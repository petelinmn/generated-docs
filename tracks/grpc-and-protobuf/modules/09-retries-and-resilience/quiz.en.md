---
title: "Quiz: retries and resilience"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 09-retries-and-resilience
part: 2
tags: [grpc, retry, hedging, health-check, idempotency]
status: draft
updated: 2026-12-16
---

# Quiz: retries and resilience

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where is the retry policy set in the example?

- A) In the channel settings
- B) In `.proto`
- C) In the service method
- D) In Kestrel

<details><summary>Answer</summary>

**A.** `ServiceConfig`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many times did the server see `broken`?

- A) Forever
- B) 4
- C) 1
- D) 3

<details><summary>Answer</summary>

**B.** `MaxAttempts = 4`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the client get after all attempts?

- A) `Unknown`
- B) `Cancelled`
- C) `Unavailable`
- D) `OK`

<details><summary>Answer</summary>

**C.** The last error.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What did health print after `ready = false`?

- A) `Serving`
- B) `Unknown`
- C) Nothing
- D) `NotServing`

<details><summary>Answer</summary>

**D.** The check failed.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is dangerous to retry?

- A) A non-idempotent write
- B) A read by key
- C) A health check
- D) A list

<details><summary>Answer</summary>

**A.** Double execution.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does the server see the attempt number?

- A) `grpc-status`
- B) `grpc-previous-rpc-attempts`
- C) `user-agent`
- D) `:path`

<details><summary>Answer</summary>

**B.** Visible in the output.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is hedging?

- A) Compression
- B) A cache
- C) A parallel copy of a request in advance
- D) A retry in an hour

<details><summary>Answer</summary>

**C.** Against tail latency.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What limits all retries together?

- A) Nothing
- B) The message size
- C) The TLS version
- D) The call deadline

<details><summary>Answer</summary>

**D.** The time is common.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Three layers of three attempts give up to…

- A) 27 requests
- B) 9 requests
- C) 6 requests
- D) 3 requests

<details><summary>Answer</summary>

**A.** 3×3×3.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 When can a call no longer be retried?

- A) It always can
- B) Response headers were received
- C) 10 ms passed
- D) There was one retry

<details><summary>Answer</summary>

**B.** It is committed.
→ [Expert](expert.en.md)

</details>
