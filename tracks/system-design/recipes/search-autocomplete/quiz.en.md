---
title: "Quiz: autocomplete"
lang: en
track: system-design
kind: recipe
doc: quiz
slug: search-autocomplete
part: 2
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Quiz: autocomplete

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a request cost in a trie with ready tops?

- A) Depends on the number of phrases
- B) On the prefix length
- C) On the number of users
- D) On the log size

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What do you pay for a ready top?

<details><summary>Answer</summary>

Memory and build time. → [Basics](basics.en.md)

</details>

## 3. 🟡 How do you update without disturbing reads?

<details><summary>Answer</summary>

Build a new index and swap the reference. → [Advanced](advanced.en.md)

</details>

## 4. 🔴 The build broke. What does the user see?

<details><summary>Answer</summary>

The previous suggestions; alert on index age. → [Expert](expert.en.md)

</details>
