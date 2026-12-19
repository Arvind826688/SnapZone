# Decisions (Architecture Decision Records)

Significant decisions with lasting consequences, newest last. Format:
context → decision → consequences → status. Verified against the code before
recording.

---

## ADR-SZ-1: Overlay-as-UI; minimal feature surface

- **Status:** Accepted (initial design; reaffirmed 2026-12-19)
- **Context:** Screenshot tools typically grow editors, galleries, uploaders,
  and trays. Each adds UI and settings surface.
- **Decision:** The overlay window *is* the UI; no preview, no editor, no
  gallery, no tray menu. The hotkey captures; files land in the save folder.
- **Consequences:** (+) The capture path is two function calls; the app reads
  in one sitting; settings stay a flat JSON file. (−) Users wanting annotation
  or preview must use another tool after capture — an explicit product
  boundary ([plan.md](plan.md) §2).

## ADR-SZ-2: GDI `CopyFromScreen` over newer capture APIs

- **Status:** Accepted (initial design)
- **Context:** Windows offers GDI `CopyFromScreen`, DXGI duplication, and
  Windows.Graphics.Capture (Win10 1903+). DXGI/WGC are faster and handle
  protected/desktop content differently but add significant interop or TFM
  requirements.
- **Decision:** GDI blit via `System.Drawing` — one call, works on the
  declared TFM, zero extra dependencies beyond `System.Drawing.Common`.
- **Consequences:** (+) Simplest correct capture; instant. (−) Secure-desktop
  and some protected windows fail/render black (documented in
  [spec-errors.md](spec-errors.md) §1/§7); no per-monitor DPI elegance
  ([roadmap.md](roadmap.md) §5). A WGC migration is a plan revision.
- **Related:** [spec-engine.md](spec-engine.md) §4.

## ADR-SZ-3: Best-effort failure handling (silent at runtime)

- **Status:** Accepted (initial design; trade-off documented)
- **Context:** Capture/save/clipboard can each fail for environmental reasons
  (secure desktop, disk full, clipboard lock).
- **Decision:** Every step individually try/caught; failures log via
  `Debug.WriteLine` and degrade (skip save, skip clipboard, keep overlay);
  nothing propagates to crash the app.
- **Consequences:** (+) The utility never dies mid-workflow; the overlay is
  always ready. (−) Failures are invisible at runtime (debugger only) — a
  user-visible toast is the candidate fix if feedback becomes a problem;
  recorded as a known gap ([spec-errors.md](spec-errors.md) §6).

## ADR-SZ-4: Settings as a plain JSON file in AppData

- **Status:** Accepted (initial design)
- **Context:** Alternatives: .NET user settings (registry-backed), registry
  keys, INI.
- **Decision:** `System.Text.Json` → `%APPDATA%\SnapZone\config.json`;
  corrupt file ⇒ silent defaults.
- **Consequences:** (+) Human-editable, portable with the user profile, no
  registry pollution. (−) No schema migration (unknown fields ignored); no
  validation (bad values surface at use time, e.g. an invalid hotkey string
  fails registration).

## ADR-SZ-5: Start tagging releases & move binaries to Releases (PROPOSED)

- **Status:** Proposed (2026-12-19, documentation pass)
- **Context:** The repo commits a ~7 MB portable zip and ~2 MB logos; no tags
  or Releases exist.
- **Proposal:** CI builds/publishes on tag; artifacts (portable zip, Inno
  setup) attach to the GitHub Release; the committed zip moves out of git;
  only source + small icons remain.
- **Consequences:** (+) Clone size drops ~11 MB; versions become addressable.
  (−) One-time history weight remains unless rewritten (not recommended).
- **Decision needed from:** repo owner. No action taken in this docs pass.

## ADR-SZ-6: Windows/WPF-only; no cross-platform abstraction

- **Status:** Accepted (initial design)
- **Context:** Capture and hotkeys have cross-platform equivalents
  (Maui/Avalonia + per-OS capture), at real abstraction cost.
- **Decision:** Target Windows 10/11 with WPF + Win32; declare it.
- **Consequences:** (+) Direct use of the platform's strengths (hotkeys, GDI,
  DPI APIs) with no abstraction tax. (−) No macOS/Linux — permanent unless a
  plan revision changes it.
