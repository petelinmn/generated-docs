---
title: "Quiz: Resilience"
lang: en
track: microservices
kind: module
doc: quiz
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Quiz: Resilience

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why is a timeout needed on a network call?

- A) To speed up the network
- B) So that a hung dependency does not hold the caller's resources indefinitely
- C) To encrypt traffic
- D) To cache answers

<details><summary>Answer</summary>

**B.** Without a timeout threads and connections run out, and the calling service fails.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 With 30 % failures and one retry the success share in the model was about…

- A) 70 %
- B) 91 %
- C) 99 %
- D) 50 %

<details><summary>Answer</summary>

**B.** `1 − 0.3² ≈ 91 %`. With no retries 70 %, with three 99 %.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many calls does a completely unavailable dependency receive from 1000 requests with three retries?

- A) 1000
- B) 2000
- C) 4000
- D) 3000

<details><summary>Answer</summary>

**C.** Each request makes four calls: 4000. The load on the failed service grows fourfold.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which states does a circuit breaker have?

- [ ] A) Closed
- [ ] B) Open
- [ ] C) Half-open
- [ ] D) Blocked for ever

<details><summary>Answer</summary>

**A, B, C.** There is no fourth: after a pause the breaker tries a call.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why jitter with exponential backoff?

- A) So that retries do not happen at once for many clients
- B) To speed up a retry
- C) To encrypt
- D) To increase the timeout

<details><summary>Answer</summary>

**A.** Randomness spreads retries and smooths peaks.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a bulkhead do?

- A) Encrypts calls
- B) Gives each dependency its own resource pool
- C) Speeds up the network
- D) Retries calls

<details><summary>Answer</summary>

**B.** A slow dependency occupies only its own threads.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which techniques help avoid failure amplification by retries?

- [ ] A) A retry budget
- [ ] B) Retries at every level of the chain
- [ ] C) Retries at one level only
- [ ] D) Endless retries without a pause

<details><summary>Answer</summary>

**A, C.** B and D amplify the failure: in a chain of three levels with three attempts up to 27 calls reach the bottom.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which order of patterns around a call (outside in) is typical?

- A) Timeout, retry, breaker, fallback
- B) Fallback, breaker, retry, timeout
- C) Breaker, fallback, timeout, retry
- D) Retry, timeout, fallback, breaker

<details><summary>Answer</summary>

**B.** The timeout limits each attempt, retries go inside the breaker, the fallback closes the chain.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is a metastable failure?

- A) A failure that passed by itself
- B) A state in which overload is sustained by retries even after the cause is gone
- C) A network failure
- D) A disk failure

<details><summary>Answer</summary>

**B.** Client retries create load that keeps the service from recovering; load removal and a retry budget are needed.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 A call timed out. Can we assume the operation was not executed?

<details><summary>Answer</summary>

No: it may have executed and the answer got lost. So a retry is acceptable only for idempotent operations or with an idempotency key.

→ [Expert](expert.en.md)

</details>
