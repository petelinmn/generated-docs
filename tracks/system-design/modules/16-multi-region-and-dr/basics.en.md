---
title: "Multi-region and disaster recovery: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 16-multi-region-and-dr
part: 3
tags: [system-design, disaster-recovery, rpo, rto, multi-region, failover, backup, point-in-time-recovery]
versions: ".NET 11, C# 15 (code verified on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Multi-region and disaster recovery: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Replication and partitioning](../06-replication-and-partitioning/basics.en.md), [01 · Design process](../01-design-process/basics.en.md) (availability) · **Time:** ~2 h

## What this module is about

Everything built so far survived the failure of a node or an availability zone. But a whole **region** (a group of data centers of one cloud provider in one geographic area) can also fail: because of a network outage, a provider configuration mistake or a natural disaster. Worse still is trouble that does not depend on infrastructure: someone deleted a table by mistake and replication faithfully deleted it everywhere ([module 06](../06-replication-and-partitioning/basics.en.md)). **Disaster recovery** (DR) is the set of measures and procedures prepared in advance that bring a system back to work after such events.

Almost everyone has backups, but not everyone has a tested recovery plan: during a disaster it turns out that the copy is incomplete and recovery takes a day. The module answers these questions:

1. **How much data can be lost and for how long can the system be down** (RPO and RTO).
2. **What DR strategies exist** and how to choose between them by cost and speed.
3. **How to compute loss and downtime** with a simple model.
4. **How a backup differs from a replica** and what point-in-time recovery is.

After the module you can state recovery requirements, choose a strategy for them, estimate the loss when a region fails and explain why a replica does not replace a backup. The next step is the [design case studies](../17-design-case-studies/basics.en.md), where all modules are applied together.

## Preparation

A .NET SDK is required (the track targets .NET 11; the examples were verified on .NET 10). Create a console project:

```bash
dotnet new console -o recovery
cd recovery
```

Put the files `Ex01_Recovery.cs` and `Ex02_Failover.cs` from the sections below next to `Program.cs`; ready-made versions are in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. No extra packages are needed. The running example is an online store's orders: the primary region is `eu`, the secondary is `us`.

## RPO and RTO

An analogy: an emergency exit in a building. You must decide how many seconds of evacuation are acceptable and how many belongings may be left inside. For data there are the same two numbers:

- **RPO** (recovery point objective) is the maximum acceptable data loss measured in time: "we may lose at most five minutes of writes".
- **RTO** (recovery time objective) is the maximum acceptable time to restore operation: "downtime of no more than 15 minutes".

```mermaid
flowchart LR
    A["Last copy of data<br/>in the standby"] -- "loss = RPO" --> B["Failure"]
    B -- "downtime = RTO" --> C["Operation restored"]
```

RPO is determined by how data reaches the secondary region. With synchronous replication writes are acknowledged only after delivery to both regions: nothing is lost, but each write waits for the cross-region latency, and when the second region is unavailable writing is impossible ([CAP, module 07](../07-consistency-and-cap/basics.en.md)). With asynchronous replication writes are acknowledged immediately, and when the primary region fails the writes that did not arrive are lost. The file `Ex01_Recovery.cs` models this loss and the downtime:

```csharp
// Example: data loss (RPO) and downtime (RTO) of a failover, and why replicas are not backups.
// Module: system-design/16-multi-region-and-dr (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Recovery"
namespace MultiRegion.Examples;

public sealed record Write(TimeSpan At, string Key, string? Value); // a null value is a delete

public static class Recovery
{
    // Writes younger than the replication lag have not reached the other region yet.
    public static IReadOnlyList<Write> LostOnFailover(IEnumerable<Write> writes, TimeSpan failureAt, TimeSpan lag) =>
        [.. writes.Where(w => w.At <= failureAt && w.At > failureAt - lag)];

    public static TimeSpan Downtime(TimeSpan detect, TimeSpan decide, TimeSpan promote, TimeSpan redirect) =>
        detect + decide + promote + redirect;

    // Replays a log up to a moment: a replica follows deletes, point-in-time recovery stops before them.
    public static Dictionary<string, string> StateAt(IEnumerable<Write> log, TimeSpan moment)
    {
        var state = new Dictionary<string, string>();
        foreach (Write w in log.Where(w => w.At <= moment).OrderBy(w => w.At))
            if (w.Value is null) state.Remove(w.Key);
            else state[w.Key] = w.Value;
        return state;
    }
}
```

`Write` is a write with a time, a key and a value (`null` means a delete). `LostOnFailover` returns the writes younger than the replication lag: they had no time to reach the replica. `Downtime` sums the stages of the outage. The beginning of `Program.cs`:

```csharp
using MultiRegion.Examples;

static TimeSpan S(int s) => TimeSpan.FromSeconds(s);
static TimeSpan M(int m) => TimeSpan.FromMinutes(m);

// 1. RPO: what an asynchronous replica has not received when the primary dies.
var writes = Enumerable.Range(1, 10).Select(i => new Write(S(i * 10), $"order-{i}", "paid")).ToList();
var lost = Recovery.LostOnFailover(writes, failureAt: S(100), lag: S(25));
Console.WriteLine($"lost writes: {string.Join(", ", lost.Select(w => w.Key))}");
Console.WriteLine($"lost with a zero lag: {Recovery.LostOnFailover(writes, S(100), TimeSpan.Zero).Count}");

// 2. RTO is a sum of steps.
TimeSpan rto = Recovery.Downtime(detect: M(1), decide: M(10), promote: M(3), redirect: M(1));
Console.WriteLine($"downtime: {rto.TotalMinutes} min");
Console.WriteLine($"downtime with an automatic decision (30 s): {Recovery.Downtime(M(1), S(30), M(3), M(1)).TotalMinutes} min");
```

```text
lost writes: order-8, order-9, order-10
lost with a zero lag: 0
downtime: 15 min
downtime with an automatic decision (30 s): 5.5 min
```

Walk-through. Ten orders arrived every 10 seconds; the region failed at second 100, and the replica lagged by 25 seconds. The writes of the last 25 seconds (at seconds 80, 90 and 100) did not reach the replica: these are `order-8`, `order-9` and `order-10`, so the RPO here is 25 seconds. With zero lag (synchronous replication) nothing is lost. Downtime is the sum of detection (1 minute), the human decision (10), promoting the replica to primary (3) and redirecting clients (1): 15 minutes, and the decision takes the most. If automation makes the decision in 30 seconds, downtime drops to 5.5 minutes: RTO is reduced first of all by automation, not by faster servers.

## Strategies

The faster you need to recover and the less you can lose, the more expensive the standby. Typical strategies, from cheap to expensive:

| Strategy | What runs in the secondary region | Cost and speed |
|---|---|---|
| Backup and restore | only copies of data | cheapest, slower recovery (hours) |
| Pilot light | data is replicated, applications are off | must be started and scaled up |
| Warm standby | a scaled-down but working copy | only needs scaling up |
| Multi-site active/active | all regions serve traffic | the most expensive and complex, near-instant recovery |

Concrete RPO and RTO depend on the system and configuration: they are measured in drills, not taken from a table. The choice follows from requirements: a service that can be down for a day is fine with backup and restore, while a payment gateway needs active-active. Requirements are set separately by criticality of function: catalog search and payment acceptance do not need the same RTO. Failover and failback, who decides on switching, and active-active are covered in the [advanced theory](advanced.en.md#failover-and-failback).

## Automatic failover

To shorten RTO, failure detection and switching are automated. But automation must not switch because of one failed probe, or it will flap: traffic is thrown back and forth on brief glitches, and each switch is costly. So thresholds are introduced: switch only after several failures in a row, and return after a longer streak of successes. The file `Ex02_Failover.cs`:

```csharp
// Example: failover with thresholds, so one bad probe does not move the traffic.
// Module: system-design/16-multi-region-and-dr (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Failover"
namespace MultiRegion.Examples;

// Not thread-safe: one health checker feeds it.
public sealed class FailoverController(string primary, string secondary, int failAfter, int recoverAfter)
{
    private int _failures, _successes;

    private readonly string _primary = primary;

    public string Active { get; private set; } = primary;

    public void Probe(bool primaryHealthy)
    {
        (_successes, _failures) = primaryHealthy ? (_successes + 1, 0) : (0, _failures + 1);

        if (Active == _primary && _failures >= failAfter) Active = secondary;
        // Returning needs a longer streak: flapping is worse than staying on the secondary.
        else if (Active == secondary && _successes >= recoverAfter) Active = _primary;
    }
}
```

`Probe` receives the result of the next health check of the primary region. The counters count consecutive failures and successes, and returning requires a longer streak (`recoverAfter`). The continuation of `Program.cs`:

```csharp
// 3. Failover with thresholds: one bad probe does not move the traffic.
var controller = new FailoverController("eu", "us", failAfter: 3, recoverAfter: 5);
foreach (bool healthy in new[] { true, false, true, false, false, false })
{
    controller.Probe(healthy);
    Console.WriteLine($"probe {(healthy ? "ok  " : "fail")} -> active {controller.Active}");
}
for (int i = 0; i < 4; i++) controller.Probe(true);
Console.WriteLine($"after 4 good probes: {controller.Active}");
controller.Probe(true);
Console.WriteLine($"after 5 good probes: {controller.Active}");
```

```text
probe ok   -> active eu
probe fail -> active eu
probe ok   -> active eu
probe fail -> active eu
probe fail -> active eu
probe fail -> active us
after 4 good probes: us
after 5 good probes: eu
```

Walk-through. The first failure is isolated: a success follows, the counter resets, and traffic stays in `eu`. Three failures in a row (lines 4–6) switch traffic to `us`. Returning requires five successes in a row: after four `us` stays active, after the fifth it is `eu`. The asymmetry of thresholds protects against flapping: a primary region that has just failed does not get traffic back immediately. These numbers are tuned per system.

## A replica is not a backup

A replica repeats all changes of the primary database, including mistaken ones: an accidental `DELETE`, malicious encryption of data or a bug that corrupts records are replicated as faithfully as everything else. What protects against such trouble is a **backup** with **point-in-time recovery** (PITR): the database keeps a change log, and the state can be assembled for any moment before the error. The continuation of `Program.cs` shows this on a log of three writes:

```csharp
// 4. A replica copies a delete; point-in-time recovery stops before it.
var log = new List<Write>
{
    new(S(10), "orders", "1000 rows"),
    new(S(20), "customers", "500 rows"),
    new(S(30), "orders", null), // somebody ran DELETE by mistake
};
Console.WriteLine($"replica state: {string.Join(", ", Recovery.StateAt(log, S(60)).Keys)}");
Console.WriteLine($"restored to second 25: {string.Join(", ", Recovery.StateAt(log, S(25)).Keys)}");
```

```text
replica state: customers
restored to second 25: orders, customers
```

Walk-through. At second 30 the `orders` table was deleted by mistake. The replica's state at second 60 repeated the delete: only `customers` is left. Recovery to second 25, before the error, brings both tables back. `StateAt` replays the log up to the chosen moment, so it serves both a replica (the moment "now") and PITR (a moment before the error). A replica protects against hardware and region failure, a backup with PITR against human and software errors; both are needed, and backups are kept separately: in another region and another account, protected from deletion, and regularly checked to ensure the system can be restored from them.

## When to use

| Situation | What to choose |
|---|---|
| The service may be down for a day, losing a day of data is acceptable | backup and restore in another region |
| Must be back within an hour, losing minutes is acceptable | pilot light or warm standby with asynchronous replication |
| Minutes of downtime are unacceptable, losses are unacceptable | active-active with synchronous or conflict-tolerant replication |
| Protection from human errors and malicious changes | backups with PITR, separate from the replica |
| A small product, one team, one region | the provider's automatic backups and regular recovery tests |
| Data residency requirements | choose regions by law, not only by latency |

| Criterion | Backup and restore | Pilot light | Warm standby | Active-active |
|---|---|---|---|---|
| Standby cost | low | low to medium | medium | high |
| RTO | hours | tens of minutes | minutes | close to zero |
| RPO | time since the last copy | replication lag | replication lag | close to zero, or conflicts |
| Complexity | low | medium | medium | high |
| What runs in standby | copies | data | a scaled-down application | everything |

Analogues: replication in [PostgreSQL](../../../postgresql/overview.en.md) and geo-replication in the [cloud](../../../cloud/overview.en.md) implement the same ideas; for your own clusters see [Kubernetes](../../../kubernetes/overview.en.md) and [Kafka](../../../kafka/overview.en.md) with cross-cluster replication.

## Try it yourself

<details>
<summary>1. How does the list of lost writes change if the replication lag grows from 25 to 45 seconds?</summary>

The writes at seconds 60 and 70 (`order-6` and `order-7`) are added to `order-8`, `order-9` and `order-10`: everything younger than 45 seconds before the failure is lost. The larger the lag, the worse the RPO; it must be measured and tracked as a metric ([module 14](../14-observability-and-slo/basics.en.md)).

</details>

<details>
<summary>2. What happens with <code>failAfter: 1</code> and one random probe failure?</summary>

Traffic immediately switches to the secondary region and can return only after a streak of successes: because of one network glitch the service moves to the standby (where data may be older) and clients feel the switch. A threshold of several checks removes such false alarms but adds seconds to RTO.

</details>

<details>
<summary>3. Why must recovery "to second 25" be set up in advance rather than after the disaster?</summary>

The change log and copies must be kept before the error happens. If PITR is not enabled, recovery is possible only to the moment of the last regular copy, and everything written after it is lost.

</details>

## Common beginner mistakes

- ❌ "We have a replica, backups are not needed" → ✅ a replica copies mistakes too; both are needed.
- ❌ Backups in the same region and account → ✅ separately, protected from deletion.
- ❌ Never testing recovery → ✅ regularly restore the system from a backup.
- ❌ One RTO for every function → ✅ by criticality of function.
- ❌ The decision to switch waits for a human at 3 a.m. → ✅ automation with thresholds or an explicit procedure.
- ❌ Switching after one failed probe → ✅ several checks in a row, returning after a longer streak.

## Summary

- RPO is the acceptable data loss, RTO the acceptable downtime; requirements are set by criticality of function.
- With asynchronous replication what has not arrived is lost: RPO equals the lag. Downtime is a sum of stages, and the main way to reduce it is to automate the decision.
- DR strategies (backup and restore, pilot light, warm standby, active-active) differ in cost and recovery speed; concrete numbers are measured in drills.
- Automatic failover uses thresholds to avoid flapping.
- A replica does not replace a backup: point-in-time recovery protects against mistakes the replica repeats.

**Next:** each module taught separate techniques. The [design case studies](../17-design-case-studies/basics.en.md) bring them together on several well-known systems.

## Related materials

- Next level: [advanced theory](advanced.en.md): failover and failback, active-active, drills
- Before: [15 · Security architecture](../15-security-architecture/basics.en.md)
- Next module: [17 · Design case studies](../17-design-case-studies/basics.en.md)
- Analog: [Replication and partitioning](../06-replication-and-partitioning/overview.en.md)
- Analog: [Cloud](../../../cloud/overview.en.md)

## Sources

- [AWS: disaster recovery options in the cloud](https://docs.aws.amazon.com/whitepapers/latest/disaster-recovery-workloads-on-aws/disaster-recovery-options-in-the-cloud.html)
- [Azure Well-Architected: disaster recovery](https://learn.microsoft.com/azure/well-architected/reliability/disaster-recovery)
