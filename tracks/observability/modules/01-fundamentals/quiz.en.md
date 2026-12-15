---
title: "Quiz: Observability fundamentals"
lang: en
track: observability
kind: module
doc: quiz
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Quiz: Observability fundamentals

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What are the three main observability signals?

- A) CPU, memory, disk
- B) Metrics, logs, traces
- C) Alerts, dashboards, reports
- D) Requests, responses, errors

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which metric type only grows?

<details><summary>Answer</summary>

A counter; its name usually ends in `_total`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does Prometheus do with the `/metrics` endpoint?

- A) Accepts pushes from it
- B) Polls it periodically (pull)
- C) Encrypts it
- D) Deletes metrics

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why write logs as JSON?

<details><summary>Answer</summary>

So fields can be filtered and linked (for example by `trace_id`).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does RED stand for?

- A) Resource, Error, Delay
- B) Rate, Errors, Duration
- C) Read, Execute, Delete
- D) Request, Exception, Disk

<details><summary>Answer</summary>

**B.** A method for services.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is the USE method for?

<details><summary>Answer</summary>

For resources: Utilization, Saturation, Errors.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a `user_id` label on a metric dangerous?

- A) Digits are not allowed
- B) Each value creates a separate series, so cardinality explodes
- C) Prometheus does not support labels
- D) The label hides the value

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What advantage does the pull model have?

<details><summary>Answer</summary>

An unreachable target shows as `up == 0`; the endpoint is easy to check by hand.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `promtool check metrics` check?

<details><summary>Answer</summary>

The format and the naming and description conventions of metrics.
→ [Basics](basics.en.md)

</details>

## 10. 🟡 List the four golden signals.

<details><summary>Answer</summary>

Latency, traffic, errors, saturation.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 `up == 1`. What does it guarantee?

- A) The service is healthy
- B) The last metrics scrape succeeded
- C) There are no errors
- D) Latency is normal

<details><summary>Answer</summary>

**B.** Service health is shown by RED metrics.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why is a counter's value read through `rate`?

<details><summary>Answer</summary>

A counter resets on restart; `rate` gives the speed and handles the reset.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 What makes Prometheus memory grow?

<details><summary>Answer</summary>

The number of active time series (cardinality), not the number of requests to the application.
→ [Expert](expert.en.md)

</details>
