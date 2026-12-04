<h1 align="center">BlackSharp.UI.Avalonia</h1>

<p align="center">
    <img src="https://raw.githubusercontent.com/Blacktempel/BlackSharp/master/Assets/BlackSharpFull.png" width="128" height="128" alt="BlackSharp.UI.Avalonia logo"/>
</p>

[![NuGet](https://img.shields.io/nuget/v/BlackSharp.UI.Avalonia?label=NuGet)](https://www.nuget.org/packages/BlackSharp.UI.Avalonia/)
[![NuGet downloads](https://img.shields.io/nuget/dt/BlackSharp.UI.Avalonia?label=Downloads)](https://www.nuget.org/packages/BlackSharp.UI.Avalonia/)
[![.NET](https://img.shields.io/badge/8%20%7C%209%20%7C%2010%20%7C%2011-912BD4?logo=dotnet&logoColor=white&labelColor=555555)](#supported-net-versions)
[![GitHub Sponsors](https://img.shields.io/badge/GitHub%20Sponsors-Sponsor-EA4AAA?logo=githubsponsors&logoColor=white)](https://github.com/sponsors/Blacktempel)
[![PayPal](https://img.shields.io/badge/PayPal-Donate-003087?logo=paypal&logoColor=white)](https://paypal.me/Blacktempel)
[![License](https://img.shields.io/badge/License-MPL--2.0-FF7518)](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE)

`BlackSharp.UI.Avalonia` provides reusable controls, themes, behaviors and
dialog services for Avalonia desktop applications.

## Features

### Windows and dialogs

- Custom title bars with optional icons and menus
- Message boxes with standard and custom buttons
- Countdown dialogs with automatic close
- MVVM message, confirmation and theme services

### Input, navigation and layout

- Numeric input with configurable type and precision
- Bindable hotkey capture
- Busy overlay with optional message and progress indicator
- Keyboard tab previews (e.g. Ctrl+Tab, Ctrl+Shift+Tab)
- Drag-and-drop reordering for tabs and compatible grid rows
- Drag previews, insertion markers and reorder commands
- Selection-preserving scrolling (Ctrl+Up/Down)
- Window-width text wrapping and configurable grid margins

### Typography and themes

- Global font-family, -size and installed font enumeration
- Opt-in Fluent themes with font-scaled control metrics
- XAML helpers for font scaling, spacing and corner radii

### Desktop integration and utilities

- Global hotkeys with command bindings
- Window click-through (Win32 and X11 with XFixes)
- Monitor names, device paths and EDID serial numbers (Windows)
- Dialog icons and theme-aware brushes
- Color, font family and string comparison converters

## Supported .NET versions

| .NET version | Support |
| --- | --- |
| .NET 8 | ✅ |
| .NET 9 | ✅ |
| .NET 10 | ✅ |
| .NET 11 | ✅ |

## NuGet

```shell
dotnet add package BlackSharp.UI.Avalonia
```

## Supported platforms

The shared controls run on Avalonia desktop.
Some native functionality is not available on all platforms.

| Operating system | Support |
| --- | --- |
| Windows | ✅ |
| Linux | ✅ |
| Other | ✅ |

## Usage

### Add the shared resources

Merge the base dictionary in your application's `App.axaml`. Add the styles
include if you use `BusyPanel` or single-line tabs. The scalable dictionary is optional.

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             x:Class="ExampleApp.App">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceInclude Source="avares://BlackSharp.UI.Avalonia/Themes/Themes.axaml"/>
                <ResourceInclude Source="avares://BlackSharp.UI.Avalonia/Themes/ScalableControlThemes.axaml"/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>

    <Application.Styles>
        <FluentTheme/>
        <StyleInclude Source="avares://BlackSharp.UI.Avalonia/Styles/Styles.axaml"/>
    </Application.Styles>
</Application>
```

### Opt into scalable Fluent controls

Load `ScalableControlThemes.axaml` after `Themes.axaml` as shown above. It
includes the global font bindings and adds font scaling to selected Fluent
control metrics. Use `GlobalFontThemes.axaml` in place of the scalable
dictionary if you want global typography only.

Change the font on the UI thread after Avalonia initializes:

```csharp
using BlackSharp.UI.Avalonia.Global;

GlobalFontSettings.Current.FontSize = 16.0;
```

`12.0` device-independent pixels is the baseline font size.

### Run the demo

The [demo](https://github.com/Blacktempel/BlackSharp/tree/master/BlackSharp.UI.Avalonia.Demo)
targets .NET 10.

Open **Settings layout** in the demo to try the available controls and behaviors.
Note that not all features and controls are available in the demo.

## Support and license

Report issues in the [BlackSharp issue tracker](https://github.com/Blacktempel/BlackSharp/issues).
Licensed under the [Mozilla Public License 2.0](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE).
