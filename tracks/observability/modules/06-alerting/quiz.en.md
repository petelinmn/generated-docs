---
title: "Quiz: alerting"
lang: en
track: observability
kind: module
doc: quiz
slug: 06-alerting
part: 2
tags: [observability, alerting, alertmanager, prometheus, promtool]
status: draft
updated: 2026-12-16
---

# Quiz: alerting

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `for: 5m` do?

- A) Repeats the alert every 5 minutes
- B) Keeps the alert 5 minutes
- C) Waits 5 minutes before the query
- D) Requires the condition to hold 5 minutes

<details><summary>Answer</summary>

**D.** Protection from spikes.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Who sends notifications?

- A) Alertmanager
- B) An exporter
- C) Grafana Loki
- D) `promtool`

<details><summary>Answer</summary>

**A.** Prometheus only sends alerts to it.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did `amtool` print for `severity=page`?

- A) `page`
- B) `on-call`
- C) `team-chat`
- D) `data-team`

<details><summary>Answer</summary>

**B.** A child route.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where does `severity=ticket` without `team` go?

- A) Nowhere
- B) `data-team`
- C) `team-chat`
- D) `on-call`

<details><summary>Answer</summary>

**C.** The root receiver.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why did the `wrong.yml` test fail?

- A) Invalid YAML
- B) No Prometheus
- C) No labels
- D) `for` was not over yet

<details><summary>Answer</summary>

**D.** The alert was expected too early.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why `group_by`?

- A) One notification per group
- B) To sort metrics
- C) To speed queries
- D) To encrypt

<details><summary>Answer</summary>

**A.** Less noise.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does the inhibit rule of the example do?

- A) Switches Alertmanager off
- B) Mutes a datacenter's alerts when it is down as a whole
- C) Deletes metrics
- D) Raises severity

<details><summary>Answer</summary>

**B.** Consequences are not needed.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to catch a metric that disappeared?

- A) `topk()`
- B) `sum()`
- C) `absent()`
- D) `rate()`

<details><summary>Answer</summary>

**C.** An ordinary expression returns nothing.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens to `for` with a flapping condition?

- A) It accumulates
- B) The alert fires at once
- C) Nothing
- D) The count starts again

<details><summary>Answer</summary>

**D.** It must be continuous.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why `keep_firing_for`?

- A) Not to resolve because of a short break
- B) To wake faster
- C) To store in the TSDB
- D) To repeat the notification

<details><summary>Answer</summary>

**A.** Against flapping.
→ [Expert](expert.en.md)

</details>
