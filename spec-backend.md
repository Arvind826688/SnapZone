# Spec — Backend Services & Interfaces (spec-backend)

Components, Win32 interop, build, and packaging.

## 1. Application structure

| File | Role |
|---|---|
| `App.xaml(.cs)` | application resource + startup |
| `AssemblyInfo.cs` | theme info (WPF) |
| `MainWindow.xaml(.cs)` | the overlay UI + interaction wiring |
| `Helpers/DpiHelper.cs` | DPI math |
| `Helpers/HotkeyService.cs` | Win32 hotkeys + `NativeMethods` |
| `Models/AppSettings.cs` | settings model |
| `Services/ScreenCaptureService.cs` | capture/save/clipboard |
| `Services/SettingsService.cs` | settings persistence |

## 2. Project configuration (`SnapZone.csproj`)

| Property | Value | Why |
|---|---|---|
| `OutputType` | WinExe | no console |
| `TargetFramework` | `net8.0-windows10.0.22621.0` | Windows 11 22H2 TFM |
| `UseWPF` / `UseWindowsForms` | true / true | WPF UI + `System.Drawing`/`Forms.Keys` interop |
| `Nullable` | enable | |
| `ApplicationManifest` | `app.manifest` | DPI awareness |
| `AllowUnsafeBlocks` | true | (available; used by interop-adjacent code) |
| Package | `System.Drawing.Common` | GDI capture |

## 3. Win32 interop surface (`NativeMethods`)

| Import | Purpose |
|---|---|
| `RegisterHotKey(hwnd, id, fsModifiers, vk)` | global hotkey registration |
| `UnregisterHotKey(hwnd, id)` | release |
| `WM_HOTKEY = 0x0312` | hotkey message id |

The `HwndSource.AddHook` pattern routes `WM_HOTKEY` into the `HotkeyPressed`
event — no message pump of our own.

## 4. Build & CI

| Command | Where |
|---|---|
| `dotnet build` | CI gate (windows-latest, .NET 8 SDK) — [spec-ci.md](spec-ci.md) |
| `dotnet run --project SnapZone.csproj` | local run |
| `dotnet build -c Release` | release binary |

## 5. Packaging (`installer.iss`)

Inno Setup script installing the published EXE (app icon, start-menu entry,
uninstaller). The committed `installer/SnapZone-1.0.0-Portable.zip` is the
no-install artifact. Publishing flow (dotnet publish → Inno compile → release
attach) is the roadmap's packaging item ([roadmap.md](roadmap.md) §3).

## 6. Runtime interop & manifest

`app.manifest` declares Windows DPI awareness — required for the `DpiHelper`
math to be meaningful. The app requests no elevation; it runs at the user's
privilege level ([security.md](security.md) §2).

## 7. Configuration surface

Everything is the settings file ([spec-data.md](spec-data.md) §2) — no env
vars, no registry, no CLI args. The settings service is the single writer
(single-instance app assumption; multi-launch guard is roadmap-polish).

## 8. Observability

`Debug.WriteLine` only — visible under a debugger or in a `dotnet run`
console's debug view. No file logging (a `--log` flag is a candidate, not
promised). This is a deliberate minimalism for a utility
([decisions.md](decisions.md) ADR-SZ-1).
