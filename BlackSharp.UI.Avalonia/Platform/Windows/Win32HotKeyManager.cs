// SPDX-License-Identifier: MPL-2.0

using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.Win32.Input;
using BlackSharp.MVVM.Platform.Interfaces;
using BlackSharp.UI.Avalonia.Platform.Interfaces;
using BlackSharp.UI.Avalonia.Platform.Windows.Interop;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Input;

using PlatformOperatingSystem = BlackSharp.Core.Platform.OperatingSystem;
using WindowsKernel32 = BlackSharp.Core.Interop.Windows.Native.Kernel32;
using WindowsUser32 = BlackSharp.Core.Interop.Windows.Native.User32;

namespace BlackSharp.UI.Avalonia.Platform.Windows
{
    /// <summary>
    /// Registers global hot keys with a Win32 window.
    /// </summary>
    /// <typeparam name="TIdentifier">The enumeration type that identifies each hot key.</typeparam>
    public sealed class Win32HotKeyManager<TIdentifier> : IHotKeyManager<TIdentifier>
        where TIdentifier : Enum
    {
        #region Fields

        /// <summary>
        /// Identifies a hot key that is absent from the Win32 registry.
        /// </summary>
        private const int ErrorHotKeyNotRegistered = 1419;

        /// <summary>
        /// Identifies an invalid window handle.
        /// </summary>
        private const int ErrorInvalidWindowHandle = 1400;

        /// <summary>
        /// Combines the modifier flags accepted by the Win32 hot key manager.
        /// </summary>
        private const KeyModifiers SupportedModifiers = KeyModifiers.Alt | KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Meta;

        /// <summary>
        /// Stores requested bindings by application identifier.
        /// </summary>
        private readonly Dictionary<TIdentifier, Win32HotKey> _bindings = new();

        /// <summary>
        /// Stores active bindings by native hot key identifier.
        /// </summary>
        private readonly Dictionary<int, Win32HotKey> _registered = new();

        /// <summary>
        /// Holds native identifiers retired during the current dispatcher turn.
        /// </summary>
        private readonly List<ushort> _retiredIDs = new();

        /// <summary>
        /// Holds the window associated with the active manager.
        /// </summary>
        private TopLevel _topLevel;

        /// <summary>
        /// Holds the Win32 window handle used for registration.
        /// </summary>
        private IntPtr _windowHandle;

        /// <summary>
        /// Indicates whether the manager is disposed.
        /// </summary>
        private bool _disposed;

        #endregion

        #region Public

        /// <inheritdoc/>
        /// <exception cref="PlatformNotSupportedException">The process is not running on Windows.</exception>
        /// <exception cref="InvalidOperationException">Another window owns the manager or the window has no native handle.</exception>
        public void EnableHotKeyHandling(TopLevel topLevel)
        {
            VerifyAccess();
            ArgumentNullException.ThrowIfNull(topLevel);

            if (!PlatformOperatingSystem.IsWindows())
            {
                throw new PlatformNotSupportedException("Win32 global hot keys require a Windows desktop session.");
            }

            if (_topLevel == topLevel)
            {
                return;
            }

            if (_topLevel != null)
            {
                throw new InvalidOperationException("The hot key manager is already enabled for another window.");
            }

            var handle = topLevel.TryGetPlatformHandle();

            if (handle == null || handle.Handle == IntPtr.Zero)
            {
                throw new InvalidOperationException("The window has no native handle for hot key registration.");
            }

            Win32Properties.AddWndProcHookCallback(topLevel, WndProc);

            _topLevel     = topLevel;
            _windowHandle = handle.Handle;

            _topLevel.Closed += TopLevelClosed;

            // Register the bindings that were requested before a window was attached.
            foreach (var binding in _bindings.Values)
            {
                RegisterNative(binding);
            }
        }

        /// <inheritdoc/>
        public void DisableHotKeyHandling(TopLevel topLevel)
        {
            VerifyAccess();
            ArgumentNullException.ThrowIfNull(topLevel);

            if (_topLevel == topLevel)
            {
                Disable();
            }
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentException">The key or modifier combination is unsupported on Windows.</exception>
        public void RegisterHotKey(IHotKey<TIdentifier> hotKey, ICommand command, string description = null)
        {
            VerifyAccess();

            ArgumentNullException.ThrowIfNull(hotKey);
            ArgumentNullException.ThrowIfNull(command);

            var key = (Key)hotKey.Key;

            if (key == Key.None)
            {
                UnregisterHotKey(hotKey);

                return;
            }

            if (key is Key.F12 or Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt
                    or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin)
            {
                throw new ArgumentException($"Unsupported Win32 hot key: {key}.", nameof(hotKey));
            }

            var virtualKey = (uint)KeyInterop.VirtualKeyFromKey(key);
            var modifiers  = (KeyModifiers)hotKey.Modifiers;

            if (virtualKey == 0 || (modifiers & ~SupportedModifiers) != 0)
            {
                throw new ArgumentException("Unsupported Win32 hot key combination.", nameof(hotKey));
            }

            if (_bindings.TryGetValue(hotKey.ID, out var previous))
            {
                if (previous.VirtualKey == virtualKey && previous.Modifiers == (uint)modifiers)
                {
                    previous.Command = command;

                    if (_topLevel != null && previous.NativeID == 0)
                    {
                        RegisterNative(previous);
                    }

                    return;
                }

                UnregisterNative(previous);
            }

            var binding = new Win32HotKey(hotKey.ID, virtualKey, (uint)modifiers, command);
            _bindings[hotKey.ID] = binding;

            if (_topLevel != null)
            {
                RegisterNative(binding);
            }
        }

        /// <inheritdoc/>
        public void UnregisterHotKey(IHotKey<TIdentifier> hotKey)
        {
            VerifyAccess();

            ArgumentNullException.ThrowIfNull(hotKey);

            if (_bindings.Remove(hotKey.ID, out var binding))
            {
                UnregisterNative(binding);
            }
        }

        /// <inheritdoc/>
        public void ClearHotKeys()
        {
            VerifyAccess();
            ReleaseRegistrations();

            _bindings.Clear();
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            Dispatcher.UIThread.VerifyAccess();

            if (_disposed)
            {
                return;
            }

            _disposed = true;
            Disable();

            _bindings.Clear();
            ReleaseRetiredIDs();
        }

        #endregion

        #region Private

        /// <summary>
        /// Verifies UI-thread access and checks whether the manager is disposed.
        /// </summary>
        private void VerifyAccess()
        {
            Dispatcher.UIThread.VerifyAccess();
            ObjectDisposedException.ThrowIf(_disposed, this);
        }

        /// <summary>
        /// Releases the registrations for the closing window.
        /// </summary>
        /// <param name="sender">The closing window.</param>
        /// <param name="args">The window event arguments.</param>
        private void TopLevelClosed(object sender, EventArgs args)
        {
            Disable(true);
            ReleaseRetiredIDs();
        }

        /// <summary>
        /// Releases the Win32 registrations and detaches the window.
        /// </summary>
        /// <param name="windowClosed">Whether the associated window closed.</param>
        private void Disable(bool windowClosed = false)
        {
            if (_topLevel == null)
            {
                return;
            }

            ReleaseRegistrations(windowClosed);
            _topLevel.Closed -= TopLevelClosed;

            Win32Properties.RemoveWndProcHookCallback(_topLevel, WndProc);

            _topLevel     = null;
            _windowHandle = IntPtr.Zero;
        }

        /// <summary>
        /// Releases each registered binding.
        /// </summary>
        /// <param name="windowClosed">Whether the associated window closed.</param>
        private void ReleaseRegistrations(bool windowClosed = false)
        {
            // Release the native identifier owned by each binding.
            foreach (var binding in _bindings.Values)
            {
                UnregisterNative(binding, windowClosed);
            }
        }

        /// <summary>
        /// Allocates a shared-library hot key identifier and registers the binding with the window.
        /// </summary>
        /// <param name="binding">The requested hot key binding.</param>
        private void RegisterNative(Win32HotKey binding)
        {
            var nativeID = WindowsKernel32.GlobalAddAtom("BlackSharp.UI.Avalonia.HotKey." + Guid.NewGuid().ToString("N"));

            if (nativeID == 0)
            {
                var error = Marshal.GetLastPInvokeError();

                ReportFailure(new Win32Exception(error, $"Could not allocate a Win32 identifier for hot key '{binding.ID}'."));
                return;
            }

            if (!WindowsUser32.RegisterHotKey(_windowHandle, nativeID, binding.Modifiers, binding.VirtualKey))
            {
                var error = Marshal.GetLastPInvokeError();
                WindowsKernel32.GlobalDeleteAtom(nativeID);

                ReportFailure(new Win32Exception(error, $"Could not register Win32 hot key '{binding.ID}'."));
                return;
            }

            binding.NativeID = nativeID;
            _registered.Add(nativeID, binding);
        }

        /// <summary>
        /// Removes a binding from message dispatch and unregisters its native hot key.
        /// </summary>
        /// <param name="binding">The binding to release.</param>
        /// <param name="windowClosed">Whether the associated window closed.</param>
        private void UnregisterNative(Win32HotKey binding, bool windowClosed = false)
        {
            var nativeID = binding.NativeID;

            if (nativeID == 0)
            {
                return;
            }

            binding.NativeID = 0;
            _registered.Remove(nativeID);

            if (!WindowsUser32.UnregisterHotKey(_windowHandle, nativeID))
            {
                var error = Marshal.GetLastPInvokeError();

                if (error is not (ErrorHotKeyNotRegistered or ErrorInvalidWindowHandle) && !windowClosed)
                {
                    ReleaseAtomOnWindowClose(_topLevel, nativeID);

                    ReportFailure(new Win32Exception(error, $"Could not unregister Win32 hot key '{binding.ID}'."));
                    return;
                }
            }

            // Keep the atom reserved until queued window messages get a chance to dispatch.
            _retiredIDs.Add(nativeID);

            if (_retiredIDs.Count == 1)
            {
                Dispatcher.UIThread.Post(ReleaseRetiredIDs, DispatcherPriority.Background);
            }
        }

        /// <summary>
        /// Releases the atoms held for retired registrations.
        /// </summary>
        private void ReleaseRetiredIDs()
        {
            // Drop this manager's reference to each retired atom.
            foreach (var nativeID in _retiredIDs)
            {
                WindowsKernel32.GlobalDeleteAtom(nativeID);
            }

            _retiredIDs.Clear();
        }

        /// <summary>
        /// Releases an atom when the window associated with a failed unregistration closes.
        /// </summary>
        /// <param name="topLevel">The window associated with the atom.</param>
        /// <param name="nativeID">The atom held by the native registration.</param>
        private static void ReleaseAtomOnWindowClose(TopLevel topLevel, ushort nativeID)
        {
            topLevel.Closed += ReleaseAtom;

            void ReleaseAtom(object sender, EventArgs args)
            {
                topLevel.Closed -= ReleaseAtom;
                WindowsKernel32.GlobalDeleteAtom(nativeID);
            }
        }

        /// <summary>
        /// Queues a native failure notification on the UI thread.
        /// </summary>
        /// <param name="error">The native failure.</param>
        private void ReportFailure(Exception error)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (!_disposed)
                {
                    RegistrationFailed?.Invoke(this, error);
                }
            });
        }

        /// <summary>
        /// Executes the command for a matching Win32 hot key message.
        /// </summary>
        /// <param name="hwnd">The native window handle.</param>
        /// <param name="message">The Win32 message ID.</param>
        /// <param name="wParam">The native identifier for a hot key message.</param>
        /// <param name="lParam">The packed modifiers and virtual key for a hot key message.</param>
        /// <param name="handled">Set to true when the message matches an active binding.</param>
        /// <returns>Zero.</returns>
        private IntPtr WndProc(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (message != Shell32.WM_HOTKEY
             || hwnd != _windowHandle
             || !_registered.TryGetValue(unchecked((int)wParam.ToInt64()), out var binding))
            {
                return IntPtr.Zero;
            }

            var chord = unchecked((uint)lParam.ToInt64());

            if ((chord & ushort.MaxValue) != binding.Modifiers || (chord >> 16) != binding.VirtualKey)
            {
                return IntPtr.Zero;
            }

            handled = true;
            var command = binding.Command;

            if (command.CanExecute(null))
            {
                command.Execute(null);
            }

            return IntPtr.Zero;
        }

        #endregion

        #region Events

        /// <inheritdoc/>
        public event EventHandler<Exception> RegistrationFailed;

        #endregion

        #region Nested Types

        /// <summary>
        /// Stores a Win32 hot key and its current command.
        /// </summary>
        private sealed class Win32HotKey
        {
            #region Constructor

            /// <summary>
            /// Initializes a binding for the requested Win32 hot key.
            /// </summary>
            /// <param name="id">The application identifier.</param>
            /// <param name="virtualKey">The Win32 virtual key.</param>
            /// <param name="modifiers">The Win32 modifier bits.</param>
            /// <param name="command">The command for the hot key.</param>
            public Win32HotKey(TIdentifier id, uint virtualKey, uint modifiers, ICommand command)
            {
                ID         = id;
                VirtualKey = virtualKey;
                Modifiers  = modifiers;
                Command    = command;
            }

            #endregion

            #region Properties

            /// <summary>
            /// Gets the application hot key identifier.
            /// </summary>
            public TIdentifier ID { get; }

            /// <summary>
            /// Gets the Win32 virtual key.
            /// </summary>
            public uint VirtualKey { get; }

            /// <summary>
            /// Gets the Win32 modifier bits.
            /// </summary>
            public uint Modifiers { get; }

            /// <summary>
            /// Gets or sets the command for the binding.
            /// </summary>
            public ICommand Command { get; set; }

            /// <summary>
            /// Gets or sets the native hot key identifier.
            /// Zero means the binding is inactive.
            /// </summary>
            public ushort NativeID { get; set; }

            #endregion
        }

        #endregion
    }
}
