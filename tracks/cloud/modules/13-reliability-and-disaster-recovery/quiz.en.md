---
title: "Quiz: 13 · Reliability and disaster recovery"
lang: en
track: cloud
kind: module
doc: quiz
slug: 13-reliability-and-disaster-recovery
part: 3
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-08
---

# Quiz: 13 · Reliability and disaster recovery

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Two 99.9% services are both required. Availability is about:

- A) 100%
- B) 99.8%
- C) 99.9%
- D) 99.999%

<details><summary>Answer</summary>

**B.** Availabilities multiply.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A VM is deployed in zone 1. It is:

- A) Protected against region loss
- B) Zone-redundant
- C) Not able to survive that zone failing
- D) Automatically copied to zone 2

<details><summary>Answer</summary>

**C.** Zonal does not mean resilient.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A region pair guarantees:

- A) Automatic failover of everything
- B) Zero RPO
- C) A free copy of every service
- D) No automatic failover of your resources

<details><summary>Answer</summary>

**D.** Pairing is about recovery and update order.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 RTO is:

- A) Tolerable downtime
- B) Tolerable data loss
- C) Average latency
- D) Backup retention

<details><summary>Answer</summary>

**A.** Data loss is RPO.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The application deleted a table by mistake. What helps:

- A) More instances
- B) Point-in-time restore
- C) GRS
- D) A second zone

<details><summary>Answer</summary>

**B.** Replication repeats the deletion.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Azure SQL Database PITR default:

- A) 35 days
- B) 10 years
- C) 7 days
- D) 1 hour

<details><summary>Answer</summary>

**C.** Configurable from 1 to 35.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 With GRS, an acknowledged write had not reached the secondary:

- A) Impossible
- B) The client gets a late error
- C) The write replays itself
- D) It is possible, replication is asynchronous

<details><summary>Answer</summary>

**D.** Hence a non-zero RPO.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A read from the secondary address may:

- A) Return stale data
- B) Change data
- C) Always match the primary
- D) Trigger a failover

<details><summary>Answer</summary>

**A.** The replica lags.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The weakest point of many DR plans:

- A) A low DNS SLA
- B) They were never drilled
- C) Too many backups
- D) Infrastructure code

<details><summary>Answer</summary>

**B.** Drills expose hidden dependencies.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 After the primary region returns:

- A) The replica can be deleted at once
- B) RPO resets
- C) A separate failback procedure is needed
- D) Everything returns by itself

<details><summary>Answer</summary>

**C.** The data diverged.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Protecting backups from a malicious administrator:

- A) Tags
- B) More replicas
- C) Short retention
- D) Immutability and isolation

<details><summary>Answer</summary>

**D.** Replicas go with the original.
→ [Expert theory](expert.en.md)

</details>
