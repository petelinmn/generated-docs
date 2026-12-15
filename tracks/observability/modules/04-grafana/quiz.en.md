---
title: "Quiz: Grafana"
lang: en
track: observability
kind: module
doc: quiz
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Quiz: Grafana

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does Grafana store?

- A) Metrics
- B) Dashboards, users, settings; the data stays in the sources
- C) Logs
- D) Traces

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a data source for?

<details><summary>Answer</summary>

A connection from Grafana to a store (Prometheus, Loki and others) from which panels take data.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `access: proxy` mean?

- A) Requests come from the browser
- B) The Grafana server performs the requests
- C) The source is off
- D) Read-only access

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which panel shows one number?

<details><summary>Answer</summary>

`stat`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What are dashboard variables for?

- A) Passwords
- B) So one dashboard works for different values (service, environment)
- C) Encryption
- D) Export

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How does the `service` variable get into a query?

<details><summary>Answer</summary>

By substituting `$service` into the panel's expression.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is provisioning?

- A) Backup
- B) Describing sources and dashboards with files that Grafana reads
- C) Encryption
- D) Upgrading

<details><summary>Answer</summary>

**B.**
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you connect CI to the API safely?

<details><summary>Answer</summary>

A service account with a minimal role and a token.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does the API return without credentials?

<details><summary>Answer</summary>

`401`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What unit does `percentunit` set?

<details><summary>Answer</summary>

Fractions: 0.1 is shown as 10%.
→ [Basics](basics.en.md)

</details>

## 11. 🔴 Why can't a provisioned dashboard be deleted through the API?

- A) It is a bug
- B) The file is the source of truth
- C) A different role is needed
- D) It is encrypted

<details><summary>Answer</summary>

**B.**
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why bind a dashboard to a source's `uid` rather than its name?

<details><summary>Answer</summary>

A name can change, a `uid` is stable; renaming does not break dashboards.
→ [Expert](expert.en.md)

</details>

## 13. 🔴 Why is a dashboard with 30 panels refreshing every 5 seconds dangerous?

<details><summary>Answer</summary>

Every refresh is queries to Prometheus; the load is multiplied by the number of viewers. Recording rules and a sensible `refresh` help.
→ [Expert](expert.en.md)

</details>
