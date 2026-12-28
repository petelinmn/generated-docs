---
title: "Quiz: Observability"
lang: en
track: microservices
kind: module
doc: quiz
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Observability

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a correlation id for?

- A) For encryption
- B) To join the log records of one request across services
- C) To speed up requests
- D) For balancing

<details><summary>Answer</summary>

**B.** The identifier is passed between services and ends up in every record.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 Why does the average response time mislead?

- A) It is computed inaccurately
- B) Rare very slow requests barely change the average
- C) It is always too high
- D) It cannot be measured

<details><summary>Answer</summary>

**B.** That is why percentiles (p95, p99) are used.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does tracing show?

- A) Only errors
- B) The path of a request through services with operation durations
- C) CPU load
- D) Database size

<details><summary>Answer</summary>

**B.** The span tree shows where time was spent.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which statements about liveness and readiness are true?

- [ ] A) A liveness failure leads to a restart
- [ ] B) A readiness failure stops traffic being sent
- [ ] C) They are the same thing
- [ ] D) Liveness should not depend on an external database

<details><summary>Answer</summary>

**A, B, D.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does the RED method include?

- A) Rate, Errors, Duration
- B) Read, Execute, Delete
- C) Request, Error, Delay
- D) Rate, Entropy, Drop

<details><summary>Answer</summary>

**A.** Rate, errors, duration.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why pass the trace context in broker messages?

- A) For encryption
- B) So the trace does not break at the asynchronous boundary
- C) For speed
- D) It is not needed

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is an error budget?

- A) Money for monitoring
- B) The allowed share of SLO violations
- C) The number of bugs
- D) A log limit

<details><summary>Answer</summary>

**B.** While it is not exhausted, the team ships new things.

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How is tail sampling better than head sampling?

- A) Always cheaper
- B) It keeps traces with errors and slow ones, deciding after completion
- C) It needs no memory
- D) Simpler

<details><summary>Answer</summary>

**B.** But it requires buffering traces.

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is a user_id label in a metric dangerous?

- A) Only violates privacy
- B) High cardinality creates many series and overloads the store
- C) Slows the network
- D) Changes percentiles

<details><summary>Answer</summary>

**B.** User identifiers belong in logs and traces.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why can percentiles of different instances not be averaged and what to do instead?

<details><summary>Answer</summary>

The average of p99 is not the p99 of the combined load. Merge histograms (or raw values) and compute the percentile over the overall distribution.

→ [Expert](expert.en.md)

</details>
