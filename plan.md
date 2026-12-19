# SnapZone — Project Plan

**SnapZone** — a fast, resizable overlay screenshot tool for Windows 11 built
with C#, WPF, and .NET 8.

> Status: **Implemented & build-verified** — CI runs `dotnet build` on
> `windows-latest` (green, including Dependabot bumps). No test suite yet —
> docs distinguish traced-in-source from CI-proven ([plan.md](plan.md) §3).

---

## 1. Objectives

1. **Capture speed as the product**: a global hotkey snaps whatever is inside
   a resizable transparent overlay — no mode switching, no dialogs.
2. **DPI-honest captures**: the overlay is WPF logical units; the capture is
   physical pixels — the DPI bridge is a first-class component.
3. **Small and configurable**: settings (hotkey, border, save path, format,
   clipboard) persist to a JSON file in AppData.

## 2. Scope

### In scope
- Frameless, resizable, transparent overlay window (custom border color and
  thickness).
- Global hotkey registration via Win32 `RegisterHotKey` with a
  shortcut-string parser (`Ctrl+Shift+S` default).
- Screen capture via GDI `CopyFromScreen` (physical pixels), save to file
  (png/jpg/bmp/gif, timestamped names, collision counter) and clipboard.
- DPI conversion helpers (logical ↔ physical, title-bar/border compensation).
- Settings persistence (`%APPDATA%\SnapZone\config.json`) with window
  position/size restore.
- Inno Setup installer (`installer.iss`) + committed portable zip.
- CI: `dotnet build` on Windows.

### Out of scope (explicitly)
- **Scrolling capture / full-page capture**, OCR/annotation editor, video/GIF
  recording.
- **Multi-monitor selection UI** (capture region spans whatever coordinates
  the overlay occupies).
- **Cloud upload/share links.**
- **macOS/Linux** — WPF + Win32 hotkeys are Windows-only by design.

## 3. Functional requirements (as implemented)

| # | Requirement | Status | Verified by |
|---|---|---|---|
| FR-1 | Resizable frameless overlay with custom border | Implemented (traced) | `MainWindow.xaml(.cs)` |
| FR-2 | Global hotkey triggers capture | Implemented (traced) | `HotkeyService.RegisterHotkey` + `WM_HOTKEY` hook |
| FR-3 | Hotkey string parsing (`Ctrl+Shift+S` form; Win/Alt/Shift/Ctrl; single char or `Keys` enum names) | Implemented (traced) | `TryParseShortcut` |
| FR-4 | Capture region = overlay interior in physical pixels | Implemented (traced) | `DpiHelper.GetCaptureRegion`, `ScreenCaptureService.CaptureRegion` |
| FR-5 | Save with timestamped filename + collision counter | Implemented (traced) | `ScreenCaptureService.SaveImage` |
| FR-6 | Clipboard copy (PNG via WPF `BitmapFrame`) | Implemented (traced) | `CopyToClipboard` |
| FR-7 | Settings persisted to `%APPDATA%\SnapZone\config.json` | Implemented (traced) | `SettingsService`, `AppSettings` |
| FR-8 | Capture flash + optional sound toggles | Implemented (traced) | `AppSettings.ShowCaptureFlash/PlayCaptureSound` |
| FR-9 | Minimum capture size guard | Implemented (traced) | `AppSettings.MinCaptureWidth/Height` |
| FR-10 | Installer (Inno Setup) + portable zip | Implemented (traced) | `installer.iss`, `installer/SnapZone-1.0.0-Portable.zip` |

## 4. Non-functional requirements

| # | Requirement | Approach |
|---|---|---|
| NFR-1 | Fast | hotkey → `CopyFromScreen` (single GDI call); no intermediate UI |
| NFR-2 | DPI-correct | `DpiHelper` scales via `CompositionTarget.TransformToDevice` |
| NFR-3 | Defensive failure | capture/save/clipboard wrap try/catch and report via `Debug.WriteLine` — the app never crashes on a failed snap |
| NFR-4 | Build-verified CI | `dotnet build` on `windows-latest` |

## 5. Architecture at a glance

```mermaid
flowchart TD
    UI["MainWindow.xaml (Resizable Overlay)"] --> Hotkey["Helpers/HotkeyService.cs"]
    UI --> DPI["Helpers/DpiHelper.cs"]
    Hotkey --> Capture["Services/ScreenCaptureService.cs"]
    UI --> Settings["Services/SettingsService.cs (Models/AppSettings.cs)"]
```

Details: [spec-engine.md](spec-engine.md) (capture + DPI math), [spec-backend.md](spec-backend.md)
(components & build), [spec-data.md](spec-data.md) (settings schema).

## 6. Milestones

| Milestone | Status |
|---|---|
| M1 — Overlay window + resize + border customization | Implemented (traced) |
| M2 — Global hotkey service (Win32) | Implemented (traced) |
| M3 — Capture/save/clipboard service | Implemented (traced) |
| M4 — DPI helpers + settings persistence | Implemented (traced) |
| M5 — Installer + portable zip + icon assets | Implemented (traced) |
| M6 — CI (`dotnet build` on Windows) | Implemented (CI-verified) |
| M7 — Test harness for testable units (hotkey parser, slug/format logic, settings round-trip) | **Planned** — [roadmap.md](roadmap.md) §1 |
| M8 — Capture correctness tests (render-to-image on CI) | **Planned** — [roadmap.md](roadmap.md) §2 |

## 7. Risks & mitigations

| Risk | Mitigation |
|---|---|
| CI-only-build means runtime paths (overlay, capture) are untested on CI | roadmap §2's capture smoke via rendered-image tests; docs mark runtime claims as traced |
| Global hotkey conflicts with other apps | `RegisterHotKey` returns false → surfaced to settings; user picks another combo |
| DPI math drift across Windows versions | centralized in `DpiHelper`; capture-region math documented ([spec-engine.md](spec-engine.md) §3) |
| Binary assets bloat the repo (installer zip ~7 MB, PNGs ~2 MB each) | noted in [commits.md](commits.md) §5 as a maintainer decision — releases would be the natural home |
