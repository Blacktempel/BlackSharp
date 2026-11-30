// SPDX-License-Identifier: MPL-2.0

using BlackSharp.UI.Avalonia.Demo.Services;
using CommunityToolkit.Mvvm.Input;

namespace BlackSharp.UI.Avalonia.Demo.ViewModels
{
    /// <summary>
    /// Exposes the command for opening the settings demo.
    /// </summary>
    public sealed class MainWindowViewModel
    {
        #region Constructor

        /// <summary>
        /// Creates a command that asks the dialog service to open the settings demo.
        /// </summary>
        /// <param name="dialogService">The service that opens the settings demo.</param>
        /// <exception cref="ArgumentNullException"><paramref name="dialogService"/> is <see langword="null"/>.</exception>
        public MainWindowViewModel(IDemoDialogService dialogService)
        {
            ArgumentNullException.ThrowIfNull(dialogService);

            OpenSettingsCommand = new AsyncRelayCommand(dialogService.ShowSettingsAsync);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the designer launcher model with a command that completes immediately.
        /// </summary>
        public static MainWindowViewModel DesignInstance { get; } = new(new DesignDialogService());

        /// <summary>
        /// Gets the command for opening the settings demo.
        /// </summary>
        public IAsyncRelayCommand OpenSettingsCommand { get; }

        #endregion

        #region Nested Types

        /// <summary>
        /// Supplies a completed task for the designer's settings command.
        /// </summary>
        private sealed class DesignDialogService : IDemoDialogService
        {
            #region Public

            /// <summary>
            /// Returns a completed task.
            /// </summary>
            /// <returns>The completed task for the command.</returns>
            public Task ShowSettingsAsync() => Task.CompletedTask;

            #endregion
        }

        #endregion
    }
}
