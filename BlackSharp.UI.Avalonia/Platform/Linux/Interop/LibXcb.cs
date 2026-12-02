// SPDX-License-Identifier: MPL-2.0

using System.Runtime.InteropServices;

namespace BlackSharp.UI.Avalonia.Platform.Linux.Interop
{
    /// <summary>
    /// Provides XCB requests for keyboard maps and passive key grabs.
    /// </summary>
    internal static class LibXcb
    {
        #region Fields

        /// <summary>
        /// Names the system XCB library.
        /// </summary>
        private const string DLL_NAME = "libxcb.so.1";

        #endregion

        #region Imports

        /// <summary>
        /// Connects to the default X display and returns its selected screen index.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern IntPtr xcb_connect(IntPtr displayName, out int screen);

        /// <summary>
        /// Returns zero for a connection that has no fatal error.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern int xcb_connection_has_error(IntPtr connection);

        /// <summary>
        /// Closes the connection and releases its grabs.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern void xcb_disconnect(IntPtr connection);

        /// <summary>
        /// Returns the setup data owned by the connection.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern IntPtr xcb_get_setup(IntPtr connection);

        /// <summary>
        /// Iterates the screens in the setup data.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern ScreenIterator xcb_setup_roots_iterator(IntPtr setup);

        /// <summary>
        /// Advances the iterator to the next screen.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern void xcb_screen_next(ref ScreenIterator iterator);

        /// <summary>
        /// Requests the symbols assigned to a range of X keycodes.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern RequestCookie xcb_get_keyboard_mapping(IntPtr connection, byte first, byte count);

        /// <summary>
        /// Receives the mapping reply. The caller owns the returned buffer.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern IntPtr xcb_get_keyboard_mapping_reply(IntPtr connection, RequestCookie cookie, IntPtr error);

        /// <summary>
        /// Returns the symbol array within a keyboard mapping reply.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern IntPtr xcb_get_keyboard_mapping_keysyms(IntPtr reply);

        /// <summary>
        /// Requests the keycodes assigned to X modifier bits.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern RequestCookie xcb_get_modifier_mapping(IntPtr connection);

        /// <summary>
        /// Receives the modifier mapping reply. The caller owns the returned buffer.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern IntPtr xcb_get_modifier_mapping_reply(IntPtr connection, RequestCookie cookie, IntPtr error);

        /// <summary>
        /// Returns the keycode array within a modifier mapping reply.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern IntPtr xcb_get_modifier_mapping_keycodes(IntPtr reply);

        /// <summary>
        /// Requests a passive key grab with a checked result.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern RequestCookie xcb_grab_key_checked(
            IntPtr connection, byte ownerEvents, uint window, ushort modifiers, byte keycode, byte pointerMode, byte keyboardMode);

        /// <summary>
        /// Releases the passive grab for the specified key and modifiers.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern RequestCookie xcb_ungrab_key(IntPtr connection, byte keycode, uint window, ushort modifiers);

        /// <summary>
        /// Waits for the checked request result. The caller owns a returned error buffer.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern IntPtr xcb_request_check(IntPtr connection, RequestCookie cookie);

        /// <summary>
        /// Sends requests queued in the connection's output buffer.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern int xcb_flush(IntPtr connection);

        /// <summary>
        /// Returns a queued event, or zero when none is available. The caller owns the returned buffer.
        /// </summary>
        [DllImport(DLL_NAME)]
        internal static extern IntPtr xcb_poll_for_event(IntPtr connection);

        #endregion

        #region Nested Types

        /// <summary>
        /// Stores the sequence number returned for an XCB request.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal readonly struct RequestCookie
        {
            #region Fields

            /// <summary>
            /// Holds the native request sequence.
            /// </summary>
            private readonly uint _sequence;

            #endregion
        }

        /// <summary>
        /// Stores the current screen in a native XCB iterator.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct ScreenIterator
        {
            #region Fields

            /// <summary>
            /// Points to the current native screen entry.
            /// </summary>
            internal IntPtr Data;

            /// <summary>
            /// Holds the number of unvisited entries in the iterator.
            /// </summary>
            internal int Remaining;

            /// <summary>
            /// Holds the iterator's native byte offset.
            /// </summary>
            internal int Index;

            #endregion
        }

        #endregion
    }
}
