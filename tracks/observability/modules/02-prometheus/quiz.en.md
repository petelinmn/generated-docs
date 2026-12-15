---
title: "Quiz: Prometheus"
lang: en
track: observability
kind: module
doc: quiz
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Quiz: Prometheus

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does Prometheus get metrics?

- A) Accepts pushes from applications
- B) Polls targets over HTTP on a schedule
- C) Reads logs
- D) Connects to a database

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which utility checks the configuration?

<details><summary>Answer</summary>

`promtool check config`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is an exporter?

- A) A metrics store
- B) A process that turns a system's data into the Prometheus format
- C) A control panel
- D) An alert rule

<details><summary>Answer</summary>

**B.** For example `node_exporter`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which labels does Prometheus add to every target?

<details><summary>Answer</summary>

`job` and `instance`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How does `metric_relabel_configs` differ from `relabel_configs`?

- A) It does not
- B) It works after the scrape and can drop metrics
- C) It chooses targets
- D) It sets the scrape interval

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is a recording rule for?

<details><summary>Answer</summary>

To compute a heavy query in advance and store the result as a new series.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you compute a percentile from a histogram?

- A) `avg()`
- B) `histogram_quantile(0.9, sum by (le) (rate(..._bucket[5m])))`
- C) `quantile()` on a counter
- D) You cannot

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which jobs suit the Pushgateway?

<details><summary>Answer</summary>

Short ones that finish before a scrape (backups, migrations).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is the default retention?

<details><summary>Answer</summary>

15 days (`--storage.tsdb.retention.time`).
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How do you reload the configuration without a restart?

<details><summary>Answer</summary>

`POST /-/reload` with `--web.enable-lifecycle`, or SIGHUP.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What happens on `reload` with an error in the configuration?

- A) Prometheus exits
- B) The old configuration stays and the error is logged
- C) Part of the settings are applied
- D) Data is deleted

<details><summary>Answer</summary>

**B.**
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why do alerts on Pushgateway data need a timestamp metric?

<details><summary>Answer</summary>

The gateway keeps the last value until it is deleted, so "no success for a long time" is visible only from a timestamp.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 What is the minimum `rate` window with a 2-second scrape?

<details><summary>Answer</summary>

At least four scrape intervals (≈ 10 s); a `[1s]` window returns nothing.
→ [Expert](expert.en.md)

</details>
