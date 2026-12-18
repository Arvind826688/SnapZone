<p align="center">
  <img src="snapzone.png" alt="SnapZone Logo" width="400"/>
</p>

# SnapZone

A fast, resizable overlay screenshot tool for Windows 11 built with C#, WPF, and .NET 8.

[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**Status:** Available (Windows 11 WPF desktop application + Inno Setup installer `installer.iss`)

## Key Capabilities (Verified in Source)

- **Resizable Transparent Overlay** (`MainWindow.xaml`, `MainWindow.xaml.cs`): Frameless overlay window resizable from any edge/corner with customizable border color and thickness.
- **Global Hotkey Capture** (`Helpers/HotkeyService.cs`, `Services/ScreenCaptureService.cs`): Instant capture via customizable global hotkey (`Ctrl+Shift+S` default).
- **DPI-Aware & Persistent** (`Helpers/DpiHelper.cs`, `Services/SettingsService.cs`, `Models/AppSettings.cs`): High-DPI scaling support, auto-save with timestamps, and clipboard copy.

## Architecture

```mermaid
flowchart TD
    UI["MainWindow.xaml (Resizable Overlay)"] --> Hotkey["Helpers/HotkeyService.cs"]
    UI --> DPI["Helpers/DpiHelper.cs"]
    Hotkey --> Capture["Services/ScreenCaptureService.cs"]
    UI --> Settings["Services/SettingsService.cs (Models/AppSettings.cs)"]
```

## Quick Start

### Prerequisites
- Windows 10/11, .NET 8 SDK (`net8.0-windows10.0.22621.0`)

### Build & Run
```powershell
git clone https://github.com/Arvind826688/SnapZone.git
cd SnapZone
dotnet run --project SnapZone.csproj
```

## Tech Stack
- C#, .NET 8, WPF, `System.Drawing.Common` 8.0.0, Inno Setup (`installer.iss`).

## License
Licensed under the [MIT License](LICENSE).