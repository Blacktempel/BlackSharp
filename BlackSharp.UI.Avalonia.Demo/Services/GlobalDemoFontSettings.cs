// SPDX-License-Identifier: MPL-2.0

using BlackSharp.UI.Avalonia.Global;

namespace BlackSharp.UI.Avalonia.Demo.Services
{
    /// <summary>
    /// Provides access to the library's shared font size.
    /// </summary>
    internal sealed class GlobalDemoFontSettings : IDemoFontSettings
    {
        #region Properties

        /// <summary>
        /// Gets or sets the shared font size in device-independent pixels.
        /// </summary>
        /// <remarks>The property forwards to <see cref="GlobalFontSettings.FontSize"/>.</remarks>
        public double FontSize
        {
            get => GlobalFontSettings.Current.FontSize;
            set => GlobalFontSettings.Current.FontSize = value;
        }

        #endregion
    }
}
