---
title: "Cloud security"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 07-cloud-security
part: 2
levels: [1, 2, 3, 4]
tags: [cloud-security, iam, least-privilege, shared-responsibility, cspm, encryption-at-rest, audit-logging, public-exposure]
versions: "Python 3.14 (модель / model); облачные провайдеры в общем виде / cloud providers in general"
status: draft
updated: 2026-12-15
---

# Cloud security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In the cloud responsibility is shared: the provider is responsible for the "cloud" (hardware, hypervisor, services), you for what is "in the cloud" (accounts, permissions, settings, data). The main risks are excessive IAM permissions, accidentally open storage and networks, unencrypted data and missing logs. Protection is least privilege, closed-by-default networks, encryption, audit logs and automated configuration checks (CSPM).

## Key ideas

- The shared responsibility model: configuration is your zone.
- IAM: minimum rights; an explicit deny beats an allow; the wildcard `*` is a risk.
- Identities: people get SSO and MFA, services get managed identities, no long-lived keys.
- Networks: private subnets, closed-by-default security groups, public access is an exception.
- Data: encryption at rest and in transit, keys in a KMS, versioning and backups.
- Logs: cloud action audit is on, stored separately and immutable.
- CSPM and policy as code find configuration errors automatically.

## Minimal example

```python
from fnmatch import fnmatchcase
print(fnmatchcase("storage:GetObject", "storage:Get*"))
```

```text
True
```

## When to use and when not to

- ✅ Any use of a public cloud.
- ✅ Several accounts/subscriptions and teams: common rules are needed.
- ❌ Assuming the provider "protected everything".
- ❌ Using the root account and shared keys for daily work.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | shared responsibility, IAM, a policy evaluation model |
| [2. Advanced](advanced.en.md) | network, data, encryption, logs |
| [3. Expert](expert.en.md) | CSPM, gotchas, checklist |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: Kubernetes security](../06-kubernetes-security/overview.en.md)
- [Next module: IaC security](../08-iac-security/overview.en.md)
- [Cloud (Azure)](../../../cloud/overview.en.md)
- [Identity: authorization](../../../identity/modules/05-authorization-models/overview.en.md)
- [Cryptography: key management](../../../cryptography/modules/10-key-management/overview.en.md)
- [Track glossary](../../glossary.en.md)
