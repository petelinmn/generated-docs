---
title: "Exercises: scaling and cost"
lang: en
track: observability
kind: module
doc: exercises
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
status: draft
updated: 2026-12-16
---

# Exercises: scaling and cost

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A calculation

100,000 series, a 30 s interval. How many samples per second?

<details><summary>Hint</summary>

Division.

</details>

<details><summary>Solution</summary>

About 3333.

</details>

## 2. Dropping

Drop the `go_gc_.*` metrics.

<details><summary>Hint</summary>

`drop`.

</details>

<details><summary>Solution</summary>

```yaml
metric_relabel_configs:
  - source_labels: [__name__]
    regex: go_gc_.*
    action: drop
```

</details>

## 3. Replacing a label

What is needed instead of `path`?

<details><summary>Hint</summary>

A template.

</details>

<details><summary>Solution</summary>

A `route` label with the route template; the particular path goes to the log and span.

</details>
