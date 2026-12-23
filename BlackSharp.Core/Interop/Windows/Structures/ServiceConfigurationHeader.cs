// SPDX-License-Identifier: MPL-2.0

using System.Runtime.InteropServices;

namespace BlackSharp.Core.Interop.Windows.Structures
{
    /// <summary>
    /// Represents the leading fields of QUERY_SERVICE_CONFIGW.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ServiceConfigurationHeader
    {
        /// <summary>
        /// Identifies the configured service type.
        /// </summary>
        public uint ServiceType;

        /// <summary>
        /// Identifies the configured start mode.
        /// </summary>
        public uint StartType;

        /// <summary>
        /// Identifies how Windows handles a start failure.
        /// </summary>
        public uint ErrorControl;

        /// <summary>
        /// Points to the configured UTF-16 binary path in the query buffer.
        /// </summary>
        public IntPtr BinaryPathName;
    }
}
