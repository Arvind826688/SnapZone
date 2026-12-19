<p align="center">
  <img src="snapzone.png" alt="SnapZone Logo" width="400"/>
</p>

# SnapZone

A fast, resizable overlay screenshot tool for Windows 11 built with C#, WPF,
and .NET 8.

[![CI](https://github.com/Arvind826688/SnapZone/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Arvind826688/SnapZone/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
![.NET](https://img.shields.io/badge/.NET-8-blue)

**Status:** Available (Windows 11 WPF desktop application + Inno Setup
installer `installer.iss`). CI builds on Windows; runtime capture paths are
traced-in-source with tests on the roadmap ([plan.md](plan.md) §3).

## Key Capabilities (Verified in Source)

- **Resizable Transparent Overlay** (`MainWindow.xaml`, `MainWindow.xaml.cs`):
  Frameless overlay window resizable from any edge/corner with customizable
  border color and thickness.
- **Global Hotkey Capture** (`Helpers/HotkeyService.cs`,
  `Services/ScreenCaptureService.cs`): Instant capture via customizable global
  hotkey (`Ctrl+Shift+S` default) — Win32 `RegisterHotKey` with an
  `HwndSource` hook; shortcut-string parser.
- **DPI-Aware & Persistent** (`Helpers/DpiHelper.cs`,
  `Services/SettingsService.cs`, `Models/AppSettings.cs`): High-DPI scaling
  support, auto-save with timestamped filenames and collision handling, and
  clipboard copy.
- **Settings** (`Models/AppSettings.cs`): hotkey, border, save path, image
  format, clipboard/flash/sound toggles, window position restore — persisted
  to `%APPDATA%\SnapZone\config.json`.
- **Packaging**: Inno Setup installer + portable zip.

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

The overlay appears; resize it over any screen area and press the capture
hotkey (`Ctrl+Shift+S` by default) — the snap lands in
`Pictures\Screenshots` (or your configured path) and/or the clipboard.

## Project Documentation

| Document | Purpose |
|---|---|
| [plan.md](plan.md) | Objectives, scope, requirements, milestones |
| [roadmap.md](roadmap.md) | Future work, in scope |
| [changelog.md](changelog.md) | Version history (Keep a Changelog) |
| [spec-engine.md](spec-engine.md) | Capture + DPI math |
| [spec-backend.md](spec-backend.md) | Components, hotkey service, build |
| [spec-data.md](spec-data.md) | Settings schema & artifacts |
| [spec-ux.md](spec-ux.md) | Overlay interaction design |
| [spec-delivery.md](spec-delivery.md) | Packaging & installer |
| [spec-ci.md](spec-ci.md) | CI pipeline design |
| [spec-errors.md](spec-errors.md) | Error handling model |
| [spec-i18n.md](spec-i18n.md) | Localization posture |
| [spec-visual.md](spec-visual.md) | Presentation standards |
| [spec-start.md](spec-start.md) | Getting-started guide |
| [security.md](security.md) | Threat model (desktop app) |
| [privacy-policy.md](privacy-policy.md) | Data handling & privacy |
| [terms-of-service.md](terms-of-service.md) | Usage terms |
| [research-log.md](research-log.md) | Research sources & findings |
| [glossary.md](glossary.md) | Terminology |
| [decisions.md](decisions.md) | Architecture decision records |
| [commits.md](commits.md) | Commit conventions & history |
| [play-listing.md](play-listing.md) | Hands-on scenarios |

## Tech Stack
- C#, .NET 8, WPF, `System.Drawing.Common`, Win32 (`RegisterHotKey`), Inno
  Setup (`installer.iss`).

## License
Licensed under the [MIT License](LICENSE).
