---
title: "17 · Multicloud and migration: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 17-multicloud-and-migration
part: 3
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 17 · Multicloud and migration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Whether multicloud is worth its money.

## Multicloud

The word covers different things:

| Variant | Price | What it gives |
|---|---|---|
| Different applications in different clouds | moderate: two platforms for teams | the best service per task, merger legacy |
| A portable application "just in case" | ongoing: common features only | a cheaper exit if it ever happens |
| One application in two clouds at once | very high: network, data, permissions, monitoring | protection against a whole provider failing |

For most availability goals several zones and a [second region](../13-reliability-and-disaster-recovery/overview.en.md) of the same cloud are cheaper and more reliable than a second cloud. Justified reasons: a regulator's or customer's requirement, a unique service, an acquired company.

## Lock-in and exit

Lock-in comes first from **data** (volume and the cost of moving it out), then the permission model, managed services without equivalents, and the team's skills. Rather than avoiding it entirely, know the price of leaving: a list of dependencies, an export format, a time estimate. Record it in an architecture decision and revisit it.

## Common mistakes

- Rehosting everything and expecting savings without further change.
- Migrating without an inventory: forgotten integrations and scheduled jobs.
- Data transfer verified only by row counts.
- No rollback plan and no owner of that decision.
- Old permissions translated into overly broad roles.
- A wrapper over every SDK that only manages the simplest operations.

## Interview questions

<details><summary>1. The Azure equivalent of S3?</summary>

Blob Storage.

→ [basics](basics.en.md#service-mappings)

</details>

<details><summary>2. Is a name mapping enough?</summary>

No, behaviour differs.

→ [basics](basics.en.md#service-mappings)

</details>

<details><summary>3. Rehost versus replatform?</summary>

Location only versus a platform change with edits.

→ [basics](basics.en.md#migration-strategies)

</details>

<details><summary>4. What is Azure Migrate called now?</summary>

Azure Catalyst.

→ [basics](basics.en.md#tools)

</details>

<details><summary>5. What proves portability?</summary>

One test suite against every implementation.

→ [advanced](advanced.en.md#portability)

</details>

<details><summary>6. Why is one bulk copy not enough?</summary>

The source changes while copying.

→ [advanced](advanced.en.md#moving-data)

</details>

<details><summary>7. What is the point of no return?</summary>

After it, rollback needs reverse sync.

→ [advanced](advanced.en.md#cutover-and-rollback)

</details>

<details><summary>8. What is usually cheaper than a second cloud for availability?</summary>

Zones and a second region.

→ [expert](expert.en.md#multicloud)

</details>

<details><summary>9. What locks you in most?</summary>

Data.

→ [expert](expert.en.md#lock-in-and-exit)

</details>

<details><summary>10. Why are row counts not enough?</summary>

Contents may differ.

→ [expert](expert.en.md#common-mistakes)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Cloud fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [09 · Containers](../../modules/09-containers/overview.en.md)
- [10 · Infrastructure as code](../../modules/10-infrastructure-as-code/overview.en.md)
- [Architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

## Sources

- [Select a migration strategy](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/plan/select-cloud-migration-strategy)
- [Azure Catalyst](https://azure.microsoft.com/en-us/products/catalyst)
- [Azure Migrate documentation](https://learn.microsoft.com/en-us/azure/migrate/migrate-services-overview)
- [Database Migration Service](https://learn.microsoft.com/en-us/azure/dms/dms-overview)
- [AWS to Azure](https://learn.microsoft.com/en-us/azure/architecture/aws-professional/)
- [Google Cloud to Azure](https://learn.microsoft.com/en-us/azure/architecture/gcp-professional/services)
- [AzCopy](https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azcopy-v10)
