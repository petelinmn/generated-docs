---
title: "Проектирование схемы и DDL"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 03-data-modeling-ddl
part: 1
levels: [1, 2, 3, 4]
tags: [ddl, data-types, primary-key, foreign-key, constraints, normalization]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Проектирование схемы и DDL

🌐 **Русский** · [English](overview.en.md)

## Коротко

DDL описывает структуру базы: таблицы, столбцы, типы и ограничения. Ограничения — это правила, которые сервер проверяет при любой записи, поэтому корректность данных не зависит от того, какая программа их пишет. Проектирование схемы — это выбор типов, ключей и связей, а затем их безопасное изменение, когда в таблицах уже есть данные и с ними работает приложение.

## Ключевые идеи

- Тип выбирают по смыслу: деньги — `numeric`, момент времени — `timestamptz`.
- Первичный ключ идентифицирует строку, внешний гарантирует существование родителя.
- `NOT NULL`, `UNIQUE`, `CHECK` защищают данные в любом пути записи.
- `CHECK` и `UNIQUE` по-особому относятся к `NULL`.
- Индекс на внешнем ключе сам не появляется.
- Нормализация убирает повтор фактов.
- Изменения делают миграциями: расширить, перенести, сузить.

## Минимальный пример

```sql
CREATE TABLE customers (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE
);

CREATE TABLE orders (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    amount numeric(12,2) NOT NULL CHECK (amount >= 0)
);
```

## Когда применять

- ✅ Объявляйте правило в схеме, если оно должно выполняться всегда.
- ❌ Не переносите в `CHECK` бизнес-логику, зависящую от других строк или внешних сервисов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | типы, таблицы, ключи, ограничения |
| [2. Продвинутая теория](advanced.ru.md) | нормализация, ON DELETE, generated columns, enum, миграции |
| [3. Экспертная теория](expert.ru.md) | каталог, отложенные и exclusion-ограничения, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn postgresql 03-data-modeling-ddl level 5` |
| 6. Тесты | ещё не создан — `/learn postgresql 03-data-modeling-ddl level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [02 · SQL-запросы](../02-sql-queries/overview.ru.md).
- Дальше: [04 · Соединения и подзапросы](../04-joins-and-subqueries/overview.ru.md).
- [System design: выбор хранилища](../../../system-design/modules/04-data-storage/overview.ru.md)
- [Идентичность элементов списка в React](../../../react/modules/04-lists-and-keys/overview.ru.md)
- [Секционирование PostgreSQL](../10-partitioning/overview.ru.md)
- [Рецепт: миграции схемы](../../recipes/schema-migrations/overview.ru.md)
- [Проект: сервис склада](../../projects/inventory-service/overview.ru.md)
- [SQL Server: моделирование и DDL](../../../mssql/modules/03-data-modeling-ddl/overview.ru.md)
- Типы и схема в колоночной СУБД: [Типы данных и схема](../../../clickhouse/modules/02-data-types-and-schema/overview.ru.md)

## Источники

- [PostgreSQL 17: data types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: table basics](https://www.postgresql.org/docs/17/ddl-basics.html)
