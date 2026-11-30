// SPDX-License-Identifier: MPL-2.0

using Avalonia;

namespace BlackSharp.UI.Avalonia.Demo
{
    /// <summary>
    /// Starts the Avalonia desktop demo.
    /// </summary>
    public static class Program
    {
        #region Public

        /// <summary>
        /// Runs the application with the classic desktop lifetime.
        /// </summary>
        /// <param name="args">The arguments passed to the desktop lifetime.</param>
        [STAThread]
        public static void Main(string[] args)
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        /// <summary>
        /// Configures the demo application builder with platform detection.
        /// </summary>
        /// <returns>The builder for the demo's <see cref="App"/>.</returns>
        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder
                .Configure<App>()
                .UsePlatformDetect()
                .WithInterFont();
        }

        #endregion
    }
}
