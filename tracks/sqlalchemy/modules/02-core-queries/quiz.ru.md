---
title: "Квиз: 02 · Запросы Core"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Квиз: 02 · Запросы Core

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое `product.c.price`?

- A) значение цены
- B) объект столбца
- C) строка SQL
- D) метод

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как задать «цена > 1 и цена < 5»?

- A) `where(c.price > 1 and c.price < 5)`
- B) `where(c.price > 1, c.price < 5)`
- C) `where("1 < price < 5")`
- D) `where(1 < c.price < 5)`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `query.where(...)` без присваивания:

- A) изменит `query`
- B) не изменит: вернётся новый объект
- C) ошибка
- D) выполнит запрос

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 `create_all` при изменившемся описании существующей таблицы:

- A) добавит столбец
- B) ничего не изменит
- C) пересоздаст таблицу
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `where(c.id.in_([]))` вернёт:

- A) все строки
- B) ничего
- C) ошибку SQL
- D) строки с `NULL`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Категории без товаров тоже нужны в отчёте:

- A) `join`
- B) `outerjoin`
- C) `union`
- D) `where`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Чем фильтруют результат `count`?

- A) `where`
- B) `having`
- C) `order_by`
- D) `limit`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Чем `literal_binds` опасен?

<details>
<summary>Ответ</summary>


Значения вставляются в текст SQL; такую строку с пользовательскими данными выполнять нельзя. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Что сделает `update(t).values(name="x")` без `where`?

<details>
<summary>Ответ</summary>


Изменит все строки без предупреждения. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Какие функции вставляют строку в SQL как есть? (несколько ответов)

- A) `text`
- B) `literal_column`
- C) `bindparam`
- D) `func.lower`

<details>
<summary>Ответ</summary>


**A, B.** → [Экспертная теория](expert.ru.md)


</details>
