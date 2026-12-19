# Spec — UX (spec-ux)

The overlay interaction experience.

## 1. Product shape

**The overlay is the UI.** No main window, no tray menus — a frameless
resizable rectangle over the screen whose interior is the future screenshot.
Everything else is settings-file configuration.

## 2. Interaction rules

| Action | Behavior |
|---|---|
| Launch | overlay appears (last position/size from settings, centered on first run) |
| Resize | drag any edge/corner — the border visual tracks the region live |
| Capture | press the global hotkey → flash (optional) + sound (optional) → file/clipboard written; overlay stays for the next shot |
| Border | color/thickness from settings; visible against any background (default cyan `#00D4FF`) |
| Quit | close the window (Alt+F4 / taskbar) — hotkey unregisters on dispose |

## 3. Feedback contract

| Event | Feedback |
|---|---|
| Capture succeeded | flash overlay (`ShowCaptureFlash`), optional sound (`PlayCaptureSound`), file written |
| Capture failed (secure desktop, etc.) | silent (Debug-level) — the app survives; no false "success" |
| Hotkey taken at registration | registration fails; settings remain editable (explicit conflict UI is roadmap §7) |
| First run | centered default 400×300 overlay; `LastWindow*` starts at -1 sentinel |

## 4. UX principles

1. **Zero-friction capture** — the hotkey is the entire interaction; no
   dialogs between framing and saving.
2. **WYSIWYG framing** — the overlay interior maps 1:1 (DPI-corrected) to the
   saved pixels ([spec-engine.md](spec-engine.md) §3).
3. **Persisted context** — window geometry and settings survive restarts.
4. **Non-destructive failure** — a failed capture never loses the overlay or
   the app.

## 5. UX anti-goals (scope)

No in-app preview/gallery (the save folder is the gallery), no annotation
tools, no timestamps burned into images, no capture-delay timer, no
multi-capture queue. Each is a plan revision ([plan.md](plan.md) §2,
[decisions.md](decisions.md) ADR-SZ-1).

## 6. Accessibility notes

The overlay is keyboard-resizable only via OS accessibility tooling (it's a
window like any other); the hotkey is user-configurable, which is the main
accessibility lever. Screen-reader announcements are not implemented (the
flash/sound are the capture cues).
