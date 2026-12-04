// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using System.Collections.Specialized;

namespace BlackSharp.UI.Avalonia.Controls
{
    /// <summary>
    /// Adds a keyboard driven tab switcher to a reorderable tab control.
    /// </summary>
    /// <remarks>
    /// Ctrl+Tab and Ctrl+Shift+Tab move the preview selection. Releasing Ctrl activates it,
    /// while Escape cancels the preview. The displayed item template is supplied by the application.
    /// When focus is lost or remains on the outgoing tab, the selected tab header receives it.
    /// The overlay border receives the <c>tab-switcher-popup</c> class and its list receives
    /// <c>tab-switcher-items</c>. Applications can style those elements and the list's
    /// <see cref="ListBoxItem"/> containers. Avalonia's default list appearance supports
    /// the keyboard behavior as well.
    /// </remarks>
    [PseudoClasses(":keyboard-switching", SingleLinePseudoClass)]
    [TemplatePart("PART_TabHeaderStrip", typeof(Grid))]
    [TemplatePart("PART_TabHeaderScrollViewer", typeof(ScrollViewer))]
    [TemplatePart("PART_ScrollTabsLeftButton", typeof(RepeatButton))]
    [TemplatePart("PART_ScrollTabsRightButton", typeof(RepeatButton))]
    public class KeyboardSwitchingTabControl : ReorderableTabControl
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyboardSwitchingTabControl"/> class.
        /// </summary>
        public KeyboardSwitchingTabControl()
        {
            PseudoClasses.Set(":keyboard-switching", true);
        }

        #endregion

        #region Fields

        private const string SingleLinePseudoClass = ":single-line";

        /// <summary>
        /// Specifies the horizontal distance in device-independent pixels per wheel step.
        /// </summary>
        private const double HeaderWheelStep = 50;

        /// <summary>
        /// Specifies the comparison tolerance in device-independent pixels for header bounds.
        /// </summary>
        private const double HeaderEdgeTolerance = 0.5;

        /// <summary>
        /// Provides the default text preview for switcher items.
        /// </summary>
        private static readonly IDataTemplate s_defaultSwitchItemTemplate =
            new FuncDataTemplate<object>((item, _) => new TextBlock
            {
                Text = item is TabItem tab ? tab.Header?.ToString() : item?.ToString(),
            });

        /// <summary>
        /// Holds the visible preview popup while a keyboard switch is in progress.
        /// </summary>
        private Border _switcher;

        /// <summary>
        /// Displays the available tabs and highlights the previewed one.
        /// </summary>
        private ListBox _switcherList;

        /// <summary>
        /// Preserves the tab order for the lifetime of the current preview.
        /// </summary>
        private object[] _switcherItems;

        /// <summary>
        /// Identifies the item currently highlighted in the preview.
        /// </summary>
        private int _switcherIndex;

        /// <summary>
        /// Hosts the tab-switching popup above the window content.
        /// </summary>
        private OverlayLayer _overlayLayer;

        /// <summary>
        /// Receives shortcuts and pointer events even when a child control has focus.
        /// </summary>
        private TopLevel _topLevel;

        /// <summary>
        /// Provides the deactivation event used to cancel an unfinished preview.
        /// </summary>
        private Window _window;

        /// <summary>
        /// Holds the tab header viewport beside the scroll buttons.
        /// </summary>
        private Grid _tabHeaderStrip;

        /// <summary>
        /// Holds the scroll viewer for the tab headers.
        /// </summary>
        private ScrollViewer _tabHeaderScrollViewer;

        /// <summary>
        /// Holds the button for scrolling toward the leading end of the tab strip.
        /// </summary>
        private RepeatButton _scrollTabsLeftButton;

        /// <summary>
        /// Holds the button for scrolling toward the trailing end of the tab strip.
        /// </summary>
        private RepeatButton _scrollTabsRightButton;

        #endregion

        #region Avalonia Properties

        /// <summary>
        /// Defines the <see cref="IsSingleLine"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> IsSingleLineProperty =
            AvaloniaProperty.Register<KeyboardSwitchingTabControl, bool>(nameof(IsSingleLine));

        /// <summary>
        /// Defines the <see cref="ScrollTabsLeftText"/> property.
        /// </summary>
        public static readonly StyledProperty<string> ScrollTabsLeftTextProperty =
            AvaloniaProperty.Register<KeyboardSwitchingTabControl, string>(nameof(ScrollTabsLeftText), "Scroll tabs left");

        /// <summary>
        /// Defines the <see cref="ScrollTabsRightText"/> property.
        /// </summary>
        public static readonly StyledProperty<string> ScrollTabsRightTextProperty =
            AvaloniaProperty.Register<KeyboardSwitchingTabControl, string>(nameof(ScrollTabsRightText), "Scroll tabs right");

        /// <summary>
        /// Defines the <see cref="SwitchItemTemplate"/> property.
        /// </summary>
        public static readonly StyledProperty<IDataTemplate> SwitchItemTemplateProperty =
            AvaloniaProperty.Register<KeyboardSwitchingTabControl, IDataTemplate>(nameof(SwitchItemTemplate));

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets whether the horizontal tab strip scrolls in a single row.
        /// </summary>
        /// <remarks>
        /// Merge <c>avares://BlackSharp.UI.Avalonia/Themes/Themes.axaml</c> for the header template.
        /// Include <c>avares://BlackSharp.UI.Avalonia/Styles/Styles.axaml</c> for the theme selector.
        /// The layout applies to top and bottom tab strips.
        /// </remarks>
        public bool IsSingleLine
        {
            get => GetValue(IsSingleLineProperty);
            set => SetValue(IsSingleLineProperty, value);
        }

        /// <summary>
        /// Gets or sets the tooltip and accessible name of the left scroll button.
        /// </summary>
        public string ScrollTabsLeftText
        {
            get => GetValue(ScrollTabsLeftTextProperty);
            set => SetValue(ScrollTabsLeftTextProperty, value);
        }

        /// <summary>
        /// Gets or sets the tooltip and accessible name of the right scroll button.
        /// </summary>
        public string ScrollTabsRightText
        {
            get => GetValue(ScrollTabsRightTextProperty);
            set => SetValue(ScrollTabsRightTextProperty, value);
        }

        /// <summary>
        /// Gets or sets the template used to display items in the keyboard switcher.
        /// </summary>
        /// <remarks>
        /// When unset, the control uses its regular tab item template.
        /// </remarks>
        public IDataTemplate SwitchItemTemplate
        {
            get => GetValue(SwitchItemTemplateProperty);
            set => SetValue(SwitchItemTemplateProperty, value);
        }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(TabControl);

        #endregion

        #region Protected

        /// <inheritdoc/>
        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            if (_tabHeaderStrip != null)
            {
                _tabHeaderStrip.RemoveHandler(PointerWheelChangedEvent, OnTabHeaderPointerWheelChanged);
                _tabHeaderStrip.SizeChanged -= OnTabHeaderSizeChanged;
            }

            if (_tabHeaderScrollViewer != null)
            {
                _tabHeaderScrollViewer.ScrollChanged -= OnTabHeaderScrollChanged;
            }

            if (_scrollTabsLeftButton != null)
            {
                _scrollTabsLeftButton.Click -= OnScrollTabsLeftClick;
            }

            if (_scrollTabsRightButton != null)
            {
                _scrollTabsRightButton.Click -= OnScrollTabsRightClick;
            }

            base.OnApplyTemplate(e);

            _tabHeaderStrip        = e.NameScope.Find<Grid        >("PART_TabHeaderStrip"       );
            _tabHeaderScrollViewer = e.NameScope.Find<ScrollViewer>("PART_TabHeaderScrollViewer");
            _scrollTabsLeftButton  = e.NameScope.Find<RepeatButton>("PART_ScrollTabsLeftButton" );
            _scrollTabsRightButton = e.NameScope.Find<RepeatButton>("PART_ScrollTabsRightButton");

            if (_tabHeaderStrip != null)
            {
                _tabHeaderStrip.AddHandler(PointerWheelChangedEvent, OnTabHeaderPointerWheelChanged, RoutingStrategies.Tunnel);
                _tabHeaderStrip.SizeChanged += OnTabHeaderSizeChanged;
            }

            if (_tabHeaderScrollViewer != null)
            {
                _tabHeaderScrollViewer.ScrollChanged += OnTabHeaderScrollChanged;
            }

            if (_scrollTabsLeftButton != null)
            {
                _scrollTabsLeftButton.Click += OnScrollTabsLeftClick;
            }

            if (_scrollTabsRightButton != null)
            {
                _scrollTabsRightButton.Click += OnScrollTabsRightClick;
            }

            UpdateTabHeaderNavigation();
        }

        /// <inheritdoc/>
        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);

            _topLevel = TopLevel.GetTopLevel(this);
            _window   = _topLevel as Window;

            // Listen at the window so shortcuts also work while a sensor grid or another child has focus.
            _topLevel?.AddHandler(KeyDownEvent       , OnTopLevelKeyDown       , RoutingStrategies.Tunnel, handledEventsToo: true);
            _topLevel?.AddHandler(KeyUpEvent         , OnTopLevelKeyUp         , RoutingStrategies.Tunnel, handledEventsToo: true);
            _topLevel?.AddHandler(PointerPressedEvent, OnTopLevelPointerPressed, RoutingStrategies.Tunnel, handledEventsToo: true);

            if (_topLevel != null)
            {
                _topLevel.SizeChanged += OnTopLevelSizeChanged;
            }

            Items.CollectionChanged += OnItemsCollectionChanged;

            if (_window != null)
            {
                _window.Deactivated += OnWindowDeactivated;
            }
        }

        /// <inheritdoc/>
        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            CloseSwitcher(false);

            _topLevel?.RemoveHandler(KeyDownEvent       , OnTopLevelKeyDown       );
            _topLevel?.RemoveHandler(KeyUpEvent         , OnTopLevelKeyUp         );
            _topLevel?.RemoveHandler(PointerPressedEvent, OnTopLevelPointerPressed);

            if (_topLevel != null)
            {
                _topLevel.SizeChanged -= OnTopLevelSizeChanged;
            }

            Items.CollectionChanged -= OnItemsCollectionChanged;

            if (_window != null)
            {
                _window.Deactivated -= OnWindowDeactivated;
            }

            _topLevel = null;
            _window   = null;

            base.OnDetachedFromVisualTree(e);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == IsSingleLineProperty)
            {
                PseudoClasses.Set(SingleLinePseudoClass, change.GetNewValue<bool>());
            }

            if (change.Property == IsSingleLineProperty || change.Property == TabStripPlacementProperty)
            {
                UpdateTabHeaderNavigation();
            }
        }

        #endregion

        #region Private

        /// <summary>
        /// Updates the scroll buttons when the header strip changes size.
        /// </summary>
        /// <param name="sender">The header strip.</param>
        /// <param name="e">The size change event.</param>
        private void OnTabHeaderSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateTabHeaderNavigation();
        }

        /// <summary>
        /// Updates the scroll buttons when the header scroll metrics change.
        /// </summary>
        /// <param name="sender">The header scroll viewer.</param>
        /// <param name="e">The scroll change event.</param>
        private void OnTabHeaderScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (ReferenceEquals(e.Source, _tabHeaderScrollViewer))
            {
                UpdateTabHeaderNavigation();
            }
        }

        /// <summary>
        /// Moves the header viewport toward the leading end of the strip.
        /// </summary>
        /// <param name="sender">The left scroll button.</param>
        /// <param name="e">The click event.</param>
        private void OnScrollTabsLeftClick(object sender, RoutedEventArgs e)
        {
            ScrollTabHeaders(-(_tabHeaderScrollViewer?.Viewport.Width ?? 0) / 2);
        }

        /// <summary>
        /// Moves the header viewport toward the trailing end of the strip.
        /// </summary>
        /// <param name="sender">The right scroll button.</param>
        /// <param name="e">The click event.</param>
        private void OnScrollTabsRightClick(object sender, RoutedEventArgs e)
        {
            ScrollTabHeaders((_tabHeaderScrollViewer?.Viewport.Width ?? 0) / 2);
        }

        /// <summary>
        /// Translates wheel movement over the header strip into horizontal scrolling.
        /// </summary>
        /// <param name="sender">The header strip.</param>
        /// <param name="e">The pointer wheel event.</param>
        private void OnTabHeaderPointerWheelChanged(object sender, PointerWheelEventArgs e)
        {
            if ((e.KeyModifiers & (KeyModifiers.Alt | KeyModifiers.Control | KeyModifiers.Meta)) != KeyModifiers.None)
            {
                return;
            }

            // A horizontal gesture supplies its own axis.
            // A vertical wheel scrolls the same viewport.
            var delta = e.Delta.Y;

            if (e.Delta.X != 0)
            {
                delta = FlowDirection == FlowDirection.RightToLeft ? -e.Delta.X : e.Delta.X;
            }

            e.Handled = ScrollTabHeaders(-delta * HeaderWheelStep);
        }

        /// <summary>
        /// Adds a horizontal distance to the header viewport offset.
        /// </summary>
        /// <param name="distance">The signed distance in device-independent pixels.</param>
        /// <returns>Whether the scroll viewer changed its offset.</returns>
        private bool ScrollTabHeaders(double distance)
        {
            var viewer = _tabHeaderScrollViewer;
            if (!IsSingleLine || TabStripPlacement is not (Dock.Top or Dock.Bottom) || viewer == null)
            {
                return false;
            }

            var offset = viewer.Offset;
            viewer.SetCurrentValue(ScrollViewer.OffsetProperty, offset.WithX(offset.X + distance));

            return viewer.Offset != offset;
        }

        /// <summary>
        /// Shows the scroll buttons for an overflowing strip. Dims the arrow at each scroll limit.
        /// </summary>
        private void UpdateTabHeaderNavigation()
        {
            var viewer = _tabHeaderScrollViewer;
            var strip  = _tabHeaderStrip;

            if (viewer == null || strip == null)
            {
                return;
            }

            // The full strip width excludes the feedback from reserving space for the buttons.
            var hasOverflow = IsSingleLine
                && TabStripPlacement is Dock.Top or Dock.Bottom
                && strip.Bounds.Width > 0
                && viewer.Extent.Width - strip.Bounds.Width > HeaderEdgeTolerance;

            // Both buttons retain focus at the limits. Only the arrows indicate the available direction.
            UpdateScrollButton(_scrollTabsLeftButton , hasOverflow, viewer.Offset.X > HeaderEdgeTolerance);
            UpdateScrollButton(_scrollTabsRightButton, hasOverflow, viewer.ScrollBarMaximum.X - viewer.Offset.X > HeaderEdgeTolerance);
        }

        /// <summary>
        /// Sets a scroll button's visibility and the opacity of its icon.
        /// </summary>
        /// <param name="button">The scroll button, if present in the template.</param>
        /// <param name="isVisible">Whether the header strip overflows.</param>
        /// <param name="canScroll">Whether the viewport can move in the button's direction.</param>
        private static void UpdateScrollButton(RepeatButton button, bool isVisible, bool canScroll)
        {
            if (button == null)
            {
                return;
            }

            button.IsVisible = isVisible;
            if (button.Content is PathIcon icon)
            {
                icon.Opacity = canScroll ? 1 : 0.4;
            }
        }

        /// <summary>
        /// Checks whether an item at the given index can be activated by the switcher.
        /// </summary>
        /// <param name="index">The index in the tab items collection.</param>
        /// <returns>Whether the item exists and its available header is visible and enabled.</returns>
        private bool CanSwitchToTab(int index)
        {
            if (index < 0 || index >= Items.Count)
            {
                return false;
            }

            var tab = ContainerFromIndex(index) as TabItem ?? Items[index] as TabItem;

            return tab == null || (tab.IsEffectivelyVisible && tab.IsEffectivelyEnabled);
        }

        /// <summary>
        /// Closes the switcher and optionally activates its preview selection.
        /// </summary>
        /// <param name="activateSelection">Whether to activate the previewed item.</param>
        private void CloseSwitcher(bool activateSelection)
        {
            if (_switcher == null)
            {
                return;
            }

            var selectedItem = _switcherItems[_switcherIndex];

            _overlayLayer?.Children.Remove(_switcher);

            _switcher      = null;
            _switcherList  = null;
            _switcherItems = null;
            _overlayLayer  = null;

            // A tab can be removed, hidden or disabled while the preview is open.
            if (!activateSelection
             || !CanSwitchToTab(Items.IndexOf(selectedItem))
             || Equals(SelectedItem, selectedItem))
            {
                return;
            }

            var topLevel      = _topLevel;
            var previousFocus = topLevel?.FocusManager?.GetFocusedElement();

            SelectedItem = selectedItem;

            if (topLevel == null || TryRestoreTabFocus(topLevel, selectedItem, previousFocus))
            {
                return;
            }

            // Selection bindings can replace focused content during the next layout pass.
            Dispatcher.UIThread.Post(() =>
            {
                if (topLevel is not Window { IsActive: false })
                {
                    TryRestoreTabFocus(topLevel, selectedItem, previousFocus);
                }
            }, DispatcherPriority.Loaded);
        }

        /// <summary>
        /// Finds the preview item represented by a pointer event inside the switcher list.
        /// </summary>
        /// <param name="source">The pointer event source.</param>
        /// <returns>The clicked item, or null when no item was clicked.</returns>
        private object FindClickedItem(object source)
        {
            if (source is not Visual visual)
            {
                return null;
            }

            // Walk up the visual tree to find the clicked ListBoxItem, but stop at the switcher list.
            for (Visual current = visual; current != null; current = current.GetVisualParent())
            {
                if (current is ListBoxItem item)
                {
                    return item.Content;
                }

                if (ReferenceEquals(current, _switcherList))
                {
                    break;
                }
            }

            return null;
        }

        /// <summary>
        /// Opens the preview and advances it in the requested direction.
        /// </summary>
        /// <param name="direction">One for the next tab, or minus one for the previous tab.</param>
        /// <returns>Whether the preview moved.</returns>
        private bool MovePreview(int direction)
        {
            if (_switcher == null)
            {
                if (!IsEffectivelyEnabled || !IsEffectivelyVisible || Items.Count < 2)
                {
                    return false;
                }

                var switcherItems = Items.Where((_, index) => CanSwitchToTab(index)).ToArray();

                if (switcherItems.Length < 2)
                {
                    return false;
                }

                _overlayLayer = OverlayLayer.GetOverlayLayer(this);

                if (_overlayLayer == null)
                {
                    return false;
                }

                _switcherItems = switcherItems;
                _switcherIndex = Array.IndexOf(_switcherItems, SelectedItem);

                if (_switcherIndex < 0 && direction < 0)
                {
                    _switcherIndex = 0;
                }

                _switcherList = new ListBox
                {
                    Focusable    = false,
                    ItemTemplate = SwitchItemTemplate ?? ItemTemplate ?? s_defaultSwitchItemTemplate,
                    ItemsSource  = _switcherItems,
                };

                _switcherList.Classes.Add("tab-switcher-items");
                _switcherList.AddHandler(PointerPressedEvent, OnSwitcherPointerPressed, RoutingStrategies.Tunnel, handledEventsToo: true);

                _switcher = new Border
                {
                    Child   = _switcherList,
                    Padding = new Thickness(6),
                    ZIndex  = 100,
                };

                _switcher.Classes.Add("tab-switcher-popup");
                _overlayLayer.Children.Add(_switcher);

                PositionSwitcher();
            }

            _switcherIndex = (_switcherIndex + direction + _switcherItems.Length) % _switcherItems.Length;

            _switcherList.SelectedIndex = _switcherIndex;
            _switcherList.ScrollIntoView(_switcherItems[_switcherIndex]);

            return true;
        }

        /// <summary>
        /// Cancels the preview when the window loses keyboard focus.
        /// </summary>
        private void OnWindowDeactivated(object sender, EventArgs e)
        {
            CloseSwitcher(false);
        }

        /// <summary>
        /// Dismisses a preview whose item order may no longer match the available tabs.
        /// </summary>
        private void OnItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            CloseSwitcher(false);
        }

        /// <summary>
        /// Handles tab switching shortcuts before focused child controls consume them.
        /// </summary>
        private void OnTopLevelKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && _switcher != null)
            {
                CloseSwitcher(false);

                e.Handled = true;
                return;
            }

            if (e.Key != Key.Tab
             || (e.KeyModifiers != KeyModifiers.Control
              && e.KeyModifiers != (KeyModifiers.Control | KeyModifiers.Shift)))
            {
                return;
            }

            if (MovePreview(e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -1 : 1))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Activates the previewed tab when either Ctrl key is released.
        /// </summary>
        private void OnTopLevelKeyUp(object sender, KeyEventArgs e)
        {
            if (_switcher != null && e.Key is Key.LeftCtrl or Key.RightCtrl)
            {
                CloseSwitcher(true);

                e.Handled = true;
            }
        }

        /// <summary>
        /// Dismisses the switcher when the user clicks outside it.
        /// </summary>
        private void OnTopLevelPointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (_switcher == null || e.Source is not Visual visual)
            {
                return;
            }

            // Walk up the visual tree to see if the click was inside the switcher.
            for (Visual current = visual; current != null; current = current.GetVisualParent())
            {
                if (ReferenceEquals(current, _switcher))
                {
                    return;
                }
            }

            CloseSwitcher(false);
        }

        /// <summary>
        /// Keeps the switcher centered if the window is resized while it is visible.
        /// </summary>
        private void OnTopLevelSizeChanged(object sender, SizeChangedEventArgs e)
        {
            PositionSwitcher();
        }

        /// <summary>
        /// Activates a tab immediately when its preview item is clicked.
        /// </summary>
        private void OnSwitcherPointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (!e.GetCurrentPoint(_switcherList).Properties.IsLeftButtonPressed)
            {
                return;
            }

            var item = FindClickedItem(e.Source);
            var index = item == null ? -1 : Array.IndexOf(_switcherItems, item);

            if (index < 0)
            {
                return;
            }

            _switcherIndex = index;

            CloseSwitcher(true);

            e.Handled = true;
        }

        /// <summary>
        /// Positions the keyboard switcher within its overlay layer.
        /// </summary>
        private void PositionSwitcher()
        {
            if (_switcher == null || _overlayLayer == null)
            {
                return;
            }

            var size   = _overlayLayer.Bounds.Size;

            if (size.Width <= 0 || size.Height <= 0)
            {
                size = _topLevel?.ClientSize ?? default;
            }

            var width     = Math.Max(1, Math.Min(390, size.Width  - 32));
            var maxHeight = Math.Max(1, Math.Min(440, size.Height - 32));

            _switcher.Width     = width;
            _switcher.MaxHeight = maxHeight;

            _switcher.Measure(new Size(width, maxHeight));

            var height = Math.Min(maxHeight, _switcher.DesiredSize.Height);

            Canvas.SetLeft(_switcher, Math.Max(0, (size.Width  - width ) / 2));
            Canvas.SetTop (_switcher, Math.Max(0, (size.Height - height) / 2));
        }

        /// <summary>
        /// Moves lost or outgoing tab focus to the selected tab header.
        /// </summary>
        /// <param name="topLevel">The host where the switch was committed.</param>
        /// <param name="selectedItem">The item activated by that switch.</param>
        /// <param name="previousFocus">The previously focused element, or null if no element was focused.</param>
        /// <returns>Whether focus was restored, moved elsewhere, or the switch no longer applies.</returns>
        private bool TryRestoreTabFocus(TopLevel topLevel, object selectedItem, IInputElement previousFocus)
        {
            if (!ReferenceEquals(_topLevel, topLevel)
             || _switcher != null
             || !Equals(SelectedItem, selectedItem))
            {
                return true;
            }

            if (topLevel.FocusManager?.GetFocusedElement()
                is InputElement { IsEffectivelyEnabled: true, IsEffectivelyVisible: true } focused
             && ReferenceEquals(TopLevel.GetTopLevel(focused), topLevel))
            {
                // Respect focus explicitly assigned by the consumer in response to the selection change.
                if (!ReferenceEquals(focused, previousFocus))
                {
                    return true;
                }

                // An unchanged, external target can still be valid, for example a shared sensor grid.
                if (!ReferenceEquals(focused, this) && !this.IsVisualAncestorOf(focused))
                {
                    return false;
                }
            }

            return ContainerFromIndex(SelectedIndex) is TabItem tab && tab.Focus(NavigationMethod.Unspecified);
        }

        #endregion
    }
}
