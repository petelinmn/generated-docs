---
title: "Квиз: SQL-запросы"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 02-sql-queries
part: 1
tags: [sql, select, where, having, null, aggregates]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: SQL-запросы

🌐 **Русский** · [English](quiz.en.md)

> Таблица `orders` — из [базовой теории](basics.ru.md). 🟢 базовая · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как найти строки без суммы?

- A) `amount = NULL`
- B) `amount IS NULL`
- C) `amount == NULL`

<details><summary>Ответ</summary>

**B.** Сравнение с `NULL` неизвестно и строк не даёт; `==` в SQL нет.

</details>

## 2. 🟢 Что гарантирует порядок строк?

- A) Порядок вставки
- B) Первичный ключ
- C) `ORDER BY`

<details><summary>Ответ</summary>

**C.**

</details>

## 3. 🟢 Что даст `count(amount)` по всей таблице?

- A) 6
- B) 5
- C) 255

<details><summary>Ответ</summary>

**B.** `NULL` пропускается; 6 дал бы `count(*)`, 255 — `sum`.

</details>

## 4. 🟢 Где фильтруют по `sum(amount)`?

- A) `WHERE`
- B) `HAVING`
- C) `ORDER BY`

<details><summary>Ответ</summary>

**B.**

</details>

## 5. 🟡 Что вернёт запрос?

```sql
SELECT 1 NOT IN (2, NULL);
```

- A) true
- B) false
- C) NULL

<details><summary>Ответ</summary>

**C.** Неизвестно, не равна ли единица значению `NULL`.

</details>

## 6. 🟡 Какая строка будет первой при `ORDER BY amount DESC, id`?

- A) id 5
- B) id 4
- C) id 3

<details><summary>Ответ</summary>

**B.** `NULL` при убывании стоит в начале.

</details>

## 7. 🟡 Какие операции убирают повторы? (несколько)

- A) `UNION`
- B) `UNION ALL`
- C) `EXCEPT`
- D) `INTERSECT`

<details><summary>Ответ</summary>

**A, C, D.** Повторы сохраняют только варианты с `ALL`.

</details>

## 8. 🟡 Найдите ошибку

```sql
SELECT customer, amount*2 AS d FROM orders WHERE d > 50;
```

<details><summary>Ответ</summary>

`WHERE` не видит псевдоним: `WHERE amount*2 > 50`.

</details>

## 9. 🟡 Значения 90, 90, 40: что даст `rank()` по убыванию?

- A) 1, 1, 2
- B) 1, 2, 3
- C) 1, 1, 3

<details><summary>Ответ</summary>

**C.** A — это `dense_rank`, B — `row_number`.

</details>

## 10. 🔴 Что даст `sum(amount) OVER (ORDER BY amount)` для заказа 5?

- A) 165
- B) 255
- C) 90

<details><summary>Ответ</summary>

**B.** Рамка по умолчанию включает равную строку 6.

</details>

## 11. 🔴 Что вернёт запрос?

```sql
SELECT sum(amount), count(*) FROM orders WHERE false;
```

<details><summary>Ответ</summary>

`NULL`, `0`.

</details>

## 12. 🔴 Открытый вопрос: когда keyset-пагинация не подходит?

<details><summary>Ответ</summary>

Когда нужен прыжок на произвольный номер страницы или у сортировки нет однозначного ключа.

</details>
