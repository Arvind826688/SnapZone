# Spec — i18n (spec-i18n)

Localization posture for the Windows utility.

## 1. Current state (and why)

- **UI language:** English only — the app has essentially no text UI (the
  overlay is a visual tool; settings are a JSON file).
- **No resource/localization infrastructure** — WPF `.resx` satellite
  assemblies would be the mechanism if strings ever appear
  ([decisions.md](decisions.md) ADR-SZ-2 keeps the app string-minimal).

## 2. What is already locale-safe

| Aspect | State |
|---|---|
| Timestamped filenames | `yyyy-MM-dd_HH-mm-ss` — fixed custom format (no locale drift) |
| Settings JSON | invariant culture via System.Text.Json defaults |
| Color parsing | hex string (`#00D4FF`) — locale-free |
| Hotkey strings | parsed case-insensitively with `ToUpperInvariant` (not locale-sensitive `ToUpper`) |
| Path building | `Path.Combine` + `Environment.GetFolderPath` — OS-localized folders (Pictures) resolved by the OS, not hardcoded strings |

## 3. Boundaries (documented, accepted)

- `DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")` uses an explicit format —
  correct; any future date rendering should follow the same explicit-format
  rule.
- No RTL/Unicode-specific UI (no text UI).
- Hotkey `Keys` enum names are English (inherent to Win32).

## 4. Rules for contributors

1. Any new user-visible string goes through a resources file from day one —
   do not hardcode if a toast/dialog is added (roadmap's conflict-feedback
   item).
2. All dates/numbers use explicit invariant formats.
3. Keep `ToUpperInvariant`/`ToLowerInvariant` (never locale-sensitive
   variants) in parsing code.

## 5. Revisit triggers

Open an ADR before localizing if: a settings UI with text is added, toasts
are added, or the tool is distributed to non-English users as a product.
Estimated shape: WPF `.resx` + `Localize` helper ([spec-delivery.md](spec-delivery.md) §6
versioning applies).
