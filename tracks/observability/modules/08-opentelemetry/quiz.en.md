---
title: "Quiz: OpenTelemetry"
lang: en
track: observability
kind: module
doc: quiz
slug: 08-opentelemetry
part: 2
tags: [opentelemetry, otlp, metrics, resource, semantic-conventions]
status: draft
updated: 2026-12-16
---

# Quiz: OpenTelemetry

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What describes the data source?

- A) Baggage
- B) A resource
- C) A view
- D) An exemplar

<details><summary>Answer</summary>

**B.** `service.name` and so on.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did the API without an SDK return?

- A) An ordinary recording span
- B) `None`
- C) `NonRecordingSpan`
- D) An error

<details><summary>Answer</summary>

**C.** A no-op.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many orders have the status `paid`?

- A) 1
- B) 2
- C) 4
- D) 3

<details><summary>Answer</summary>

**D.** 1 + 2.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is OTLP?

- A) A telemetry transfer protocol
- B) A database
- C) A query language
- D) A dashboard

<details><summary>Answer</summary>

**A.** Based on protobuf.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why does a library need only the API?

- A) To write to a file
- B) Not to impose an SDK on the application
- C) To run 10 times faster
- D) pip requires it

<details><summary>Answer</summary>

**B.** The application chooses.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does the view change in the example?

- A) The protocol
- B) The log level
- C) The histogram boundaries
- D) The service name

<details><summary>Answer</summary>

**C.** `[0.1, 0.5, 1.0]`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why has the first record no `trace_id`?

- A) A formatter error
- B) Logs are off
- C) Too early for the SDK
- D) It is outside a span

<details><summary>Answer</summary>

**D.** There is no current context.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which bucket did 2.0 s fall into?

- A) Above the last boundary
- B) Up to 0.1
- C) Up to 0.5
- D) Up to 1.0

<details><summary>Answer</summary>

**A.** `[1, 2, 0, 1]`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does Prometheus expect?

- A) JSON
- B) Cumulative values
- C) Deltas
- D) Only gauges

<details><summary>Answer</summary>

**B.** Temporality.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is the OTLP/HTTP port?

- A) 9090
- B) 3100
- C) 4318
- D) 4317

<details><summary>Answer</summary>

**C.** 4317 is gRPC.
→ [Expert](expert.en.md)

</details>
