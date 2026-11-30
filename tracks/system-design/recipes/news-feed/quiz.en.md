---
title: "Quiz: news feed"
lang: en
track: system-design
kind: recipe
doc: quiz
slug: news-feed
part: 2
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Quiz: news feed

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where do you start a design?

- A) Choosing a database
- B) Requirements
- C) A queue
- D) A class diagram

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 What is expensive under push?

- A) Reading
- B) A popular author's post
- C) Following
- D) Deleting a reader's account

<details><summary>Answer</summary>

**B.** One write per follower. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does a new follower see under pure push without backfill?

<details><summary>Answer</summary>

Only posts made after following. → [Basics](basics.en.md)

</details>

## 4. 🟡 Why a hybrid?

<details><summary>Answer</summary>

To avoid millions of writes per celebrity post without slowing ordinary reads. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Why does `Read` remove duplicates by `Id`?

<details><summary>Answer</summary>

An author may have become a celebrity after some posts were fanned out. → [Advanced](advanced.en.md)

</details>

## 6. 🔴 The inbox cache is lost. What now?

<details><summary>Answer</summary>

Pull temporarily and rebuild inboxes from the source of truth. → [Expert](expert.en.md)

</details>
