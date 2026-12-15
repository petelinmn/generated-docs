---
title: "Cloud security: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 07-cloud-security
part: 2
tags: [cloud-security, iam, least-privilege, shared-responsibility, cspm, encryption-at-rest, audit-logging, public-exposure]
versions: "Python 3.14 (модель / model); облачные провайдеры в общем виде / cloud providers in general"
status: draft
updated: 2026-12-15
---

# Cloud security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Policy evaluation.** The model repeats the general order: collect all applicable rules; if among them there is an explicit deny — refuse; otherwise, if there is an allow — grant; otherwise — an implicit deny (verified: `deny (explicit)`, `allow`, `deny (implicit)`). Real providers add permission boundaries, organization policies, session policies and conditions — the result is the intersection of all layers.

**Patterns.** `fnmatch` matches `*` with any sequence including `/`; so `bucket/reports/*` also covers nested `reports/secret/…` paths — a separate deny is needed (verified).

**Encryption.** At rest — envelope encryption (see [secrets](../04-secrets-management/expert.en.md)): the data key is encrypted by a KMS key; access to the key is a separate right.

**Log.** The log of management actions records "who, what, when, from where"; it is useful only if it is stored out of the attacker's reach.

> ⚠️ Verify: real cloud services (IAM, security groups, KMS, audit logs, CSPM tools) were not run: the test environment has no cloud account. The policy syntax of specific providers differs from the model; check the evaluation order "an explicit deny beats an allow, otherwise deny by default" against your provider's documentation (for Azure — [cloud](../../../cloud/overview.en.md)).

## Reference

| Area | What to do | Sign of a mistake |
|---|---|---|
| IAM | minimum rights, explicit denies | `*` on `*` |
| identities | SSO+MFA, managed identities | long-lived keys |
| network | private subnets, closed groups | management port on the internet |
| storage | encryption, versions, access log | public access |
| keys | KMS, role separation | one person has both keys and data |
| logs | audit in all regions, a separate account | log disabled |
| CSPM | automated checks | no comparison with a baseline |

## Gotchas

### Gotcha 1. `*` also covers `/`

`reports/*` includes `reports/secret/x`; an explicit deny is needed (verified).

### Gotcha 2. Implicit deny

No rule means refusal; "does not work" often means "no allow".

### Gotcha 3. `storage:*` is not "read"

Includes deletion and permission changes; give specific actions (verified by the audit).

### Gotcha 4. Public access by default

Some resources are created open; the `check_bucket` check catches `public access`.

### Gotcha 5. The log in the same account

An attacker with rights will delete the log; keep it in a separate account.

### Gotcha 6. The root account

Bypasses restrictions; MFA and only for rare operations.

## Code review checklist

- [ ] No `*`/`*` and extra `service:*`; rights are granted by roles, not people.
- [ ] People — SSO+MFA, services — managed identities; no long-lived keys.
- [ ] No public storage or open management ports.
- [ ] Encryption at rest and in transit; keys in a KMS with role separation.
- [ ] The audit log is on everywhere, immutable, in a separate account.
- [ ] Environments are separated by accounts; the root account is protected.
- [ ] CSPM/policies in CI check configuration continuously.

## Interview questions

**1. Who is responsible for a cloud storage's configuration?**

<details><summary>Answer</summary>

You: shared responsibility — the provider answers for the platform, not for your settings.

</details>

**2. (Trick) (Trick) There is `Get reports/*` allow and `reports/secret/*` deny. What happens reading `reports/secret/k`?**

<details><summary>Answer</summary>

Refusal: the explicit deny is stronger (verified).

</details>

**3. What is an implicit deny?**

<details><summary>Answer</summary>

No matching allow — access is closed.

</details>

**4. Why is `storage:*` dangerous?**

<details><summary>Answer</summary>

Includes deletion and permission changes; specific actions are needed.

</details>

**5. (Trick) (Trick) A service works with an access key in code. What is better?**

<details><summary>Answer</summary>

A managed identity/federation: no static key.

</details>

**6. Why keep the audit log in a separate account?**

<details><summary>Answer</summary>

An attacker with rights in the main account cannot erase it.

</details>

**7. What is CSPM?**

<details><summary>Answer</summary>

Continuous checking of cloud configuration against baselines.

</details>

**8. (Trick) (Trick) Why is "access does not work" often not a bug?**

<details><summary>Answer</summary>

No allow — an implicit deny by default.

</details>

**9. Why is the root account not for daily work?**

<details><summary>Answer</summary>

It bypasses restrictions; compromise is full access.

</details>

**10. What does `check_bucket` from the example check?**

<details><summary>Answer</summary>

Public access, encryption, versions, access log.

</details>

## Cheat sheet

```text
shared responsibility: configuration is yours
IAM: explicit deny > allow > default deny
no *:*   SSO+MFA   managed identities
encryption+KMS   log in a separate account   CSPM
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [NIST SP 800-144: Guidelines on Security and Privacy in Public Cloud Computing](https://csrc.nist.gov/pubs/sp/800/144/final)
- [AWS: Policy evaluation logic](https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html)
- [Azure: Security best practices](https://learn.microsoft.com/en-us/azure/security/fundamentals/best-practices-and-patterns)
- [CIS Benchmarks (cloud)](https://www.cisecurity.org/cis-benchmarks)
- [Python: fnmatch](https://docs.python.org/3/library/fnmatch.html)
