<h1 align="center">BlackSharp.IO.Ports</h1>

<p align="center">
    <img src="https://raw.githubusercontent.com/Blacktempel/BlackSharp/master/Assets/BlackSharpFull.png" width="128" height="128" alt="BlackSharp.IO.Ports logo"/>
</p>

[![NuGet](https://img.shields.io/nuget/v/BlackSharp.IO.Ports?label=NuGet)](https://www.nuget.org/packages/BlackSharp.IO.Ports/)
[![NuGet downloads](https://img.shields.io/nuget/dt/BlackSharp.IO.Ports?label=Downloads)](https://www.nuget.org/packages/BlackSharp.IO.Ports/)
[![.NET Framework](https://img.shields.io/badge/Framework-4.7.2%20%7C%204.8.1-512BD4?logo=dotnet&logoColor=white&labelColor=555555)](#supported-net-versions)
[![.NET](https://img.shields.io/badge/8%20%7C%209%20%7C%2010%20%7C%2011-912BD4?logo=dotnet&logoColor=white&labelColor=555555)](#supported-net-versions)
[![GitHub Sponsors](https://img.shields.io/badge/GitHub%20Sponsors-Sponsor-EA4AAA?logo=githubsponsors&logoColor=white)](https://github.com/sponsors/Blacktempel)
[![PayPal](https://img.shields.io/badge/PayPal-Donate-003087?logo=paypal&logoColor=white)](https://paypal.me/Blacktempel)
[![License](https://img.shields.io/badge/License-MPL--2.0-FF7518)](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE)

`BlackSharp.IO.Ports` provides native serial-port and raw USB-device access.
Its serial-port API uses the underlying operating system directly.

## Features

- USB serial device discovery
- Configurable baud rate, data bits, parity and stop bits
- No flow control, XON/XOFF, RTS/CTS or combined XON/XOFF and RTS/CTS
- DTR/RTS control, buffer purge, read/write timeouts and close waits
- Serial receive notifications through `DataReceived`
- Raw USB reads and writes through `USBDeviceStream` on supported platforms
- Linux USB discovery with optional vendor and product ID filtering
- Configurable libusb interfaces, bulk endpoints and kernel-driver detachment
- libusb control transfers and endpoint halt recovery
- Optional Windows read IOCTL mapping for driver-backed USB devices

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
dotnet add package BlackSharp.IO.Ports
```

## Supported platforms

| Operating system | Support | Serial | Raw USB |
| --- | --- | --- | --- |
| Windows | ✅ | Win32 COM port handles with overlapped I/O | Native driver-backed device handles |
| Linux | ✅ | POSIX I/O with `termios` | libusb |
| Other | ❌ | Not implemented | Not implemented |

Linux raw USB access requires `libusb-1.0.so.0` and operating-system permissions
for the target device. On Windows, supply the native device path from a
device-specific enumerator to `USBDeviceInfo`. `USBDeviceStream.GetDevices()`
enumerates raw USB devices on Linux only.

## Usage

### Serial port

Replace `COM12` with the target port. Linux accepts a full path such as
`/dev/ttyUSB0` or a short name such as `ttyUSB0`.

```csharp
using BlackSharp.IO.Ports;

using var port = new SerialPort("COM12")
{
    BaudRate     = 115200,
    DataBits     = 8,
    Parity       = Parity.None,
    StopBits     = StopBits.One,
    Handshake    = Handshake.None,
    ReadTimeout  = 500,
    WriteTimeout = 500,
    CloseTimeout = TimeSpan.FromMilliseconds(500),
    DtrEnable    = false,
    RtsEnable    = false,
};

port.Open();
port.Write(new byte[] { 0x01, 0x02, 0x03 });

var buffer = new byte[256];
int read = port.Read(buffer, 0, buffer.Length);

Console.WriteLine($"Received {read} bytes.");

bool closed = port.TryClose(TimeSpan.FromMilliseconds(500));

if (!closed)
{
    Console.WriteLine("The port is still closing in the background.");
}
```

### Raw USB on Linux

Replace the example IDs, interface, endpoints and request byte with the values
for your device.

```csharp
using BlackSharp.IO.Ports;

var devices = USBDeviceStream.GetDevices(
    (vendorID, productID) => vendorID == 0x1234 && productID == 0x5678);

var options = new USBDeviceStreamOptions
{
    InterfaceNumber = 0,
    ReadEndpoint    = 0x81,
    WriteEndpoint   = 0x01,
};

using var stream = USBDeviceStream.Open(devices.FirstOrDefault(), options);

if (stream != null && stream.Write(new byte[] { 0x01 }, 500, out int bytesWritten))
{
    var response = new byte[64];

    if (stream.Read(response, 500, out int bytesRead))
    {
        Console.WriteLine($"Sent {bytesWritten} bytes and received {bytesRead} bytes.");
    }
}
```

### Serial port close timeouts

`TryClose(timeout)` returns `false` if the native close path does not finish
within the specified timeout. Discard that `SerialPort` instance. The close
request stays in the background, so the OS may still hold the port until the
request finishes or the process exits.

The close worker rotates after a timeout. Requests still queued on the old
worker move to the new worker. A permanently blocked native operation can
leave the old background thread running until process exit.

## Support and license

Report issues in the [BlackSharp issue tracker](https://github.com/Blacktempel/BlackSharp/issues).
Licensed under the [Mozilla Public License 2.0](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE).
