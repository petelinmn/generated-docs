---
title: "Quiz: booking"
lang: en
track: system-design
kind: recipe
doc: quiz
slug: ticket-booking
part: 3
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Quiz: booking

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Find the bug: read "free", then record the booking with a separate query.

<details><summary>Answer</summary>

Someone else takes the seat in between. Use one atomic operation. → [Basics](basics.en.md)

</details>

## 2. 🟢 What happens to a hold after its time?

- A) It stays forever
- B) The seat counts as free
- C) A ticket is issued
- D) The venue is deleted

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟡 A write with a stale version

<details><summary>Answer</summary>

It is rejected; re-read and retry. → [Advanced](advanced.en.md)

</details>

## 4. 🟡 Why a waiting room?

<details><summary>Answer</summary>

To admit as many buyers as the system can take, in order. → [Advanced](advanced.en.md)

</details>

## 5. 🔴 Money taken, hold expired. What now?

<details><summary>Answer</summary>

Refund automatically; better still, design to capture after confirming the seat. → [Expert](expert.en.md)

</details>
