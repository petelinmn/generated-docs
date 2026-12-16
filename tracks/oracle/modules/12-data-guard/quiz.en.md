---
title: "Quiz: data Guard"
lang: en
track: oracle
kind: module
doc: quiz
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
status: draft
updated: 2026-12-16
---

# Quiz: data Guard

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a standby receive?

- A) Nothing
- B) The redo of the primary
- C) Only table copies
- D) SQL from clients

<details><summary>Answer</summary>

**B.** Redo shipping.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a switchover?

- A) Copying
- B) Removing the standby
- C) A planned role exchange
- D) A crash

<details><summary>Answer</summary>

**C.** Without loss.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 The role of a single database?

- A) `STANDBY`
- B) No role
- C) `READ ONLY`
- D) `PRIMARY`

<details><summary>Answer</summary>

**D.** As in the query.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Is Data Guard in Free?

- A) No
- B) Yes
- C) Only logical
- D) Only on Windows

<details><summary>Answer</summary>

**A.** An Enterprise Edition option.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which mode does not wait for the standby on commit?

- A) None
- B) Maximum Performance
- C) Maximum Protection
- D) Maximum Availability

<details><summary>Answer</summary>

**B.** Asynchronous.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What do `NOLOGGING` loads require?

- A) `ROW MOVEMENT`
- B) Partitioning
- C) `FORCE LOGGING`
- D) Nothing

<details><summary>Answer</summary>

**C.** Otherwise blocks do not arrive.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does apply lag show?

- A) The database size
- B) The number of sessions
- C) Backup time
- D) How far apply is behind

<details><summary>Answer</summary>

**D.** Monitoring.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What manages switching?

- A) `DGMGRL`
- B) `expdp`
- C) `tkprof`
- D) `sqlldr`

<details><summary>Answer</summary>

**A.** The broker.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Maximum Protection, the standby is gone. What about the primary?

- A) It drops the standby
- B) It stops
- C) It goes on asynchronously
- D) Nothing

<details><summary>Answer</summary>

**B.** The no-loss guarantee.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Does a standby protect from a wrong `UPDATE`?

- A) Only physical
- B) Only in SYNC
- C) No
- D) Yes

<details><summary>Answer</summary>

**C.** The change is replicated.
→ [Expert](expert.en.md)

</details>
