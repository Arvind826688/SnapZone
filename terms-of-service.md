# Terms of Service

**Effective date:** 2026-12-19 · **Project:** SnapZone · **Maintainer:**
Arvind826688 (UnnatSystems)

These terms govern use of the SnapZone **source code, binaries, installer,
and repository services** (issues, PRs, CI). By cloning, building,
installing, or contributing, you agree to them. The code is MIT-licensed
([LICENSE](LICENSE)); these terms add repository-usage expectations and do
not narrow the license.

## 1. License grant

MIT: use, copy, modify, merge, publish, distribute, sublicense, and sell —
with the copyright/permission notice retained. Personal and commercial use
both permitted.

## 2. What this software is (and is not)

A **local Windows screenshot utility**: screen capture on a global hotkey,
file/clipboard output, no network. It is not: an annotation editor, a
recording tool, or a secure/sandboxed capture system — screenshots contain
whatever was on your screen, and their handling is your responsibility.

## 3. Acceptable use

For repository services (issues, PRs, Actions):

- Be civil; no harassment, hate, or abuse ([GitHub Community Guidelines](https://docs.github.com/en/site-policy/github-terms/github-community-guidelines) as baseline).
- No spam, advertising, or off-topic flooding; no malicious payloads; no CI
  abuse.
- **Do not attach real screenshots containing personal/confidential content**
  to issues — sanitize or use synthetic images.
- Do not redistribute the committed installer/portable artifacts under a
  different name or with modified binaries without preserving attribution
  per MIT.

The maintainer may remove content or restrict repository features for
violations.

## 4. Contributions

- Welcome within the documented scope ([plan.md](plan.md) §2) — annotation
  editors, recording, and cloud features are plan revisions
  ([decisions.md](decisions.md) ADR-SZ-1).
- Contributions are licensed back under MIT (standard PR licensing).
- You confirm you have the rights to submit what you submit.
- Conventions: [commits.md](commits.md); parser/settings changes are the
  natural first test targets ([roadmap.md](roadmap.md) §1).

## 5. Warranty and liability

Per the MIT license: provided **"AS IS", WITHOUT WARRANTY OF ANY KIND**; the
authors are **not liable** for any claim or damages. For a screenshot tool
this concretely includes: capture correctness on unusual DPI/multi-monitor
setups (documented limits, [spec-engine.md](spec-engine.md) §3), hotkey
conflicts with other software, and the consequences of what your captures
contain.

## 6. Availability

Best-effort, zero-SLA personal project. Tags/releases proposed via
[decisions.md](decisions.md) ADR-SZ-5.

## 7. Third-party services

- **GitHub** hosts the project under [GitHub's Terms](https://docs.github.com/en/site-policy/github-terms/github-terms-of-service).
- The software contacts **no third-party services** — zero network
  ([privacy-policy.md](privacy-policy.md) §4).

## 8. Changes to these terms

Changes land as commits to this file with a new effective date and a
[changelog.md](changelog.md) note. Continued use of repository services after
a change constitutes acceptance; downloaded code/binaries remain under the
license (and these terms as of your download).

## 9. Contact

Open an issue at https://github.com/Arvind826688/SnapZone/issues.
