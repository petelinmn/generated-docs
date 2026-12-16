---
title: "Quiz: distributed tracing"
lang: en
track: observability
kind: module
doc: quiz
slug: 07-distributed-tracing
part: 2
tags: [observability, tracing, spans, context-propagation, sampling]
status: draft
updated: 2026-12-16
---

# Quiz: distributed tracing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What do all spans of a trace share?

- A) The name
- B) The duration
- C) `trace_id`
- D) `span_id`

<details><summary>Answer</summary>

**C.** It ties them.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How did the context get into the "second service"?

- A) Through a global variable
- B) Through a database
- C) It did not
- D) Through the `traceparent` header

<details><summary>Answer</summary>

**D.** `inject` and `extract`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What status does the failed payment have?

- A) `ERROR`
- B) `UNSET`
- C) `OK`
- D) `FAILED`

<details><summary>Answer</summary>

**A.** Set explicitly.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many of 10000 traces were kept at 10%?

- A) None
- B) About 1000
- C) Exactly 100
- D) All

<details><summary>Answer</summary>

**B.** Probabilistic selection by identifier.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why does the same trace get one decision?

- A) It is always `DROP`
- B) By time
- C) It depends on `trace_id`
- D) The decision is cached on the server

<details><summary>Answer</summary>

**C.** Deterministic selection.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does head sampling lose?

- A) Metrics
- B) Logs
- C) Headers
- D) Some interesting traces with errors

<details><summary>Answer</summary>

**D.** The decision is made in advance.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which span name is better?

- A) `GET /orders/{id}`
- B) `GET /orders/873`
- C) `request 2026-12-16`
- D) `ann@example.com`

<details><summary>Answer</summary>

**A.** Low cardinality.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which kind has a call to another service?

- A) `CONSUMER`
- B) `CLIENT`
- C) `SERVER`
- D) `INTERNAL`

<details><summary>Answer</summary>

**B.** An outgoing request.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does tail sampling need?

- A) Switching the context off
- B) HTTP/1.1
- C) All spans of a trace in one place
- D) Only the root span

<details><summary>Answer</summary>

**C.** The decision is on the whole trace.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 For a batch of messages from different traces one takes…

- A) One random parent
- B) A new `traceparent` without connections
- C) Baggage
- D) Links

<details><summary>Answer</summary>

**D.** Several connections.
→ [Expert](expert.en.md)

</details>
