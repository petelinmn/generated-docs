---
title: "Quiz: 12 · Asynchrony and background tasks"
lang: en
track: django
kind: module
doc: quiz
slug: 12-async-and-tasks
part: 3
tags: [django, asgi, async-await, background-tasks, message-queue]
versions: "Django 6.1, django-tasks-db 0.13; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 12 · Asynchrony and background tasks

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `async def` speed up?

- A) a complex computation
- B) three simultaneous network calls
- C) one database query
- D) a template

<details>
<summary>Answer</summary>


**B.** Asynchrony helps where there is waiting. → [Basics](basics.en.md)


</details>

## 2. 🟢 How to count orders in an asynchronous view?

<details>
<summary>Answer</summary>


`await Order.objects.acount()`. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `enqueue` do?

<details>
<summary>Answer</summary>


Puts a task into the queue and returns a record of the result. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is the number of an order passed to a task?

<details>
<summary>Answer</summary>


Arguments are stored in JSON, and fresh data is needed. → [Basics](basics.en.md)


</details>

## 5. 🟢 Is `ImmediateBackend` suitable for a production server?

<details>
<summary>Answer</summary>


No: it runs the task at once, and the customer waits. → [Basics](basics.en.md)


</details>

## 6. 🟡 Who runs the tasks of `django-tasks-db`?

<details>
<summary>Answer</summary>


A separate process, `db_worker`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What happens to a task in `on_commit` if the transaction is rolled back?

<details>
<summary>Answer</summary>


It does not get into the queue. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What happens with `Order.objects.count()` in `async def`?

<details>
<summary>Answer</summary>


`SynchronousOnlyOperation`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Does `asyncio.gather` work in a view under WSGI?

<details>
<summary>Answer</summary>


Yes, inside one request, but the server thread is busy. → [Expert](expert.en.md)


</details>

## 10. 🔴 A required parameter was added to a task. What breaks?

<details>
<summary>Answer</summary>


Old records in the queue: they do not have this argument. → [Expert](expert.en.md)


</details>
