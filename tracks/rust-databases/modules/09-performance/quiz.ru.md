---
title: "Квиз: 09 · Производительность"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 09-performance
part: 3
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 На странице 50 товаров, на каждый — запрос за отзывами. Сколько запросов?

- A) 1
- B) 50
- C) 51
- D) 100

<details>
<summary>Ответ</summary>


**C.** Один за списком и пятьдесят за отзывами. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему вставка в одной транзакции быстрее?

<details>
<summary>Ответ</summary>


Журнал пишется на диск один раз. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что делает `UNNEST($1::text[], $2::int[])`?

<details>
<summary>Ответ</summary>


Превращает массивы в строки таблицы. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что означает `Seq Scan` на большой таблице с избирательным условием?

<details>
<summary>Ответ</summary>


Просмотр всех строк: вероятно, не хватает индекса. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему со вторым планом исчезла сортировка?

<details>
<summary>Ответ</summary>


Индекс уже хранит строки в нужном порядке. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем заменить `OFFSET 190000`?

<details>
<summary>Ответ</summary>


Условием `id > последний`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Процессор базы занят на 100%. Поможет ли увеличить пул?

<details>
<summary>Ответ</summary>


Нет, станет хуже. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Нужны и `COPY`, и `ON CONFLICT`. Как быть?

<details>
<summary>Ответ</summary>


`COPY` во временную таблицу, затем `INSERT … SELECT … ON CONFLICT`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Сохранит ли `= ANY($1)` порядок массива?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему `IN` с разной длиной хуже `ANY`?

<details>
<summary>Ответ</summary>


Каждый текст готовится отдельно и засоряет кэш. → [Экспертная теория](expert.ru.md)


</details>
