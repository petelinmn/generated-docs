---
title: "Quiz: 09 · Middleware, signals, cache"
lang: en
track: django
kind: module
doc: quiz
slug: 09-middleware-signals-cache
part: 2
tags: [django, middleware, signals, caching, cache-invalidation]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Middleware, signals, cache

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which middleware sees the response last?

- A) the last in the list
- B) the first in the list
- C) any
- D) none

<details>
<summary>Answer</summary>


**B.** The wrappers are nested: the outer one sees the request first and the response last. → [Basics](basics.en.md)


</details>

## 2. 🟢 When does `get_or_set` call the function?

<details>
<summary>Answer</summary>


Only on a miss. → [Basics](basics.en.md)


</details>

## 3. 🟢 The price was changed in the database. What does the cache show?

<details>
<summary>Answer</summary>


The old one until the key is dropped or its lifetime ends. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is `list(...)` put into a cache and not a QuerySet?

<details>
<summary>Answer</summary>


To store ready data explicitly; a lazy object has not read anything yet. → [Basics](basics.en.md)


</details>

## 5. 🟢 Can a cache decide whether goods are in stock?

<details>
<summary>Answer</summary>


No: it may be stale, the database decides. → [Basics](basics.en.md)


</details>

## 6. 🟡 Does `update()` send the `post_save` signal?

<details>
<summary>Answer</summary>


No. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why `Vary: X-Currency`?

<details>
<summary>Answer</summary>


So that versions for different values of the header are kept separately. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does a 304 response save?

<details>
<summary>Answer</summary>


Sending the body and not all the work of the server. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Does a `try/except` around `get_response` catch an error of a view?

<details>
<summary>Answer</summary>


No, a 500 response is returned; `process_exception` is needed. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is dangerous about `cache.clear()` in a shared Redis?

<details>
<summary>Answer</summary>


It removes all keys of the database, including someone else's. → [Expert](expert.en.md)


</details>
