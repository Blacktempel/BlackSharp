// SPDX-License-Identifier: MPL-2.0

using BlackSharp.MVVM.ComponentModel;
using BlackSharp.UI.Avalonia.Demo.Services;
using BlackSharp.UI.Avalonia.Global;

namespace BlackSharp.UI.Avalonia.Demo.ViewModels
{
    /// <summary>
    /// Stores a normalized font size.
    /// </summary>
    public sealed class DemoFontViewModel : ViewModelBase
    {
        #region Constructor

        /// <summary>
        /// Reads the initial font size from the supplied settings.
        /// </summary>
        /// <param name="fontSettings">The settings that supply the initial font size.</param>
        /// <exception cref="ArgumentNullException"><paramref name="fontSettings"/> is <see langword="null"/>.</exception>
        public DemoFontViewModel(IDemoFontSettings fontSettings)
        {
            ArgumentNullException.ThrowIfNull(fontSettings);

            _fontSettings = fontSettings;
            _fontSize     = Normalize(fontSettings.FontSize);
        }

        #endregion

        #region Fields

        /// <summary>
        /// The minimum selectable font size in device-independent pixels.
        /// </summary>
        public const double MinimumFontSize = 8;

        /// <summary>
        /// The maximum selectable font size in device-independent pixels.
        /// </summary>
        public const double MaximumFontSize = 28;

        /// <summary>
        /// The baseline font size in device-independent pixels.
        /// </summary>
        public const double DefaultFontSize = GlobalFontSettings.DefaultFontSize;

        /// <summary>
        /// Stores the normalized font size in device-independent pixels.
        /// </summary>
        private double _fontSize;

        /// <summary>
        /// Stores the font settings that supply the initial size. Receives updates to the normalized size.
        /// </summary>
        private readonly IDemoFontSettings _fontSettings;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the normalized font size in device-independent pixels.
        /// </summary>
        /// <remarks>
        /// Assignments round to the nearest integer with midpoints rounded away from zero.
        /// The rounded size is clamped to <see cref="MinimumFontSize"/> through <see cref="MaximumFontSize"/>.
        /// Non-finite assignments use <see cref="DefaultFontSize"/>.
        /// A changed size is written to the supplied font settings.
        /// The setter then raises a change notification for <see cref="NumericFontSize"/>.
        /// </remarks>
        public double FontSize
        {
            get => _fontSize;
            set
            {
                var size = Normalize(value);
                if (SetField(ref _fontSize, size))
                {
                    _fontSettings.FontSize = size;
                    OnPropertyChanged(nameof(NumericFontSize));
                }
            }
        }

        /// <summary>
        /// Gets the font size as a decimal in device-independent pixels. Sets it through <see cref="FontSize"/>.
        /// An assignment of <see langword="null"/> retains the current size.
        /// </summary>
        public decimal? NumericFontSize
        {
            get => (decimal)_fontSize;
            set
            {
                if (value.HasValue)
                {
                    FontSize = (double)value.Value;
                }
            }
        }

        #endregion

        #region Private

        /// <summary>
        /// Rounds finite sizes to the nearest integer with midpoints rounded away from zero.
        /// Clamps the rounded size to the supported range.
        /// </summary>
        /// <param name="size">The requested size in device-independent pixels.</param>
        /// <returns>The normalized size, or <see cref="DefaultFontSize"/> for a non-finite value.</returns>
        private static double Normalize(double size)
        {
            return double.IsFinite(size)
                 ? Math.Clamp(Math.Round(size, MidpointRounding.AwayFromZero), MinimumFontSize, MaximumFontSize)
                 : DefaultFontSize;
        }

        #endregion
    }
}
