---
title: "Identity lifecycle"
lang: en
track: identity
kind: module
doc: overview
slug: 15-identity-lifecycle
part: 3
levels: [1, 2, 3, 4]
tags: [identity-lifecycle, joiner-mover-leaver, provisioning, access-review, privileged-access, just-in-time, audit-log, least-privilege, scim]
versions: "NIST SP 800-53 (AC, AU families), Python 3.14"
status: draft
updated: 2026-12-15
---

# Identity lifecycle

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An identity lives longer than one role: a person is hired, transferred, terminated, services are created and forgotten. Lifecycle management (joiner–mover–leaver) grants and revokes rights automatically, a periodic access review finds the excess, privileges are granted for a time (JIT), and an audit log proves what happened. The main risks are the accumulation of rights on transfers and forgotten accounts.

## Key ideas

- Joiner–mover–leaver: hiring, transfer, termination — each changes rights.
- On a transfer the old role's rights are revoked, otherwise rights accumulate.
- Termination means disabling everywhere: the account, sessions, tokens, keys, cloud access.
- An access review compares actual rights with those due by role.
- Privileges are for a time, with a reason (JIT).
- The audit log is protected from editing; a hash chain detects changes.
- Every service account has an owner and a review date.

## Minimal example

```python
move("ada", "finance", revoke_old=False)    # the old access stays
print(review(users))
```

```text
review findings: [('ada', ['ci', 'git'])]
```

## When to use and when not to

- ✅ Any organization with people and services: automation of joiner–mover–leaver.
- ✅ Compliance requirements: reviews and a log.
- ✅ Privileged access: JIT.
- ❌ Manual granting of rights without a revocation procedure.
- ❌ Eternal admin rights and service accounts with no owner.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | joiner–mover–leaver, provisioning |
| [2. Advanced](advanced.en.md) | access review, JIT, privileged access |
| [3. Expert](expert.en.md) | the audit log, compliance, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [Zero Trust and authorization at scale](../14-zero-trust-and-authz-at-scale/overview.en.md)
- - Provisioning: [SSO and federation](../09-sso-and-federation/overview.en.md)
- - Models: [Authorization models](../05-authorization-models/overview.en.md)
- - Logs: [Application security · logging](../../../application-security/modules/13-logging-and-errors/overview.en.md)
- - Secrets: [Cryptography · key management](../../../cryptography/modules/10-key-management/overview.en.md)
- - [Track glossary](../../glossary.en.md)
