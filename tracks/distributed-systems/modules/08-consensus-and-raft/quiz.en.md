---
title: "Quiz: consensus and Raft"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
status: draft
updated: 2026-12-15
---

# Quiz: consensus and Raft

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many votes does a leader need in a 5-node cluster?

- A) 2
- B) 3
- C) 4
- D) 5

<details><summary>Answer</summary>

**B.** A majority. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why random election timeouts?

- A) a faster network
- B) less memory
- C) encryption
- D) to avoid split votes

<details><summary>Answer</summary>

**D.** Identical — endless elections. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 When is an entry committed?

- A) when it is on a majority of nodes
- B) when the leader wrote it
- C) when a client read it
- D) when a timeout passed

<details><summary>Answer</summary>

**A.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many times does a node vote per term?

- A) any number
- B) twice
- C) once
- D) never

<details><summary>Answer</summary>

**C.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What happened to `commit` when only the leader remained?

- A) stayed 1: no majority
- B) grew to 2
- C) became 0
- D) grew to 3

<details><summary>Answer</summary>

**A.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happened to `lost-write` after the partition?

- A) committed
- B) handed to the new leader
- C) overwritten by the new leader's log
- D) saved on all

<details><summary>Answer</summary>

**C.** Not committed. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does a voting node check about the candidate?

- A) address
- B) version
- C) name
- D) whether its log is at least as up to date

<details><summary>Answer</summary>

**D.** `(lt, li) >= (my_lt, my_li)`. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does the old leader do on seeing a larger term?

- A) stays a leader
- B) becomes a follower
- C) crashes
- D) restarts elections

<details><summary>Answer</summary>

**B.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What number of nodes is recommended?

- A) odd (3, 5)
- B) even
- C) any
- D) 1

<details><summary>Answer</summary>

**A.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 How does Raft work around FLP?

- A) ignores it
- B) excludes failures
- C) partial synchrony: timeouts and randomness
- D) uses GPS

<details><summary>Answer</summary>

**C.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Which term's entries does a leader commit by the number of copies?

- A) only the current
- B) any
- C) only the past
- D) none

<details><summary>Answer</summary>

**A.** ⚠️ From the paper. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What must be persisted before replying?

- A) only the log
- B) only the term
- C) nothing
- D) term, voted_for and the log

<details><summary>Answer</summary>

**D.** ⚠️ From the paper. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
