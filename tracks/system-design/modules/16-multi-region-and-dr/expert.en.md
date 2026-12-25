---
title: "Multi-region and recovery: expert"
lang: en
track: system-design
kind: module
doc: expert
slug: 16-multi-region-and-dr
part: 3
tags: [system-design, disaster-recovery, multi-region, failover, rpo-rto, backups, crdt]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Multi-region and recovery: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Physics sets a lower bound on latency between regions, so synchronous replication over long distances makes every write more expensive. Hence the usual choice: asynchronous replication and a non-zero RPO.

```mermaid
flowchart LR
    U[Users] --> R{Router}
    R --> A[Region A: primary]
    R -.failover.-> B[Region B: standby]
    A -->|async replication| B
    A -->|backups| V[(Isolated vault)]
```

### Global databases and consistency levels

Azure Cosmos DB offers five levels, from strongest to weakest: Strong, Bounded staleness, Session, Consistent prefix, Eventual. An account with multiple write regions cannot use Strong. Choosing a level is the same [PACELC](../07-consistency-and-cap/advanced.en.md) trade-off expressed as a setting.

### How long DNS failover takes

The time is more than the TTL: first several failed probes, then the record change, and only then do caches expire.

```csharp
public static TimeSpan WorstCase(TimeSpan probeInterval, int failuresNeeded, TimeSpan recordUpdate, TimeSpan ttl) =>
    probeInterval * failuresNeeded + recordUpdate + ttl;
```

Probes every 30 s, three failures, 30 s to update and a TTL of 60 s give 180 seconds. Clients that ignore the TTL switch even later. Anycast does not depend on DNS caches: the route changes. File: [Ex04_Drill.cs](code/Examples/Ex04_Drill.cs).

### Immutable backups

A copy that cannot be deleted before its date is not destroyed even by a compromised account. In S3 Object Lock compliance mode nobody, including root, can delete or overwrite a version, and the period cannot be shortened; governance mode allows users with a special permission to bypass it. The period can be extended in both modes.

```csharp
public bool TryDelete(string name) =>
    _objects.TryGetValue(name, out var o) && clock.GetUtcNow() >= o.RetainUntil && _objects.Remove(name);
```

This models the idea, not a storage API.

### Drills (game days)

A scenario, goals and stop conditions are set in advance, recovery is performed by the runbook, and the actuals are compared with the targets.

```csharp
TimeSpan recovery = serviceRestored - failure, loss = failure - newestRecoveredWrite;
return new(recovery, loss, recovery <= rto, loss <= rpo);
```

Recovery in 45 minutes against a target of 30 is a drill result that has to be written down and fixed.

## Reference

| Scenario | Helps | Does not help |
|---|---|---|
| Zone failure | several zones | — |
| Region failure | a second region | zones only |
| Accidental delete | backups, point-in-time recovery | a replica |
| Data corrupted by the application | point-in-time recovery | active-active |
| Compromised account | isolated backups | backups next to the data |
| A bad release | rollback, gradual rollout | a second region with the same release |

| Merge in active-active | What happens to concurrent changes |
|---|---|
| LWW | one is lost |
| OR-Set | an add beats a removal that had not seen it |
| Application | by a business rule |

| Drill step | What is checked |
|---|---|
| Restore from a backup | backups are readable and complete |
| Traffic switch | routing and caches |
| Running without the primary region | hidden dependencies |
| Failback | moving the data accumulated meanwhile |

| S3 Object Lock mode | Who can delete before the date |
|---|---|
| Governance | users with a special permission |
| Compliance | nobody |

## Gotchas

### Time without an offset

```csharp
var t = new DateTime(2026, 3, 29, 12, 0, 0, DateTimeKind.Unspecified);
Console.WriteLine(JsonSerializer.Serialize(t));
Console.WriteLine(JsonSerializer.Serialize(DateTime.SpecifyKind(t, DateTimeKind.Utc)));
```

Result: `"2026-03-29T12:00:00"` and `"2026-03-29T12:00:00Z"`. Each region may read the first string its own way. Store UTC and use `DateTimeOffset`.

### An OR-Set grows

Removed tags in the example are kept forever: to drop them you need to know that all replicas have seen them.

### A fast LWW still loses data

In the test, merging baskets with stamps 1 and 2 took the second one whole: the `pen` added in the first vanished without an error.

### Compliance mode cannot be undone

A long period set by mistake in compliance mode cannot be shortened: you will pay for the storage. Try the policy in governance mode first.

### The TTL is not the whole failover time

With a TTL of 60 s the estimated worst case in the example is 180 s.

## Trade-offs and alternatives

| Choice | Pro | Con |
|---|---|---|
| One zone | cheap | a zone failure is downtime |
| Several zones | protects against most failures | not against a region failure |
| Active and standby region | a clear model | the standby idles and rots |
| Active-active | short recovery, close to users | conflicts and complexity |
| Manual failover | fewer false alarms | longer RTO |

## Interview questions

**1. How does RPO differ from RTO?**

<details><summary>Answer</summary>

The first is how much data, in time, may be lost; the second how long recovery may take.

</details>

**2. What RPO does asynchronous replication give?**

<details><summary>Answer</summary>

Not zero: roughly the lag at the moment of failure.

</details>

**3. Pilot light and warm standby?**

<details><summary>Answer</summary>

In the first the applications are off, in the second a scaled down copy can already serve.

</details>

**4. Why backups if there are three regions?**

<details><summary>Answer</summary>

Corruption and deletion are replicated to all regions.

</details>

**5. What is dangerous about automatic failover?**

<details><summary>Answer</summary>

False switches, flapping, two leaders.

</details>

**6. What is a home region?**

<details><summary>Answer</summary>

The region accepting all writes of a given user: no conflicts arise.

</details>

**7. How do you check that recovery works?**

<details><summary>Answer</summary>

Perform it regularly and measure time and data completeness.

</details>

**8. What besides the database slows a failover down?**

<details><summary>Answer</summary>

DNS and caches, quotas, secrets, external dependencies, getting the decision approved.

</details>

**9. How do you handle data residency requirements?**

<details><summary>Answer</summary>

The recovery region and backups must be in a permitted jurisdiction.

</details>

**10. Trick question: does active-active give RPO = 0?**

<details><summary>Answer</summary>

Not if replication is asynchronous; and on data corruption you restore from a backup, that is, with losses.

</details>

**11. Can you get Strong in Cosmos DB with multiple write regions?**

<details><summary>Answer</summary>

No.

</details>

**12. What makes up DNS failover time?**

<details><summary>Answer</summary>

Detection, the record change, expiry of caches by TTL.

</details>

**13. Governance or compliance?**

<details><summary>Answer</summary>

The first allows a bypass with a special permission, the second allows nobody.

</details>

**14. What do you record after a drill?**

<details><summary>Answer</summary>

Actual RTO and RPO, deviations and fixes with owners.

</details>

**15. Trick question: the drill succeeded a year ago. Is that enough?**

<details><summary>Answer</summary>

No: the system and its dependencies change.

</details>

## Code review checklist

- [ ] Time is stored and transferred with an offset or in UTC.
- [ ] Data modified in several regions has a chosen and tested conflict resolution rule.
- [ ] The standby region does not depend on services of the primary one.
- [ ] RPO and RTO are verified by drills, including a restore from backup.
- [ ] Clients reconnect and resolve the name again instead of keeping the old address.
- [ ] A failback procedure is described.

## Related materials

- [Advanced theory](advanced.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [AWS: disaster recovery options](https://docs.aws.amazon.com/whitepapers/latest/disaster-recovery-workloads-on-aws/disaster-recovery-options-in-the-cloud.html)
- [Azure Cosmos DB: consistency levels](https://learn.microsoft.com/azure/cosmos-db/consistency-levels)
- [Amazon S3 Object Lock](https://docs.aws.amazon.com/AmazonS3/latest/userguide/object-lock.html)
