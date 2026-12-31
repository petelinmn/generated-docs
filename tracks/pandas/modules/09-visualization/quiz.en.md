---
title: "Quiz: 09 · Visualization"
lang: en
track: pandas
kind: module
doc: quiz
slug: 09-visualization
part: 2
tags: [pandas, matplotlib, data-visualization, charts]
versions: "Matplotlib 3.11, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Visualization

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The revenue of eight kinds must be compared. What do you choose?

- A) a pie chart
- B) sorted bars
- C) a line through the kinds
- D) bars of eight colours in alphabetical order

<details>
<summary>Answer</summary>


**B.** A line (C) promises a transition between kinds, slices of a pie (A) are hard to compare. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why does the axis of bars start at zero?

<details>
<summary>Answer</summary>


The value is conveyed by the length of a bar. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is better in a title?

<details>
<summary>Answer</summary>


The conclusion: "Riga overtook Porto in April". → [Basics](basics.en.md)


</details>

## 4. 🟢 What is `Axes`?

<details>
<summary>Answer</summary>


One drawing with axes on a `Figure` sheet. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why draw daily values in grey next to the average?

<details>
<summary>Answer</summary>


Both the trend and the spread are visible. → [Basics](basics.en.md)


</details>

## 6. 🟡 There are ten series. How do you show them?

<details>
<summary>Answer</summary>


Small drawings with a common scale, one is highlighted on each. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why not a rainbow for a heat map?

<details>
<summary>Answer</summary>


It draws borders that are not in the data. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The average check is 17 euros, but almost nobody pays that. Which chart shows it?

<details>
<summary>Answer</summary>


A histogram. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 A server builds charts and eats memory. The reason?

<details>
<summary>Answer</summary>


`pyplot` figures are not closed; create a `Figure` directly. → [Expert](expert.en.md)


</details>

## 10. 🔴 An SVG with a cloud of dots takes 5 MB. What do you do?

<details>
<summary>Answer</summary>


`rasterized=True` for the dots. → [Expert](expert.en.md)


</details>
