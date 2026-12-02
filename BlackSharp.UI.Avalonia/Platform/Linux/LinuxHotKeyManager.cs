// SPDX-License-Identifier: MPL-2.0

using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using BlackSharp.MVVM.Platform.Interfaces;
using BlackSharp.UI.Avalonia.Platform.Interfaces;
using System.Windows.Input;

using PlatformOperatingSystem = BlackSharp.Core.Platform.OperatingSystem;

namespace BlackSharp.UI.Avalonia.Platform.Linux
{
    /// <summary>
    /// Manages global hot keys on X11 and through the Wayland desktop portal.
    /// </summary>
    /// <typeparam name="TIdentifier">The enumeration type that identifies each hot key.</typeparam>
    /// <remarks>
    /// Call the manager on the Avalonia UI thread. The Wayland portal allows the user to choose the bindings.
    /// </remarks>
    public sealed class LinuxHotKeyManager<TIdentifier> : IHotKeyManager<TIdentifier>
        where TIdentifier : Enum
    {
        #region Fields

        /// <summary>
        /// Stores the requested binding for each shortcut ID.
        /// </summary>
        private readonly Dictionary<string, LinuxHotKeyBinding> _bindings = new(StringComparer.Ordinal);

        /// <summary>
        /// Holds the window associated with the active manager.
        /// </summary>
        private TopLevel _topLevel;

        /// <summary>
        /// Owns the current desktop registrations.
        /// </summary>
        private IDisposable _session;

        /// <summary>
        /// Identifies the desktop session for queued callbacks.
        /// </summary>
        private long _generation;

        /// <summary>
        /// Indicates whether a registration refresh is queued.
        /// </summary>
        private bool _refreshQueued;

        /// <summary>
        /// Indicates whether the manager is disposed.
        /// </summary>
        private bool _disposed;

        #endregion

        #region Public

        /// <inheritdoc/>
        /// <exception cref="PlatformNotSupportedException">The process is not running on Linux.</exception>
        /// <exception cref="InvalidOperationException">Another window already owns the manager.</exception>
        public void EnableHotKeyHandling(TopLevel topLevel)
        {
            VerifyAccess();

            ArgumentNullException.ThrowIfNull(topLevel);

            if (!PlatformOperatingSystem.IsLinux())
            {
                throw new PlatformNotSupportedException("Linux global hot keys require a Linux desktop session.");
            }

            if (_topLevel == topLevel)
            {
                return;
            }

            if (_topLevel != null)
            {
                throw new InvalidOperationException("The hot key manager is already enabled for another window.");
            }

            _topLevel = topLevel;
            _topLevel.Closed += TopLevelClosed;

            QueueRefresh();
        }

        /// <inheritdoc/>
        public void DisableHotKeyHandling(TopLevel topLevel)
        {
            VerifyAccess();

            ArgumentNullException.ThrowIfNull(topLevel);

            if (_topLevel != null && _topLevel == topLevel)
            {
                Disable();
            }
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentException">The key or modifier combination is unsupported.</exception>
        public void RegisterHotKey(IHotKey<TIdentifier> hotKey, ICommand command, string description = null)
        {
            VerifyAccess();

            ArgumentNullException.ThrowIfNull(hotKey);
            ArgumentNullException.ThrowIfNull(command);

            if ((Key)hotKey.Key == Key.None)
            {
                UnregisterHotKey(hotKey);

                return;
            }

            var id      = hotKey.ID.ToString();
            var binding = LinuxHotKeyBinding.Create(id, (Key)hotKey.Key, (KeyModifiers)hotKey.Modifiers, description, command);

            _bindings.TryGetValue(id, out var previous);
            _bindings[id] = binding;

            if (previous == null || previous with { Command = command } != binding)
            {
                QueueRefresh();
            }
        }

        /// <inheritdoc/>
        public void UnregisterHotKey(IHotKey<TIdentifier> hotKey)
        {
            VerifyAccess();

            ArgumentNullException.ThrowIfNull(hotKey);

            if (_bindings.Remove(hotKey.ID.ToString()))
            {
                QueueRefresh();
            }
        }

        /// <inheritdoc/>
        public void ClearHotKeys()
        {
            VerifyAccess();

            _bindings.Clear();
            CloseSession();
        }

        /// <summary>
        /// Releases the desktop registrations and detaches the window.
        /// </summary>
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
        }

        #endregion

        #region Private

        /// <summary>
        /// Verifies the UI thread and the manager's lifetime.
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
            Disable();
        }

        /// <summary>
        /// Detaches the window and closes the desktop session.
        /// </summary>
        private void Disable()
        {
            if (_topLevel != null)
            {
                _topLevel.Closed -= TopLevelClosed;
                _topLevel = null;
            }

            CloseSession();
        }

        /// <summary>
        /// Disposes the desktop session and invalidates its queued callbacks.
        /// </summary>
        private void CloseSession()
        {
            ++_generation;

            _session?.Dispose();
            _session = null;
        }

        /// <summary>
        /// Queues a refresh for the current batch of binding changes.
        /// </summary>
        private void QueueRefresh()
        {
            if (_topLevel == null || _refreshQueued)
            {
                return;
            }

            ++_generation;

            _refreshQueued = true;
            Dispatcher.UIThread.Post(Refresh, DispatcherPriority.Background);
        }

        /// <summary>
        /// Opens a desktop session for the current set of bindings.
        /// </summary>
        private void Refresh()
        {
            _refreshQueued = false;
            CloseSession();

            if (_topLevel == null || _bindings.Count == 0)
            {
                return;
            }

            var generation = _generation;
            var bindings   = _bindings.Values.ToArray();
            var listener   = new SessionListener(this, generation);

            try
            {
                if (IsWaylandSession())
                {
                    var handle = _topLevel.TryGetPlatformHandle();

                    var parent = handle?.HandleDescriptor == "XID" && handle.Handle != IntPtr.Zero
                        ? $"x11:{handle.Handle.ToInt64():x}"
                        : string.Empty;

                    _session = new WaylandHotKeySession(parent, bindings, listener);
                }
                else
                {
                    _session = new X11HotKeySession(bindings, listener);
                }
            }
            catch (Exception error)
            {
                PostFailure(generation, error);
            }
        }

        /// <summary>
        /// Checks the session type and Wayland socket environment variables.
        /// </summary>
        /// <returns>Whether the process is running in a Wayland session.</returns>
        private static bool IsWaylandSession()
        {
            var sessionType = Environment.GetEnvironmentVariable("XDG_SESSION_TYPE");

            if (string.Equals(sessionType, "x11", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return string.Equals(sessionType, "wayland", StringComparison.OrdinalIgnoreCase)
                || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"));
        }

        /// <summary>
        /// Queues execution of the current command for an activation.
        /// </summary>
        /// <param name="generation">The session that sent the activation.</param>
        /// <param name="id">The shortcut ID.</param>
        private void PostActivation(long generation, string id)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (generation == _generation && _bindings.TryGetValue(id, out var binding) && binding.Command.CanExecute(null))
                {
                    binding.Command.Execute(null);
                }
            });
        }

        /// <summary>
        /// Queues a failure notification for the current session.
        /// </summary>
        /// <param name="generation">The session that reported the failure.</param>
        /// <param name="error">The registration or session error.</param>
        private void PostFailure(long generation, Exception error)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (generation == _generation)
                {
                    RegistrationFailed?.Invoke(this, error);
                }
            });
        }

        #endregion

        #region Events

        /// <inheritdoc/>
        public event EventHandler<Exception> RegistrationFailed;

        #endregion

        #region Nested Types

        /// <summary>
        /// Relays notifications from a desktop session to the manager.
        /// </summary>
        private sealed class SessionListener : ILinuxHotKeySessionListener
        {
            #region Constructor

            /// <summary>
            /// Associates the listener with the manager and the desktop session generation.
            /// </summary>
            /// <param name="manager">The manager that owns the session.</param>
            /// <param name="generation">The generation of the session.</param>
            public SessionListener(LinuxHotKeyManager<TIdentifier> manager, long generation)
            {
                _manager    = manager;
                _generation = generation;
            }

            #endregion

            #region Fields

            /// <summary>
            /// The manager that receives the session notifications.
            /// </summary>
            private readonly LinuxHotKeyManager<TIdentifier> _manager;

            /// <summary>
            /// The generation of the session associated with this listener.
            /// </summary>
            private readonly long _generation;

            #endregion

            #region Public

            /// <inheritdoc/>
            public void OnActivated(string id)
            {
                _manager.PostActivation(_generation, id);
            }

            /// <inheritdoc/>
            public void OnRegistrationFailed(Exception error)
            {
                _manager.PostFailure(_generation, error);
            }

            /// <inheritdoc/>
            public void OnKeyboardMappingChanged()
            {
                if (_generation == _manager._generation)
                {
                    _manager.QueueRefresh();
                }
            }

            #endregion
        }

        #endregion
    }
}
