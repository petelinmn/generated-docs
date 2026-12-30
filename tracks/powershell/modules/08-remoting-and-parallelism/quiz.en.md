---
title: "Quiz: Remoting and parallelism"
lang: en
track: powershell
kind: module
doc: quiz
slug: 08-remoting-and-parallelism
part: 3
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Quiz: Remoting and parallelism

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 About how long did three pauses take in parallel?

<details><summary>Answer</summary>

1 s.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What came out without `$using:`?

<details><summary>Answer</summary>

Empty brackets.

</details>

## 3. 🟢 How to get a job result?

<details><summary>Answer</summary>

`Receive-Job`.

</details>

## 4. 🟢 What is splatting?

<details><summary>Answer</summary>

Parameters as a table.

</details>

## 5. 🟡 How many items in the dictionary?

<details><summary>Answer</summary>

50.

</details>

## 6. 🟡 Why were results sorted?

<details><summary>Answer</summary>

Order is not guaranteed.

</details>

## 7. 🟡 Which collection to share?

<details><summary>Answer</summary>

A thread-safe one.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: `$result +=` inside `-Parallel`

<details><summary>Answer</summary>

A variable of another runspace.

</details>

## 9. 🔴 Why does a remote object have no methods?

<details><summary>Answer</summary>

Deserialisation.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design polling 200 servers

<details><summary>Answer</summary>

A limit, a timeout, errors as objects, a report.

</details>
