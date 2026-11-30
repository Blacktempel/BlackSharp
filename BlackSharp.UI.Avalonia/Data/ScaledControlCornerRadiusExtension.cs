// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Markup.Xaml;

namespace BlackSharp.UI.Avalonia.Data
{
    /// <summary>
    /// Creates a one-way binding for a uniform radius scaled by the global font size.
    /// </summary>
    public sealed class ScaledControlCornerRadiusExtension : MarkupExtension
    {
        #region Constructor

        /// <summary>
        /// Stores a uniform corner radius.
        /// </summary>
        /// <param name="radius">The unscaled radius of each corner in device-independent pixels.</param>
        public ScaledControlCornerRadiusExtension(double radius)
        {
            _radius = new CornerRadius(radius);
        }

        #endregion

        #region Fields

        /// <summary>
        /// Holds the unscaled uniform corner radius.
        /// </summary>
        private readonly CornerRadius _radius;

        #endregion

        #region Public

        /// <summary>
        /// Uses the stored radius as the baseline for the one-way scaling binding.
        /// </summary>
        /// <param name="serviceProvider">The XAML service provider. This method does not use it.</param>
        /// <returns>The binding for the scaled radius. An unavailable or invalid font size yields the stored radius.</returns>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return ScaledControlMetricBinding.Create(_radius,
                static (radius, factor) => new CornerRadius(radius.TopLeft * factor));
        }

        #endregion
    }
}
