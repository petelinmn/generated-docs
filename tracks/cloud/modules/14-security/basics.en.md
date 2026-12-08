---
title: "14 · Security: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 14-security
part: 3
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 14 · Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Who is responsible for what, and which layers exist.

## Shared responsibility

| Area | IaaS | PaaS | SaaS |
|---|---|---|---|
| Data, accounts, configuration | you | you | you |
| Application | you | shared | shared |
| Network controls | you | shared | Microsoft |
| Operating system | you | Microsoft | Microsoft |
| Physical servers and datacentre | Microsoft | Microsoft | Microsoft |

The higher the service level, the less you maintain — but data and access remain yours.

## Zero Trust and layers

Three principles: **verify explicitly**, **least privilege** (who, what, for how long), **assume breach**. It follows that being on "your" network earns no trust, every layer checks for itself, and actions are audited.

Start with identity: MFA, no shared accounts, time-bound instead of standing privileges. Then network, data and monitoring.

## Network isolation

| | Service endpoint | Private endpoint |
|---|---|---|
| Service address | stays public | a private IP in your VNet |
| DNS | unchanged | needs setup (usually a private DNS zone) |
| From on-premises | no | yes, over VPN or ExpressRoute |
| Cost | no extra charge | paid |

Microsoft recommends private endpoints. One **does not disable** public access by itself: you do that separately in the resource settings. In front of a web app you put a **WAF** (Application Gateway or Front Door) against SQL injection, XSS and the like; **DDoS Protection** works at L3 and L4, and L7 needs the WAF.

> ⚠️ Check: The network part is from the documentation and was not run. Private endpoint pricing and on-premises access over VPN/ExpressRoute were not separately checked.

## Related materials

- [Advanced theory](advanced.en.md)
- [Security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)
- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [05 · Networking](../../modules/05-networking/overview.en.md)
- [11 · Secrets and configuration](../../modules/11-secrets-and-configuration/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)
- [Pipeline security](../../../cicd/modules/14-pipeline-security/overview.en.md)

## Sources

- [Shared responsibility](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [Security design principles](https://learn.microsoft.com/en-us/azure/well-architected/security/principles)
- [Private endpoint](https://learn.microsoft.com/en-us/azure/private-link/private-endpoint-overview)
- [Service endpoints](https://learn.microsoft.com/en-us/azure/virtual-network/virtual-network-service-endpoints-overview)
- [Encryption at rest](https://learn.microsoft.com/en-us/azure/security/fundamentals/encryption-atrest)
- [Encryption overview](https://learn.microsoft.com/en-us/azure/security/fundamentals/encryption-overview)
- [Cloud security posture management](https://learn.microsoft.com/en-us/azure/defender-for-cloud/concept-cloud-security-posture-management)
- [Web Application Firewall](https://learn.microsoft.com/en-us/azure/web-application-firewall/overview)
- [DDoS Protection](https://learn.microsoft.com/en-us/azure/ddos-protection/ddos-protection-overview)
- [Shared access signatures](https://learn.microsoft.com/en-us/azure/storage/common/storage-sas-overview)
