# Play Listing — Hands-on Scenarios

Guided, self-verifying scenarios for SnapZone. Each play: goal, steps,
expected outcome. (No automated tests exist yet — Plays 2, 4, and 5 are
exactly what roadmap §1 turns into xUnit cases.)

## Play 1 — The 30-second screenshot

- **Goal:** the core loop.
- **Steps:** `dotnet run --project SnapZone.csproj` → resize the cyan overlay
  over any screen area → press `Ctrl+Shift+S`.
- **Expected:** flash; `Screenshot_2026-12-19_HH-mm-ss.png` appears in
  `Pictures\Screenshots` with exactly the framed pixels.
- **Covers:** FR-1–FR-5 ([plan.md](plan.md) §3).

## Play 2 — Hotkey parser table (pure logic)

- **Goal:** verify the shortcut grammar without a screen.
- **Steps:** call `HotkeyService.TryParseShortcut` with:
  `Ctrl+Shift+S` · `Ctrl+D1` · `Ctrl+F5` · `Win+Q` · `S` · `Ctrl+` · `""` ·
  `Ctrl+Bogus`.
- **Expected:** true/mods/key for the first five; false for the last three
  (no modifier, no key, unknown key).
- **Roadmap tie-in:** the literal first test table ([roadmap.md](roadmap.md) §1).

## Play 3 — Settings persistence round-trip

- **Goal:** verify config survives restarts.
- **Steps:** change the border color/thickness via the settings file →
  restart the app → observe the overlay; then corrupt the JSON (add `{{`) →
  restart.
- **Expected:** customized border restored from JSON; corrupted file
  silently replaced with defaults (documented fallback).

## Play 4 — Filename collision counter

- **Goal:** multiple captures in the same second.
- **Steps:** capture twice within one second.
- **Expected:** `Screenshot_…_HH-mm-ss.png` and
  `Screenshot_…_HH-mm-ss_1.png` — no overwrite.
- **Mechanics:** `SaveImage` collision loop ([spec-engine.md](spec-engine.md) §5).

## Play 5 — Format mapping

- **Goal:** verify extension handling.
- **Steps:** set `ImageFormat` to `jpg`, `bmp`, `gif`, `jpeg`, `PNG`, and
  `webp` (invalid) in turn → capture each time.
- **Expected:** valid values produce the matching format; `jpeg` aliases to
  jpg; invalid falls back to png.

## Play 6 — Clipboard output

- **Goal:** the no-file path.
- **Steps:** enable `CopyToClipboard` → capture → paste into Word/Paint.
- **Expected:** the framed pixels paste correctly (WPF bitmap format).

## Play 7 — Hotkey conflict feedback

- **Goal:** registration failure path.
- **Steps:** start a second app that owns `Ctrl+Shift+S` (e.g. another
  Snip-like tool) → set SnapZone to the same combo → observe.
- **Expected:** registration fails (the combo stays with the other app);
  SnapZone keeps running. Explicit conflict UI is roadmap §7.

## Play 8 — DPI correctness

- **Goal:** captures are pixel-accurate at high DPI.
- **Steps:** set Windows display scaling to 150% → frame a window with known
  pixel dimensions (e.g. a 400×300 test image at 1:1) → capture → check the
  PNG's dimensions.
- **Expected:** exactly 400×300 (DPI math compensates the logical/physical
  gap).
- **Mechanics:** [spec-engine.md](spec-engine.md) §3.

## Play 9 — Window position persistence

- **Goal:** context restore.
- **Steps:** position/resize the overlay → close → relaunch.
- **Expected:** the overlay reopens at the same position/size
  (`LastWindow*` settings; centered on first run via the -1 sentinel).

## Play 10 — Contributor onboarding path

- **Goal:** clone → green → first change.
- **Steps:**
  1. Plays 1–2. 2. `dotnet build` green.
  3. Read [plan.md](plan.md) §2 (Windows/WPF-only; capture-speed identity) +
     [decisions.md](decisions.md) (ADR-SZ-1/2 before proposing editors or
     capture-API changes).
  4. Take a [roadmap.md](roadmap.md) item — §1's parser/settings tests are
     the natural start; follow [commits.md](commits.md).
- **Exit:** CI green on your branch ([spec-ci.md](spec-ci.md)).
