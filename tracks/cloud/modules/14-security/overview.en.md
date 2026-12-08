---
title: "14 · Security"
lang: en
track: cloud
kind: module
doc: overview
slug: 14-security
part: 3
levels: [1, 2, 3, 4]
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-07
---

# 14 · Security

🌐 [Русский](overview.ru.md) · **English**

> The cloud protects the datacentre and the hypervisor; who has access, what is exposed to the network and what the data contains are always your part. Defence is built in layers on the assumption that one is already breached.

## In short

SAS link permissions and expiry were checked against the Azurite emulator. Envelope encryption is shown as a model using .NET cryptography. Network isolation, WAF and Defender for Cloud are described from the documentation and were not run.

## Key ideas

- Zero Trust: verify explicitly, grant the minimum, assume breach.
- Identity is the main perimeter.
- A private endpoint alone does not close public access.
- Encryption at rest is on by default and does not stop someone with permissions.
- Anyone who holds a SAS link can use it.

## Minimal example

```text
user ── MFA, conditional access ──► identity (Entra ID)
internet ── DDoS protection ──► WAF ──► application (managed identity)
                                            │ private endpoint
                                            ▼
                                      data (encrypted, public access off)
```

## When to use and when not

| Task | Means |
|---|---|
| Access for people | Entra ID, MFA, time-bound roles |
| Access for services | managed identity and RBAC |
| Take a service off the internet | a private endpoint plus disabled public access |
| Attacks on a web app | a WAF |
| Find weak settings | Defender for Cloud |
| Temporary access to a file | a short-lived user delegation SAS |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | shared responsibility, layers of defence, network |
| [2. Advanced theory](advanced.en.md) | SAS, encryption, Defender for Cloud |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 14-security level 5` |
| 6. Tests | not created yet — `/learn cloud 14-security level 6` |

## Related materials

- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)
- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [05 · Networking](../../modules/05-networking/overview.en.md)
- [11 · Secrets and configuration](../../modules/11-secrets-and-configuration/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)
- [Pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)
- [Cloud: governance](../16-governance/overview.en.md)
- How data encryption works: [symmetric encryption](../../../cryptography/modules/03-symmetric-encryption/overview.en.md)
- How key management works: [key management](../../../cryptography/modules/10-key-management/overview.en.md)
