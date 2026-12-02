// SPDX-License-Identifier: MPL-2.0

using Avalonia.Threading;
using BlackSharp.Core.Interop.Linux.Native;
using BlackSharp.UI.Avalonia.Platform.Linux.Interop;
using System.Runtime.InteropServices;

namespace BlackSharp.UI.Avalonia.Platform.Linux
{
    /// <summary>
    /// Registers passive key grabs on an X11 root window.
    /// </summary>
    internal sealed class X11HotKeySession : IDisposable
    {
        #region Constructor

        /// <summary>
        /// Opens an X11 connection for the supplied bindings.
        /// </summary>
        /// <param name="bindings">The shortcuts to grab.</param>
        /// <param name="listener">The receiver for shortcut activations, errors and keyboard mapping changes.</param>
        public X11HotKeySession(IReadOnlyList<LinuxHotKeyBinding> bindings, ILinuxHotKeySessionListener listener)
        {
            _listener   = listener;
            _timer      = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
            _connection = LibXcb.xcb_connect(IntPtr.Zero, out var screen);

            try
            {
                if (_connection == IntPtr.Zero || LibXcb.xcb_connection_has_error(_connection) != 0)
                {
                    throw new InvalidOperationException("The X11 display could not be opened.");
                }

                var setup    = LibXcb.xcb_get_setup(_connection);
                var iterator = LibXcb.xcb_setup_roots_iterator(setup);

                // Advance to the screen selected by the display connection.
                for (int index = 0; index < screen && iterator.Remaining > 0; ++index)
                {
                    LibXcb.xcb_screen_next(ref iterator);
                }

                if (iterator.Remaining <= 0)
                {
                    throw new InvalidOperationException("The selected X11 screen was not found.");
                }

                _root = unchecked((uint)Marshal.ReadInt32(iterator.Data));
                var map = new X11KeyboardMap(_connection, setup);

                // Install the grabs for each logical shortcut.
                foreach (var binding in bindings)
                {
                    Register(binding, map);
                }

                LibXcb.xcb_flush(_connection);

                _timer.Tick += ReadEvents;
                _timer.Start();
            }
            catch
            {
                Dispose();

                throw;
            }
        }

        #endregion

        #region Fields

        /// <summary>
        /// Identifies X11 KeyPress events.
        /// </summary>
        private const byte KeyPressEvent = 2;

        /// <summary>
        /// Identifies X11 MappingNotify events.
        /// </summary>
        private const byte MappingNotifyEvent = 34;

        /// <summary>
        /// Stores the asynchronous pointer and keyboard grab mode.
        /// </summary>
        private const byte AsyncGrabMode = 1;

        /// <summary>
        /// Locates the keycode within a KeyPress event.
        /// </summary>
        private const int KeycodeOffset = 1;

        /// <summary>
        /// Locates the input state within a KeyPress event.
        /// </summary>
        private const int EventStateOffset = 28;

        /// <summary>
        /// Selects keyboard modifier bits from the X11 input state.
        /// </summary>
        private const ushort KeyboardModifierMask = 0xFF;

        /// <summary>
        /// Stores the shortcut ID for each successfully grabbed chord.
        /// </summary>
        private readonly Dictionary<int, string> _grabs = new();

        /// <summary>
        /// The receiver for shortcut activations, errors and keyboard mapping changes.
        /// </summary>
        private readonly ILinuxHotKeySessionListener _listener;

        /// <summary>
        /// Polls pending events from the grab connection on the UI thread.
        /// </summary>
        private readonly DispatcherTimer _timer;

        /// <summary>
        /// Holds the native connection that owns the grabs.
        /// </summary>
        private IntPtr _connection;

        /// <summary>
        /// Holds the root window ID of the selected screen.
        /// </summary>
        private readonly uint _root;

        #endregion

        #region Public

        /// <summary>
        /// Stops event polling and closes the X11 connection.
        /// </summary>
        public void Dispose()
        {
            _timer.Stop();
            _timer.Tick -= ReadEvents;

            if (_connection != IntPtr.Zero)
            {
                LibXcb.xcb_disconnect(_connection);
                _connection = IntPtr.Zero;
            }
        }

        #endregion

        #region Private

        /// <summary>
        /// Grabs the mapped keycodes for a logical shortcut. Releases the partial grabs if a registration fails.
        /// </summary>
        /// <param name="binding">The shortcut to grab.</param>
        /// <param name="map">The X server's keyboard map.</param>
        private void Register(LinuxHotKeyBinding binding, X11KeyboardMap map)
        {
            var acquired = new List<int>();

            try
            {
                var modifiers = map.GetModifiers(binding.Modifiers);
                var lockMask  = map.LockMask & ~modifiers;

                // Grab each keycode assigned to the key symbol.
                foreach (var keycode in map.FindKeycodes(binding.KeyName))
                {
                    // Register each combination of lock modifiers for the same shortcut.
                    for (int locks = lockMask; ; locks = (locks - 1) & lockMask)
                    {
                        var mask  = (ushort)(modifiers | locks);
                        var chord = GetChord(keycode, mask);

                        if (_grabs.ContainsKey(chord))
                        {
                            throw new InvalidOperationException($"The X11 hot key '{binding.ID}' duplicates another binding.");
                        }

                        var cookie = LibXcb.xcb_grab_key_checked(
                            _connection, 0, _root, mask, keycode, AsyncGrabMode, AsyncGrabMode);

                        var error = LibXcb.xcb_request_check(_connection, cookie);

                        if (error != IntPtr.Zero)
                        {
                            var errorCode = Marshal.ReadByte(error, 1);
                            LibC.free(error);

                            throw new InvalidOperationException($"The X server rejected hot key '{binding.ID}' (error {errorCode}).");
                        }

                        _grabs.Add(chord, binding.ID);
                        acquired.Add(chord);

                        if (locks == 0)
                        {
                            break;
                        }
                    }
                }

                if (acquired.Count == 0)
                {
                    throw new InvalidOperationException($"The X11 keyboard does not map the key '{binding.KeyName}' for '{binding.ID}'.");
                }
            }
            catch (InvalidOperationException error)
            {
                // Release the chords successfully grabbed for the failed binding.
                foreach (var chord in acquired)
                {
                    _grabs.Remove(chord);
                    LibXcb.xcb_ungrab_key(_connection, (byte)(chord >> 8), _root, (ushort)(chord & KeyboardModifierMask));
                }

                _listener.OnRegistrationFailed(error);
            }
        }

        /// <summary>
        /// Dispatches available key presses and handles mapping changes.
        /// </summary>
        /// <param name="sender">The polling timer.</param>
        /// <param name="args">The timer event arguments.</param>
        private void ReadEvents(object sender, EventArgs args)
        {
            bool mappingChanged = false;

            // Read each pending event and free its native buffer.
            while (true)
            {
                var message = LibXcb.xcb_poll_for_event(_connection);

                if (message == IntPtr.Zero)
                {
                    break;
                }

                try
                {
                    switch (Marshal.ReadByte(message))
                    {
                        case KeyPressEvent:
                        {
                            var keycode   = Marshal.ReadByte(message, KeycodeOffset);
                            var modifiers = (ushort)(Marshal.ReadInt16(message, EventStateOffset) & KeyboardModifierMask);

                            if (_grabs.TryGetValue(GetChord(keycode, modifiers), out var id))
                            {
                                _listener.OnActivated(id);
                            }
                        } break;
                        case MappingNotifyEvent:
                        {
                            mappingChanged = true;
                        } break;
                    }
                }
                finally
                {
                    LibC.free(message);
                }
            }

            if (LibXcb.xcb_connection_has_error(_connection) != 0)
            {
                Dispose();
                _listener.OnRegistrationFailed(new InvalidOperationException("The X11 hot key connection was lost."));
            }
            else if (mappingChanged)
            {
                _listener.OnKeyboardMappingChanged();
            }
        }

        /// <summary>
        /// Combines the keycode and modifier bits in a lookup key.
        /// </summary>
        /// <param name="keycode">The X11 keycode.</param>
        /// <param name="modifiers">The X11 keyboard state bits.</param>
        /// <returns>The packed lookup key.</returns>
        private static int GetChord(byte keycode, ushort modifiers)
        {
            return (keycode << 8) | modifiers;
        }

        #endregion
    }
}
