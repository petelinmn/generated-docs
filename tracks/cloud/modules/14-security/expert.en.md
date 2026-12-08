---
title: "14 · Security: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 14-security
part: 3
tags: [security, zero-trust, private-link, encryption, defender-for-cloud]
versions: "Azure security services; Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 14 · Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). How defences fail and what to do in an incident.

## Typical attack paths

- A leaked application secret → a broad role → the whole subscription.
- A management port of a VM open to the internet.
- A public Blob container holding a database copy.
- A CI pipeline with a permanent key and the Owner role.
- SSRF in the app → a request to the identity endpoint → a token.

Against each, no single tool helps as much as limiting the blast radius: narrow roles, no long-lived secrets, segmentation and audit.

## Incident

1. Revoke access: disable the identity, rotate keys (note that SAS signed with the old key stop working).
2. Preserve evidence: logs, disk snapshots — before deleting resources.
3. Work out from the audit what was read and changed. Logs you never enabled will not appear.
4. Rebuild from code and backups rather than repairing what was compromised.

## Common mistakes and equivalents

- "There is a private endpoint, so the internet cannot reach it".
- "The data is encrypted, so it is safe".
- Owner on the subscription "to make it work".
- A year-long SAS embedded in a mobile app.
- Nobody triages Defender recommendations.

| Azure | AWS | Google Cloud |
|---|---|---|
| Defender for Cloud | Security Hub, GuardDuty | Security Command Center |
| Private endpoint | Interface VPC endpoint (PrivateLink) | Private Service Connect |
| Azure WAF | AWS WAF | Cloud Armor |
| DDoS Protection | Shield | Cloud Armor |
| SAS | presigned URL | signed URL |

> ⚠️ Check: The mappings are approximate.

## Interview questions

<details><summary>1. What always stays with the customer?</summary>

Data, accounts, access, configuration.

→ [basics](basics.en.md#shared-responsibility)

</details>

<details><summary>2. The three Zero Trust principles?</summary>

Verify explicitly, least privilege, assume breach.

→ [basics](basics.en.md#zero-trust-and-layers)

</details>

<details><summary>3. Does a private endpoint close public access?</summary>

No, that is a separate setting.

→ [basics](basics.en.md#network-isolation)

</details>

<details><summary>4. DDoS Protection or WAF for L7?</summary>

The WAF.

→ [basics](basics.en.md#network-isolation)

</details>

<details><summary>5. Who can use a SAS link?</summary>

Anyone who holds it.

→ [advanced](advanced.en.md#sas-access-by-link)

</details>

<details><summary>6. What does a KEK do?</summary>

Encrypts data keys.

→ [advanced](advanced.en.md#encryption)

</details>

<details><summary>7. Must data be re-encrypted when the KEK rotates?</summary>

No, only the DEK is re-wrapped.

→ [advanced](advanced.en.md#encryption)

</details>

<details><summary>8. What does free CSPM give?</summary>

Recommendations, secure score, inventory.

→ [advanced](advanced.en.md#defender-for-cloud)

</details>

<details><summary>9. Why is SSRF dangerous in the cloud?</summary>

It can yield an identity token.

→ [expert](expert.en.md#typical-attack-paths)

</details>

<details><summary>10. What before deleting a compromised resource?</summary>

Preserve logs and snapshots.

→ [expert](expert.en.md#incident)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
