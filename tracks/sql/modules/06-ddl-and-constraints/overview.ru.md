---
title: "DDL и ограничения"
lang: ru
track: sql
kind: module
doc: overview
slug: 06-ddl-and-constraints
part: 1
levels: [1, 2, 3, 4]
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# DDL и ограничения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Схема — это договор между данными и приложением. `CREATE TABLE` задаёт столбцы и типы, а ограничения (`PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `CHECK`, `NOT NULL`) заставляют базу отвергать неверные данные независимо от того, какой код пишет в неё. Правильно выбранные типы и ограничения избавляют от целого класса ошибок.

## Ключевые идеи

- Тип столбца — первая линия защиты: `numeric` для денег, `timestamptz` для моментов.
- `PRIMARY KEY` — идентичность строки; `UNIQUE` допускает несколько `NULL`.
- `FOREIGN KEY` хранит ссылочную целостность, `ON DELETE` выбирает поведение.
- `CHECK` с условием `NULL` проходит: проверка не срабатывает.
- `ALTER TABLE` меняет схему; на больших таблицах важна блокировка.
- `NOT VALID` + `VALIDATE` — безопасное добавление ограничений.
- Метаданные читаются из `information_schema` и `pg_catalog`.

## Минимальный пример

```sql
INSERT INTO books (author_id, title, pages) VALUES (1,'Bad',0);
```

```text
ERROR:  new row for relation "books" violates check constraint "books_pages_check"
```

## Когда применять, а когда нет

- ✅ Любая постоянная таблица: ограничения выражают инварианты данных.
- ✅ Когда несколько приложений пишут в одну базу.
- ❌ Полагаться только на проверки в приложении.
- ❌ `float` для денег, `timestamp` без зоны для моментов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | Типы, `CREATE`/`ALTER`/`DROP` |
| [2. Продвинутая](advanced.ru.md) | `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `CHECK`, `NOT NULL` |
| [3. Экспертная](expert.ru.md) | identity, generated, exclusion, отложенные ограничения, `NOT VALID` |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: изменение данных](../05-data-modification/overview.ru.md)
- [Следующий модуль: подзапросы и CTE](../07-subqueries-and-cte/overview.ru.md)
- [Реляционная модель](../01-relational-model/overview.ru.md)
- [Проектирование схемы](../13-schema-design/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Oracle: таблицы и типы данных](../../../oracle/modules/02-tables-and-data-types/overview.ru.md)
