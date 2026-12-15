---
title: "Identity lifecycle: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 15-identity-lifecycle
part: 3
tags: [identity-lifecycle, joiner-mover-leaver, provisioning, access-review, privileged-access, just-in-time, audit-log, least-privilege, scim]
versions: "NIST SP 800-53 (AC, AU families), Python 3.14"
status: draft
updated: 2026-12-15
---

# Identity lifecycle: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The source of truth and events

Usually the source of data about people is the HR system: hiring, transfer, termination produce events that start processes in the directory and applications. The "role → rights" rules are kept in one place (authorization models); individual exceptions — with an owner and an expiry.

## Roles and their lifecycle

Not only people: roles, groups and rights go stale too. Review the composition of roles; delete unused rights; do not allow a "role explosion" ([authorization models](../05-authorization-models/advanced.en.md)).

## Privileged access

- separate administrative accounts, not everyday ones;
- JIT with approval and a reason; a minimal period;
- session recording and an action log;
- secrets (passwords, keys) are issued temporarily and rotated after use ([key management](../../../cryptography/modules/10-key-management/advanced.en.md)).

## Service accounts

They outlive people and projects. Each has an owner, a purpose, a review date and secret rotation; workload identity is preferred over long-lived secrets ([service authentication](../10-service-authentication/advanced.en.md)).

## The log and compliance

The log: who (subject, service), what (action, object), when, the result; without secrets. Store it apart from those who write it, with restricted access and a retention period. To prove compliance not only logs are needed but also review records: who confirmed rights and when.

## Metrics

The time to disable after termination; the share of accounts with no owner; the number of review discrepancies; the share of permanent administrative rights. These numbers show the health of the process.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Application security · logging](../../../application-security/modules/13-logging-and-errors/basics.en.md).

## Sources

- [NIST SP 800-53 Rev. 5: Security and Privacy Controls](https://csrc.nist.gov/pubs/sp/800/53/r5/upd1/final)
- [RFC 7644: SCIM Protocol](https://www.rfc-editor.org/rfc/rfc7644)
- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
- [NIST SP 800-63B-4: Digital Identity Guidelines, Authentication and Authenticator Management](https://pages.nist.gov/800-63-4/sp800-63b.html)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
