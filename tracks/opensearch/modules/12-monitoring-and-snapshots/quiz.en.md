---
title: "Quiz: Monitoring and snapshots"
lang: en
track: opensearch
kind: module
doc: quiz
slug: 12-monitoring-and-snapshots
part: 3
tags: [opensearch, monitoring, snapshots, backup, slow-log]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Quiz: Monitoring and snapshots

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A `red` status means:

- A) No snapshots
- B) At least one primary shard is unavailable
- C) Replicas are missing
- D) High CPU load

<details><summary>Answer</summary>

**B.** Some data is unavailable.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A single-node cluster with one replica is:

- A) red
- B) unable to start
- C) yellow
- D) green

<details><summary>Answer</summary>

**C.** The replica has nowhere to go.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Do replicas protect against deleting documents by mistake?

- A) Yes
- B) Only with two
- C) Only for primaries
- D) No

<details><summary>Answer</summary>

**D.** Deletes replicate.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where do snapshots go?

- A) Into a registered repository
- B) Onto the heap
- C) Into a replica
- D) Into the slow log

<details><summary>Answer</summary>

**A.** File system or object storage.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 The first of two incremental snapshots is deleted. The second:

- A) becomes empty
- B) stays complete and restorable
- C) is corrupted
- D) is deleted too

<details><summary>Answer</summary>

**B.** Needed files are kept.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Restoring an index that is currently open under that name:

- A) silently overwrites
- B) creates a replica
- C) fails
- D) merges documents

<details><summary>Answer</summary>

**C.** Rename or close.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Write pool rejections grow. The client's first step?

- A) Retry with no pause
- B) Delete the index
- C) Disable replicas forever
- D) Reduce parallelism and retry with backoff

<details><summary>Answer</summary>

**D.** Otherwise overload grows.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `query_total` is 5,000,000. It is:

- A) a cumulative number, not a rate
- B) queries per second
- C) the error count
- D) the queue size

<details><summary>Answer</summary>

**A.** Take a difference.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Two clusters write to one repository. The risk?

- A) Merged indexes
- B) Repository corruption
- C) None
- D) A speed-up

<details><summary>Answer</summary>

**B.** Make the second read-only.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How to prove backups are usable?

- A) Counting snapshots
- B) Checking the repository size
- C) Restore regularly and check the data
- D) Seeing `SUCCESS`

<details><summary>Answer</summary>

**C.** Only a restore checks everything.
→ [Expert theory](expert.en.md)

</details>
