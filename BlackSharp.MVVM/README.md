<h1 align="center">BlackSharp.MVVM</h1>

<p align="center">
    <img src="https://raw.githubusercontent.com/Blacktempel/BlackSharp/master/Assets/BlackSharpFull.png" width="128" height="128" alt="BlackSharp.MVVM logo"/>
</p>

[![NuGet](https://img.shields.io/nuget/v/BlackSharp.MVVM?label=NuGet)](https://www.nuget.org/packages/BlackSharp.MVVM/)
[![NuGet downloads](https://img.shields.io/nuget/dt/BlackSharp.MVVM?label=Downloads)](https://www.nuget.org/packages/BlackSharp.MVVM/)
[![.NET](https://img.shields.io/badge/8%20%7C%209%20%7C%2010%20%7C%2011-912BD4?logo=dotnet&logoColor=white&labelColor=555555)](#supported-net-versions)
[![GitHub Sponsors](https://img.shields.io/badge/GitHub%20Sponsors-Sponsor-EA4AAA?logo=githubsponsors&logoColor=white)](https://github.com/sponsors/Blacktempel)
[![PayPal](https://img.shields.io/badge/PayPal-Donate-003087?logo=paypal&logoColor=white)](https://paypal.me/Blacktempel)
[![License](https://img.shields.io/badge/License-MPL--2.0-FF7518)](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE)

`BlackSharp.MVVM` provides framework-neutral view model building blocks on top
of [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet).

## Features

- A `ViewModelBase` with change-aware property setters and a notification for all properties
- A cloneable drag-and-drop view model base and event arguments for reorder requests
- Selection models that pair display text with enum values
- Shared contracts for message and confirmation dialogs, application themes and hotkeys

## Supported .NET versions

| .NET version | Support |
| --- | --- |
| .NET 8 | ✅ |
| .NET 9 | ✅ |
| .NET 10 | ✅ |
| .NET 11 | ✅ |

## NuGet

```shell
dotnet add package BlackSharp.MVVM
```

## Supported platforms

| Operating system | Support |
| --- | --- |
| Windows | ✅ |
| Linux | ✅ |
| Other | ✅ |

## Usage

Derive from `ViewModelBase` and call `SetField` in your setters. It raises a
property change notification when the value changes.

```csharp
using BlackSharp.MVVM.ComponentModel;

var counter = new CounterViewModel();
counter.PropertyChanged += (_, args) => Console.WriteLine($"{args.PropertyName}: {counter.Count}");
counter.Count = 1;

public sealed class CounterViewModel : ViewModelBase
{
    private int _count;

    public int Count
    {
        get => _count;
        set => SetField(ref _count, value);
    }
}
```

## Support and license

Report issues in the [BlackSharp issue tracker](https://github.com/Blacktempel/BlackSharp/issues).
Licensed under the [Mozilla Public License 2.0](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE).
