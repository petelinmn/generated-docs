---
title: "Реляционная модель: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Реляционная модель: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## NOT IN и NULL: классическая ловушка

`x NOT IN (…, NULL)` никогда не бывает истинным: сравнение с `NULL` даёт неизвестность для каждой строки.

```sql
SELECT count(*) FROM customers WHERE city NOT IN ('Riga', NULL);
```

```text
 count
-------
     0
(1 row)
```

```sql
SELECT count(*) FROM customers WHERE city NOT IN ('Riga');
```

```text
 count
-------
     1
(1 row)
```

Со списком, содержащим `NULL`, результат — 0 строк, без `NULL` — 1 (Anna в Riga исключена, Boris в Tallinn остался, Clara с `NULL` отброшена). Для подзапросов используйте `NOT EXISTS` ([подзапросы](../07-subqueries-and-cte/overview.ru.md)).

## Ключи: естественные и суррогатные

Естественный ключ приходит из предметной области (ISBN, код страны), суррогатный — искусственный (`identity`, UUID). Суррогатный проще и стабилен при смене бизнес-правил; естественные данные всё равно защищают `UNIQUE`.

## Составные ключи и ссылки

Ключ может состоять из нескольких столбцов (например, `(order_id, line_no)`); внешний ключ ссылается на весь набор. Ссылку можно настроить действием при удалении: `ON DELETE CASCADE`, `SET NULL`, `RESTRICT` ([схема](../06-ddl-and-constraints/overview.ru.md)).

## NULL в агрегатах и выражениях

`NULL` в арифметике даёт `NULL`; агрегаты (`sum`, `avg`) пропускают `NULL`, а `count(*)` считает строки, `count(col)` — только непустые. `COALESCE(x, 0)` подставляет значение по умолчанию.

## Нормальные формы

1НФ — атомарные значения (без списков в ячейке); 2НФ — нет зависимости от части составного ключа; 3НФ — нет зависимости неключевых атрибутов друг от друга. Нарушение приводит к аномалиям вставки, обновления и удаления.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Comparison Functions and Operators](https://www.postgresql.org/docs/17/functions-comparison.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [E. F. Codd, A Relational Model of Data for Large Shared Data Banks (1970)](https://dl.acm.org/doi/10.1145/362384.362685)
