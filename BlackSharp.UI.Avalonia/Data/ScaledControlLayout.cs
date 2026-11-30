// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;

namespace BlackSharp.UI.Avalonia.Data
{
    /// <summary>
    /// Applies attached lengths to grid row heights or column widths.
    /// </summary>
    /// <remarks>
    /// A change updates an existing track only for a finite, non-negative value.
    /// Width and height changes assign absolute lengths. A maximum-width change sets the column width limit.
    /// Ignored values leave the current track setting in place.
    /// </remarks>
    public static class ScaledControlLayout
    {
        #region Constructor

        /// <summary>
        /// Registers a change handler for each attached grid metric.
        /// </summary>
        static ScaledControlLayout()
        {
            // Check each track index before assigning an absolute length or a column limit.
            FirstColumnWidthProperty.Changed.AddClassHandler<Grid>((g, e) =>
            {
                int index = 0;
                var value = e.GetNewValue<double>();

                if ((uint)index < (uint)g.ColumnDefinitions.Count && double.IsFinite(value) && value >= 0)
                {
                    g.ColumnDefinitions[index].Width = new GridLength(value);
                }
            });

            SecondColumnWidthProperty.Changed.AddClassHandler<Grid>((g, e) =>
            {
                int index = 1;
                var value = e.GetNewValue<double>();

                if ((uint)index < (uint)g.ColumnDefinitions.Count && double.IsFinite(value) && value >= 0)
                {
                    g.ColumnDefinitions[index].Width = new GridLength(value);
                }
            });

            LastColumnWidthProperty.Changed.AddClassHandler<Grid>((g, e) =>
            {
                var index = g.ColumnDefinitions.Count - 1;
                var value = e.GetNewValue<double>();

                if ((uint)index < (uint)g.ColumnDefinitions.Count && double.IsFinite(value) && value >= 0)
                {
                    g.ColumnDefinitions[index].Width = new GridLength(value);
                }
            });

            SecondColumnMaxWidthProperty.Changed.AddClassHandler<Grid>((g, e) =>
            {
                int index = 1;
                var value = e.GetNewValue<double>();

                if ((uint)index < (uint)g.ColumnDefinitions.Count && double.IsFinite(value) && value >= 0)
                {
                    g.ColumnDefinitions[index].MaxWidth = value;
                }
            });

            FirstRowHeightProperty.Changed.AddClassHandler<Grid>((g, e) =>
            {
                int index = 0;
                var value = e.GetNewValue<double>();

                if ((uint)index < (uint)g.RowDefinitions.Count && double.IsFinite(value) && value >= 0)
                {
                    g.RowDefinitions[index].Height = new GridLength(value);
                }
            });

            LastRowHeightProperty.Changed.AddClassHandler<Grid>((g, e) =>
            {
                var index = g.RowDefinitions.Count - 1;
                var value = e.GetNewValue<double>();

                if ((uint)index < (uint)g.RowDefinitions.Count && double.IsFinite(value) && value >= 0)
                {
                    g.RowDefinitions[index].Height = new GridLength(value);
                }
            });
        }

        #endregion

        #region XAML Properties

        /// <summary>
        /// Identifies the attached metric for the first column width.
        /// </summary>
        public static readonly AttachedProperty<double> FirstColumnWidthProperty =
            AvaloniaProperty.RegisterAttached<Grid, double>("FirstColumnWidth", typeof(ScaledControlLayout), double.NaN);

        /// <summary>
        /// Identifies the attached metric for the second column width.
        /// </summary>
        public static readonly AttachedProperty<double> SecondColumnWidthProperty =
            AvaloniaProperty.RegisterAttached<Grid, double>("SecondColumnWidth", typeof(ScaledControlLayout), double.NaN);

        /// <summary>
        /// Identifies the attached metric for the last column width.
        /// </summary>
        public static readonly AttachedProperty<double> LastColumnWidthProperty =
            AvaloniaProperty.RegisterAttached<Grid, double>("LastColumnWidth", typeof(ScaledControlLayout), double.NaN);

        /// <summary>
        /// Identifies the attached metric for the second column maximum width.
        /// </summary>
        public static readonly AttachedProperty<double> SecondColumnMaxWidthProperty =
            AvaloniaProperty.RegisterAttached<Grid, double>("SecondColumnMaxWidth", typeof(ScaledControlLayout), double.NaN);

        /// <summary>
        /// Identifies the attached metric for the first row height.
        /// </summary>
        public static readonly AttachedProperty<double> FirstRowHeightProperty =
            AvaloniaProperty.RegisterAttached<Grid, double>("FirstRowHeight", typeof(ScaledControlLayout), double.NaN);

        /// <summary>
        /// Identifies the attached metric for the last row height.
        /// </summary>
        public static readonly AttachedProperty<double> LastRowHeightProperty =
            AvaloniaProperty.RegisterAttached<Grid, double>("LastRowHeight", typeof(ScaledControlLayout), double.NaN);

        #endregion

        #region Public

        /// <summary>
        /// Gets the attached first column width value.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <returns>The attached length in device-independent pixels, or <see cref="double.NaN"/> when unset.</returns>
        public static double GetFirstColumnWidth(Grid grid) => grid.GetValue(FirstColumnWidthProperty);

        /// <summary>
        /// Sets the attached value for the width of the first column.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <param name="value">The column width in device-independent pixels.</param>
        public static void SetFirstColumnWidth(Grid grid, double value) => grid.SetValue(FirstColumnWidthProperty, value);

        /// <summary>
        /// Gets the attached second column width value.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <returns>The attached length in device-independent pixels, or <see cref="double.NaN"/> when unset.</returns>
        public static double GetSecondColumnWidth(Grid grid) => grid.GetValue(SecondColumnWidthProperty);

        /// <summary>
        /// Sets the attached value for the width of the second column.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <param name="value">The column width in device-independent pixels.</param>
        public static void SetSecondColumnWidth(Grid grid, double value) => grid.SetValue(SecondColumnWidthProperty, value);

        /// <summary>
        /// Gets the attached last column width value.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <returns>The attached length in device-independent pixels, or <see cref="double.NaN"/> when unset.</returns>
        public static double GetLastColumnWidth(Grid grid) => grid.GetValue(LastColumnWidthProperty);

        /// <summary>
        /// Sets the attached value for the width of the last column.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <param name="value">The column width in device-independent pixels.</param>
        public static void SetLastColumnWidth(Grid grid, double value) => grid.SetValue(LastColumnWidthProperty, value);

        /// <summary>
        /// Gets the attached second column maximum width value.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <returns>The attached length in device-independent pixels, or <see cref="double.NaN"/> when unset.</returns>
        public static double GetSecondColumnMaxWidth(Grid grid) => grid.GetValue(SecondColumnMaxWidthProperty);

        /// <summary>
        /// Sets the attached value for the maximum width of the second column.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <param name="value">The column width limit in device-independent pixels.</param>
        public static void SetSecondColumnMaxWidth(Grid grid, double value) => grid.SetValue(SecondColumnMaxWidthProperty, value);

        /// <summary>
        /// Gets the attached first row height value.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <returns>The attached length in device-independent pixels, or <see cref="double.NaN"/> when unset.</returns>
        public static double GetFirstRowHeight(Grid grid) => grid.GetValue(FirstRowHeightProperty);

        /// <summary>
        /// Sets the attached value for the height of the first row.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <param name="value">The row height in device-independent pixels.</param>
        public static void SetFirstRowHeight(Grid grid, double value) => grid.SetValue(FirstRowHeightProperty, value);

        /// <summary>
        /// Gets the attached last row height value.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <returns>The attached length in device-independent pixels, or <see cref="double.NaN"/> when unset.</returns>
        public static double GetLastRowHeight(Grid grid) => grid.GetValue(LastRowHeightProperty);

        /// <summary>
        /// Sets the attached value for the height of the last row.
        /// </summary>
        /// <param name="grid">The grid on which the value is stored.</param>
        /// <param name="value">The row height in device-independent pixels.</param>
        public static void SetLastRowHeight(Grid grid, double value) => grid.SetValue(LastRowHeightProperty, value);

        #endregion
    }
}
