---
title: "Квиз: 07 · База данных"
lang: ru
track: fastapi
kind: module
doc: quiz
slug: 07-database
part: 2
tags: [fastapi, sqlalchemy, database-session, transactions, connection-pool]
versions: "FastAPI 0.170, SQLAlchemy 2.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · База данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько движков и сессий нужно приложению?

- A) движок и сессия на запрос
- B) один движок, сессия на запрос
- C) одна сессия на всех
- D) движок на таблицу

<details>
<summary>Ответ</summary>


**B.** Движок хранит пул соединений, сессия — состояние одного запроса. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему `cost` не попал в ответ?

<details>
<summary>Ответ</summary>


Его нет в схеме `TeaOut`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что произойдёт с незафиксированными изменениями?

<details>
<summary>Ответ</summary>


Откатятся при закрытии сессии. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Какой код вернуть при повторе уникального имени?

<details>
<summary>Ответ</summary>


`409 Conflict`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему обработчики с синхронной сессией объявляют через `def`?

<details>
<summary>Ответ</summary>


FastAPI выполнит их в пуле потоков, не блокируя цикл событий. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 `commit` стоит после `yield` и не удался. Что получил клиент?

<details>
<summary>Ответ</summary>


По умолчанию успешный ответ: он уже отправлен. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Обработчик сделал один запрос, а в журнале их 11. Откуда?

<details>
<summary>Ответ</summary>


Схема ответа читала ленивую связь у каждого объекта. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Можно ли передать одну `AsyncSession` в три задачи `gather`?

<details>
<summary>Ответ</summary>


Нет, каждой нужна своя сессия. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Сорок потоков и пул по умолчанию. Что случится при наплыве?

<details>
<summary>Ответ</summary>


Соединений не больше 15; остальные ждут и могут получить `TimeoutError`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Зачем `exclude_unset=True` в `PATCH`?

<details>
<summary>Ответ</summary>


Чтобы изменить только переданные поля. → [Экспертная теория](expert.ru.md)


</details>
