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
updated: 2026-12-07
---

# Quiz: 13 · Reliability and disaster recovery

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A VM is deployed in zone 1. It is:

- A) Zone-redundant
- B) Not able to survive that zone failing
- C) Automatically copied to zone 2
- D) Protected against region loss

<details><summary>Answer</summary>

**B.** Zonal does not mean resilient.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A region pair guarantees:

- A) Zero RPO
- B) A free copy of every service
- C) No automatic failover of your resources
- D) Automatic failover of everything

<details><summary>Answer</summary>

**C.** Pairing is about recovery and update order.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 RTO is:

- A) Tolerable data loss
- B) Average latency
- C) Backup retention
- D) Tolerable downtime

<details><summary>Answer</summary>

**D.** Data loss is RPO.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 The application deleted a table by mistake. What helps:

- A) Point-in-time restore
- B) GRS
- C) A second zone
- D) More instances

<details><summary>Answer</summary>

**A.** Replication repeats the deletion.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Azure SQL Database PITR default:

- A) 10 years
- B) 7 days
- C) 1 hour
- D) 35 days

<details><summary>Answer</summary>

**B.** Configurable from 1 to 35.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 With GRS, an acknowledged write had not reached the secondary:

- A) The client gets a late error
- B) The write replays itself
- C) It is possible, replication is asynchronous
- D) Impossible

<details><summary>Answer</summary>

**C.** Hence a non-zero RPO.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A read from the secondary address may:

- A) Change data
- B) Always match the primary
- C) Trigger a failover
- D) Return stale data

<details><summary>Answer</summary>

**D.** The replica lags.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The weakest point of many DR plans:

- A) They were never drilled
- B) Too many backups
- C) Infrastructure code
- D) A low DNS SLA

<details><summary>Answer</summary>

**A.** Drills expose hidden dependencies.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 After the primary region returns:

- A) RPO resets
- B) A separate failback procedure is needed
- C) Everything returns by itself
- D) The replica can be deleted at once

<details><summary>Answer</summary>

**B.** The data diverged.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Protecting backups from a malicious administrator:

- A) More replicas
- B) Short retention
- C) Immutability and isolation
- D) Tags

<details><summary>Answer</summary>

**C.** Replicas go with the original.
→ [Expert theory](expert.en.md)

</details>
