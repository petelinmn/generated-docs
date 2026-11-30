---
title: "Quiz: payment system"
lang: en
track: system-design
kind: recipe
doc: quiz
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Quiz: payment system

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which type holds money?

- A) `double`
- B) integer minor units
- C) `float`
- D) a formatted string

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 The same idempotency key with another amount is

<details><summary>Answer</summary>

A client error: the request is refused. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you correct a wrong posting?

<details><summary>Answer</summary>

With a reversing operation, not an edit. → [Basics](basics.en.md)

</details>

## 4. 🟡 The provider did not answer in time. State?

- A) Failed
- B) Succeeded
- C) Unknown
- D) Delete the payment

<details><summary>Answer</summary>

**C.** → [Advanced](advanced.en.md)

</details>

## 5. 🔴 Why reconcile?

<details><summary>Answer</summary>

To find mismatches the online mechanisms missed. → [Expert](expert.en.md)

</details>
