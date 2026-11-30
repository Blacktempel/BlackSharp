// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using BlackSharp.UI.Avalonia.Demo.Services;
using BlackSharp.UI.Avalonia.Demo.ViewModels;
using BlackSharp.UI.Avalonia.Demo.Views;
using Microsoft.Win32;
using System.Security;

namespace BlackSharp.UI.Avalonia.Demo
{
    /// <summary>
    /// Sets up the desktop demo.
    /// </summary>
    public sealed class App : Application
    {
        #region Public

        /// <summary>
        /// Loads the application XAML.
        /// </summary>
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
            RequestedThemeVariant = GetRequestedThemeVariant();
        }

        /// <summary>
        /// Assigns the launcher as the main window for the classic desktop lifetime outside design mode.
        /// </summary>
        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && !Design.IsDesignMode)
            {
                var font       = new DemoFontViewModel(new GlobalDemoFontSettings());
                var mainWindow = new MainWindow();
                var dialogs    = new DemoDialogService(mainWindow, font);

                mainWindow.DataContext = new MainWindowViewModel(dialogs);
                desktop.MainWindow     = mainWindow;
            }

            base.OnFrameworkInitializationCompleted();
        }

        #endregion

        #region Private

        /// <summary>
        /// Reads the current user's Windows application theme preference in design mode.
        /// </summary>
        /// <returns>
        /// <see cref="ThemeVariant.Dark"/> for <c>AppsUseLightTheme</c> set to 0.
        /// <see cref="ThemeVariant.Light"/> for the value 1.
        /// <see cref="ThemeVariant.Default"/> for an absent or unrecognized value.
        /// The default also applies outside Windows design mode.
        /// A registry read that throws <see cref="IOException"/>, <see cref="SecurityException"/>, or
        /// <see cref="UnauthorizedAccessException"/> uses the default.
        /// </returns>
        private static ThemeVariant GetRequestedThemeVariant()
        {
            if (!Design.IsDesignMode || !OperatingSystem.IsWindows())
            {
                return ThemeVariant.Default;
            }

            const string personalizationKey =
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

            // Use the current user's application theme preference for the design preview.
            try
            {
                return Registry.GetValue(personalizationKey, "AppsUseLightTheme", null) switch
                {
                    0 => ThemeVariant.Dark,
                    1 => ThemeVariant.Light,
                    _ => ThemeVariant.Default,
                };
            }
            catch (Exception exception) when (exception is IOException or SecurityException or UnauthorizedAccessException)
            {
                return ThemeVariant.Default;
            }
        }

        #endregion
    }
}
