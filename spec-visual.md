# Spec — Visual (spec-visual)

Presentation standards: overlay visuals, console/docs, naming.

## 1. Overlay visual contract

| Element | Spec |
|---|---|
| Window | frameless (`WindowStyle=None`), transparent, topmost |
| Border | customizable color (`#00D4FF` default) + thickness (3 default) |
| Feedback | capture flash (white overlay blink, toggleable) + optional camera sound |
| Geometry | user-resizable from any edge/corner; position/size persisted |

The border is the only chrome — its visibility against arbitrary backgrounds
is why the default is a saturated cyan.

## 2. Console/docs output

- No console output in the app (WinExe); diagnostics via `Debug.WriteLine`.
- Docs diagrams: `flowchart TD` for the component graph (the README's, kept).
- Tables over prose for settings/keys catalogs.

## 3. Naming conventions

| Kind | Convention | Examples |
|---|---|---|
| Components/services | PascalCase files matching class | `ScreenCaptureService.cs`, `HotkeyService.cs` |
| Settings keys | PascalCase JSON | `CaptureShortcut`, `SavePath` |
| Win32 | native names preserved | `RegisterHotKey`, `WM_HOTKEY`, `KeyModifiers` |
| Type aliases | for ambiguity resolution | `MediaBitmap`, `WpfModifierKeys`, `FormsKeys` |
| Docs files | kebab-case | `spec-engine.md`, `play-listing.md` |

## 4. File/artifact naming

| Artifact | Pattern |
|---|---|
| Screenshots | `Screenshot_yyyy-MM-dd_HH-mm-ss{(_n)}.png` |
| Settings | `%APPDATA%\SnapZone\config.json` |
| Installer | Inno Setup from `installer.iss` |
| Portable | `installer/SnapZone-1.0.0-Portable.zip` |

## 5. Badges (README header)

| Badge | Source |
|---|---|
| CI workflow | GitHub Actions badge (branch=main) |
| .NET | static `8` shield |
| License | MIT shield (LICENSE exists in this repo) |

## 6. Documentation voice

- Present tense, direct ("The overlay maps…").
- DPI math shown as arithmetic blocks, not prose ([spec-engine.md](spec-engine.md) §3).
- Statuses exactly: **Implemented (traced)**, **Implemented (CI-verified)**,
  **Planned**, **Proposed**, **Out of scope** ([plan.md](plan.md) §3).
