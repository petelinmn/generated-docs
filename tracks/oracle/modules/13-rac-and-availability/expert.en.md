---
title: "RAC and availability: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 13-rac-and-availability
part: 3
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# RAC and availability: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Cache Fusion

Every block has a master coordinator that knows whose cache holds the current copy. If an instance needs a block changed by another, it gets it over the interconnect without a disk write. The price is `gc ...` (global cache) waits.

Usual remedies for block contention: hash partitioning of an index, a `SEQUENCE` with a large `CACHE` and without `ORDER`, splitting the load by services.

## Availability levels

| Solution | Protects from |
|---|---|
| Restart | a process crash on one server |
| RAC One Node | a node failure, one active instance |
| RAC | a node failure without database downtime |
| Data Guard | a site or storage failure |
| RAC + Data Guard | both |

## Maintenance without downtime

Rolling patches update nodes one by one; services are moved first and connections are drained. Online operations (`ALTER INDEX … REBUILD ONLINE`, `DBMS_REDEFINITION`) change objects without long locks.

## Reference

| Component | Role |
|---|---|
| Clusterware (Grid Infrastructure) | node membership, restarts |
| ASM | shared storage |
| SCAN | one cluster name for clients |
| VIP | fast address failover |
| interconnect | the private network of the caches |
| voting disk, OCR | quorum and configuration |
| FAN, ONS | notifications to clients |

| `srvctl` command | Action |
|---|---|
| `status database -db name` | state of the instances |
| `add service`, `start service` | services |
| `relocate service` | move a service |
| `stop instance` | stop an instance |

## Gotchas

### Gotcha 1. `ORDER` on a sequence

In RAC it makes instances agree on every value and slows inserts a lot.

### Gotcha 2. The default service

Do not use the service named after the database for applications: it cannot be managed as flexibly.

### Gotcha 3. Sequence values out of order

Every instance has its own cache: numbers do not reflect insertion order.

## Code review checklist

- [ ] The application connects to its own service
- [ ] The pool receives FAN notifications
- [ ] Transactions can be safely repeated
- [ ] No hot blocks from monotonic keys
- [ ] A node failure was rehearsed
- [ ] There is a plan for losing the storage

## Interview questions

**1. What is RAC?**

<details><summary>Answer</summary>

Several instances over one database.

</details>

**2. How does it differ from Data Guard?**

<details><summary>Answer</summary>

Shared storage against a separate copy.

</details>

**3. What is Cache Fusion?**

<details><summary>Answer</summary>

Passing blocks between caches over the network.

</details>

**4. Why services?**

<details><summary>Answer</summary>

Managing load and failover.

</details>

**5. Trick: does RAC protect from losing the data disk?**

<details><summary>Answer</summary>

Only through storage redundancy; it creates no copy of the database.

</details>

**6. What is SCAN?**

<details><summary>Answer</summary>

A single name for connecting to the cluster.

</details>

**7. What happens to a transaction on a failed node?**

<details><summary>Answer</summary>

It is rolled back in recovery; Application Continuity may replay it.

</details>

**8. Why is a monotonic key dangerous?**

<details><summary>Answer</summary>

A hot right-hand index block.

</details>

**9. What is drain?**

<details><summary>Answer</summary>

Gently moving connections away before a stop.

</details>

**10. Is RAC in Free?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

```text
RAC: many instances, one database
connect to a service via SCAN
gc waits = blocks travelling between caches
RAC != Data Guard
srvctl manages instances and services
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Real Application Clusters Administration and Deployment Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/racad/index.html)
- [PL/SQL Packages: DBMS_SERVICE](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SERVICE.html)
