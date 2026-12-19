# Privacy Policy

**Effective date:** 2026-12-19 · **Project:** SnapZone · **Maintainer:**
Arvind826688 (UnnatSystems)

## 1. Scope

This policy covers the SnapZone **software** (source, installer, docs) and its
**repository** on GitHub. The software is a local desktop utility — it runs
entirely on your machine.

## 2. The short version

SnapZone has **no network code at all**. It captures your screen when you
press the hotkey, saves image files where you tell it (default:
`Pictures\Screenshots`), optionally copies to your clipboard, and keeps one
settings file in `%APPDATA%\SnapZone\config.json`. There is **no telemetry,
no analytics, no crash reporting, no accounts, and no uploads** — ever.

## 3. Data the software processes (all local)

| Data | Where | Lifetime |
|---|---|---|
| Captured screen images | files in your chosen save folder (+ clipboard) | until you delete them |
| Settings | `%APPDATA%\SnapZone\config.json` | until you delete them |
| Window position/size | inside that settings file | same |
| Nothing else | — | — |

**The sensitive part is inherent:** screenshots contain whatever was on your
screen. SnapZone adds no exfiltration path — no network, no sync — but the
files it writes are yours to protect ([security.md](security.md) §4).

## 4. What the software does NOT do

- No network connections (verified: no networking APIs in the codebase).
- No background services, scheduled tasks, or autostart entries.
- No registry writes beyond the Inno Setup uninstaller's standard entries.
- No reading of files beyond the captures it creates.

## 5. Installer & portable

- **Installer** (`installer.iss`): Inno Setup — writes the EXE to Program
  Files, a start-menu shortcut, and standard uninstall entries.
- **Portable zip**: self-contained; run from anywhere, settings still go to
  `%APPDATA%`.

## 6. Data the project's infrastructure processes (GitHub)

Repository interactions are governed by [GitHub's Privacy Statement](https://docs.github.com/en/site-policy/privacy-policies/github-privacy-statement).
The CI pipeline builds public source on Windows runners — no user data exists
in the repository, and no secrets are used. **Please do not attach real
screenshots of personal content to issues** — synthetic/sanitized images only.

## 7. Your rights

- **App data:** you are the controller and processor — inspect (your save
  folder), export (the files are already plain images), erase (delete files /
  `config.json`).
- **Repository data:** for personal data in commits/issues you authored, open
  an issue and the maintainer will assist via GitHub's processes.
- The project performs no processing of personal data on behalf of its users
  ([research-log.md](research-log.md) R4 records the OSS-GDPR analysis).

## 8. Children

General-audience desktop utility; no personal data is collected from anyone
by the project itself.

## 9. Changes

Material changes land as commits to this file with a new effective date and
a [changelog.md](changelog.md) note. Any feature adding network, telemetry,
or cloud upload (all out of scope — [plan.md](plan.md) §2) would require a
plan revision, an ADR, and a fresh review of this policy first.

## 10. Contact

Open an issue at https://github.com/Arvind826688/SnapZone/issues.
