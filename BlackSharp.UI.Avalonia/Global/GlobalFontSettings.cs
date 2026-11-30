// SPDX-License-Identifier: MPL-2.0

using Avalonia.Media;
using BlackSharp.MVVM.ComponentModel;

namespace BlackSharp.UI.Avalonia.Global
{
    /// <summary>
    /// Stores observable font preferences.
    /// </summary>
    public sealed class GlobalFontSettings : ViewModelBase
    {
        #region Constructor

        /// <summary>
        /// Creates the settings with the font manager's default family.
        /// The initial size is <see cref="DefaultFontSize"/>.
        /// </summary>
        private GlobalFontSettings()
        {
        }

        #endregion

        #region Fields

        /// <summary>
        /// The default font size in device-independent pixels.
        /// </summary>
        public const double DefaultFontSize = 12.0;

        /// <summary>
        /// Stores the selected font family.
        /// </summary>
        private FontFamily _fontFamily = FontManager.Current.DefaultFontFamily;

        /// <summary>
        /// Stores the selected font size in device-independent pixels.
        /// </summary>
        private double _fontSize = DefaultFontSize;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the shared font settings instance.
        /// </summary>
        public static GlobalFontSettings Current { get; } = new();

        /// <summary>
        /// Gets or sets the selected font family.
        /// </summary>
        /// <remarks>A null value selects the font manager's default family.</remarks>
        public FontFamily FontFamily
        {
            get => _fontFamily;
            set => SetField(ref _fontFamily, value ?? FontManager.Current.DefaultFontFamily);
        }

        /// <summary>
        /// Gets or sets the selected font size in device-independent pixels.
        /// </summary>
        /// <remarks>Values that are not greater than zero use <see cref="DefaultFontSize"/>.</remarks>
        public double FontSize
        {
            get => _fontSize;
            set => SetField(ref _fontSize, value > 0.0 ? value : DefaultFontSize);
        }

        #endregion

        #region Public

        /// <summary>
        /// Looks up an installed font family by case-insensitive name.
        /// </summary>
        /// <param name="name">The family name. A blank or null name selects the default family.</param>
        /// <returns>The matching family, or the font manager's default family if no match is found.</returns>
        public static FontFamily ResolveFontFamily(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return FontManager.Current.DefaultFontFamily;
            }

            return FontManager.Current.SystemFonts.FirstOrDefault(
                font => string.Equals(font.Name, name, StringComparison.OrdinalIgnoreCase),
                FontManager.Current.DefaultFontFamily);
        }

        /// <summary>
        /// Sorts the installed font-family names using the current culture. The comparison ignores case.
        /// </summary>
        /// <returns>The sorted font-family names.</returns>
        public static IReadOnlyList<string> GetSystemFontFamilies()
        {
            return FontManager.Current.SystemFonts
                .Select(font => font.Name)
                .OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase)
                .ToArray();
        }

        #endregion
    }
}
