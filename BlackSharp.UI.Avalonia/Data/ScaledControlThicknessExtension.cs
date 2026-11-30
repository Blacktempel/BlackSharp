// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Markup.Xaml;

namespace BlackSharp.UI.Avalonia.Data
{
    /// <summary>
    /// Creates a one-way binding for a thickness scaled by the global font size.
    /// </summary>
    public sealed class ScaledControlThicknessExtension : MarkupExtension
    {
        #region Constructors

        /// <summary>
        /// Stores the same baseline length for all sides.
        /// </summary>
        /// <param name="uniform">The unscaled length of each side in device-independent pixels.</param>
        public ScaledControlThicknessExtension(double uniform)
            : this(uniform, uniform, uniform, uniform)
        {
        }

        /// <summary>
        /// Stores a baseline length for each pair of opposite sides.
        /// </summary>
        /// <param name="horizontal">The unscaled left and right lengths in device-independent pixels.</param>
        /// <param name="vertical">The unscaled top and bottom lengths in device-independent pixels.</param>
        public ScaledControlThicknessExtension(double horizontal, double vertical)
            : this(horizontal, vertical, horizontal, vertical)
        {
        }

        /// <summary>
        /// Stores a baseline length for each side.
        /// </summary>
        /// <param name="left">The unscaled left length in device-independent pixels.</param>
        /// <param name="top">The unscaled top length in device-independent pixels.</param>
        /// <param name="right">The unscaled right length in device-independent pixels.</param>
        /// <param name="bottom">The unscaled bottom length in device-independent pixels.</param>
        public ScaledControlThicknessExtension(double left, double top, double right, double bottom)
        {
            _thickness = new Thickness(left, top, right, bottom);
        }

        #endregion

        #region Fields

        /// <summary>
        /// Holds the unscaled length of each side.
        /// </summary>
        private readonly Thickness _thickness;

        #endregion

        #region Public

        /// <summary>
        /// Creates a binding that applies the font scale to each side of the stored thickness.
        /// </summary>
        /// <param name="serviceProvider">The XAML service provider. This method does not use it.</param>
        /// <returns>The one-way binding. An unavailable or invalid font size yields the stored thickness.</returns>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return ScaledControlMetricBinding.Create(_thickness, static (value, factor) => new Thickness(
                value.Left * factor, value.Top * factor, value.Right * factor, value.Bottom * factor));
        }

        #endregion
    }
}
