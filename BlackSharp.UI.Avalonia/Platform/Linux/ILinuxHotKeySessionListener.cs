// SPDX-License-Identifier: MPL-2.0

namespace BlackSharp.UI.Avalonia.Platform.Linux
{
    /// <summary>
    /// Receives notifications from a Linux hot key session.
    /// </summary>
    internal interface ILinuxHotKeySessionListener
    {
        #region Public

        /// <summary>
        /// Reports a shortcut activation.
        /// </summary>
        /// <param name="id">The activated shortcut ID.</param>
        void OnActivated(string id);

        /// <summary>
        /// Reports a shortcut registration or session failure.
        /// </summary>
        /// <param name="error">The reported failure.</param>
        void OnRegistrationFailed(Exception error);

        /// <summary>
        /// Reports a keyboard mapping change on the UI thread.
        /// </summary>
        void OnKeyboardMappingChanged();

        #endregion
    }
}
