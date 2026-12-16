---
title: "Quiz: scaling and cost"
lang: en
track: observability
kind: module
doc: quiz
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
status: draft
updated: 2026-12-16
---

# Quiz: scaling and cost

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many series has `method+status`?

- A) 6
- B) 2
- C) 3
- D) 5

<details><summary>Answer</summary>

**A.** 2 × 3.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Did `route` add series?

- A) Thousands of times
- B) No
- C) Doubled
- D) Tripled

<details><summary>Answer</summary>

**B.** One value.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What gave the most series?

- A) `status`
- B) `route`
- C) `user_id`
- D) `method`

<details><summary>Answer</summary>

**C.** 15000.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is cardinality?

- A) Disk size
- B) Scrape frequency
- C) The number of dashboards
- D) The number of series

<details><summary>Answer</summary>

**D.** Label combinations.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How to halve the samples without losing series?

- A) Scrape half as often
- B) Double retention
- C) Add a label
- D) Add memory

<details><summary>Answer</summary>

**A.** The interval.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What drops unneeded series?

- A) `for`
- B) `metric_relabel_configs`
- C) `scrape_timeout`
- D) `group_by`

<details><summary>Answer</summary>

**B.** After scraping.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 The default retention of Prometheus?

- A) 1 year
- B) Forever
- C) 15 days
- D) 1 day

<details><summary>Answer</summary>

**C.** The local TSDB.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to limit traces?

- A) Labels
- B) Alertmanager
- C) PromQL
- D) Sampling

<details><summary>Answer</summary>

**D.** The share kept.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why are histograms expensive?

- A) Each bucket is a series
- B) They store strings
- C) They do not compress at all
- D) They need JSON

<details><summary>Answer</summary>

**A.** Multiplied by labels.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does `hashmod` give?

- A) Compressing blocks
- B) Splitting targets between servers
- C) Encrypting labels
- D) Computing percentiles

<details><summary>Answer</summary>

**B.** Scrape sharding.
→ [Expert](expert.en.md)

</details>
