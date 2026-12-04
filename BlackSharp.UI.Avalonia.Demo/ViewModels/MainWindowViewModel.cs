// SPDX-License-Identifier: MPL-2.0

using BlackSharp.UI.Avalonia.Demo.Services;
using CommunityToolkit.Mvvm.Input;

namespace BlackSharp.UI.Avalonia.Demo.ViewModels
{
    /// <summary>
    /// The main window view model.
    /// </summary>
    public sealed class MainWindowViewModel
    {
        #region Constructor

        /// <summary>
        /// Creates the commands that open the demos through the dialog service.
        /// </summary>
        /// <param name="dialogService">The service that opens the demo dialogs.</param>
        /// <exception cref="ArgumentNullException"><paramref name="dialogService"/> is <see langword="null"/>.</exception>
        public MainWindowViewModel(IDemoDialogService dialogService)
        {
            ArgumentNullException.ThrowIfNull(dialogService);

            OpenSettingsCommand       = new AsyncRelayCommand(dialogService.ShowSettingsAsync);
            OpenSingleLineTabsCommand = new AsyncRelayCommand(dialogService.ShowSingleLineTabsAsync);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the designer launcher model with commands that complete immediately.
        /// </summary>
        public static MainWindowViewModel DesignInstance { get; } = new(new DesignDialogService());

        /// <summary>
        /// Gets the command for opening the settings demo.
        /// </summary>
        public IAsyncRelayCommand OpenSettingsCommand { get; }

        /// <summary>
        /// Gets the command for opening the single-line tabs demo.
        /// </summary>
        public IAsyncRelayCommand OpenSingleLineTabsCommand { get; }

        #endregion

        #region Nested Types

        /// <summary>
        /// Supplies completed tasks for the designer's demo commands.
        /// </summary>
        private sealed class DesignDialogService : IDemoDialogService
        {
            #region Public

            /// <summary>
            /// Returns a completed task.
            /// </summary>
            /// <returns>A completed task.</returns>
            public Task ShowSettingsAsync() => Task.CompletedTask;

            /// <summary>
            /// Returns a completed task.
            /// </summary>
            /// <returns>A completed task.</returns>
            public Task ShowSingleLineTabsAsync() => Task.CompletedTask;

            #endregion
        }

        #endregion
    }
}
