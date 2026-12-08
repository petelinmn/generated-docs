---
title: "13 · Reliability and disaster recovery: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 13-reliability-and-disaster-recovery
part: 3
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-08
---

# 13 · Reliability and disaster recovery: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The numbers reliability is expressed in, and what a region consists of.

## SLA, SLO and arithmetic

An **SLA** is the provider's contract with compensation, an **SLO** your internal target. If a request needs every dependency, their availabilities multiply; independent copies multiply the failure probabilities.

The `using` directives:

```csharp
using System.Globalization;
using System.Net;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Storage.Blobs;
```

```csharp
double Serial(params double[] parts) => parts.Aggregate(1.0, (a, b) => a * b);
double Parallel(double one, int copies) => 1 - Math.Pow(1 - one, copies);
string Show(string name, double a) => string.Create(CultureInfo.InvariantCulture,
    $"{name,-28} {a * 100:F4}%  downtime per 30 days: {(1 - a) * 30 * 24 * 60:F1} min");

var chain = Serial(0.9995, 0.9999, 0.999);
Console.WriteLine(Show("three dependencies in a row", chain));
Console.WriteLine(Show("two independent regions", Parallel(chain, 2)));
Console.WriteLine(Show("behind a 99.99% router", Serial(0.9999, Parallel(chain, 2))));
```

```text
three dependencies in a row  99.8401%  downtime per 30 days: 69.1 min
two independent regions      99.9997%  downtime per 30 days: 0.1 min
behind a 99.99% router       99.9897%  downtime per 30 days: 4.4 min
```

The chain came out worse than its weakest dependency. The two-region figure is an upper bound: it assumes independent failures and an instant, flawless failover.

## Zones and regions

An **availability zone** is one or more physically separate datacentres with independent power, cooling and network.

- A **zone-redundant** resource is spread across zones by the service itself.
- A **zonal** resource lives in the zone you choose. That is isolation, not resilience: copies in other zones, replication and failover are yours.
- A **region** may belong to a **pair**. Pairing affects recovery order and update sequencing but **does not fail your resources over**. Some newer regions have no pair.

## RPO and RTO

**RPO** is how much data (as time) may be lost; **RTO** is how long you may be unavailable. The business sets them, not the engineer: the smaller the numbers, the costlier the solution. Different parts of a system may have different targets.

## Related materials

- [Advanced theory](advanced.en.md)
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
