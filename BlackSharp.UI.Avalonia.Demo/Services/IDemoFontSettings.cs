// SPDX-License-Identifier: MPL-2.0

namespace BlackSharp.UI.Avalonia.Demo.Services
{
    /// <summary>
    /// Exposes the font size edited by the demo.
    /// </summary>
    public interface IDemoFontSettings
    {
        #region Properties

        /// <summary>
        /// Gets or sets the font size in device-independent pixels.
        /// </summary>
        double FontSize { get; set; }

        #endregion
    }
}
