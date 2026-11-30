// SPDX-License-Identifier: MPL-2.0

using Avalonia.Data;
using Avalonia.Data.Converters;
using BlackSharp.UI.Avalonia.Converter;

namespace BlackSharp.UI.Avalonia.Data
{
    /// <summary>
    /// Configures a binding that multiplies numeric values by <see cref="Factor"/>.
    /// </summary>
    public class ScaleBinding : ReflectionBinding
    {
        #region Constructor

        /// <summary>
        /// Creates a numeric binding with a multiplier of one.
        /// </summary>
        public ScaleBinding()
            : base()
        {
            base.Converter = _Converter;
            ConverterParameter = 1.0;
        }

        /// <summary>
        /// Creates a numeric binding for a source path with a multiplier of one.
        /// </summary>
        /// <param name="path">The source property path for the underlying binding.</param>
        /// <param name="mode">The mode assigned to the binding.</param>
        public ScaleBinding(string path, BindingMode mode = BindingMode.Default)
            : base(path)
        {
            Mode = mode;
            base.Converter = _Converter;
            ConverterParameter = 1.0;
        }

        #endregion

        #region Fields

        /// <summary>
        /// Stores the converter for numeric binding values.
        /// </summary>
        DoubleMultiplyConverter _Converter = new();

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the multiplier for numeric binding values.
        /// </summary>
        /// <remarks>
        /// The default is one. A negative factor reverses the sign of the value.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The assigned factor is zero or non-finite.</exception>
        public double Factor
        {
            get { return (double)ConverterParameter; }
            set
            {
                if (value == 0.0 || !double.IsFinite(value))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value), value, "The scale factor must be finite and nonzero.");
                }

                ConverterParameter = value;
            }
        }

        /// <summary>
        /// Gets the converter that applies the numeric multiplier.
        /// </summary>
        /// <exception cref="InvalidOperationException">The property setter is called.</exception>
        public new IValueConverter Converter
        {
            get { return _Converter; }
            set
            {
                throw new InvalidOperationException($"Cannot set Converter on {nameof(ScaleBinding)}. The converter is built-in.");
            }
        }

        #endregion

        #region Public

        /// <summary>
        /// Returns this binding as the markup value.
        /// </summary>
        /// <param name="serviceProvider">The unused XAML service provider.</param>
        /// <returns>This binding instance.</returns>
        public object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        #endregion
    }
}
