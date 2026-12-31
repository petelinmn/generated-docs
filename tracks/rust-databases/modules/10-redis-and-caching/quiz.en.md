---
title: "Quiz: 10 · Redis and caching"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 10-redis-and-caching
part: 3
tags: [rust, redis, caching, cache-invalidation, distributed-lock]
versions: "Rust 1.101, redis 1.8, SQLx 0.9"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · Redis and caching

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What happens on a miss in the cache-aside scheme?

- A) an error is returned
- B) the data is taken from the database and put into the cache
- C) Redis itself goes to the database
- D) the request is repeated

<details>
<summary>Answer</summary>


**B.** The program does it. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why `set_ex` instead of `set`?

<details>
<summary>Answer</summary>


So that the entry disappears by itself. → [Basics](basics.en.md)


</details>

## 3. 🟢 What comes first: changing the database or deleting the key?

<details>
<summary>Answer</summary>


Changing and committing the database. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is the version in a key name for?

<details>
<summary>Answer</summary>


A new data format does not collide with old copies. → [Basics](basics.en.md)


</details>

## 5. 🟢 When is a cache not needed?

<details>
<summary>Answer</summary>


The query is fast, or the data changes more often than it is read. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `pipe()` save?

<details>
<summary>Answer</summary>


Network exchanges. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why a random addition to the lifetime?

<details>
<summary>Answer</summary>


So that keys do not expire at the same time. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Redis does not answer. What to show the user?

<details>
<summary>Answer</summary>


The ordinary page with data from the database. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why does a lock in Redis not protect money?

<details>
<summary>Answer</summary>


The lifetime may end while the owner is frozen, and a second one starts the work. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is dangerous about `BLPOP` on a shared connection?

<details>
<summary>Answer</summary>


It stops the commands of all other tasks. → [Expert](expert.en.md)


</details>
