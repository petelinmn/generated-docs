---
title: "Квиз: 05 · Diesel"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 05-diesel
part: 2
tags: [rust, diesel, orm, query-builder, postgresql]
versions: "Rust 1.101, Diesel 2.4, diesel-async 0.10, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 05 · Diesel

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `table!`?

- A) создаёт таблицу в базе
- B) описывает таблицу компилятору
- C) выполняет миграцию
- D) загружает строки

<details>
<summary>Ответ</summary>


**B.** Таблицу создают миграции. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Чем `Insertable` отличается от `Queryable`?

<details>
<summary>Ответ</summary>


Первая структура для вставки, вторая для чтения. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как увидеть SQL, не выполняя запрос?

<details>
<summary>Ответ</summary>


`diesel::debug_query`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что вернёт `first` на пустой выборке?

<details>
<summary>Ответ</summary>


Ошибку `NotFound`; с `optional()` — `None`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Какой тип Rust у колонки `Nullable<Text>`?

<details>
<summary>Ответ</summary>


`Option<String>`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Сколько запросов сделает `belonging_to` для 100 товаров?

<details>
<summary>Ответ</summary>


Один. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему сумма после `left_join` — `Option`?

<details>
<summary>Ответ</summary>


У товара может не быть заказов. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Зачем ошибке транзакции `From<diesel::result::Error>`?

<details>
<summary>Ответ</summary>


`BEGIN` и `COMMIT` тоже могут завершиться ошибкой. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Поле в `AsChangeset` равно `None`. Что станет с колонкой?

<details>
<summary>Ответ</summary>


Она не изменится. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем рискован `Queryable` без `Selectable`?

<details>
<summary>Ответ</summary>


Поля сопоставляются по порядку. → [Экспертная теория](expert.ru.md)


</details>
