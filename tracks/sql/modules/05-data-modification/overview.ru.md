---
title: "Изменение данных"
lang: ru
track: sql
kind: module
doc: overview
slug: 05-data-modification
part: 1
levels: [1, 2, 3, 4]
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Изменение данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

`INSERT`, `UPDATE`, `DELETE` меняют данные; `RETURNING` возвращает затронутые строки; `INSERT ... ON CONFLICT` и `MERGE` выражают «вставить или обновить». Каждая команда атомарна, а группа команд в транзакции откатывается целиком. Опасные места: `UPDATE`/`DELETE` без `WHERE`, пропуски в identity-последовательностях и гонки при «проверить, потом вставить».

## Ключевые идеи

- `INSERT` добавляет одну или много строк, умолчания берутся из `DEFAULT`.
- `UPDATE ... SET ... WHERE` и `DELETE ... WHERE`: без `WHERE` затрагиваются все строки.
- `RETURNING` отдаёт значения затронутых строк (в том числе сгенерированные `id`).
- `ON CONFLICT` — атомарный upsert по уникальному ограничению.
- `MERGE` сопоставляет источник с целью и выбирает действие для каждой строки.
- `UPDATE ... FROM` и `DELETE ... USING` меняют данные по другой таблице.
- Транзакция даёт «всё или ничего»: `BEGIN ... ROLLBACK`.

## Минимальный пример

```sql
INSERT INTO items (sku, title, price) VALUES ('D4','Cable',3.00) RETURNING *;
```

```text
 id | sku | title | qty | price | updated_at
----+-----+-------+-----+-------+------------
  4 | D4  | Cable |   0 |  3.00 |
(1 row)
```

## Когда применять, а когда нет

- ✅ Любая запись в базу: пакетные загрузки, синхронизация, счётчики.
- ✅ Идемпотентная загрузка через `ON CONFLICT`/`MERGE`.
- ❌ «Сначала `SELECT`, потом `INSERT`» вместо `ON CONFLICT`: гонка.
- ❌ `UPDATE` без `WHERE` вне транзакции.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `INSERT`, `UPDATE`, `DELETE`, `RETURNING` |
| [2. Продвинутая](advanced.ru.md) | `ON CONFLICT`, `MERGE`, `UPDATE FROM`, `DELETE USING` |
| [3. Экспертная](expert.ru.md) | identity, транзакции, `TRUNCATE`, подвохи |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: агрегация](../04-aggregation/overview.ru.md)
- [Следующий модуль: схема и ограничения](../06-ddl-and-constraints/overview.ru.md)
- [Транзакции и изоляция](../12-transactions-and-isolation/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [PL/SQL: SQL внутри PL/SQL](../../../plsql/modules/02-sql-in-plsql/overview.ru.md)
