# Security (security.md)

Threat model for SnapZone — a **desktop screenshot utility with a global
hotkey and GDI screen capture**. The posture is: local-only, no network, no
privilege escalation; the interesting risks are screen-content handling and
subprocess/interop hygiene.

## 1. Security stance (plain statement)

SnapZone reads the screen (GDI `CopyFromScreen`), writes image files to a
user-chosen folder, and touches the clipboard. It has **no network code, no
elevation, no registry writes, and no persistence beyond a settings JSON in
the user's AppData**. Its captures are as sensitive as whatever was on screen
— the tool is the user's own.

## 2. Threat model (STRIDE-lite)

| Threat | Vector | Status |
|---|---|---|
| Spoofing | n/a (no auth/identity) | n/a |
| Tampering | settings JSON hand-edited to malicious values (e.g. SavePath) | **Mitigated by scope** — values only steer where *the user's own* captures are written; no code reads/executes them |
| Repudiation | no logs | **Accepted** (Debug.WriteLine only) |
| Information disclosure | captures contain whatever was on screen (passwords, messages); clipboard receives PNG data readable by any app | **Accepted by design** — this is what a screenshot tool does; the operator's machine is the trust boundary |
| DoS | collision-counter loop on an unwritable path; hotkey conflicts | **Bounded** — collision loop only iterates while files exist with the same timestamp (second-resolution); pathological cases bounded by counter growth |
| Elevation of privilege | app.manifest | **Mitigated** — runs asInvoker (no elevation requested) |

## 3. Implemented controls (traced in source)

| Control | Where |
|---|---|
| Subprocess discipline | none needed — no `Process.Start` anywhere |
| Path building | `Path.Combine` with validated folder; filenames generated server-side (timestamp), never from user text |
| Extension allowlist | format switch maps only png/jpg/jpeg/bmp/gif → `ImageFormat`; anything else → png |
| Win32 surface | minimal: two hotkey functions; no LSA/token/credential APIs |
| Failure containment | every external interaction (GDI, disk, clipboard) individually try/caught |
| Manifest | `app.manifest` DPI awareness; no requestedExecutionLevel elevation |

## 4. Screen-content sensitivity (the real privacy topic)

A screenshot tool, by definition, captures whatever is visible — including
passwords, private messages, and DRM-protected windows (which render black or
blank due to output protection). The operator is the person pressing the
hotkey; SnapZone adds no exfiltration path. See
[privacy-policy.md](privacy-policy.md) §3 for the data-handling statement.

## 5. Global hotkey considerations

- `RegisterHotKey` is system-global: while SnapZone runs, its combo is
  unavailable to other apps — that's the feature; conflicts return false
  (handled).
- The `WM_HOTKEY` hook processes only the app's own hotkey id — no message
  spoofing surface beyond the process's own window.

## 6. Supply chain

One NuGet dependency (`System.Drawing.Common`) — Microsoft-shipped, Windows
only; Dependabot active; CI builds with the lockless pin declared in
`csproj`. No transitive network-capable deps.

## 7. Reporting

Personal educational project — no bounty/SLA. Open an issue at
https://github.com/Arvind826688/SnapZone/issues; for anything you'd rather
not post publicly, say so in the issue and the maintainer will follow up.
