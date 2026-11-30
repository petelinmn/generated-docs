---
title: "Quiz: file storage"
lang: en
track: system-design
kind: recipe
doc: quiz
slug: file-storage
part: 3
tags: [file-storage,chunking,deduplication,object-storage,sync,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Quiz: file storage

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where do file contents live?

- A) Object storage
- B) A relational table
- C) A queue
- D) A cache

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Who computes the hash of a stored chunk?

<details><summary>Answer</summary>

The server. → [Basics](basics.en.md)

</details>

## 3. 🟡 Chunks or the version commit first?

<details><summary>Answer</summary>

Chunks. → [Advanced](advanced.en.md)

</details>

## 4. 🟡 Two devices commit from base version 3. What happens?

<details><summary>Answer</summary>

One succeeds, the other gets a conflict. → [Advanced](advanced.en.md)

</details>

## 5. 🔴 A byte is added at the start. How many fixed-size chunks change?

- A) One
- B) All
- C) None
- D) The last

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>
