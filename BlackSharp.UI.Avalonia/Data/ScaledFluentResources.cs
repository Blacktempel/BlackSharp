// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;

namespace BlackSharp.UI.Avalonia.Data
{
    /// <summary>
    /// Maps attached measurements to local resources used by Fluent templates.
    /// </summary>
    /// <remarks>
    /// Finite, non-negative measurements set local resource entries.
    /// Other values remove the local entries. The attached properties retain their assigned values.
    /// </remarks>
    public static class ScaledFluentResources
    {
        #region Constructor

        /// <summary>
        /// Registers change handlers for the tree indent and refresh indicator resource entries.
        /// </summary>
        static ScaledFluentResources()
        {
            TreeIndentProperty.Changed.AddClassHandler<Grid>((grid, args) =>
                SetResource(grid, TreeIndentResourceKey, args.GetNewValue<double>()));

            RefreshIndicatorSizeProperty.Changed.AddClassHandler<RefreshVisualizer>((visualizer, args) =>
                SetResource(visualizer, RefreshIndicatorResourceKey, args.GetNewValue<double>()));
        }

        #endregion

        #region Fields

        /// <summary>
        /// Identifies the resource read by Fluent's tree item indentation binding.
        /// </summary>
        private const string TreeIndentResourceKey = "TreeViewItemIndent";

        /// <summary>
        /// Identifies the resource read by Fluent's refresh indicator.
        /// </summary>
        private const string RefreshIndicatorResourceKey = "RefreshVisualizerIndicatorSize";

        #endregion

        #region XAML Properties

        /// <summary>
        /// Identifies the indentation per tree level, in device-independent pixels.
        /// </summary>
        public static readonly AttachedProperty<double> TreeIndentProperty =
            AvaloniaProperty.RegisterAttached<Grid, double>("TreeIndent", typeof(ScaledFluentResources), double.NaN);

        /// <summary>
        /// Identifies the refresh indicator size in device-independent pixels.
        /// </summary>
        public static readonly AttachedProperty<double> RefreshIndicatorSizeProperty =
            AvaloniaProperty.RegisterAttached<RefreshVisualizer, double>("RefreshIndicatorSize", typeof(ScaledFluentResources), double.NaN);

        #endregion

        #region Public

        /// <summary>
        /// Gets the attached indentation per tree level on the header grid.
        /// </summary>
        /// <param name="grid">The Fluent tree item header grid.</param>
        /// <returns>The attached indentation in device-independent pixels, or <see cref="double.NaN"/> when unset.</returns>
        public static double GetTreeIndent(Grid grid) => grid.GetValue(TreeIndentProperty);

        /// <summary>
        /// Sets the attached indentation per tree level on the header grid.
        /// </summary>
        /// <param name="grid">The Fluent tree item header grid.</param>
        /// <param name="size">The indentation in device-independent pixels. A negative or non-finite value removes the local resource.</param>
        public static void SetTreeIndent(Grid grid, double size) => grid.SetValue(TreeIndentProperty, size);

        /// <summary>
        /// Gets the attached refresh indicator size on the visualizer.
        /// </summary>
        /// <param name="visualizer">The control containing the refresh indicator.</param>
        /// <returns>The attached size in device-independent pixels, or <see cref="double.NaN"/> when unset.</returns>
        public static double GetRefreshIndicatorSize(RefreshVisualizer visualizer) => visualizer.GetValue(RefreshIndicatorSizeProperty);

        /// <summary>
        /// Sets the attached refresh indicator size on the visualizer.
        /// </summary>
        /// <param name="visualizer">The control containing the refresh indicator.</param>
        /// <param name="size">The size in device-independent pixels. A negative or non-finite value removes the local resource.</param>
        public static void SetRefreshIndicatorSize(RefreshVisualizer visualizer, double size) => visualizer.SetValue(RefreshIndicatorSizeProperty, size);

        #endregion

        #region Private

        /// <summary>
        /// Writes a finite, non-negative measurement to the local resource dictionary.
        /// Removes the entry for all other values.
        /// </summary>
        /// <param name="control">The resource owner.</param>
        /// <param name="key">The Fluent resource key.</param>
        /// <param name="size">The metric in device-independent pixels.</param>
        private static void SetResource(Control control, string key, double size)
        {
            // Zero remains a valid local override.
            if (double.IsFinite(size) && size >= 0)
            {
                control.Resources[key] = size;
            }
            else
            {
                control.Resources.Remove(key);
            }
        }

        #endregion
    }
}
