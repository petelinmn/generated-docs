---
title: "Квиз: 12 · Асинхронность и фоновые задачи"
lang: ru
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

# Квиз: 12 · Асинхронность и фоновые задачи

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что ускорит `async def`?

- A) сложный расчёт
- B) три одновременных сетевых вызова
- C) один запрос к базе
- D) шаблон

<details>
<summary>Ответ</summary>


**B.** Асинхронность помогает там, где ждут. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как посчитать заказы в асинхронном представлении?

<details>
<summary>Ответ</summary>


`await Order.objects.acount()`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что делает `enqueue`?

<details>
<summary>Ответ</summary>


Ставит задачу в очередь и возвращает запись о результате. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему в задачу передают номер заказа?

<details>
<summary>Ответ</summary>


Аргументы хранятся в JSON, а данные нужны свежие. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Годится ли `ImmediateBackend` для рабочего сервера?

<details>
<summary>Ответ</summary>


Нет: он выполняет задачу сразу, и покупатель ждёт. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Кто выполняет задачи `django-tasks-db`?

<details>
<summary>Ответ</summary>


Отдельный процесс `db_worker`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что будет с задачей в `on_commit`, если транзакция откатится?

<details>
<summary>Ответ</summary>


Она не попадёт в очередь. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что случится при `Order.objects.count()` в `async def`?

<details>
<summary>Ответ</summary>


`SynchronousOnlyOperation`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Работает ли `asyncio.gather` в представлении под WSGI?

<details>
<summary>Ответ</summary>


Да, внутри одного запроса, но поток сервера занят. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 К задаче добавили обязательный параметр. Что сломается?

<details>
<summary>Ответ</summary>


Старые записи в очереди: у них нет этого аргумента. → [Экспертная теория](expert.ru.md)


</details>
