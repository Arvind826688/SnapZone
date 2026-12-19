# Roadmap

Future work for **SnapZone**, strictly within the declared scope: a fast,
resizable overlay screenshot tool for Windows 11. Items close gaps within
that scope; annotation editors, recording, and cloud upload are plan
revisions.

Legend: 🔎 researched (see [research-log.md](research-log.md)) · 🧪 test strategy known · 📄 spec exists

## Next (v1.1.0) — verification & polish

### 1. Test harness for the testable units 🧪
`HotkeyService.TryParseShortcut` (pure), `DpiHelper` math (via a rendered
visual or extracted calculator), `SettingsService` JSON round-trip, and
`SaveImage` naming/collision logic (with a temp dir) are all testable without
a screen. xUnit + `dotnet test` in the existing CI job.
- Tests: hotkey parsing table (Ctrl/Alt/Shift/Win, single-char + `Keys` enum
  names, invalid combos), settings round-trip, filename collision counter,
  format mapping (png/jpg/bmp/gif).

### 2. Capture correctness smoke on CI 🧪
WPF can render off-screen on CI: create the window hidden, call
`DpiHelper`/capture against a rendered `DrawingVisual` instead of the desktop,
and assert pixel dimensions/colors. This makes the DPI math CI-proven rather
than traced.

### 3. Binary assets out of the repo root 📄
The ~7 MB portable zip and ~2 MB logo PNGs live in git. Move release artifacts
to GitHub Releases (CI can build + attach the zip), keep only the small icon
in-repo. Maintainer decision recorded in [commits.md](commits.md) §5.

### 4. `System.Drawing.Common` version alignment 🧪
Dependabot bumped it 8.0.0 → 11.0.1 (green CI) while `csproj` still declares
8.0.0 — reconcile the range deliberately ([changelog.md](changelog.md)).

## Later (v1.2.0) — capture quality

### 5. Multi-monitor awareness 🧪
`CopyFromScreen` with coordinates from a window on a secondary monitor needs
per-monitor DPI handling (`PerMonitorV2` is in the manifest). Add tests +
coordinate clamping so captures from any monitor are pixel-correct.

### 6. Window-region capture (alt-mode) 📄
Optional mode: capture a specific window's bounds (Win32 `GetWindowRect`) —
complements the overlay rectangle without changing the interaction.

### 7. Settings UI polish 📄
Hotkey conflict feedback (the RegisterHotKey failure reason), first-run
save-path picker validation.

## Explicitly out of scope (do not add without a plan revision)

Annotation/editor canvas · scrolling/window full-page capture · GIF/video
recording · cloud upload/share · OCR · macOS/Linux ports.

## Release checklist (every version)

1. CI green (`dotnet build` + tests once §1 lands) — [spec-ci.md](spec-ci.md)
2. [changelog.md](changelog.md] updated (Keep a Changelog)
3. Version bumped in `SnapZone.csproj` + installer.iss kept in sync
4. [commits.md](commits.md) convention respected; docs cross-links intact
