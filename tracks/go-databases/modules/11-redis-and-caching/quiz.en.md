---
title: "Quiz: 11 · Redis and caching"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 11-redis-and-caching
part: 3
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · Redis and caching

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `Get` returned `redis.Nil`. What do you do?

- A) return 500
- B) repeat the request
- C) read from the database and write into the cache
- D) restart the client

<details>
<summary>Answer</summary>


**C.** This is an ordinary miss. → [Basics](basics.en.md)


</details>

## 2. 🟢 A price has changed. In which order do you act?

<details>
<summary>Answer</summary>


The database, then delete the key. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why have a lifetime if a key is deleted on a change?

<details>
<summary>Answer</summary>


It limits the damage if the deletion failed or was forgotten. → [Basics](basics.en.md)


</details>

## 4. 🟢 Can the last pack be sold by the stock from a cache?

<details>
<summary>Answer</summary>


No: it may be outdated, the database decides. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why put a version into the name of a key?

<details>
<summary>Answer</summary>


A new program does not read old records of another format. → [Basics](basics.en.md)


</details>

## 6. 🟡 Every five minutes the database gets a burst of equal queries. What is it?

<details>
<summary>Answer</summary>


A stampede on key expiry; `singleflight`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Redis is unavailable, a page opens for 5 seconds. What do you fix?

<details>
<summary>Answer</summary>


Short `DialTimeout` and `ReadTimeout`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Does `Pipelined` protect from someone else's commands between yours?

<details>
<summary>Answer</summary>


No, `TxPipelined` or Lua is for that. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What is a random value in a lock for?

<details>
<summary>Answer</summary>


So as not to delete a lock that another copy has already taken. → [Expert](expert.en.md)


</details>

## 10. 🔴 Bots request numbers that do not exist. The cache does not help. Why?

<details>
<summary>Answer</summary>


Absence is not cached; save it for a short time. → [Expert](expert.en.md)


</details>
