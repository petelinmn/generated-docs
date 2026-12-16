---
title: "Quiz: rAC and availability"
lang: en
track: oracle
kind: module
doc: quiz
slug: 13-rac-and-availability
part: 3
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
status: draft
updated: 2026-12-16
---

# Quiz: rAC and availability

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What do RAC nodes share?

- A) The database files
- B) The SGA
- C) Processes
- D) Memory

<details><summary>Answer</summary>

**A.** Shared storage.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does an application connect to?

- A) A block
- B) A service
- C) A file
- D) A process

<details><summary>Answer</summary>

**B.** Through a listener.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What are `GV$` views?

- A) Indexes
- B) Logs
- C) Views over all instances
- D) User tables

<details><summary>Answer</summary>

**C.** With `INST_ID`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Is RAC in Free?

- A) Yes
- B) Only two nodes
- C) Only on Linux
- D) No

<details><summary>Answer</summary>

**D.** An EE option.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is Cache Fusion?

- A) Passing blocks between caches
- B) Merging tables
- C) Compression
- D) A copy to disk

<details><summary>Answer</summary>

**A.** Over the interconnect.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What do `gc …` waits indicate?

- A) Parsing
- B) Passing blocks between nodes
- C) Reading the archive
- D) A DDL lock

<details><summary>Answer</summary>

**B.** Global cache.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does RAC not protect from?

- A) An instance crash
- B) A planned node restart
- C) Losing the shared storage
- D) A node failure

<details><summary>Answer</summary>

**C.** Data Guard is needed.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why FAN?

- A) To speed up disks
- B) To encrypt
- C) To copy
- D) To tell clients about a failure quickly

<details><summary>Answer</summary>

**D.** Without waiting for a timeout.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is harmful in `SEQUENCE … ORDER` in RAC?

- A) Agreement between nodes
- B) Duplicates
- C) Gaps disappear
- D) It turns off the data cache

<details><summary>Answer</summary>

**A.** A slowdown.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does Application Continuity do?

- A) Builds indexes
- B) Replays interrupted work
- C) Makes backups
- D) Moves a PDB

<details><summary>Answer</summary>

**B.** Unnoticed by the user.
→ [Expert](expert.en.md)

</details>
