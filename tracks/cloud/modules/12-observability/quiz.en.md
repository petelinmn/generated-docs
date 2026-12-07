---
title: "Quiz: 12 · Observability"
lang: en
track: cloud
kind: module
doc: quiz
slug: 12-observability
part: 2
tags: [observability, azure-monitor, application-insights, kql, opentelemetry]
versions: "Azure Monitor; Application Insights; Azure.Monitor.OpenTelemetry.Exporter 1.10.0; OpenTelemetry 1.21.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: 12 · Observability

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 No diagnostic setting exists. Resource logs are:

- A) Available from support
- B) Not collected
- C) Kept for 90 days
- D) Written to the Activity log

<details><summary>Answer</summary>

**B.** They cannot be obtained afterwards.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A database call from the app in Application Insights is:

- A) An exception
- B) A platform metric
- C) A dependency
- D) A request

<details><summary>Answer</summary>

**C.** An outgoing call is a dependency.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 In production the connection string is set:

- A) As a constant in code
- B) In the service name
- C) In a request header
- D) In the `APPLICATIONINSIGHTS_CONNECTION_STRING` variable

<details><summary>Answer</summary>

**D.** Settings do not belong in code.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 3% of requests take 3 s, the rest 40 ms. What shows the tail?

- A) p99
- B) p50
- C) p95
- D) The minimum

<details><summary>Answer</summary>

**A.** p95 falls among the fast requests.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 The best first filter in a KQL query is:

- A) `union *`
- B) By time
- C) By message text
- D) A sort

<details><summary>Answer</summary>

**B.** It cuts the volume sharply.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A message went through a queue and the trace broke. Why:

- A) Too little memory
- B) No Activity log
- C) The context was not carried with the message
- D) Queues always break traces

<details><summary>Answer</summary>

**C.** `traceparent` is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A stateful alert:

- A) Fires on every evaluation
- B) Has no recipients
- C) Stores secrets
- D) Fires once until resolved

<details><summary>Answer</summary>

**D.** It reduces noise.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The .NET distro by default:

- A) Limits to 5 traces per second
- B) Keeps everything
- C) Takes 1%
- D) Samples only metrics

<details><summary>Answer</summary>

**A.** That is rate-limited sampling.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 With sampling, an exact request count comes from:

- A) Action group
- B) Metrics
- C) `count()` over traces
- D) The number of spans in code

<details><summary>Answer</summary>

**B.** Metrics are not sampled.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Moving a table to the Auxiliary plan:

- A) Speeds up queries
- B) Turns on metric sampling
- C) Disables alerts on it
- D) Deletes the data

<details><summary>Answer</summary>

**C.** Plans differ in features.
→ [Expert theory](expert.en.md)

</details>
