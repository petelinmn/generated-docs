---
title: "Quiz: ride hailing"
lang: en
track: system-design
kind: recipe
doc: quiz
slug: ride-hailing
part: 3
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Quiz: ride hailing

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the main load?

- A) Orders
- B) Position updates
- C) Sign-ups
- D) Reports

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Why look at neighbouring cells?

<details><summary>Answer</summary>

A driver across the border may be closer. → [Basics](basics.en.md)

</details>

## 3. 🟡 A driver did not answer an offer. What next?

<details><summary>Answer</summary>

It expires and the order goes to the next one. → [Advanced](advanced.en.md)

</details>

## 4. 🔴 Must current positions be stored durably?

<details><summary>Answer</summary>

No: they arrive again within a few intervals. → [Expert](expert.en.md)

</details>
