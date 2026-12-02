// SPDX-License-Identifier: MPL-2.0

using BlackSharp.UI.Avalonia.Platform.Interfaces;
using BlackSharp.UI.Avalonia.Platform.Linux;
using BlackSharp.UI.Avalonia.Platform.Windows;

using PlatformOperatingSystem = BlackSharp.Core.Platform.OperatingSystem;

namespace BlackSharp.UI.Avalonia.Platform
{
    /// <summary>
    /// Creates global hot key managers for the current operating system.
    /// </summary>
    public static class HotKeyManager
    {
        #region Public

        /// <summary>
        /// Creates a hot key manager for the current operating system.
        /// </summary>
        /// <typeparam name="TIdentifier">The enumeration type that identifies the hot keys.</typeparam>
        /// <returns>The platform's hot key manager.</returns>
        /// <remarks>Currently supported on Windows and Linux.</remarks>
        /// <exception cref="PlatformNotSupportedException">The operating system is not supported.</exception>
        public static IHotKeyManager<TIdentifier> Create<TIdentifier>()
            where TIdentifier : Enum
        {
            if (PlatformOperatingSystem.IsWindows())
            {
                return new Win32HotKeyManager<TIdentifier>();
            }

            if (PlatformOperatingSystem.IsLinux())
            {
                return new LinuxHotKeyManager<TIdentifier>();
            }

            throw new PlatformNotSupportedException("Global hot key handling is available on Windows and Linux.");
        }

        #endregion
    }
}
