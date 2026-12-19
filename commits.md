# Commits — Convention & History

Commit conventions plus the development history grounding
[changelog.md](changelog.md).

## 1. Convention

Conventional Commits style: `type: imperative summary` (lowercase, no
trailing period, ≤72 chars). Types: `feat`, `fix`, `test`, `ci`, `docs`,
`chore`, `build`. Dependabot bumps use its own style
(`Bump System.Drawing.Common from 8.0.0 to 11.0.1`) and are recorded as-is.

## 2. Remote-first workflow note

Changes land via the GitHub Contents API (file-by-file commits); each push
triggers the build gate. The gate is the **final commit of a batch**.

## 3. Verified history

### v1.0.0 — initial implementation (2026-12-18)
Overlay window (resize, border customization), Win32 hotkey service, GDI
capture/save/clipboard service, DPI helpers, JSON settings, installer +
portable zip, icons/manifest, README. No tests.

### CI & maintenance (2026-12-18 →)
| Commit | Message | Evidence |
|---|---|---|
| (batch) | ci: add dotnet build workflow | CI green from introduction |
| (Dependabot) | Bump System.Drawing.Common from 8.0.0 to 11.0.1 | **run [50292445656](https://github.com/Arvind826688/SnapZone/actions/runs/50292445656): success** (lockfile ahead of csproj range — reconciliation tracked) |
| (Dependabot graph) | nuget in /. - Update #1801734571 | **run [50367312587](https://github.com/Arvind826688/SnapZone/actions/runs/50367312587): success** |

### Documentation restoration (2026-12-19)
`docs:` batch adding the 22-file documentation system with README
cross-links. Gate: `dotnet build` must stay green after the push (no code
touched).

## 4. Lessons encoded

1. **This repo set the hygiene bar** — LICENSE, CI, SECURITY, CONTRIBUTING,
   templates, and dependabot were present from the start; the restoration
   added the 22-file system around an already-solid base.
2. **Runtime claims ≠ build claims** — `dotnet build` proves compilation; the
   overlay/capture/DPI behaviors are traced-in-source with CI-provable tests
   designed on the roadmap ([spec-ci.md](spec-ci.md) §3).
3. **Lockfile/csproj drift is a decision, not an accident** — the Dependabot
   bump ran green; reconciling the declared range is deliberate maintenance
   ([roadmap.md](roadmap.md) §4).
4. **Binary artifacts in git have a cost** — ~11 MB of zip/PNGs in the tree;
   Releases are the documented home ([roadmap.md](roadmap.md) §3).

## 5. Pending maintainer decisions (recorded, not acted on)

- Move binary artifacts to GitHub Releases — roadmap §3 / ADR-SZ-5.
- `System.Drawing.Common` range reconciliation — roadmap §4.
- Release tagging — ADR-SZ-5.

## 6. Documentation commits

Docs land as `docs:` commits. Docs-only batches must not touch `*.cs`,
`*.xaml`, `SnapZone.csproj`, or `installer.iss` — the `dotnet build` CI is
the no-regression guard on every docs push ([spec-ci.md](spec-ci.md)).
