---
title: "Quiz: communication"
lang: en
track: distributed-systems
kind: module
doc: quiz
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
status: draft
updated: 2026-12-15
---

# Quiz: communication

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a call timeout mean?

- A) the server crashed
- B) the work was not done
- C) the outcome is unknown
- D) the work was done

<details><summary>Answer</summary>

**C.** The request or response may have been lost. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What makes up "exactly once"?

- A) retries and idempotent processing
- B) one send
- C) a faster network
- D) encryption

<details><summary>Answer</summary>

**A.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What makes a retry dangerous?

- A) nothing
- B) it is slow
- C) it is encrypted
- D) it increases load and may execute twice

<details><summary>Answer</summary>

**D.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to choose a timeout?

- A) at random
- B) from the latency distribution (slightly above the tail)
- C) infinite
- D) always 1 second

<details><summary>Answer</summary>

**B.** See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many requests succeeded under immediate retries in the model?

- A) 16,800
- B) 15,600
- C) 16,520
- D) 1,400

<details><summary>Answer</summary>

**D.** A metastable failure. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What saved the system in the model?

- A) backoff + jitter + shedding stale requests
- B) backoff only
- C) only more retries
- D) nothing

<details><summary>Answer</summary>

**A.** 16,800 of 16,800. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many distinct retry moments for 1000 clients without jitter?

- A) 1000
- B) 101
- C) 1
- D) 0

<details><summary>Answer</summary>

**C.** All return at once. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a breaker do in the open state?

- A) lets all calls through
- B) fails fast without a call
- C) repeats the call
- D) closes itself

<details><summary>Answer</summary>

**B.** Calls 3–5. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is passed along the call chain instead of a timeout at each link?

- A) a key
- B) a hash
- C) a token
- D) a deadline

<details><summary>Answer</summary>

**D.** See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 How many attempts are possible with 3 retries at 3 levels?

- A) 9
- B) 27
- C) 6
- D) 3

<details><summary>Answer</summary>

**B.** They multiply. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Why LIFO under overload?

- A) faster
- B) simpler
- C) serves fresh requests the client still waits for
- D) safer for data

<details><summary>Answer</summary>

**C.** ⚠️ From literature. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What must an idempotency key cover?

- A) a logical operation, not an attempt
- B) each attempt
- C) the server
- D) the network

<details><summary>Answer</summary>

**A.** See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
