# Spec — Delivery (spec-delivery)

Packaging, installer, release process.

## 1. Packaging shape

| Aspect | Value |
|---|---|
| Distribution | source repo + committed portable zip + Inno Setup script |
| App | single EXE (WPF, self-contained optional) |
| Build | `dotnet build` / `dotnet publish` |
| Installer | `installer.iss` (Inno Setup 6) |
| Version | 1.0.0 in `SnapZone.csproj` (installer.iss kept in sync manually) |

## 2. Release process (checklist)

1. CI green (`dotnet build`) — [spec-ci.md](spec-ci.md)
2. `dotnet publish -c Release` → EXE
3. Inno Setup compile `installer.iss` → setup EXE
4. Update `installer.iss` AppVersion if bumped; verify portable zip contents
5. [changelog.md](changelog.md) updated; tag `vX.Y.Z`; attach artifacts to the
   GitHub release (proposed: move the committed zip there — roadmap §3)
6. README status/badges refreshed

## 3. Environment matrix

| Environment | Status |
|---|---|
| Windows 11 + .NET 8 SDK (CI) | ✅ verified |
| Windows 10 | expected (WPF + TFM 10.0.22621 — 22H2 TFM may require 11 for some APIs; documented as Win10/11) |
| Other OS | not supported (WPF/Win32) |

## 4. Compatibility notes

- `net8.0-windows10.0.22621.0` TFM targets Windows 11 22H2 APIs; Windows 10
  works for the used surface but the TFM is 11-leaning — documented honestly.
- `System.Drawing.Common` is Windows-only from .NET 6+ — fine here, fatal for
  any cross-platform ambition (which is out of scope).

## 5. Dependencies

| Package | Version (csproj) | Role |
|---|---|---|
| System.Drawing.Common | 8.0.0 (lockfile bumped to 11.0.1 by Dependabot — reconciliation tracked) | GDI capture |

No other NuGet dependencies — WPF comes from the SDK.

## 6. Secrets & configuration

None at build time; the app's only data is the user settings file
([spec-data.md](spec-data.md) §1). CI uses `permissions: contents: read`
(implicit default in the current workflow) and no secrets.

## 7. Rollback

Installed builds uninstall via Inno Setup; portable builds are deleted.
Versioned releases (once tagged) make rollback a download away.
