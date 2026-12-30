---
title: "Quiz: Governance and cost"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 11-governance-and-cost
part: 3
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Quiz: Governance and cost

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Who answers for the meaning of a dataset?

- A) anyone who reads it
- B) an assigned owner
- C) the server administrator
- D) nobody

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is least privilege?

<details><summary>Answer</summary>

Access only to the necessary.

</details>

## 3. 🟢 What does a one-day query read from daily partitions?

<details><summary>Answer</summary>

Only that partition.

</details>

## 4. 🟢 What is a catalog?

<details><summary>Answer</summary>

A description of datasets.

</details>

## 5. 🟡 Why does a SHA-256 of an address not protect?

<details><summary>Answer</summary>

The address can be guessed and checked.

</details>

## 6. 🟡 Is data anonymous after HMAC?

<details><summary>Answer</summary>

No: it is pseudonymization.

</details>

## 7. 🟡 Find the mistake: a copy of the production database in a test environment

<details><summary>Answer</summary>

Personal data under weaker protection.

</details>

## 8. 🟡 The bill doubled. Where to start?

<details><summary>Answer</summary>

Measure which queries and tables make it.

</details>

## 9. 🔴 Why does removing names not give anonymity?

<details><summary>Answer</summary>

A combination of traits points to a person.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design access to customer data

<details><summary>Key points of a good answer</summary>

- layers with different rights;
- roles;
- pseudonyms for analysts;
- audit and review.

</details>
