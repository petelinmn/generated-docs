---
title: "Quiz: distributed systems fundamentals"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 01-fundamentals
part: 1
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
status: draft
updated: 2026-12-28
---

# Quiz: distributed systems fundamentals

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a client see if the response is lost after the work was done?

- A) success
- B) a timeout
- C) an execution error
- D) a duplicate

<details><summary>Answer</summary>

**B.** Indistinguishable from a lost request. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to avoid a double withdrawal on retries?

- A) do not retry
- B) retry faster
- C) increase the timeout
- D) a request id and deduplication on the server

<details><summary>Answer</summary>

**D.** 1000 withdrawals instead of about 1111. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What share of requests is slow at a fan-out of 100 and 1% slow calls?

- A) ≈ 63%
- B) 1%
- C) 10%
- D) 100%

<details><summary>Answer</summary>

**A.** 1 − 0.99¹⁰⁰. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is the availability of a chain of three services at 99.9%?

- A) 99.9%
- B) 99.99%
- C) ≈ 99.7%
- D) 100%

<details><summary>Answer</summary>

**C.** The product. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does increasing a detector's timeout give?

- A) detects failure faster
- B) no effect
- C) fewer false suspicions but notices failure later
- D) removes timeouts

<details><summary>Answer</summary>

**C.** A short timeout (150 ms) gives about 1% false suspicions, 800 ms practically none. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which time model is closest to real networks?

- A) partially synchronous
- B) synchronous
- C) asynchronous
- D) deterministic

<details><summary>Answer</summary>

**A.** Bounds exist but are unknown. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which failure model is the strongest?

- A) crash-stop
- B) omission
- C) crash-recovery
- D) Byzantine

<details><summary>Answer</summary>

**D.** Arbitrary behavior. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which of these is a fallacy of distributed computing?

- A) the network is unreliable
- B) latency is zero
- C) failures happen
- D) clocks drift

<details><summary>Answer</summary>

**B.** One of the eight, after "the network is reliable". See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does replication give and what does it cost?

- A) everything for free
- B) only speed
- C) fault tolerance; the price is coordination and consistency
- D) nothing

<details><summary>Answer</summary>

**C.** See the table "What you cannot get for free". See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Why is guaranteed agreement over a lossy channel impossible?

- A) too slow
- B) the acknowledgment of an acknowledgment never ends: the last message can be lost
- C) no encryption
- D) no clocks

<details><summary>Answer</summary>

**B.** The two generals problem. ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What is "exactly once" in practice?

- A) delivery without losses
- B) delivery without duplicates
- C) one packet
- D) at-least-once plus idempotent processing

<details><summary>Answer</summary>

**D.** See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What breaks the availability formula of parallel replicas?

- A) dependence of failures (common causes)
- B) the number of replicas
- C) the season
- D) the programming language

<details><summary>Answer</summary>

**A.** ⚠️ Reasoning. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
