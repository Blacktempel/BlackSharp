// SPDX-License-Identifier: MPL-2.0

using Avalonia.Input;
using BlackSharp.Core.Interop.Linux.Native;
using BlackSharp.UI.Avalonia.Platform.Linux.Interop;
using System.Runtime.InteropServices;

namespace BlackSharp.UI.Avalonia.Platform.Linux
{
    /// <summary>
    /// Resolves logical key symbols and modifiers against the X server's keyboard map.
    /// </summary>
    internal sealed class X11KeyboardMap
    {
        #region Constructor

        /// <summary>
        /// Reads the X11 keyboard and modifier mappings.
        /// </summary>
        /// <param name="connection">The open XCB connection.</param>
        /// <param name="setup">The setup data owned by the connection.</param>
        public X11KeyboardMap(IntPtr connection, IntPtr setup)
        {
            _firstKeycode = Marshal.ReadByte(setup, FirstKeycodeOffset);

            var last  = Marshal.ReadByte(setup, LastKeycodeOffset);
            var count = checked((byte)(last - _firstKeycode + 1));

            var reply = LibXcb.xcb_get_keyboard_mapping_reply(
                connection, LibXcb.xcb_get_keyboard_mapping(connection, _firstKeycode, count), IntPtr.Zero);

            if (reply == IntPtr.Zero)
            {
                throw new InvalidOperationException("The X11 keyboard mapping could not be read.");
            }

            try
            {
                _symbolsPerKey = Marshal.ReadByte(reply, ItemsPerGroupOffset);

                if (_symbolsPerKey == 0)
                {
                    throw new InvalidOperationException("The X11 keyboard mapping contains no key symbols.");
                }

                _symbols = new int[count * _symbolsPerKey];
                Marshal.Copy(LibXcb.xcb_get_keyboard_mapping_keysyms(reply), _symbols, 0, _symbols.Length);
            }
            finally
            {
                LibC.free(reply);
            }

            var modifierReply = LibXcb.xcb_get_modifier_mapping_reply(
                connection, LibXcb.xcb_get_modifier_mapping(connection), IntPtr.Zero);

            if (modifierReply == IntPtr.Zero)
            {
                throw new InvalidOperationException("The X11 modifier mapping could not be read.");
            }

            try
            {
                _keysPerModifier = Marshal.ReadByte(modifierReply, ItemsPerGroupOffset);
                _modifierKeys    = new byte[ModifierGroups * _keysPerModifier];

                Marshal.Copy(LibXcb.xcb_get_modifier_mapping_keycodes(modifierReply), _modifierKeys, 0, _modifierKeys.Length);
            }
            finally
            {
                LibC.free(modifierReply);
            }

            _altMask  = FindModifierMask("Alt_L", "Alt_R");
            _metaMask = FindModifierMask("Super_L", "Super_R");

            if (_metaMask == 0)
            {
                _metaMask = FindModifierMask("Meta_L", "Meta_R");
            }

            LockMask = (ushort)(CapsLockMask | FindModifierMask("Num_Lock", "Scroll_Lock"));
        }

        #endregion

        #region Fields

        /// <summary>
        /// Locates the minimum keycode in xcb_setup_t.
        /// </summary>
        private const int FirstKeycodeOffset = 34;

        /// <summary>
        /// Locates the maximum keycode in xcb_setup_t.
        /// </summary>
        private const int LastKeycodeOffset = 35;

        /// <summary>
        /// Locates the per-group count in both keyboard and modifier mapping replies.
        /// </summary>
        private const int ItemsPerGroupOffset = 1;

        /// <summary>
        /// Counts the modifier bits defined by the X protocol.
        /// </summary>
        private const int ModifierGroups = 8;

        /// <summary>
        /// Stores the X11 Shift modifier bit.
        /// </summary>
        private const ushort ShiftMask = 1 << 0;

        /// <summary>
        /// Stores the X11 Lock modifier bit.
        /// </summary>
        private const ushort CapsLockMask = 1 << 1;

        /// <summary>
        /// Stores the X11 Control modifier bit.
        /// </summary>
        private const ushort ControlMask = 1 << 2;

        /// <summary>
        /// Stores the first keycode represented in the keyboard map.
        /// </summary>
        private readonly byte _firstKeycode;

        /// <summary>
        /// Stores the number of symbols in each keycode entry.
        /// </summary>
        private readonly byte _symbolsPerKey;

        /// <summary>
        /// Stores the symbols grouped by keycode.
        /// </summary>
        private readonly int[] _symbols;

        /// <summary>
        /// Stores the number of keycode slots per modifier bit.
        /// </summary>
        private readonly byte _keysPerModifier;

        /// <summary>
        /// Stores the keycodes grouped by modifier bit.
        /// </summary>
        private readonly byte[] _modifierKeys;

        /// <summary>
        /// Stores the Alt modifier bits in the server's map.
        /// </summary>
        private readonly ushort _altMask;

        /// <summary>
        /// Stores the Super or Meta modifier bits in the server's map.
        /// </summary>
        private readonly ushort _metaMask;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the mask of the keyboard's lock modifiers.
        /// </summary>
        public ushort LockMask { get; }

        #endregion

        #region Public

        /// <summary>
        /// Finds the mapped keycodes for a logical key symbol.
        /// </summary>
        /// <param name="name">The XKB symbol name.</param>
        /// <returns>The keycodes assigned to the symbol.</returns>
        public IEnumerable<byte> FindKeycodes(string name)
        {
            var symbol = GetSymbol(name);

            if (symbol == 0)
            {
                yield break;
            }

            // Return each keycode whose symbol group contains the requested symbol.
            for (int offset = 0; offset < _symbols.Length; offset += _symbolsPerKey)
            {
                if (Array.IndexOf(_symbols, symbol, offset, _symbolsPerKey) >= 0)
                {
                    yield return (byte)(_firstKeycode + offset / _symbolsPerKey);
                }
            }
        }

        /// <summary>
        /// Converts Avalonia modifiers to an X11 modifier mask.
        /// </summary>
        /// <param name="modifiers">The Avalonia key modifiers.</param>
        /// <returns>The required X11 modifier bits.</returns>
        public ushort GetModifiers(KeyModifiers modifiers)
        {
            ushort mask = 0;

            if ((modifiers & KeyModifiers.Control) != 0)
            {
                mask |= ControlMask;
            }

            if ((modifiers & KeyModifiers.Shift) != 0)
            {
                mask |= ShiftMask;
            }

            if ((modifiers & KeyModifiers.Alt) != 0)
            {
                mask |= RequireModifier(_altMask, "Alt");
            }

            if ((modifiers & KeyModifiers.Meta) != 0)
            {
                mask |= RequireModifier(_metaMask, "Super");
            }

            return mask;
        }

        #endregion

        #region Private

        /// <summary>
        /// Locates the modifier bits which contain either of the named symbols.
        /// </summary>
        /// <param name="first">The first symbol name.</param>
        /// <param name="second">The second symbol name.</param>
        /// <returns>The X11 modifier mask for those symbols.</returns>
        private ushort FindModifierMask(string first, string second)
        {
            if (_keysPerModifier == 0)
            {
                return 0;
            }

            var firstSymbol  = GetSymbol(first);
            var secondSymbol = GetSymbol(second);
            ushort mask      = 0;

            // Add the modifier bit for every mapped keycode containing either symbol.
            for (int index = 0; index < _modifierKeys.Length; ++index)
            {
                var offset = (_modifierKeys[index] - _firstKeycode) * _symbolsPerKey;

                if (offset >= 0 && offset < _symbols.Length
                 && (Array.IndexOf(_symbols, firstSymbol , offset, _symbolsPerKey) >= 0
                  || Array.IndexOf(_symbols, secondSymbol, offset, _symbolsPerKey) >= 0))
                {
                    mask |= (ushort)(1 << (index / _keysPerModifier));
                }
            }

            return mask;
        }

        /// <summary>
        /// Resolves an XKB name to the 32-bit symbol used in an XCB mapping reply.
        /// </summary>
        /// <param name="name">The XKB symbol name.</param>
        /// <returns>The numeric symbol, or zero when unknown.</returns>
        private static int GetSymbol(string name)
        {
            return unchecked((int)LibX11.XStringToKeysym(name).ToUInt32());
        }

        /// <summary>
        /// Returns the nonzero modifier mask for a required modifier.
        /// </summary>
        /// <param name="mask">The modifier mask from the X server.</param>
        /// <param name="name">The requested modifier name.</param>
        /// <returns>The modifier mask.</returns>
        private static ushort RequireModifier(ushort mask, string name)
        {
            if (mask == 0)
            {
                throw new InvalidOperationException($"The X11 keyboard does not map the {name} modifier.");
            }

            return mask;
        }

        #endregion
    }
}
