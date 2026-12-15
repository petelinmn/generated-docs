---
title: "Quiz: PromQL"
lang: en
track: observability
kind: module
doc: quiz
slug: 03-promql
part: 1
tags: [observability, promql, prometheus, rate, aggregation, histogram-quantile, vector-matching, query]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Quiz: PromQL

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `rate(metric[5m])` do?

- A) Returns the last value
- B) Computes the counter's average per-second growth over 5 minutes
- C) Sums values
- D) Removes a label

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How do you select series with `service="api"` and a code starting with 5?

<details><summary>Answer</summary>

`metric{service="api", code=~"5.."}`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `sum by (service) (...)` do?

- A) Sums everything into one number
- B) Sums series, keeping the `service` label
- C) Removes `service`
- D) Sorts by `service`

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why is `rate(metric)` without a window an error?

<details><summary>Answer</summary>

The function needs a range vector, and a selector without a window gives an instant one.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do you compute the error share per service?

- A) `rate(errors) + rate(all)`
- B) `sum by (service) (rate(errors[5m])) / sum by (service) (rate(all[5m]))`
- C) `avg(errors)`
- D) `count(errors)`

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What is the correct way to get the 95th percentile across several instances?

<details><summary>Answer</summary>

`histogram_quantile(0.95, sum by (le) (rate(..._bucket[5m])))`: sum the buckets rather than average ready percentiles.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is `group_left` for?

- A) Sorting
- B) Many-to-one matching in a vector operation
- C) Rounding
- D) Removing labels

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `absent(nonexistent_metric)` return?

<details><summary>Answer</summary>

A series with the value 1: there are no series.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `offset 10m` do?

<details><summary>Answer</summary>

It shifts the evaluation 10 minutes into the past.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How does `delta` differ from `rate`?

<details><summary>Answer</summary>

`delta` is a gauge's change over the window; `rate` is a counter's growth speed with resets handled.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does `temperature + http_requests_total` give?

- A) An error
- B) An empty result: no labels in common
- C) The sum of all values
- D) A number

<details><summary>Answer</summary>

**B.**
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why is `rate(x[1s])` empty with a 2-second scrape?

<details><summary>Answer</summary>

Fewer than two values fall into the window.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 How does the filter `> 20` differ from `> bool 20`?

<details><summary>Answer</summary>

The filter drops series, `bool` returns 0 or 1 for all.
→ [Expert](expert.en.md)

</details>
