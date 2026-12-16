---
title: "Exercises: alerting"
lang: en
track: observability
kind: module
doc: exercises
slug: 06-alerting
part: 2
tags: [observability, alerting, alertmanager, prometheus, promtool]
status: draft
updated: 2026-12-16
---

# Exercises: alerting

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A new rule

An alert: p95 latency above 1 second for 10 minutes.

<details><summary>Hint</summary>

`histogram_quantile`.

</details>

<details><summary>Solution</summary>

```yaml
expr: histogram_quantile(0.95, sum by (le) (rate(http_request_duration_seconds_bucket[5m]))) > 1
for: 10m
```

</details>

## 2. Absence

An alert if the `up` metric of job `api` disappeared.

<details><summary>Hint</summary>

`absent`.

</details>

<details><summary>Solution</summary>

```yaml
expr: absent(up{job="api"})
for: 5m
```

</details>

## 3. A route

Send `team="web"` to a separate receiver.

<details><summary>Hint</summary>

A child route.

</details>

<details><summary>Solution</summary>

```yaml
- matchers: ['team="web"']
  receiver: web-team
```
And declare `web-team` in `receivers`.

</details>
