// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Styling;
using System.ComponentModel;
using System.Linq.Expressions;

namespace BlackSharp.UI.Avalonia.Global
{
    /// <summary>
    /// Manager for global resources.
    /// </summary>
    public class GlobalResourceManager
    {
        #region Constructor

        static GlobalResourceManager()
        {
            UpdateGlobalResources();
        }

        #endregion

        #region Fields

        static List<Style> _Styles = new();

        #endregion

        #region Properties

        #region GlobalFontFamily

        static object _LockObject_GFF = new object();
        static FontFamily _GlobalFontFamily = FontManager.Current.DefaultFontFamily;

        /// <summary>
        /// Gets or sets the global <see cref="FontFamily"/>.
        /// </summary>
        public static FontFamily GlobalFontFamily
        {
            get
            {
                lock (_LockObject_GFF)
                {
                    return _GlobalFontFamily;
                }
            }
            set
            {
                lock (_LockObject_GFF)
                {
                    if (_GlobalFontFamily != value)
                    {
                        _GlobalFontFamily = value;
                        UpdateGlobalResources();
                        NotifyStaticPropertyChanged(() => GlobalFontFamily);
                    }
                }
            }
        }

        #endregion

        #region GlobalFontSize

        /// <summary>
        /// Stores the lock used for font-size access.
        /// </summary>
        static object _LockObject_GFS = new object();

        /// <summary>
        /// Stores the font size used by the generated styles, in device-independent pixels.
        /// </summary>
        static double _GlobalFontSize = GlobalFontSettings.DefaultFontSize;

        /// <summary>
        /// Gets or sets the font size used by the generated global styles, in device-independent pixels.
        /// </summary>
        /// <remarks>
        /// A changed value updates the application styles. The setter then raises <see cref="StaticPropertyChanged"/>.
        /// </remarks>
        public static double GlobalFontSize
        {
            get
            {
                lock (_LockObject_GFS)
                {
                    return _GlobalFontSize;
                }
            }
            set
            {
                lock (_LockObject_GFS)
                {
                    if (_GlobalFontSize != value)
                    {
                        _GlobalFontSize = value;
                        UpdateGlobalResources();
                        NotifyStaticPropertyChanged(() => GlobalFontSize);
                    }
                }
            }
        }

        #endregion

        #endregion

        #region Private

        /// <summary>
        /// Updates the application styles for the stored font settings.
        /// </summary>
        static void UpdateGlobalResources()
        {
            var styles = Application.Current.Styles;

            // Remove each recorded font style from the active application styles.
            foreach (var style in _Styles)
            {
                styles.Remove(style);
            }

            // Record the font styles for templated controls and text blocks.
            _Styles.AddRange
            ([
                new Style(s => s.OfType<TemplatedControl>())
                {
                    Setters =
                    {
                        new Setter(TemplatedControl.FontFamilyProperty, GlobalFontFamily),
                        new Setter(TemplatedControl.FontSizeProperty  , GlobalFontSize  ),
                    }
                },
                new Style(s => s.OfType<TextBlock>())
                {
                    Setters =
                    {
                        new Setter(TextBlock.FontFamilyProperty, GlobalFontFamily),
                        new Setter(TextBlock.FontSizeProperty  , GlobalFontSize  ),
                    }
                },
            ]);

            styles.AddRange(_Styles);
        }

        #endregion

        #region Static NotifyPropertyChanged

        /// <summary>
        /// Notifies that a static property has changed.
        /// </summary>
        /// <param name="propertyName">Name of static property, which has changed.</param>
        public static void NotifyStaticPropertyChanged(string propertyName)
        {
            StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Notifies that all static properies have changed.
        /// </summary>
        public void NotifyAllStaticPropertyChanged()
        {
            NotifyStaticPropertyChanged(string.Empty);
        }

        /// <summary>
        /// Notifies that a static property has changed.
        /// </summary>
        /// <typeparam name="T">Type parameter.</typeparam>
        /// <param name="property">Expression of property, which has changed.</param>
        /// <exception cref="ArgumentException">Throws if given expression is used improperly.</exception>
        public static void NotifyStaticPropertyChanged<T>(Expression<Func<T>> property)
        {
            var expr = property.Body as MemberExpression;
            if (expr == null)
                throw new ArgumentException("Lambda does not contain member expression. Usage: () => MyClassOrObject.Property");
            NotifyStaticPropertyChanged(expr.Member.Name);
        }

        /// <summary>
        /// Property changed event.
        /// </summary>
        public static event EventHandler<PropertyChangedEventArgs> StaticPropertyChanged;

        #endregion
    }
}
