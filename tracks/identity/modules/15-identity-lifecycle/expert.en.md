---
title: "Identity lifecycle: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 15-identity-lifecycle
part: 3
tags: [identity-lifecycle, joiner-mover-leaver, provisioning, access-review, privileged-access, just-in-time, audit-log, least-privilege, scim]
versions: "NIST SP 800-53 (AC, AU families), Python 3.14"
status: draft
updated: 2026-12-15
---

# Identity lifecycle: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The lifecycle.** An account goes through stages: creation (joiner), a change of job (mover), revocation (leaver). The source of truth is the HR system or a directory; changes propagate to applications automatically (SCIM, [SSO and federation](../09-sso-and-federation/overview.en.md)). The main risks are **accumulation of rights** on transfers and **forgotten accounts** after departure.

**Mover.** On a role change the old role's rights must be revoked. Verified on the model: `ada` was transferred without revocation and kept `ci`, `git` together with finance rights; `bob` was transferred properly. This is a typical source of a separation-of-duties violation.

**Leaver.** Disabling must be fast and complete: the account, sessions, tokens, API keys, access in the cloud and at partners. Verified: `cid` after leaving has no access and `active=False`.

**Access review.** Periodically the resource owner or a manager confirms that rights are still needed; the excess is revoked. An automatic check compares actual rights with those due by role: on the model `review findings: [('ada', ['ci', 'git'])]`.

**Privileged access (PAM) and JIT.** Permanent administrative rights are replaced by granting for a time with a reason and a record: on the model `admin at +10 min: True | at +31 min: False`, and a request without a reason is rejected.

**Audit.** A log records who did what and when; it is protected from editing. A simple form is a hash chain: each entry includes the hash of the previous one; an edit breaks the chain (verified: `broken at entry 1`). In real systems the log is sent to a separate store with restricted access.

**Compliance.** Standards and regulators (SOX, ISO 27001, SOC 2, GDPR and others) require managing access and proving it by logs and reviews; the details depend on the standard.

> ⚠️ Verify: the references to the NIST SP 800-53 control families (access control, audit) are given at the level of names without numbers of individual controls; the requirements of particular standards (SOX, ISO 27001, SOC 2, GDPR) are described in general terms in the module and not checked against the texts of the standards.

## Reference

| Stage | What to do | Risk |
|---|---|---|
| joiner | create, grant the role's rights | excess rights "just in case" |
| mover | revoke the old, grant the new | accumulation of rights |
| leaver | disable everywhere, revoke tokens and keys | a forgotten account |
| periodically | access review | stale rights |
| privileges | JIT with a reason and expiry | a permanent admin |
| audit | an immutable log | rewriting history |

## Gotchas

### Gotcha 1. Accumulating rights on transfers

New rights are added and old ones not removed (verified: `ada` kept `ci`, `git`).

### Gotcha 2. Disabled in the directory but not everywhere

Tokens, API keys, cloud accounts and partner access live separately; an inventory of access points and a revocation procedure are needed.

### Gotcha 3. Permanent admin rights

A permanent admin is a permanent target; grant for a time (JIT) with a reason.

### Gotcha 4. The log can be edited

Without protection history is rewritten (verified: `broken at entry 1`). Store it separately, restrict access, use a hash chain or append-only storage.

### Gotcha 5. A rubber-stamp review

A manager approves everything unseen; give reports of differences from the role, not the full list.

### Gotcha 6. Service accounts with no owner

Each must have an owner and a review date; otherwise they outlive projects and people.

## Code review checklist

- [ ] The source of truth for people is defined; joiner/mover/leaver are automated.
- [ ] On a transfer the old role's rights are revoked.
- [ ] Disabling reaches sessions, tokens, keys and cloud access.
- [ ] There is a regular access review, every account has an owner.
- [ ] Admin rights are granted for a time, with a reason.
- [ ] The audit log is protected from editing and stored separately.
- [ ] Service secrets and keys are rotated; there is an inventory of service accounts.

## Interview questions

**1. What is joiner–mover–leaver?**

<details><summary>Answer</summary>

Three events of an account lifecycle: hiring, transfer, termination; each requires a change of rights.

</details>

**2. (Trick) (Trick) Why are transfers more dangerous than hiring?**

<details><summary>Answer</summary>

Rights accumulate: the new are granted, the old forgotten (verified on the model).

</details>

**3. What does a complete leaver mean?**

<details><summary>Answer</summary>

Disabling the account, sessions, tokens, keys, cloud and partner access.

</details>

**4. What is an access review?**

<details><summary>Answer</summary>

A periodic confirmation that rights are still needed and revocation of the excess.

</details>

**5. What is JIT access and why?**

<details><summary>Answer</summary>

Privileges for a time with a reason and a record: fewer permanently available administrative rights.

</details>

**6. (Trick) (Trick) Is disabling the account in the directory enough?**

<details><summary>Answer</summary>

No: tokens, sessions, API keys, local and cloud accounts live on.

</details>

**7. How to make a log resistant to edits?**

<details><summary>Answer</summary>

A hash chain, append-only storage, separate storage with restricted access.

</details>

**8. How does SCIM help the lifecycle?**

<details><summary>Answer</summary>

It automatically creates, updates and disables accounts in applications.

</details>

**9. (Trick) (Trick) Who owns a service account?**

<details><summary>Answer</summary>

It must have an assigned owner; otherwise it is left unattended.

</details>

**10. What does an audit log record?**

<details><summary>Answer</summary>

Who did what, when and with what result; without secrets.

</details>

## Cheat sheet

```text
joiner → mover (remove the old!) → leaver (everywhere)
access review: actual vs due by role
JIT: for a time, with a reason   audit: immutable
service accounts: an owner + an expiry
```

## Related materials

- [Advanced](advanced.en.md), [SSO and federation](../09-sso-and-federation/expert.en.md), [Authorization models](../05-authorization-models/expert.en.md)

## Sources

- [NIST SP 800-53 Rev. 5: Security and Privacy Controls](https://csrc.nist.gov/pubs/sp/800/53/r5/upd1/final)
- [RFC 7644: SCIM Protocol](https://www.rfc-editor.org/rfc/rfc7644)
- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
- [NIST SP 800-63B-4: Digital Identity Guidelines, Authentication and Authenticator Management](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
