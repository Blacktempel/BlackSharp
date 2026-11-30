// SPDX-License-Identifier: MPL-2.0

using BlackSharp.MVVM.ComponentModel;
using BlackSharp.UI.Avalonia.Demo.Services;
using CommunityToolkit.Mvvm.Input;

namespace BlackSharp.UI.Avalonia.Demo.ViewModels
{
    /// <summary>
    /// Stores sample category selections. Exposes the font editor used by the settings demo.
    /// </summary>
    public sealed class SettingsDemoViewModel : ViewModelBase
    {
        #region Constructor

        /// <summary>
        /// Stores the supplied font model. Creates the close command. Creates the font reset command.
        /// </summary>
        /// <param name="font">The font model edited by the settings demo.</param>
        /// <exception cref="ArgumentNullException"><paramref name="font"/> is <see langword="null"/>.</exception>
        public SettingsDemoViewModel(DemoFontViewModel font)
        {
            ArgumentNullException.ThrowIfNull(font);

            Font             = font;
            CloseCommand     = new RelayCommand(RequestClose);
            ResetFontCommand = new RelayCommand(ResetFont);
        }

        #endregion

        #region Fields

        /// <summary>
        /// Stores the selected General category.
        /// </summary>
        private string _selectedGeneralCategory = "Appearance";

        /// <summary>
        /// Stores the selected Behavior category.
        /// </summary>
        private string _selectedBehaviorCategory = "Navigation";

        #endregion

        #region Properties

        /// <summary>
        /// Gets the designer settings model with a font size stored in memory.
        /// </summary>
        public static SettingsDemoViewModel DesignInstance { get; } = new(new DemoFontViewModel(new DesignFontSettings()));

        /// <summary>
        /// Gets the supplied font model.
        /// </summary>
        public DemoFontViewModel Font { get; }

        /// <summary>
        /// Gets the General tab's sample categories.
        /// </summary>
        public IReadOnlyList<string> GeneralCategories { get; } = ["Appearance", "Language"];

        /// <summary>
        /// Gets the Behavior tab's sample categories.
        /// </summary>
        public IReadOnlyList<string> BehaviorCategories { get; } = ["Navigation", "Notifications"];

        /// <summary>
        /// Gets or sets the selected General category.
        /// </summary>
        public string SelectedGeneralCategory
        {
            get => _selectedGeneralCategory;
            set
            {
                if (SetField(ref _selectedGeneralCategory, value))
                {
                    OnPropertyChanged(nameof(IsAppearanceSelected));
                }
            }
        }

        /// <summary>
        /// Gets or sets the selected Behavior category.
        /// </summary>
        public string SelectedBehaviorCategory
        {
            get => _selectedBehaviorCategory;
            set
            {
                if (SetField(ref _selectedBehaviorCategory, value))
                {
                    OnPropertyChanged(nameof(IsNavigationSelected));
                }
            }
        }

        /// <summary>
        /// Gets whether the selected General category matches the first entry in <see cref="GeneralCategories"/>.
        /// </summary>
        public bool IsAppearanceSelected => SelectedGeneralCategory == GeneralCategories[0];

        /// <summary>
        /// Gets whether the selected Behavior category matches the first entry in <see cref="BehaviorCategories"/>.
        /// </summary>
        public bool IsNavigationSelected => SelectedBehaviorCategory == BehaviorCategories[0];

        /// <summary>
        /// Gets the command that raises <see cref="CloseRequested"/>.
        /// </summary>
        public IRelayCommand CloseCommand { get; }

        /// <summary>
        /// Gets the command that sets the font model to <see cref="DemoFontViewModel.DefaultFontSize"/>.
        /// </summary>
        public IRelayCommand ResetFontCommand { get; }

        #endregion

        #region Private

        /// <summary>
        /// Notifies subscribers that the dialog should close.
        /// </summary>
        private void RequestClose() => CloseRequested?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// Restores the font model's default size.
        /// </summary>
        private void ResetFont() => Font.FontSize = DemoFontViewModel.DefaultFontSize;

        #endregion

        #region Events

        /// <summary>
        /// Raised when the close command requests that the dialog close.
        /// </summary>
        public event EventHandler CloseRequested;

        #endregion

        #region Nested Types

        /// <summary>
        /// Holds the designer's font size in memory.
        /// </summary>
        private sealed class DesignFontSettings : IDemoFontSettings
        {
            #region Properties

            /// <summary>
            /// Gets or sets the designer's font size in device-independent pixels.
            /// </summary>
            public double FontSize { get; set; } = DemoFontViewModel.DefaultFontSize;

            #endregion
        }

        #endregion
    }
}
