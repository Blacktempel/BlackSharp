// SPDX-License-Identifier: MPL-2.0

using Avalonia.Data;

namespace BlackSharp.UI.Avalonia.Data
{
    /// <summary>
    /// Configures a numeric scaling binding for a font-size source.
    /// </summary>
    /// <remarks>
    /// The binding uses the source supplied in XAML or code.
    /// </remarks>
    public class ScaleFontBinding : ScaleBinding
    {
        #region Constructor

        /// <summary>
        /// Creates a binding with a multiplier of one.
        /// </summary>
        public ScaleFontBinding()
        {
        }

        /// <summary>
        /// Creates a binding with the supplied multiplier.
        /// </summary>
        /// <param name="factor">The multiplier assigned to <see cref="ScaleBinding.Factor"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="factor"/> is zero or non-finite.</exception>
        public ScaleFontBinding(double factor)
        {
            Factor = factor;
        }

        /// <summary>
        /// Creates a scaling binding for a source path.
        /// </summary>
        /// <param name="path">The source property path for the underlying binding.</param>
        /// <param name="factor">The multiplier assigned to <see cref="ScaleBinding.Factor"/>.</param>
        /// <param name="mode">The mode assigned to the binding.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="factor"/> is zero or non-finite.</exception>
        public ScaleFontBinding(string path, double factor, BindingMode mode = BindingMode.Default)
            : base(path, mode)
        {
            Factor = factor;
        }

        #endregion
    }
}
