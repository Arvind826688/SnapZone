# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] — 2026-12-18 (initial implementation)

### Added
- **Resizable transparent overlay** (`MainWindow.xaml`, `MainWindow.xaml.cs`):
  frameless WPF window resizable from any edge/corner with customizable border
  color and thickness; capture flash and optional capture sound.
- **Global hotkey service** (`Helpers/HotkeyService.cs`): Win32
  `RegisterHotKey`/`UnregisterHotKey` with an `HwndSource` hook for
  `WM_HOTKEY`; shortcut-string parser (`Ctrl+Shift+S` default; supports
  Ctrl/Alt/Shift/Win + single char or `System.Windows.Forms.Keys` names);
  re-registration on settings change; `IDisposable` cleanup.
- **Capture service** (`Services/ScreenCaptureService.cs`): GDI
  `CopyFromScreen` region capture (32bpp ARGB); save with timestamped
  filenames (`Screenshot_yyyy-MM-dd_HH-mm-ss[(_n)].{ext}`) and
  png/jpg/jpeg/bmp/gif format mapping; clipboard copy via WPF `BitmapFrame`.
- **DPI helpers** (`Helpers/DpiHelper.cs`): scale from
  `CompositionTarget.TransformToDevice`; logical→physical conversion with
  border/title-bar compensation; capture-region calculator with min-1px
  guards.
- **Settings** (`Services/SettingsService.cs`, `Models/AppSettings.cs`):
  JSON persistence to `%APPDATA%\SnapZone\config.json`; hotkey, border
  color/thickness, save path (default Pictures\Screenshots), image format,
  clipboard toggle, flash/sound toggles, min capture size, window
  position/size restore; corrupt-file fallback to defaults.
- **Packaging**: `installer.iss` (Inno Setup), portable zip, app icon and
  logo assets, `app.manifest` (DPI awareness).
- **CI**: `dotnet build` on `windows-latest` (.NET 8) — green, including
  Dependabot `System.Drawing.Common` bumps
  ([run 50292445656](https://github.com/Arvind826688/SnapZone/actions/runs/50292445656)).
- Community files: CONTRIBUTING, SECURITY, bug-report template, PR template,
  dependabot config, MIT LICENSE.

### Known gaps (documented, not yet addressed)
- No test suite; CI is build-only (runtime capture paths are traced, not
  CI-proven).
- Binary release artifacts (portable zip ~7 MB, logo PNGs ~2 MB) committed in
  the repo rather than attached to releases.

[1.0.0]: https://github.com/Arvind826688/SnapZone/releases/tag/v1.0.0
