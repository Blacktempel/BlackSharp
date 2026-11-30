<h1 align="center">BlackSharp.IO.HID</h1>

<p align="center">
    <img src="https://raw.githubusercontent.com/Blacktempel/BlackSharp/master/Assets/BlackSharpFull.png" width="128" height="128" alt="BlackSharp.IO.HID logo"/>
</p>

[![NuGet](https://img.shields.io/nuget/v/BlackSharp.IO.HID?label=NuGet)](https://www.nuget.org/packages/BlackSharp.IO.HID/)
[![NuGet downloads](https://img.shields.io/nuget/dt/BlackSharp.IO.HID?label=Downloads)](https://www.nuget.org/packages/BlackSharp.IO.HID/)
[![.NET Framework](https://img.shields.io/badge/Framework-4.7.2%20%7C%204.8.1-512BD4?logo=dotnet&logoColor=white&labelColor=555555)](#supported-net-versions)
[![.NET](https://img.shields.io/badge/8%20%7C%209%20%7C%2010%20%7C%2011-912BD4?logo=dotnet&logoColor=white&labelColor=555555)](#supported-net-versions)
[![GitHub Sponsors](https://img.shields.io/badge/GitHub%20Sponsors-Sponsor-EA4AAA?logo=githubsponsors&logoColor=white)](https://github.com/sponsors/Blacktempel)
[![PayPal](https://img.shields.io/badge/PayPal-Donate-003087?logo=paypal&logoColor=white)](https://paypal.me/Blacktempel)
[![License](https://img.shields.io/badge/License-MPL--2.0-FF7518)](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE)

`BlackSharp.IO.HID` discovers HID interfaces and exchanges raw HID reports.

## Features

- Enumeration of currently available HID interfaces
- Vendor and product IDs, device paths, report lengths and other metadata when available
- Input and output reports through `HIDStream`
- Feature reports through `GetFeature` and `SetFeature`
- Worker-based reads and writes with configurable timeouts
- Native I/O cancellation during stream disposal

## Supported .NET versions

| .NET version | Support |
| --- | --- |
| .NET Framework 4.7.2 | ✅ |
| .NET Framework 4.8.1 | ✅ |
| .NET Standard 2.0 | ✅ |
| .NET 8 | ✅ |
| .NET 9 | ✅ |
| .NET 10 | ✅ |
| .NET 11 | ✅ |

## NuGet

```shell
dotnet add package BlackSharp.IO.HID
```

## Supported platforms

| Operating system | Support | Implementation |
| --- | --- | --- |
| Windows | ✅ | SetupAPI enumeration and native HID handles |
| Linux | ✅ | sysfs discovery and `/dev/hidraw*` access |
| Other | ❌ | Not implemented |

The application needs permission to open the selected HID interface.
This may require elevated privileges.

## Usage

List the HID interfaces exposed by the operating system:

```csharp
using BlackSharp.IO.HID;

foreach (var device in HIDDeviceEnumerator.GetDevices())
{
    Console.WriteLine($"{device.VendorID:X4}:{device.ProductID:X4} {device.ProductName}");
}
```

Open a selected interface through `HIDDevice.Open()` or `TryOpen(out stream)`.
Dispose the stream when you finish.

## Support and license

Report issues in the [BlackSharp issue tracker](https://github.com/Blacktempel/BlackSharp/issues).
Licensed under the [Mozilla Public License 2.0](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE).
