// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using System.Windows.Input;

namespace BlackSharp.UI.Avalonia.Controls
{
    /// <summary>
    /// Arranges settings tabs above a configurable action footer.
    /// </summary>
    /// <remarks>
    /// Supply tab headers and page content through the inherited properties of <see cref="KeyboardSwitchingTabControl"/>.
    /// Use <see cref="SettingsCategoryPanel"/> in a page that needs a collapsible category list.
    /// The default template binds its footer buttons to the configured commands.
    /// Merge <c>avares://BlackSharp.UI.Avalonia/Themes/Themes.axaml</c> to load the default control theme.
    /// </remarks>
    public class SettingsLayout : KeyboardSwitchingTabControl
    {
        #region Constructor

        /// <summary>
        /// Disables tab reordering by default for this control type.
        /// </summary>
        static SettingsLayout()
        {
            IsReorderingEnabledProperty.OverrideDefaultValue<SettingsLayout>(false);
        }

        #endregion

        #region Avalonia Properties

        /// <summary>
        /// Defines the <see cref="SaveButtonContent"/> property.
        /// </summary>
        public static readonly StyledProperty<object> SaveButtonContentProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(SaveButtonContent));

        /// <summary>
        /// Defines the <see cref="SaveButtonCommand"/> property.
        /// </summary>
        public static readonly StyledProperty<ICommand> SaveButtonCommandProperty =
            AvaloniaProperty.Register<SettingsLayout, ICommand>(nameof(SaveButtonCommand));

        /// <summary>
        /// Defines the <see cref="SaveButtonCommandParameter"/> property.
        /// </summary>
        public static readonly StyledProperty<object> SaveButtonCommandParameterProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(SaveButtonCommandParameter));

        /// <summary>
        /// Defines the <see cref="ApplyButtonContent"/> property.
        /// </summary>
        public static readonly StyledProperty<object> ApplyButtonContentProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(ApplyButtonContent));

        /// <summary>
        /// Defines the <see cref="ApplyButtonCommand"/> property.
        /// </summary>
        public static readonly StyledProperty<ICommand> ApplyButtonCommandProperty =
            AvaloniaProperty.Register<SettingsLayout, ICommand>(nameof(ApplyButtonCommand));

        /// <summary>
        /// Defines the <see cref="ApplyButtonCommandParameter"/> property.
        /// </summary>
        public static readonly StyledProperty<object> ApplyButtonCommandParameterProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(ApplyButtonCommandParameter));

        /// <summary>
        /// Defines the <see cref="RevertButtonContent"/> property.
        /// </summary>
        public static readonly StyledProperty<object> RevertButtonContentProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(RevertButtonContent));

        /// <summary>
        /// Defines the <see cref="RevertButtonCommand"/> property.
        /// </summary>
        public static readonly StyledProperty<ICommand> RevertButtonCommandProperty =
            AvaloniaProperty.Register<SettingsLayout, ICommand>(nameof(RevertButtonCommand));

        /// <summary>
        /// Defines the <see cref="RevertButtonCommandParameter"/> property.
        /// </summary>
        public static readonly StyledProperty<object> RevertButtonCommandParameterProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(RevertButtonCommandParameter));

        /// <summary>
        /// Defines the <see cref="CloseButtonContent"/> property.
        /// </summary>
        public static readonly StyledProperty<object> CloseButtonContentProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(CloseButtonContent));

        /// <summary>
        /// Defines the <see cref="CloseButtonCommand"/> property.
        /// </summary>
        public static readonly StyledProperty<ICommand> CloseButtonCommandProperty =
            AvaloniaProperty.Register<SettingsLayout, ICommand>(nameof(CloseButtonCommand));

        /// <summary>
        /// Defines the <see cref="CloseButtonCommandParameter"/> property.
        /// </summary>
        public static readonly StyledProperty<object> CloseButtonCommandParameterProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(CloseButtonCommandParameter));

        /// <summary>
        /// Defines the <see cref="FooterLeadingContent"/> property.
        /// </summary>
        public static readonly StyledProperty<object> FooterLeadingContentProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(FooterLeadingContent));

        /// <summary>
        /// Defines the <see cref="FooterStatusContent"/> property.
        /// </summary>
        public static readonly StyledProperty<object> FooterStatusContentProperty =
            AvaloniaProperty.Register<SettingsLayout, object>(nameof(FooterStatusContent));

        /// <summary>
        /// Defines the <see cref="IsSaveButtonDefault"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> IsSaveButtonDefaultProperty =
            AvaloniaProperty.Register<SettingsLayout, bool>(nameof(IsSaveButtonDefault));

        /// <summary>
        /// Defines the <see cref="IsCloseButtonCancel"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> IsCloseButtonCancelProperty =
            AvaloniaProperty.Register<SettingsLayout, bool>(nameof(IsCloseButtonCancel));

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content of the save button.
        /// </summary>
        /// <remarks>
        /// The template hides this button when its content is null.
        /// </remarks>
        public object SaveButtonContent
        {
            get => GetValue(SaveButtonContentProperty);
            set => SetValue(SaveButtonContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the command for the save button. A null value supplies no command.
        /// </summary>
        public ICommand SaveButtonCommand
        {
            get => GetValue(SaveButtonCommandProperty);
            set => SetValue(SaveButtonCommandProperty, value);
        }

        /// <summary>
        /// Gets or sets the optional parameter passed to the save command.
        /// </summary>
        public object SaveButtonCommandParameter
        {
            get => GetValue(SaveButtonCommandParameterProperty);
            set => SetValue(SaveButtonCommandParameterProperty, value);
        }

        /// <summary>
        /// Gets or sets the content of the apply button.
        /// </summary>
        /// <remarks>
        /// The template hides this button when its content is null.
        /// </remarks>
        public object ApplyButtonContent
        {
            get => GetValue(ApplyButtonContentProperty);
            set => SetValue(ApplyButtonContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the command for the apply button. A null value supplies no command.
        /// </summary>
        public ICommand ApplyButtonCommand
        {
            get => GetValue(ApplyButtonCommandProperty);
            set => SetValue(ApplyButtonCommandProperty, value);
        }

        /// <summary>
        /// Gets or sets the optional parameter passed to the apply command.
        /// </summary>
        public object ApplyButtonCommandParameter
        {
            get => GetValue(ApplyButtonCommandParameterProperty);
            set => SetValue(ApplyButtonCommandParameterProperty, value);
        }

        /// <summary>
        /// Gets or sets the content of the revert button.
        /// </summary>
        /// <remarks>
        /// The template hides this button when its content is null.
        /// </remarks>
        public object RevertButtonContent
        {
            get => GetValue(RevertButtonContentProperty);
            set => SetValue(RevertButtonContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the command for the revert button. A null value supplies no command.
        /// </summary>
        public ICommand RevertButtonCommand
        {
            get => GetValue(RevertButtonCommandProperty);
            set => SetValue(RevertButtonCommandProperty, value);
        }

        /// <summary>
        /// Gets or sets the optional parameter passed to the revert command.
        /// </summary>
        public object RevertButtonCommandParameter
        {
            get => GetValue(RevertButtonCommandParameterProperty);
            set => SetValue(RevertButtonCommandParameterProperty, value);
        }

        /// <summary>
        /// Gets or sets the content of the close button.
        /// </summary>
        /// <remarks>
        /// The template hides this button when its content is null.
        /// </remarks>
        public object CloseButtonContent
        {
            get => GetValue(CloseButtonContentProperty);
            set => SetValue(CloseButtonContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the command for the close button. A null value supplies no command.
        /// </summary>
        public ICommand CloseButtonCommand
        {
            get => GetValue(CloseButtonCommandProperty);
            set => SetValue(CloseButtonCommandProperty, value);
        }

        /// <summary>
        /// Gets or sets the optional parameter passed to the close command.
        /// </summary>
        public object CloseButtonCommandParameter
        {
            get => GetValue(CloseButtonCommandParameterProperty);
            set => SetValue(CloseButtonCommandParameterProperty, value);
        }

        /// <summary>
        /// Gets or sets the optional content at the leading edge of the footer.
        /// </summary>
        public object FooterLeadingContent
        {
            get => GetValue(FooterLeadingContentProperty);
            set => SetValue(FooterLeadingContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the optional content between the leading content and the action buttons.
        /// </summary>
        public object FooterStatusContent
        {
            get => GetValue(FooterStatusContentProperty);
            set => SetValue(FooterStatusContentProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the save button is the default action.
        /// </summary>
        /// <remarks>
        /// The default template binds this value to the save button's <see cref="global::Avalonia.Controls.Button.IsDefault"/>.
        /// </remarks>
        public bool IsSaveButtonDefault
        {
            get => GetValue(IsSaveButtonDefaultProperty);
            set => SetValue(IsSaveButtonDefaultProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the close button is the cancel action.
        /// </summary>
        /// <remarks>
        /// The default template binds this value to the close button's <see cref="global::Avalonia.Controls.Button.IsCancel"/>.
        /// </remarks>
        public bool IsCloseButtonCancel
        {
            get => GetValue(IsCloseButtonCancelProperty);
            set => SetValue(IsCloseButtonCancelProperty, value);
        }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(SettingsLayout);

        #endregion
    }
}
