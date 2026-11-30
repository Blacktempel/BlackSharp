<h1 align="center">BlackSharp.Platform.Startup</h1>

<p align="center">
    <img src="https://raw.githubusercontent.com/Blacktempel/BlackSharp/master/Assets/BlackSharpFull.png" width="128" height="128" alt="BlackSharp.Platform.Startup logo"/>
</p>

[![NuGet](https://img.shields.io/nuget/v/BlackSharp.Platform.Startup?label=NuGet)](https://www.nuget.org/packages/BlackSharp.Platform.Startup/)
[![NuGet downloads](https://img.shields.io/nuget/dt/BlackSharp.Platform.Startup?label=Downloads)](https://www.nuget.org/packages/BlackSharp.Platform.Startup/)
[![.NET Framework](https://img.shields.io/badge/Framework-4.7.2%20%7C%204.8.1-512BD4?logo=dotnet&logoColor=white&labelColor=555555)](#supported-net-versions)
[![.NET](https://img.shields.io/badge/8%20%7C%209%20%7C%2010%20%7C%2011-912BD4?logo=dotnet&logoColor=white&labelColor=555555)](#supported-net-versions)
[![GitHub Sponsors](https://img.shields.io/badge/GitHub%20Sponsors-Sponsor-EA4AAA?logo=githubsponsors&logoColor=white)](https://github.com/sponsors/Blacktempel)
[![PayPal](https://img.shields.io/badge/PayPal-Donate-003087?logo=paypal&logoColor=white)](https://paypal.me/Blacktempel)
[![License](https://img.shields.io/badge/License-MPL--2.0-FF7518)](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE)

`BlackSharp.Platform.Startup` registers application commands for system boot or
user login.

## Features

- Windows boot tasks that run as `SYSTEM` through Task Scheduler
- Non-elevated Windows login tasks for the current user or a specified group
- Linux system-wide boot registration with systemd
- XDG desktop autostart entries for graphical Linux sessions
- Separate executable paths, arguments and working directories through `StartupCommand`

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
dotnet add package BlackSharp.Platform.Startup
```

## Supported platforms

| Operating system | Support | Boot registration | Login registration |
| --- | --- | --- | --- |
| Windows | ✅ | Task Scheduler boot task | Task Scheduler login task |
| Linux | ✅ | System-level systemd service | XDG desktop autostart file |
| Other | ❌ | Not supported | Not supported |

Boot registration needs administrative privileges. On Linux, a writable
`/etc/systemd/system` and a working `systemctl` are required for system-level
registration. XDG autostart requires a desktop environment that reads those
entries and write access to the selected autostart directory. Windows login
tasks run non-elevated; creating or removing a task still requires permission
to manage that task.

`ProcessPrivilege.IsElevated` checks the current process for an administrator
token on Windows or an effective user ID of zero on Linux.

## Usage

### Register startup at graphical login

Call this when the user enables or disables startup in your application's
settings. Supply the absolute path to the installed executable and pass each
argument separately. This example uses the platform checks in modern .NET.

```csharp
using BlackSharp.Platform.Startup.Models;
using BlackSharp.Platform.Startup.Platform.Linux;
using BlackSharp.Platform.Startup.Platform.Windows;

static void SetStartAtLogin(string executablePath, bool enabled)
{
    var command = new StartupCommand(
        executablePath,
        new[] { "--minimized" },
        Path.GetDirectoryName(executablePath)!);

    if (OperatingSystem.IsWindows())
    {
        WindowsTaskStartupRegistration.SetCurrentUserLoginTaskEnabled(
            "ExampleApp", "Start Example App at login", command, enabled);
    }
    else if (OperatingSystem.IsLinux())
    {
        var directory = LinuxDesktopAutostartRegistration.GetCurrentUserAutostartDirectory();
        var desktopEntryPath = Path.Combine(directory, "example-app.desktop");

        LinuxDesktopAutostartRegistration.SetEnabled(
            desktopEntryPath, "Example App", command, enabled);
    }
    else
    {
        throw new PlatformNotSupportedException();
    }
}
```

### Configure a boot command

Use `WindowsTaskStartupRegistration.SetBootTaskEnabled` or
`LinuxSystemdStartupRegistration.SetEnabled` for a non-interactive boot
process. Use a task or unit name owned by your application. Boot registration
runs with system privileges; place the executable in a trusted installation
directory.

On Linux, you can preview the unit:

```csharp
using BlackSharp.Platform.Startup.Models;
using BlackSharp.Platform.Startup.Platform.Linux;

var command = new StartupCommand(
    "/opt/example-agent/example-agent",
    Array.Empty<string>(),
    "/opt/example-agent");

Console.WriteLine(LinuxSystemdStartupRegistration.CreateUnitContent(
    "Example background agent", command));
```

The systemd registration method accepts a simple unit name ending in
`.service`. It enables the unit for boot. Disabling it removes the registration.

## Support and license

Report issues in the [BlackSharp issue tracker](https://github.com/Blacktempel/BlackSharp/issues).
Licensed under the [Mozilla Public License 2.0](https://github.com/Blacktempel/BlackSharp/blob/master/LICENSE).
