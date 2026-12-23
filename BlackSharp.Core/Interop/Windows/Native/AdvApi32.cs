// SPDX-License-Identifier: MPL-2.0

using BlackSharp.Core.Interop.Windows.Structures;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Text;

namespace BlackSharp.Core.Interop.Windows.Native
{
    /// <summary>
    /// Provides selected Windows security, service-control, and registry functions.
    /// </summary>
    public static class AdvApi32
    {
        #region Fields

        const string DLL_NAME = "advapi32.dll";

        /// <summary>
        /// Grants read access to a registry key.
        /// </summary>
        public const uint KeyRead    = 0x00020019;

        /// <summary>
        /// Identifies a null-terminated registry string.
        /// </summary>
        public const uint RegSz      = 1;

        /// <summary>
        /// Identifies arbitrary binary registry data.
        /// </summary>
        public const uint RegBinary  = 3;

        /// <summary>
        /// Identifies a 32-bit registry value.
        /// </summary>
        public const uint RegDword   = 4;

        /// <summary>
        /// Identifies a sequence of null-terminated registry strings.
        /// </summary>
        public const uint RegMultiSz = 7;

        /// <summary>
        /// Identifies a 64-bit registry value.
        /// </summary>
        public const uint RegQword   = 11;

        /// <summary>
        /// Represents the predefined local-machine registry key.
        /// </summary>
        public static readonly IntPtr HkeyLocalMachine =
            new(unchecked((int)0x80000002));

        /// <summary>
        /// Grants access to connect to the service control manager.
        /// </summary>
        public const uint SC_MANAGER_CONNECT        = 0x0001;

        /// <summary>
        /// Grants access to create services.
        /// </summary>
        public const uint SC_MANAGER_CREATE_SERVICE = 0x0002;

        /// <summary>
        /// Grants access to query a service configuration.
        /// </summary>
        public const uint SERVICE_QUERY_CONFIG  = 0x0001;

        /// <summary>
        /// Grants access to change a service configuration.
        /// </summary>
        public const uint SERVICE_CHANGE_CONFIG = 0x0002;

        /// <summary>
        /// Grants access to query service status.
        /// </summary>
        public const uint SERVICE_QUERY_STATUS  = 0x0004;

        /// <summary>
        /// Grants access to start a service.
        /// </summary>
        public const uint SERVICE_START         = 0x0010;

        /// <summary>
        /// Grants access to stop a service.
        /// </summary>
        public const uint SERVICE_STOP          = 0x0020;

        /// <summary>
        /// Grants access to delete a service.
        /// </summary>
        public const uint SERVICE_DELETE        = 0x00010000;

        /// <summary>
        /// Identifies a kernel-mode driver service.
        /// </summary>
        public const uint SERVICE_KERNEL_DRIVER = 0x00000001;

        /// <summary>
        /// Configures a service for manual start.
        /// </summary>
        public const uint SERVICE_DEMAND_START  = 0x00000003;

        /// <summary>
        /// Records the error and continues system startup.
        /// </summary>
        public const uint SERVICE_ERROR_NORMAL  = 0x00000001;

        /// <summary>
        /// Leaves an existing service configuration value unchanged.
        /// </summary>
        public const uint SERVICE_NO_CHANGE     = 0xFFFFFFFF;

        /// <summary>
        /// Requests that a service stop.
        /// </summary>
        public const uint SERVICE_CONTROL_STOP  = 0x00000001;

        #endregion

        #region Imports

        /// <summary>
        /// Adds an allowed-access entry to an access-control list.
        /// </summary>
        [DllImport(DLL_NAME, SetLastError = true)]
        public static extern bool AddAccessAllowedAce(IntPtr acl, uint dwAceRevision, uint AccessMask, IntPtr sid);

        /// <summary>
        /// Allocates and initializes a security identifier.
        /// </summary>
        [DllImport(DLL_NAME, SetLastError = true)]
        public static extern bool AllocateAndInitializeSid(ref SidIdentifierAuthority pIdentifierAuthority,
            byte nSubAuthorityCount, int dwSubAuthority0, int dwSubAuthority1, int dwSubAuthority2, int dwSubAuthority3,
            int dwSubAuthority4, int dwSubAuthority5, int dwSubAuthority6, int dwSubAuthority7, out IntPtr pSid);

        /// <summary>
        /// Changes the configuration of an installed service.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ChangeServiceConfig(IntPtr service, uint serviceType, uint startType, uint errorControl,
            string binaryPathName, string loadOrderGroup, IntPtr tagId, string dependencies, string serviceStartName,
            string password, string displayName);

        /// <summary>
        /// Closes a service-control handle.
        /// </summary>
        [DllImport(DLL_NAME, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseServiceHandle(IntPtr serviceControlObject);

        /// <summary>
        /// Sends a control code to a service.
        /// </summary>
        [DllImport(DLL_NAME, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ControlService(IntPtr service, uint control, IntPtr serviceStatus);

        /// <summary>
        /// Converts a security identifier to its canonical string representation.
        /// </summary>
        /// <param name="sid">The native security identifier.</param>
        /// <param name="text">Receives a UTF-16 string that the caller must release with <see cref="Kernel32.LocalFree"/>.</param>
        /// <returns>Whether conversion succeeded; the last Windows error is set on failure.</returns>
        [DllImport(DLL_NAME, EntryPoint = "ConvertSidToStringSidW", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ConvertSidToStringSid(IntPtr sid, out IntPtr text);

        /// <summary>
        /// Converts a security descriptor string into a self-relative native security descriptor.
        /// </summary>
        /// <param name="value">The security descriptor in SDDL format.</param>
        /// <param name="revision">The security descriptor revision.</param>
        /// <param name="descriptor">Receives a descriptor that the caller must release with <see cref="Kernel32.LocalFree"/>.</param>
        /// <param name="size">Receives the descriptor size in bytes.</param>
        /// <returns>Whether conversion succeeded; the last Windows error is set on failure.</returns>
        [DllImport(DLL_NAME, EntryPoint = "ConvertStringSecurityDescriptorToSecurityDescriptorW", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ConvertStringSecurityDescriptorToSecurityDescriptor(string value, uint revision, out IntPtr descriptor, out uint size);

        /// <summary>
        /// Creates a service in the service-control database.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr CreateService(IntPtr serviceControlManager, string serviceName, string displayName,
            uint desiredAccess, uint serviceType, uint startType, uint errorControl, string binaryPathName,
            string loadOrderGroup, IntPtr tagId, string dependencies, string serviceStartName, string password);

        /// <summary>
        /// Marks a service for deletion.
        /// </summary>
        [DllImport(DLL_NAME, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DeleteService(IntPtr service);

        /// <summary>
        /// Releases a security identifier allocated by the system.
        /// </summary>
        [DllImport(DLL_NAME)]
        public static extern IntPtr FreeSid(IntPtr pSid);

        /// <summary>
        /// Retrieves an entry from a native access-control list.
        /// </summary>
        /// <param name="acl">The access-control list to inspect.</param>
        /// <param name="index">The zero-based entry index.</param>
        /// <param name="ace">Receives a pointer into the supplied access-control list.</param>
        /// <returns>Whether the entry exists; the last Windows error is set on failure.</returns>
        [DllImport(DLL_NAME, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetAce(IntPtr acl, uint index, out IntPtr ace);

        /// <summary>
        /// Retrieves selected security information for a named Windows object.
        /// </summary>
        /// <param name="path">The name or path of the object.</param>
        /// <param name="type">The native SE_OBJECT_TYPE value identifying the object kind.</param>
        /// <param name="information">The requested SECURITY_INFORMATION flags.</param>
        /// <param name="owner">Receives the owner identifier within the returned descriptor.</param>
        /// <param name="group">Receives the primary group identifier within the returned descriptor.</param>
        /// <param name="dacl">Receives the discretionary access-control list within the returned descriptor.</param>
        /// <param name="sacl">Receives the system access-control list within the returned descriptor.</param>
        /// <param name="descriptor">Receives a descriptor that the caller must release with <see cref="Kernel32.LocalFree"/>.</param>
        /// <returns>Zero on success, or the Windows error code on failure.</returns>
        [DllImport(DLL_NAME, EntryPoint = "GetNamedSecurityInfoW", CharSet = CharSet.Unicode)]
        public static extern uint GetNamedSecurityInfo(string path, int type, uint information, out IntPtr owner,
            out IntPtr group, out IntPtr dacl, out IntPtr sacl, out IntPtr descriptor);

        /// <summary>
        /// Retrieves security information from an open Windows handle.
        /// </summary>
        /// <param name="handle">The object handle.</param>
        /// <param name="objectType">The native object type identifier.</param>
        /// <param name="information">The requested security information flags.</param>
        /// <param name="owner">Receives the owner SID pointer within the descriptor.</param>
        /// <param name="group">A pointer to the primary group output slot, or zero.</param>
        /// <param name="dacl">A pointer to the discretionary ACL output slot, or zero.</param>
        /// <param name="sacl">A pointer to the system ACL output slot, or zero.</param>
        /// <param name="descriptor">Receives the security descriptor. Release it with <see cref="Kernel32.LocalFree"/>.</param>
        /// <returns>Zero on success, or a Win32 error code.</returns>
        [DllImport(DLL_NAME, ExactSpelling = true)]
        public static extern uint GetSecurityInfo(
            SafePipeHandle handle, int objectType, uint information, out IntPtr owner,
            IntPtr group, IntPtr dacl, IntPtr sacl, out IntPtr descriptor);

        /// <summary>
        /// Initializes an access-control list.
        /// </summary>
        [DllImport(DLL_NAME, SetLastError = true)]
        public static extern bool InitializeAcl(IntPtr acl, uint aclLength, uint aclRevision);

        /// <summary>
        /// Initializes a security descriptor.
        /// </summary>
        [DllImport(DLL_NAME, SetLastError = true)]
        public static extern bool InitializeSecurityDescriptor(out SecurityDescriptor securityDescriptor, uint dwRevision);

        /// <summary>
        /// Opens the service control manager.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr OpenSCManager(string machineName, string databaseName, uint desiredAccess);

        /// <summary>
        /// Opens an installed service.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr OpenService(IntPtr serviceControlManager, string serviceName, uint desiredAccess);

        /// <summary>
        /// Reads the configuration of an installed service.
        /// </summary>
        /// <param name="service">A service handle with configuration query access.</param>
        /// <param name="configuration">The output buffer. Pass <see cref="IntPtr.Zero"/> with a zero buffer size to query the required size.</param>
        /// <param name="bufferSize">The size of the output buffer in bytes.</param>
        /// <param name="bytesNeeded">Receives the required size in bytes if the buffer is too small.</param>
        /// <returns>Whether the query succeeded. Windows sets the last error on failure.</returns>
        [DllImport(DLL_NAME, EntryPoint = "QueryServiceConfigW", ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool QueryServiceConfig(IntPtr service, IntPtr configuration, uint bufferSize, out uint bytesNeeded);

        /// <summary>
        /// Closes an open registry key.
        /// </summary>
        [DllImport(DLL_NAME, SetLastError = true)]
        public static extern int RegCloseKey(IntPtr key);

        /// <summary>
        /// Enumerates a registry key's subkeys.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern int RegEnumKeyEx(IntPtr key, uint index, StringBuilder name, ref uint nameLength, IntPtr reserved, IntPtr keyClass, IntPtr keyClassLength, IntPtr lastWriteTime);

        /// <summary>
        /// Reads a registry value with optional type restrictions.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode)]
        public static extern int RegGetValue(IntPtr key, string subKey, string value, uint flags, out uint type, out uint data, ref uint dataSize);

        /// <summary>
        /// Opens a registry key.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern int RegOpenKeyEx(IntPtr key, string subKey, uint options, uint desiredAccess, out IntPtr result);

        /// <summary>
        /// Retrieves registry value data into a byte buffer.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern int RegQueryValueEx(IntPtr key, string valueName, IntPtr reserved, out uint type, [Out] byte[] data, ref uint dataSize);

        /// <summary>
        /// Retrieves registry value data into unmanaged memory.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern int RegQueryValueEx(IntPtr key, string valueName, IntPtr reserved, out uint type, IntPtr data, ref uint dataSize);

        /// <summary>
        /// Sets the discretionary access-control list of a security descriptor.
        /// </summary>
        [DllImport(DLL_NAME, SetLastError = true)]
        public static extern bool SetSecurityDescriptorDacl(ref SecurityDescriptor sdb, bool bDaclPresent, IntPtr acl, bool bDaclDefaulted);

        /// <summary>
        /// Starts a service.
        /// </summary>
        [DllImport(DLL_NAME, CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool StartService(IntPtr service, uint serviceArgumentCount, string[] serviceArgumentVectors);

        #endregion
    }
}
