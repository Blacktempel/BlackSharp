// SPDX-License-Identifier: MPL-2.0

using Avalonia.Controls;
using BlackSharp.UI.Avalonia.Demo.ViewModels;
using BlackSharp.UI.Avalonia.Demo.Views;

namespace BlackSharp.UI.Avalonia.Demo.Services
{
    /// <summary>
    /// Opens the demos as owned modal dialogs.
    /// </summary>
    internal sealed class DemoDialogService : IDemoDialogService
    {
        #region Constructor

        /// <summary>
        /// Stores the owner window. Stores the font model passed to each settings dialog.
        /// </summary>
        /// <param name="owner">The window that owns the demo dialogs.</param>
        /// <param name="font">The font model shared by the settings dialogs.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="owner"/> or <paramref name="font"/> is null.
        /// </exception>
        public DemoDialogService(Window owner, DemoFontViewModel font)
        {
            _owner = owner ?? throw new ArgumentNullException(nameof(owner));
            _font  = font  ?? throw new ArgumentNullException(nameof(font));
        }

        #endregion

        #region Fields

        /// <summary>
        /// Stores the owner of the demo dialogs.
        /// </summary>
        private readonly Window _owner;

        /// <summary>
        /// Stores the font model reused by each settings dialog.
        /// </summary>
        private readonly DemoFontViewModel _font;

        #endregion

        #region Public

        /// <summary>
        /// Opens a settings window with the shared font model.
        /// </summary>
        /// <returns>A task that completes when the modal dialog closes.</returns>
        public async Task ShowSettingsAsync()
        {
            var model  = new SettingsDemoViewModel(_font);
            var dialog = new SettingsDemoWindow { DataContext = model };

            // Scope the close request subscription to this modal dialog.
            model.CloseRequested += CloseDialog;

            try
            {
                await dialog.ShowDialog(_owner);
            }
            finally
            {
                model.CloseRequested -= CloseDialog;
            }

            void CloseDialog(object sender, EventArgs e)
            {
                dialog.Close();
            }
        }

        /// <summary>
        /// Opens the single-line tabs window.
        /// </summary>
        /// <returns>A task that completes when the modal dialog closes.</returns>
        public Task ShowSingleLineTabsAsync()
        {
            return new SingleLineTabsDemoWindow().ShowDialog(_owner);
        }

        #endregion
    }
}
