---
title: "Quiz: notification service"
lang: en
track: system-design
kind: recipe
doc: quiz
slug: notification-service
part: 2
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Quiz: notification service

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What status does intake return?

- A) 200
- B) 202
- C) 204
- D) 302

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What protects against a client resending?

<details><summary>Answer</summary>

An idempotency key. → [Basics](basics.en.md)

</details>

## 3. 🟡 What do you retry?

- A) All errors
- B) Transient ones only
- C) Bad addresses only
- D) Nothing

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 4. 🟡 Find the problem: one queue for login codes and campaigns.

<details><summary>Answer</summary>

Codes wait behind millions of mails. Split the queues. → [Advanced](advanced.en.md)

</details>

## 5. 🔴 The provider accepted, the reply was lost. What now?

<details><summary>Answer</summary>

The outcome is unknown: retry with the same key if supported, otherwise choose between a duplicate and a loss. → [Expert](expert.en.md)

</details>
