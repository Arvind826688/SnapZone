# Glossary

Terms as used in this project's documentation.

## Windows & WPF

**WPF (Windows Presentation Foundation)** — the UI framework; the overlay is
a WPF `Window`.

**Logical vs physical pixels** — WPF measures in 96-DPI logical units; the
screen (and GDI) works in physical pixels; `DpiHelper` converts between them
(the correctness core).

**DPI scale** — `CompositionTarget.TransformToDevice` M11/M22 (e.g. 1.5 at
150% scaling).

**app.manifest** — Windows application manifest declaring DPI awareness and
(no) elevation.

**Frameless window** — `WindowStyle=None` chrome-less window; the overlay.

**Topmost** — window z-order above other windows while the overlay is active.

## Capture

**GDI capture** — `Graphics.CopyFromScreen`: blits screen pixels into a
bitmap; the single call behind every snap.

**32bpp ARGB** — the capture pixel format.

**Capture region** — the overlay interior in physical pixels (border and
title-bar compensated).

**Capture flash / capture sound** — post-capture feedback toggles.

**Collision counter** — `_1`, `_2`… suffix appended when a timestamped
filename already exists.

## Hotkeys

**Global hotkey** — a key combo registered system-wide via Win32
`RegisterHotKey`; works regardless of window focus.

**`RegisterHotKey` / `UnregisterHotKey`** — the Win32 pair
(`NativeMethods`); false return = combo taken.

**`WM_HOTKEY`** — the Windows message (0x0312) delivered to the registering
window; consumed via `HwndSource.AddHook`.

**Hotkey string** — the settings form of a combo (`Ctrl+Shift+S`); parsed by
`TryParseShortcut` (Ctrl/Alt/Shift/Win + single char or `FormsKeys` name).

**Modifier flags** — `KeyModifiers` bitfield (Alt=1, Control=2, Shift=4,
Win=8).

**Hotkey conflict** — another application already owns the combo;
`RegisterHotKey` returns false.

## Storage

**Settings service** — `SettingsService`: loads/saves `AppSettings` JSON at
`%APPDATA%\SnapZone\config.json`; corrupt files fall back to defaults.

**`GetSavePath()`** — resolves the empty `SavePath` to
`Pictures\Screenshots`.

**Slug-free naming** — screenshots use a fixed timestamp pattern (no
user-text filenames).

## Process

**ADR** — architecture decision record ([decisions.md](decisions.md)).

**Inno Setup** — Windows installer script system (`installer.iss`).

**Portable zip** — the run-anywhere build committed under `installer/`.
