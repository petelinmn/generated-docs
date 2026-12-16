---
title: "Data Guard: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Data Guard: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Transport and apply

With `SYNC`, `LGWR` waits for the write into the standby redo log to be confirmed; `ASYNC` sends afterwards. Fast Sync (`SYNC NOAFFIRM`) does not wait for the disk write. The standby requests missed logs itself (gap resolution). Real-time apply applies redo from standby redo logs without waiting for archiving.

## Monitoring

```sql
SELECT name, value FROM v$dataguard_stats WHERE name IN ('transport lag', 'apply lag');
SELECT process, status, sequence# FROM v$managed_standby;
```

## After a failover

The old primary comes back as a standby: `REINSTATE` (needs Flashback Database) or is rebuilt. Fast-Start Failover with an observer switches automatically.

## What Data Guard does not replace

A wrong `DELETE` is replicated with the rest of the redo: backups and Flashback are needed. To replicate some tables or between releases, GoldenGate or a logical standby is used.

## Reference

| Term | Meaning |
|---|---|
| primary | the main database |
| standby | the reserve one |
| switchover | a planned role exchange without loss |
| failover | making a standby primary in an emergency |
| transport lag | redo not yet delivered |
| apply lag | delivered but not applied |
| broker (`DGMGRL`) | managing the configuration |
| FSFO, observer | automatic failover |

| Licence | What it gives |
|---|---|
| Data Guard (EE) | a standby and switching |
| Active Data Guard | reading while applying, extra features |

## Gotchas

### Gotcha 1. A standby open for reading

Opening a physical standby for reads with apply running needs a separate Active Data Guard licence.

### Gotcha 2. `NOLOGGING`

Without `FORCE LOGGING` direct loads leave corrupt blocks on the standby.

### Gotcha 3. Maximum Protection and one standby

Losing the standby or the network stops the primary.

## Code review checklist

- [ ] The protection mode is chosen by RPO and latency
- [ ] `FORCE LOGGING` is on
- [ ] Transport and apply lag are monitored
- [ ] Switching is rehearsed
- [ ] The application connects to a role service
- [ ] There is a plan to bring the old primary back

## Interview questions

**1. What is a standby?**

<details><summary>Answer</summary>

A database applying the redo of the primary.

</details>

**2. Switchover against failover?**

<details><summary>Answer</summary>

Planned without loss against emergency.

</details>

**3. Physical against logical?**

<details><summary>Answer</summary>

A block copy against applying SQL.

</details>

**4. What protection modes are there?**

<details><summary>Answer</summary>

Performance, Availability, Protection.

</details>

**5. Trick: will Data Guard save from `DROP TABLE`?**

<details><summary>Answer</summary>

No, the drop is replicated (delay and Flashback aside).

</details>

**6. What is apply lag?**

<details><summary>Answer</summary>

How far apply is behind.

</details>

**7. What does the broker do?**

<details><summary>Answer</summary>

Manages the configuration and switching.

</details>

**8. Why standby redo logs?**

<details><summary>Answer</summary>

Synchronous transport and real-time apply.

</details>

**9. What is reinstate?**

<details><summary>Answer</summary>

Returning the former primary as a standby.

</details>

**10. Is it in Free?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

```text
primary -> redo -> standby
MaxPerformance (async) / MaxAvailability (sync) / MaxProtection
dgmgrl: SHOW CONFIGURATION; SWITCHOVER; FAILOVER
watch transport lag and apply lag
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Data Guard Concepts and Administration](https://docs.oracle.com/en/database/oracle/oracle-database/26/sbydb/index.html)
- [Data Guard Broker](https://docs.oracle.com/en/database/oracle/oracle-database/26/dgbkr/index.html)
