// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Styling;
using System.Collections;

namespace BlackSharp.UI.Avalonia.Controls
{
    /// <summary>
    /// Places a collapsible category list next to a settings page.
    /// </summary>
    /// <remarks>
    /// The default template binds the category list selection to <see cref="SelectedCategory"/>.
    /// It presents the page content in a separate column.
    /// The category list scrolls vertically when needed.
    /// Merge <c>avares://BlackSharp.UI.Avalonia/Themes/Themes.axaml</c> to load the default control theme.
    /// </remarks>
    public class SettingsCategoryPanel : ContentControl
    {
        #region Avalonia Properties

        /// <summary>
        /// Defines the <see cref="Categories"/> property.
        /// </summary>
        public static readonly StyledProperty<IEnumerable> CategoriesProperty =
            AvaloniaProperty.Register<SettingsCategoryPanel, IEnumerable>(nameof(Categories));

        /// <summary>
        /// Defines the <see cref="SelectedCategory"/> property.
        /// </summary>
        public static readonly StyledProperty<object> SelectedCategoryProperty =
            AvaloniaProperty.Register<SettingsCategoryPanel, object>(
                nameof(SelectedCategory),
                defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Defines the <see cref="CategoryTemplate"/> property.
        /// </summary>
        public static readonly StyledProperty<IDataTemplate> CategoryTemplateProperty =
            AvaloniaProperty.Register<SettingsCategoryPanel, IDataTemplate>(nameof(CategoryTemplate));

        /// <summary>
        /// Defines the <see cref="CategoryItemContainerTheme"/> property.
        /// </summary>
        public static readonly StyledProperty<ControlTheme> CategoryItemContainerThemeProperty =
            AvaloniaProperty.Register<SettingsCategoryPanel, ControlTheme>(nameof(CategoryItemContainerTheme));

        /// <summary>
        /// Defines the <see cref="CategoryPaneWidth"/> property.
        /// </summary>
        public static readonly StyledProperty<double> CategoryPaneWidthProperty =
            AvaloniaProperty.Register<SettingsCategoryPanel, double>(
                nameof(CategoryPaneWidth),
                200,
                validate: width => double.IsNaN(width) || (double.IsFinite(width) && width >= 0));

        /// <summary>
        /// Defines the <see cref="IsCategoryPaneExpanded"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> IsCategoryPaneExpandedProperty =
            AvaloniaProperty.Register<SettingsCategoryPanel, bool>(
                nameof(IsCategoryPaneExpanded),
                true,
                defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Defines the <see cref="ShowCategoryToggle"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> ShowCategoryToggleProperty =
            AvaloniaProperty.Register<SettingsCategoryPanel, bool>(nameof(ShowCategoryToggle), true);

        /// <summary>
        /// Defines the <see cref="CategoryToggleToolTip"/> property.
        /// </summary>
        public static readonly StyledProperty<string> CategoryToggleToolTipProperty =
            AvaloniaProperty.Register<SettingsCategoryPanel, string>(nameof(CategoryToggleToolTip), "Toggle categories");

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the items displayed in the category list. A null value supplies no items.
        /// </summary>
        public IEnumerable Categories
        {
            get => GetValue(CategoriesProperty);
            set => SetValue(CategoriesProperty, value);
        }

        /// <summary>
        /// Gets or sets the selected category, or null when nothing is selected.
        /// </summary>
        public object SelectedCategory
        {
            get => GetValue(SelectedCategoryProperty);
            set => SetValue(SelectedCategoryProperty, value);
        }

        /// <summary>
        /// Gets or sets the template used to render a category item.
        /// </summary>
        /// <remarks>
        /// A null value leaves template selection to the category list.
        /// </remarks>
        public IDataTemplate CategoryTemplate
        {
            get => GetValue(CategoryTemplateProperty);
            set => SetValue(CategoryTemplateProperty, value);
        }

        /// <summary>
        /// Gets or sets the theme used for the category list's item containers.
        /// </summary>
        /// <remarks>
        /// The default control theme supplies a category item theme.
        /// A null value passes no item container theme to the list.
        /// </remarks>
        public ControlTheme CategoryItemContainerTheme
        {
            get => GetValue(CategoryItemContainerThemeProperty);
            set => SetValue(CategoryItemContainerThemeProperty, value);
        }

        /// <summary>
        /// Gets or sets the expanded list width in device-independent pixels.
        /// </summary>
        /// <remarks>
        /// The default is 200 device-independent pixels.
        /// Set to <see cref="double.NaN"/> for automatic sizing.
        /// Fixed widths must be finite and nonnegative.
        /// </remarks>
        public double CategoryPaneWidth
        {
            get => GetValue(CategoryPaneWidthProperty);
            set => SetValue(CategoryPaneWidthProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the category list is visible.
        /// </summary>
        /// <remarks>
        /// The default value is <see langword="true"/>.
        /// The default template binds the toggle to this property.
        /// Collapsing the list retains the selected category.
        /// </remarks>
        public bool IsCategoryPaneExpanded
        {
            get => GetValue(IsCategoryPaneExpandedProperty);
            set => SetValue(IsCategoryPaneExpandedProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the default template displays the category toggle.
        /// </summary>
        /// <remarks>
        /// The default value is <see langword="true"/>.
        /// </remarks>
        public bool ShowCategoryToggle
        {
            get => GetValue(ShowCategoryToggleProperty);
            set => SetValue(ShowCategoryToggleProperty, value);
        }

        /// <summary>
        /// Gets or sets the tooltip text for the category toggle.
        /// </summary>
        /// <remarks>
        /// The default template uses this text as the toggle's accessible name.
        /// The default text is <c>Toggle categories</c>.
        /// </remarks>
        public string CategoryToggleToolTip
        {
            get => GetValue(CategoryToggleToolTipProperty);
            set => SetValue(CategoryToggleToolTipProperty, value);
        }

        #endregion
    }
}
