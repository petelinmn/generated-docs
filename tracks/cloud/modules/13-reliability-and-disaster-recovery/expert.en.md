---
title: "13 · Reliability and disaster recovery: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 13-reliability-and-disaster-recovery
part: 3
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 13 · Reliability and disaster recovery: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). What breaks in practice.

## Failover and failback

Check in advance: who decides, on what signals, how traffic is redirected (DNS TTL, Front Door), what happens to queues and background jobs, whether two schedulers will start running. **Failback** is a separate procedure: data diverged during the outage. Microsoft advises not to rely on its managed failover between paired regions as your main plan.

## Hidden dependencies

Plans fail on details: images only in one region's registry, Key Vault and configuration in the same place, quotas not requested in the second region, the needed SKU missing there, monitoring and CI living in the lost region. List everything the application cannot start without and prove it with drills. Microsoft advises regular restore tests and plan reviews, ideally every six months.

## Common mistakes and equivalents

- "We have GRS, so we have backups".
- One service's SLA taken as the availability of the whole system.
- A zonal resource in one zone assumed to be fault-tolerant.
- An RTO promised without time to detect and decide.
- Backups deletable by the same account as the data.

| Azure | AWS | Google Cloud |
|---|---|---|
| Availability zones | Availability Zones | Zones |
| Region pairs | no direct equivalent | Cloud Storage dual-region |
| Azure Backup | AWS Backup | Backup and DR Service |
| Site Recovery | Elastic Disaster Recovery | Backup and DR Service |

> ⚠️ Check: The mappings are approximate.

## Interview questions

<details><summary>1. SLA versus SLO?</summary>

A contract versus an internal target.

→ [basics](basics.en.md#sla-slo-and-arithmetic)

</details>

<details><summary>2. What happens to availability of serial dependencies?</summary>

It multiplies and drops.

→ [basics](basics.en.md#sla-slo-and-arithmetic)

</details>

<details><summary>3. Zonal versus zone-redundant?</summary>

One chosen zone versus spread by the service.

→ [basics](basics.en.md#zones-and-regions)

</details>

<details><summary>4. What is RPO?</summary>

Tolerable data loss measured in time.

→ [basics](basics.en.md#rpo-and-rto)

</details>

<details><summary>5. When is the secondary readable?</summary>

With RA-GRS and RA-GZRS.

→ [advanced](advanced.en.md#storage-redundancy)

</details>

<details><summary>6. Why does an async replica lose data?</summary>

The latest acknowledged writes had not arrived.

→ [advanced](advanced.en.md#asynchrony-and-data-loss)

</details>

<details><summary>7. Why is replication no backup?</summary>

Mistakes replicate.

→ [advanced](advanced.en.md#backups)

</details>

<details><summary>8. What is warm standby?</summary>

A scaled-down running copy.

→ [advanced](advanced.en.md#cross-region-strategies)

</details>

<details><summary>9. Why is failback separate?</summary>

The data diverged.

→ [expert](expert.en.md#failover-and-failback)

</details>

<details><summary>10. An example of a hidden regional dependency?</summary>

A registry or Key Vault only there.

→ [expert](expert.en.md#hidden-dependencies)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Multi-region and DR](../../../system-design/modules/16-multi-region-and-dr/overview.en.md)
- [01 · Cloud fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [04 · Storage](../../modules/04-storage/overview.en.md)
- [12 · Observability](../../modules/12-observability/overview.en.md)

## Sources

- [Availability zones](https://learn.microsoft.com/en-us/azure/reliability/availability-zones-overview)
- [Region pairs](https://learn.microsoft.com/en-us/azure/reliability/regions-paired)
- [Reliability metrics](https://learn.microsoft.com/en-us/azure/well-architected/reliability/metrics)
- [Disaster recovery](https://learn.microsoft.com/en-us/azure/well-architected/reliability/disaster-recovery)
- [Storage redundancy](https://learn.microsoft.com/en-us/azure/storage/common/storage-redundancy)
- [Azure Backup](https://learn.microsoft.com/en-us/azure/backup/backup-overview)
- [Backup soft delete](https://learn.microsoft.com/en-us/azure/backup/backup-azure-security-feature-cloud)
- [Azure SQL automated backups](https://learn.microsoft.com/en-us/azure/azure-sql/database/automated-backups-overview)
- [Site Recovery](https://learn.microsoft.com/en-us/azure/site-recovery/site-recovery-overview)
