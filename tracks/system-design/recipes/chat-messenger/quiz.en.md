---
title: "Quiz: messenger"
lang: en
track: system-design
kind: recipe
doc: quiz
slug: chat-messenger
part: 3
tags: [chat,websocket,ordering,presence,idempotency,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Quiz: messenger

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where is a single order needed?

- A) System-wide
- B) Within a chat
- C) Within a device
- D) Nowhere

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Why `clientId`?

<details><summary>Answer</summary>

So a resend creates no duplicate. → [Basics](basics.en.md)

</details>

## 3. 🟡 Store or deliver first?

<details><summary>Answer</summary>

Store. → [Advanced](advanced.en.md)

</details>

## 4. 🟡 Marks "read up to 5" and then "up to 3" arrive. Result?

- A) 3
- B) 5
- C) 8
- D) Error

<details><summary>Answer</summary>

**B.** A watermark only grows. → [Advanced](advanced.en.md)

</details>

## 5. 🔴 The client got messages 1 and 3. What next?

<details><summary>Answer</summary>

Show 1, hold 3 and request everything after 1. → [Expert](expert.en.md)

</details>
