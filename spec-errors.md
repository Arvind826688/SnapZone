# Spec — Errors (spec-errors)

Error-handling model: the capture pipeline is deliberately best-effort.

## 1. Error taxonomy

| Layer | Kind | Mechanism |
|---|---|---|
| Capture | GDI failure (secure desktop, disconnected session, bad region) | try/catch → `Debug.WriteLine` → **null** (caller skips save/clipboard) |
| Save | disk full, invalid path, IO lock | try/catch → debug log → **null** (caller keeps bitmap for clipboard fallback) |
| Clipboard | clipboard locked by another process | try/catch → debug log (silent to user) |
| Hotkey | combo already registered elsewhere | `RegisterHotKey` returns false → surfaced to settings (conflict UI roadmap §7) |
| Hotkey | malformed shortcut string | parser returns false → registration fails |
| Settings | corrupt config.json | silent fallback to defaults (documented behavior) |
| Settings | save I/O failure | debug log (settings stay in memory) |
| Startup | invalid port… (n/a) | — |

## 2. The best-effort philosophy

A screenshot utility that **crashes on a failed snap is worse than one that
skips**. Every capture/save/clipboard step is individually guarded; no
exception escapes to `App`, so the overlay always survives to take the next
shot. The trade-off: failures are **silent at runtime** (Debug-level only) —
documented as a deliberate choice ([decisions.md](decisions.md) ADR-SZ-3),
with a user-visible toast as a candidate if ever needed.

## 3. Failure-degradation ladder

| Failure | Degradation |
|---|---|
| Save fails | clipboard copy still attempted (independent step) |
| Clipboard fails | file was still written |
| Both fail | overlay remains; nothing persisted — next hotkey works |
| Hotkey registration fails | app runs; user can change the combo |
| Settings corrupt | defaults applied; app fully functional |

## 4. Hotkey parsing failures (pure function)

| Input | Result |
|---|---|
| `""` | false |
| `"S"` (no modifier) | false |
| `"Ctrl+"` | key unparsed → false |
| `"Ctrl+Shift+S"` | Ctrl+Shift + S key |
| `"Ctrl+D1"` | Ctrl + D1 (single char digit) |
| `"Ctrl+F5"` | Ctrl + F5 (`Keys` enum parse) |
| `"Ctrl+Bogus"` | modifiers set, vk=0 → false |

## 5. Exit codes

None — a WPF GUI app; failures are in-app states. The process exits 0 on
normal window close.

## 6. Known gaps (documented, roadmap)

| Gap | Path |
|---|---|
| Silent runtime failures (no toast) | candidate; ADR-SZ-3 trade-off |
| Hotkey conflict feedback in settings UI | roadmap §7 |
| Multi-monitor mixed-DPI capture mis-scale | roadmap §5 |
| No file-logging option | candidate (`--log`) |

## 7. Message change policy

User-visible strings today are minimal (none in the happy path). Any added
messages (toasts, conflict feedback) should ride with tests once the harness
lands ([commits.md](commits.md) §4).
