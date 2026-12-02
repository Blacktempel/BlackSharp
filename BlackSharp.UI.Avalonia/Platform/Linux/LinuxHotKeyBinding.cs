// SPDX-License-Identifier: MPL-2.0

using Avalonia.Input;
using System.Globalization;
using System.Windows.Input;

namespace BlackSharp.UI.Avalonia.Platform.Linux
{
    /// <summary>
    /// Stores the Linux representation of a keyboard shortcut.
    /// </summary>
    /// <param name="ID">The application shortcut ID.</param>
    /// <param name="Description">The display description for the desktop portal.</param>
    /// <param name="KeyName">The XKB keysym name.</param>
    /// <param name="Modifiers">The Avalonia key modifiers.</param>
    /// <param name="Command">The command associated with the shortcut.</param>
    internal sealed record LinuxHotKeyBinding(string ID, string Description, string KeyName, KeyModifiers Modifiers, ICommand Command)
    {
        #region Properties

        /// <summary>
        /// Gets the preferred trigger in XDG shortcut syntax.
        /// </summary>
        public string PortalTrigger
        {
            get
            {
                var parts = new List<string>(5);

                if ((Modifiers & KeyModifiers.Control) != 0)
                {
                    parts.Add("CTRL");
                }

                if ((Modifiers & KeyModifiers.Alt) != 0)
                {
                    parts.Add("ALT");
                }

                if ((Modifiers & KeyModifiers.Shift) != 0)
                {
                    parts.Add("SHIFT");
                }

                if ((Modifiers & KeyModifiers.Meta) != 0)
                {
                    parts.Add("LOGO");
                }

                parts.Add(KeyName);

                return string.Join("+", parts);
            }
        }

        #endregion

        #region Public

        /// <summary>
        /// Converts an Avalonia key and its modifiers to a Linux shortcut binding.
        /// </summary>
        /// <param name="id">The application shortcut ID.</param>
        /// <param name="key">The Avalonia key.</param>
        /// <param name="modifiers">The Avalonia modifier flags.</param>
        /// <param name="description">The optional portal description.</param>
        /// <param name="command">The command associated with the shortcut.</param>
        /// <returns>The converted shortcut.</returns>
        /// <exception cref="ArgumentException">The key or modifier flags are unsupported.</exception>
        public static LinuxHotKeyBinding Create(string id, Key key, KeyModifiers modifiers, string description, ICommand command)
        {
            if ((modifiers & ~(KeyModifiers.Alt | KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Meta)) != 0)
            {
                throw new ArgumentException("Unsupported Linux hot key modifiers.", nameof(modifiers));
            }

            var keyName = GetKeyName(key) ?? throw new ArgumentException($"Unsupported Linux hot key: {key}.", nameof(key));

            return new LinuxHotKeyBinding(id, string.IsNullOrWhiteSpace(description) ? id : description, keyName, modifiers, command);
        }

        #endregion

        #region Private

        /// <summary>
        /// Maps a logical Avalonia key to its XKB keysym name.
        /// </summary>
        /// <param name="key">The Avalonia key.</param>
        /// <returns>The keysym name, or null for unsupported keys.</returns>
        private static string GetKeyName(Key key)
        {
            if (key >= Key.A && key <= Key.Z)
            {
                return ((char)('a' + (int)key - (int)Key.A)).ToString();
            }

            if (key >= Key.D0 && key <= Key.D9)
            {
                return ((int)key - (int)Key.D0).ToString(CultureInfo.InvariantCulture);
            }

            if (key >= Key.NumPad0 && key <= Key.NumPad9)
            {
                return "KP_" + ((int)key - (int)Key.NumPad0).ToString(CultureInfo.InvariantCulture);
            }

            if (key >= Key.F1 && key <= Key.F24)
            {
                return "F" + ((int)key - (int)Key.F1 + 1).ToString(CultureInfo.InvariantCulture);
            }

            return key switch
            {
                Key.Back               => "BackSpace",
                Key.Tab                => "Tab",
                Key.Enter              => "Return",
                Key.Pause              => "Pause",
                Key.CapsLock           => "Caps_Lock",
                Key.Escape             => "Escape",
                Key.Space              => "space",
                Key.PageUp             => "Page_Up",
                Key.PageDown           => "Page_Down",
                Key.End                => "End",
                Key.Home               => "Home",
                Key.Left               => "Left",
                Key.Up                 => "Up",
                Key.Right              => "Right",
                Key.Down               => "Down",
                Key.PrintScreen        => "Print",
                Key.Insert             => "Insert",
                Key.Delete             => "Delete",
                Key.Apps               => "Menu",
                Key.Multiply           => "KP_Multiply",
                Key.Add                => "KP_Add",
                Key.Separator          => "KP_Separator",
                Key.Subtract           => "KP_Subtract",
                Key.Decimal            => "KP_Decimal",
                Key.Divide             => "KP_Divide",
                Key.NumLock            => "Num_Lock",
                Key.Scroll             => "Scroll_Lock",
                Key.OemSemicolon       => "semicolon",
                Key.OemPlus            => "equal",
                Key.OemComma           => "comma",
                Key.OemMinus           => "minus",
                Key.OemPeriod          => "period",
                Key.OemQuestion        => "slash",
                Key.OemTilde           => "grave",
                Key.OemOpenBrackets    => "bracketleft",
                Key.OemPipe            => "backslash",
                Key.OemCloseBrackets   => "bracketright",
                Key.OemQuotes          => "apostrophe",
                Key.OemBackslash       => "less",
                Key.BrowserBack        => "XF86Back",
                Key.BrowserForward     => "XF86Forward",
                Key.BrowserRefresh     => "XF86Refresh",
                Key.BrowserStop        => "XF86Stop",
                Key.BrowserSearch      => "XF86Search",
                Key.BrowserFavorites   => "XF86Favorites",
                Key.BrowserHome        => "XF86HomePage",
                Key.VolumeMute         => "XF86AudioMute",
                Key.VolumeDown         => "XF86AudioLowerVolume",
                Key.VolumeUp           => "XF86AudioRaiseVolume",
                Key.MediaNextTrack     => "XF86AudioNext",
                Key.MediaPreviousTrack => "XF86AudioPrev",
                Key.MediaStop          => "XF86AudioStop",
                Key.MediaPlayPause     => "XF86AudioPlay",
                Key.MediaRecord        => "XF86AudioRecord",
                Key.LaunchMail         => "XF86Mail",
                Key.SelectMedia        => "XF86AudioMedia",
                Key.LaunchApplication1 => "XF86Launch0",
                Key.LaunchApplication2 => "XF86Launch1",
                _                      => null,
            };
        }

        #endregion
    }
}
