---
title: "Квиз: 13 · Производительность и пул"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 13-performance-and-pooling
part: 3
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 13 · Производительность и пул

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему вставка по одной строке медленная?

- A) `INSERT` блокирует таблицу
- B) на каждую строку — отдельная поездка в базу
- C) ORM создаёт объекты
- D) нет индекса

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `pool_size=2, max_overflow=1`. Сколько запросов идёт одновременно?

<details>
<summary>Ответ</summary>


Три. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Нужна сумма по таблице. Что быстрее всего?

<details>
<summary>Ответ</summary>


`select(func.sum(...))`: строки не покидают базу. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что экономит `yield_per`?

<details>
<summary>Ответ</summary>


Память, а не время. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Сколько `Engine` нужно процессу?

<details>
<summary>Ответ</summary>


Обычно один на базу. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему значение в тексте запроса замедляет работу?

<details>
<summary>Ответ</summary>


Каждый текст новый: кэш компиляции не помогает. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 База перезапустилась, первый запрос упал. Что включить?

<details>
<summary>Ответ</summary>


`pool_pre_ping=True`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Меняет ли длина списка в `IN` ключ кэша?

<details>
<summary>Ответ</summary>


Нет: список разворачивается позже. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 100 запросов в секунду, соединение занято 50 мс. Сколько соединений занято в среднем?

<details>
<summary>Ответ</summary>


Пять: 100 × 0,05. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 После `fork` два процесса получают чужие ответы. Причина?

<details>
<summary>Ответ</summary>


Они делят одно соединение; у каждого должен быть свой пул. → [Экспертная теория](expert.ru.md)


</details>
