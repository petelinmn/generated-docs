---
title: "Quiz: video platform"
lang: en
track: system-design
kind: recipe
doc: quiz
slug: video-platform
part: 3
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Quiz: video platform

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Who delivers video to viewers?

- A) Application servers
- B) A CDN
- C) A database
- D) A queue

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Why is redoing a job safe in the example?

<details><summary>Answer</summary>

Completing an already completed job changes nothing. → [Basics](basics.en.md)

</details>

## 3. 🟡 The buffer is nearly empty and the network fast. What does the example player pick?

<details><summary>Answer</summary>

The lowest quality. → [Advanced](advanced.en.md)

</details>

## 4. 🟡 What is lost with a batched counter if the process dies?

<details><summary>Answer</summary>

Unflushed views. → [Advanced](advanced.en.md)

</details>

## 5. 🔴 A job always fails. What do you do?

<details><summary>Answer</summary>

Cap attempts and move it to dead letters. → [Expert](expert.en.md)

</details>
