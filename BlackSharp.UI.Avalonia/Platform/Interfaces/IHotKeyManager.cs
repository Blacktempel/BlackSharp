// SPDX-License-Identifier: MPL-2.0

using Avalonia.Controls;
using BlackSharp.MVVM.Platform.Interfaces;
using System.Windows.Input;

namespace BlackSharp.UI.Avalonia.Platform.Interfaces
{
    /// <summary>
    /// Manages global hot keys associated with a top-level window.
    /// </summary>
    /// <typeparam name="TIdentifier">The enumeration type used to uniquely identify each hot key.</typeparam>
    /// <remarks>
    /// Call the manager on the Avalonia UI thread. Closing the window releases its registrations.
    /// Disposing the manager also removes its configured bindings.
    /// </remarks>
    public interface IHotKeyManager<TIdentifier> : IDisposable
        where TIdentifier : Enum
    {
        #region Public

        /// <summary>
        /// Enables global hot key handling for the window and applies configured bindings.
        /// </summary>
        /// <param name="topLevel">The window that owns the registrations.</param>
        /// <exception cref="ArgumentNullException"><paramref name="topLevel"/> is null.</exception>
        /// <exception cref="InvalidOperationException">Another window already owns the manager.</exception>
        void EnableHotKeyHandling(TopLevel topLevel);

        /// <summary>
        /// Releases the active registrations for the specified window.
        /// </summary>
        /// <param name="topLevel">The window that owns the registrations.</param>
        /// <exception cref="ArgumentNullException"><paramref name="topLevel"/> is null.</exception>
        void DisableHotKeyHandling(TopLevel topLevel);

        /// <summary>
        /// Configures a hot key for the specified command.
        /// </summary>
        /// <param name="hotKey">The shortcut ID and the integer values of the Avalonia key and modifiers.</param>
        /// <param name="command">The command to execute when the shortcut is activated.</param>
        /// <param name="description">
        /// The localized label for the Wayland shortcut portal. A blank or null label uses the shortcut ID.
        /// </param>
        /// <remarks>
        /// Configuring an existing shortcut ID replaces its binding and command.
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="hotKey"/> or <paramref name="command"/> is null.</exception>
        /// <exception cref="ArgumentException">The key or modifier combination is unsupported.</exception>
        void RegisterHotKey(IHotKey<TIdentifier> hotKey, ICommand command, string description = null);

        /// <summary>
        /// Removes a hot key binding and releases its active registration.
        /// </summary>
        /// <param name="hotKey">The hot key whose ID identifies the binding to remove.</param>
        /// <exception cref="ArgumentNullException"><paramref name="hotKey"/> is null.</exception>
        void UnregisterHotKey(IHotKey<TIdentifier> hotKey);

        /// <summary>
        /// Removes all configured bindings and releases their active registrations.
        /// </summary>
        void ClearHotKeys();

        #endregion

        #region Events

        /// <summary>
        /// Occurs on the UI thread when the desktop backend reports a registration or session error.
        /// </summary>
        event EventHandler<Exception> RegistrationFailed;

        #endregion
    }
}
