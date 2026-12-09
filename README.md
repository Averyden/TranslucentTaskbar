<div align="center">

<img src="docs/icon.png" alt="TranslucentTaskbar icon" width="96" />

# TranslucentTaskbar

[![.NET](https://img.shields.io/badge/.NET-8.0--windows-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows%2010-0078D6?logo=windows11&logoColor=white)](https://www.microsoft.com/software-download/windows10)
[![handmade](https://img.shields.io/badge/self--built%20%26%20self--trusted-100%25%20handmade-7AA2F7)](#)

A tiny WPF tray app that makes the Windows 10 taskbar translucent (blur / acrylic / clear) and keeps it that way. Written from scratch against `SetWindowCompositionAttribute`, no third-party taskbar tools involved.

</div>

## Why

Windows 10 has no built-in way to get a properly translucent taskbar, and the existing tools are closed-source binaries you're expected to just trust. This one is ~400 lines you can read in one sitting: no updaters, no network calls, no DLL injection, just P/Invoke calls painting an accent policy onto the taskbar window.
i mostly built this because I couldn't be bothered installing a random third-party app for something this simple, so I wrote my own instead.

## Features

- **Blur / Acrylic / Clear / Off** modes, switchable live
- **Tint presets** (dark, blue, magenta, none) with a typeable **0–100 % opacity** control
- **Stays applied**: a 1-second re-apply loop survives lock screens, Explorer restarts and resolution changes
- **Settings persistence** to `%APPDATA%\TranslucentTaskbar\settings.json`
- **Optional autostart** via the HKCU Run key (checkbox in the dashboard)
- **Tray icon + dashboard**: double-click the tray icon, everything is two clicks away

## How it works

The taskbar is just a window (`Shell_TrayWnd`, plus `Shell_SecondaryTrayWnd` on extra monitors). The semi-undocumented `SetWindowCompositionAttribute` API accepts an `ACCENT_POLICY` that tells DWM how to composite it: blur behind, acrylic, or a tinted gradient. Windows stores none of this, so the app stays resident and re-applies the policy.

```
Native.cs          P/Invoke declarations (user32)
TaskbarApplier.cs  accent policy + 1 s re-apply loop
Settings.cs        JSON persistence + autostart Run key
MainWindow.xaml    the dashboard
App.xaml           tray icon
```

## Building

Requires the .NET 8 SDK.

```pwsh
dotnet build
dotnet run --project TranslucentTaskbar.csproj
```

Release single-file:

```pwsh
dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true --self-contained false
```

## Usage

| Action | Result |
| --- | --- |
| Double-click tray icon | Open dashboard |
| Right-click tray icon | Dashboard / Exit |
| Pick a mode + tint + opacity | Applies instantly and persists |
| Exit (tray menu) | Restores the Windows default taskbar |

## Notes

- Acrylic can stutter on Windows 10. That's a DWM quirk, not a bug here; Blur is the smooth daily-driver mode.
- Killing the process without exiting leaves the effect applied until Explorer restarts.

## License

[MIT](LICENSE): do whatever, just keep the notice.
