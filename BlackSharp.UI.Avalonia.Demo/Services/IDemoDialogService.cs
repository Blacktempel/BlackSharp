// SPDX-License-Identifier: MPL-2.0

namespace BlackSharp.UI.Avalonia.Demo.Services
{
    /// <summary>
    /// Provides access to the settings demo dialog.
    /// </summary>
    public interface IDemoDialogService
    {
        #region Public

        /// <summary>
        /// Opens the settings demo.
        /// </summary>
        /// <returns>A task that completes when the request finishes.
        /// An opened dialog completes the request on close.</returns>
        Task ShowSettingsAsync();

        #endregion
    }
}
