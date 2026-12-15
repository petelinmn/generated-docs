---
title: "Cloud security: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 07-cloud-security
part: 2
tags: [cloud-security, iam, least-privilege, shared-responsibility, cspm, encryption-at-rest, audit-logging, public-exposure]
versions: "Python 3.14 (модель / model); облачные провайдеры в общем виде / cloud providers in general"
status: draft
updated: 2026-12-15
---

# Cloud security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Account organization

Separate environments and teams by accounts/subscriptions; the root account is protected with MFA and not for daily work; common policies and denies are set at the organization level (permission boundaries). This limits the damage from compromising one environment.

## Identities

- People: SSO with MFA, short-lived sessions, rights by groups ([federation](../../../identity/modules/09-sso-and-federation/overview.en.md)).
- Services: managed identities and workload federation instead of static keys.
- Regular review: unused rights and accounts are removed.

## Encryption and keys

Enable encryption by default on disk and in services; use managed keys (KMS) with role separation: a key administrator ≠ a data user ([key management](../../../cryptography/modules/10-key-management/overview.en.md)). In transit — TLS only.

## Logs and detection

Turn on the cloud action log in all regions, send it to a separate account with deletion forbidden, set alerts on dangerous actions (disabling the log, changing policies, sign-in without MFA) ([detection](../11-detection-and-monitoring/overview.en.md)).

## CSPM and policy as code

CSPM (Cloud Security Posture Management) continuously compares configuration with baselines (CIS) and finds open storage, excess permissions, unencrypted disks. The same checks are run in the pipeline over infrastructure code before deployment ([IaC](../08-iac-security/overview.en.md)).

## Typical incidents

- Public storage with data.
- A leaked key with administrator rights.
- An open management port to the internet.
- A disabled log, unnoticed attacker actions.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [NIST SP 800-144: Guidelines on Security and Privacy in Public Cloud Computing](https://csrc.nist.gov/pubs/sp/800/144/final)
- [AWS: Policy evaluation logic](https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html)
- [Azure: Security best practices](https://learn.microsoft.com/en-us/azure/security/fundamentals/best-practices-and-patterns)
- [CIS Benchmarks (cloud)](https://www.cisecurity.org/cis-benchmarks)
- [Python: fnmatch](https://docs.python.org/3/library/fnmatch.html)
