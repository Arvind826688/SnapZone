# Research Log

Sources consulted and findings applied during the documentation restoration
(2026-12-19). Format: what was researched → what was learned → where it
landed.

## R1 — Repo-state facts (verified, not assumed)

**Sources:**
- The repository API: tree (28 files), metadata (MIT license **present**,
  default `main`), run history (CI added via "ci: add dotnet build workflow";
  Dependabot `System.Drawing.Common` bump green).

**Findings applied:**
- This repo is the **most complete** of the set on hygiene: LICENSE, CI,
  SECURITY, CONTRIBUTING, templates, dependabot all present. The restoration
  adds the 22-file system around that solid base.
- Binary bloat in git: `installer/SnapZone-1.0.0-Portable.zip` (~7 MB),
  `snapzone.png` (~2 MB), `snapzonelogo.png` (~2 MB) — recorded as a
  maintainer decision (Releases as the natural home; [roadmap.md](roadmap.md) §3,
  [commits.md](commits.md) §5).
- Lockfile/csproj drift: Dependabot bumped `System.Drawing.Common` to 11.0.1
  while `csproj` declares 8.0.0 (CI green on the bump) — reconciliation
  tracked ([roadmap.md](roadmap.md) §4).

## R2 — GDI capture correctness

**Sources:**
- In-source review of `ScreenCaptureService` (`CopyFromScreen`,
  `Format32bppArgb`, `SourceCopy`) + `DpiHelper` math.

**Findings applied:**
- `CopyFromScreen` reads physical screen pixels; WPF coordinates are logical —
  the DPI bridge is the correctness core, documented with the arithmetic
  ([spec-engine.md](spec-engine.md) §3).
- Known GDI limits: secure desktop (UAC prompts) fails; DRM-protected windows
  render black; multi-monitor mixed-DPI can mis-scale — all documented as the
  pattern's honest costs with the per-monitor roadmap item.

## R3 — Win32 global hotkeys

**Sources:**
- In-source review of `HotkeyService`/`NativeMethods`
  (`RegisterHotKey`/`UnregisterHotKey`, `WM_HOTKEY = 0x0312`, `HwndSource`
  hook).

**Findings applied:**
- The `HwndSource.AddHook` pattern is the WPF-idiomatic way to receive
  `WM_HOTKEY` without a message pump — documented in
  [spec-engine.md](spec-engine.md) §2.
- `RegisterHotKey` returning false (combo taken) is the conflict signal —
  surfaced as settings feedback on the roadmap §7.
- The parser's dual key forms (single char / `FormsKeys` enum name) and the
  ≥1-modifier requirement are specified as the pure-function test table
  ([roadmap.md](roadmap.md) §1).

## R4 — OSS/GDPR framing for a zero-network desktop app

**Sources:**
- [TermsFeed – Will GDPR affect open-source projects?](https://www.termsfeed.com/blog/gdpr-open-source/)
- [GDPR.eu – privacy notice guidelines](https://gdpr.eu/privacy-notice/)

**Findings applied:**
- A zero-network desktop tool gives users full controller/processor status;
  the privacy policy's structure leads with "no network at all" and the
  inherent sensitivity of screen content ([privacy-policy.md](privacy-policy.md)
  §2–3).

## R5 — WPF testing on CI (feasibility)

**Sources:**
- WPF/CI constraints knowledge applied to this repo: interactive desktop
  capture can't run on hosted runners; off-screen rendering (hidden window +
  `DrawingVisual`) can.

**Findings applied:**
- The CI plan splits pure-function tests (immediately CI-able) from the
  off-screen render smoke for the DPI math ([spec-ci.md](spec-ci.md) §3) —
  honest about what CI can prove.

## Accuracy checks performed during restoration

- Verified the hotkey parser's accepted forms and failure cases against
  `TryParseShortcut` before writing the test table.
- Verified `GetSavePath` default resolution and the timestamp/collision
  naming against `SaveImage`.
- Verified the settings-file location (`ApplicationData` + `SnapZone`) and
  the corrupt-file fallback behavior.
- Verified the manifest (`app.manifest`) DPI awareness claim before citing it
  in security docs.
