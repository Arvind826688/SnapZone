# Spec — CI (spec-ci)

Continuous integration design and the plan.

## 1. Pipeline (`.github/workflows/ci.yml`)

```yaml
triggers:  push → main, pull_request → main
jobs:
  build (windows-latest)
    - checkout
    - setup-dotnet (8.0.x)
    - dotnet build
```

Green in history, including Dependabot bumps
([run 50367312587](https://github.com/Arvind826688/SnapZone/actions/runs/50367312587),
[run 50292445656](https://github.com/Arvind826688/SnapZone/actions/runs/50292445656)).

## 2. Gates and why each exists

| Gate | Catches |
|---|---|
| `dotnet build` on Windows | compile breaks, XAML/Win32 interop signature errors, NuGet resolution |

## 3. What's missing (the honest list) and the plan

| Gap | Plan |
|---|---|
| No tests | roadmap §1: xUnit for `TryParseShortcut`, settings round-trip, save-naming/collision, format mapping — all runnable on CI (no screen needed) |
| No capture-path verification | roadmap §2: off-screen WPF render + `DpiHelper` math assertions |
| No lint gate | candidate (`dotnet format` — style parity) |
| No packaging build | roadmap §3: publish + Inno compile + release attach |

## 4. Design decisions

- **windows-latest** — the only runner that can build WPF; the OS is also the
  product's target.
- **Build-only first** — WPF runtime testing on CI is genuinely hard (no
  interactive desktop); the roadmap's off-screen render approach is the
  pragmatic middle.
- **No matrix** — one Windows runner is the signal; a .NET SDK matrix adds
  little for a pinned TFM.

## 5. Hygiene rules

1. Main stays green (Dependabot bumps have been green).
2. Docs-only pushes keep the build green.
3. `System.Drawing.Common` bumps: reconcile the `csproj` range deliberately
   ([roadmap.md](roadmap.md) §4) — the lockfile/csproj split is tracked.

## 6. Extending CI (roadmap-ordered)

| Candidate | Value | Cost |
|---|---|---|
| `dotnet test` job | unit harness (roadmap §1) | small |
| Off-screen render smoke | DPI math proven (roadmap §2) | medium |
| Publish + Inno + release attach | real artifacts per tag | medium |
| `dotnet format` gate | style parity | trivial |
