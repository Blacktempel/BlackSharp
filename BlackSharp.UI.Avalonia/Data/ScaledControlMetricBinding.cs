// SPDX-License-Identifier: MPL-2.0

using Avalonia.Data;
using Avalonia.Data.Converters;
using BlackSharp.UI.Avalonia.Global;

namespace BlackSharp.UI.Avalonia.Data
{
    /// <summary>
    /// Binds control metrics to the current global font size.
    /// </summary>
    internal static class ScaledControlMetricBinding
    {
        #region Internal

        /// <summary>
        /// Creates a one-way binding to the global font size.
        /// The converter divides the current font size by the global default to obtain the scale factor.
        /// </summary>
        /// <typeparam name="T">The metric type.</typeparam>
        /// <param name="baseline">The metric at the baseline font size.</param>
        /// <param name="scale">The callback that receives the baseline metric and the scale factor.</param>
        /// <returns>The binding. An unavailable, non-finite or non-positive font size yields the baseline metric.</returns>
        internal static Binding Create<T>(T baseline, Func<T, double, T> scale)
        {
            return new Binding(nameof(GlobalFontSettings.FontSize))
            {
                Source        = GlobalFontSettings.Current,
                Mode          = BindingMode.OneWay,
                // Keep the baseline when the binding cannot resolve the source value.
                FallbackValue = baseline,
                Converter     = new FuncValueConverter<double, T>(size =>
                    double.IsFinite(size) && size > 0
                        ? scale(baseline, size / GlobalFontSettings.DefaultFontSize)
                        : baseline),
            };
        }

        #endregion
    }
}
