---
title: "Quiz: OpenTelemetry Collector"
lang: en
track: observability
kind: module
doc: quiz
slug: 11-collector
part: 3
tags: [opentelemetry, collector, pipelines, otlp]
status: draft
updated: 2026-12-16
---

# Quiz: OpenTelemetry Collector

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What connects the components?

- A) `extensions`
- B) The order in the file
- C) `service.pipelines`
- D) `receivers`

<details><summary>Answer</summary>

**C.** Declaring is not enough.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many spans reached the exporter?

- A) Two
- B) None
- C) Four
- D) One

<details><summary>Answer</summary>

**D.** `/health` was filtered.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happened to `user.email`?

- A) Removed
- B) Encrypted
- C) Stayed
- D) Became a label

<details><summary>Answer</summary>

**A.** The `attributes` processor.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to check a configuration?

- A) No way
- B) `validate`
- C) `lint`
- D) `run --dry`

<details><summary>Answer</summary>

**B.** A Collector command.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which processor is put first?

- A) `filter`
- B) `resource`
- C) `memory_limiter`
- D) `attributes`

<details><summary>Answer</summary>

**C.** Memory protection.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What did `validate` say about `broken.yaml`?

- A) No exporter
- B) Invalid YAML
- C) The port is busy
- D) A processor is not configured

<details><summary>Answer</summary>

**D.** A reference in a pipeline.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is deprecated in 0.167?

- A) The `batch` processor
- B) OTLP
- C) `debug`
- D) Pipelines

<details><summary>Answer</summary>

**A.** Batching is in the exporter queue.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a gateway give?

- A) Trace storage
- B) Common rules in one place
- C) Always less delay in the application
- D) No need for the SDK

<details><summary>Answer</summary>

**B.** Centralization.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What with a slow backend?

- A) The Collector compresses twice
- B) Nothing
- C) The queue grows and overflows
- D) The application always stops

<details><summary>Answer</summary>

**C.** Data is lost.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why a connector?

- A) To connect a database
- B) To open a port
- C) To encrypt
- D) To join pipelines

<details><summary>Answer</summary>

**D.** For example metrics from spans.
→ [Expert](expert.en.md)

</details>
