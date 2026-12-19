# Spec — Getting Started (spec-start)

Zero to a screenshot, then zero to contributing.

## 1. Prerequisites

| Requirement | Version | Notes |
|---|---|---|
| Windows | 10/11 | WPF + Win32 hotkeys; CI builds on Windows Server |
| .NET SDK | 8.0.x (`net8.0-windows10.0.22621.0`) | `dotnet build` is the CI gate |
| (users) | .NET 8 Desktop Runtime | for the installed/portable build |

## 2. Build & run

```powershell
git clone https://github.com/Arvind826688/SnapZone.git
cd SnapZone
dotnet run --project SnapZone.csproj
```

Or produce a binary: `dotnet build -c Release` →
`bin\Release\net8.0-windows10.0.22621.0\SnapZone.exe`.

## 3. First screenshot (30 seconds)

1. Run the app — a frameless overlay window appears with a cyan border.
2. Drag its edges/corners to size it over the area you want.
3. Press **Ctrl+Shift+S** (default hotkey).
4. The screen inside the overlay is captured: a flash plays, and the PNG
   lands in `Pictures\Screenshots` as `Screenshot_2026-12-19_10-30-00.png`
   (and/or the clipboard, per settings).

## 4. Settings

`%APPDATA%\SnapZone\config.json` — edit while the app is closed (loaded at
startup, saved on change):

| Key | Default | Meaning |
|---|---|---|
| `CaptureShortcut` | `Ctrl+Shift+S` | global hotkey string |
| `BorderColor` / `BorderThickness` | `#00D4FF` / 3 | overlay frame |
| `SavePath` | `Pictures\Screenshots` | empty = default |
| `ImageFormat` | `png` | png/jpg/jpeg/bmp/gif |
| `CopyToClipboard` | false | also copy on capture |
| `ShowCaptureFlash` / `PlayCaptureSound` | true / false | feedback |
| `MinCaptureWidth/Height` | 50 / 50 | guard |
| `LastWindow*` | restored | overlay position/size |

## 5. Run the build (CI parity)

```powershell
dotnet build
```

CI runs exactly this on `windows-latest` with the .NET 8 SDK
([spec-ci.md](spec-ci.md)). A test harness (`dotnet test`) is roadmap §1 —
the hotkey parser and settings round-trip are the first targets.

## 6. Installer

`installer.iss` is an Inno Setup script — open it in Inno Setup Compiler and
build to produce the setup EXE (the committed portable zip is the pre-built
artifact).

## 7. Troubleshooting

| Symptom | Cause | Fix |
|---|---|---|
| Hotkey doesn't fire | another app owns the combo | change `CaptureShortcut` (e.g. `Ctrl+Alt+Z`); `RegisterHotKey` fails silently if taken |
| Capture is blank/black | protected content (DRM window) or UWP full-screen exclusion | capture a different region; typical GDI limitation |
| Wrong-size capture on high-DPI | multi-monitor mixed DPI edge case | known roadmap item ([roadmap.md](roadmap.md) §5) |
| Settings lost | invalid JSON in `config.json` | file is replaced with defaults (documented behavior); fix the JSON or delete it |
| `dotnet build` fails on SDK mismatch | wrong .NET SDK | install 8.0.x (`dotnet --version` to check) |

## 8. Contributor quick-path

1. Read [plan.md](plan.md) §2 (Windows/WPF-only scope; capture speed is the
   identity).
2. `dotnet build` green before/after.
3. Follow [commits.md](commits.md); hotkey-parser and settings changes are
   the natural first tests once roadmap §1 lands.
4. Architecture proposals (annotation editor, recording) are plan revisions —
   ADR first ([decisions.md](decisions.md)).
