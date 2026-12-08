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
updated: 2026-12-08
---

# Quiz: 12 · Observability

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where do KQL log queries run?

- A) In the Activity log as a file
- B) In a Log Analytics workspace
- C) In the metrics database
- D) In Key Vault

<details><summary>Answer</summary>

**B.** Logs are stored there.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 No diagnostic setting exists. Resource logs are:

- A) Written to the Activity log
- B) Available from support
- C) Not collected
- D) Kept for 90 days

<details><summary>Answer</summary>

**C.** They cannot be obtained afterwards.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A database call from the app in Application Insights is:

- A) A request
- B) An exception
- C) A platform metric
- D) A dependency

<details><summary>Answer</summary>

**D.** An outgoing call is a dependency.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 In production the connection string is set:

- A) In the `APPLICATIONINSIGHTS_CONNECTION_STRING` variable
- B) As a constant in code
- C) In the service name
- D) In a request header

<details><summary>Answer</summary>

**A.** Settings do not belong in code.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 3% of requests take 3 s, the rest 40 ms. What shows the tail?

- A) The minimum
- B) p99
- C) p50
- D) p95

<details><summary>Answer</summary>

**B.** p95 falls among the fast requests.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The best first filter in a KQL query is:

- A) A sort
- B) `union *`
- C) By time
- D) By message text

<details><summary>Answer</summary>

**C.** It cuts the volume sharply.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A message went through a queue and the trace broke. Why:

- A) Queues always break traces
- B) Too little memory
- C) No Activity log
- D) The context was not carried with the message

<details><summary>Answer</summary>

**D.** `traceparent` is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A stateful alert:

- A) Fires once until resolved
- B) Fires on every evaluation
- C) Has no recipients
- D) Stores secrets

<details><summary>Answer</summary>

**A.** It reduces noise.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The .NET distro by default:

- A) Samples only metrics
- B) Limits to 5 traces per second
- C) Keeps everything
- D) Takes 1%

<details><summary>Answer</summary>

**B.** That is rate-limited sampling.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 With sampling, an exact request count comes from:

- A) The number of spans in code
- B) Action group
- C) Metrics
- D) `count()` over traces

<details><summary>Answer</summary>

**C.** Metrics are not sampled.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Moving a table to the Auxiliary plan:

- A) Deletes the data
- B) Speeds up queries
- C) Turns on metric sampling
- D) Disables alerts on it

<details><summary>Answer</summary>

**D.** Plans differ in features.
→ [Expert theory](expert.en.md)

</details>
