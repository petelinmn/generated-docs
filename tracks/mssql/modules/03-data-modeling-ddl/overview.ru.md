---
title: "Моделирование данных и DDL"
lang: ru
track: mssql
kind: module
doc: overview
slug: 03-data-modeling-ddl
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Моделирование данных и DDL

🌐 **Русский** · [English](overview.en.md)

## Коротко

Схема задаёт типы и правила, которые база соблюдает сама: ключи, ограничения, значения по умолчанию.

## Ключевые идеи

- `decimal` для денег, `nvarchar` для Unicode.
- Именованные ограничения.
- Первичный ключ по умолчанию кластерный; внешний ключ без индекса.
- `UNIQUE` допускает один `NULL`.
- DDL транзакционен.

## Минимальный пример

```sql
CREATE TABLE accounts (
    id int IDENTITY PRIMARY KEY,
    balance decimal(12,2) NOT NULL CONSTRAINT ck_balance CHECK (balance >= 0)
);
```

## Когда применять, а когда нет

- ✅ Правила, которые всегда должны выполняться, — в базе.
- ❌ Сложная бизнес-логика в ограничениях и триггерах.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | типы, ключи, ограничения |
| [2. Продвинутая теория](advanced.ru.md) | точность, `NULL`, DDL в транзакции |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn mssql 03-data-modeling-ddl level 5` |
| 6. Тесты | ещё не созданы — `/learn mssql 03-data-modeling-ddl level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [запросы](../02-tsql-queries/overview.ru.md)
- То же в других треках: [PostgreSQL: DDL](../../../postgresql/modules/03-data-modeling-ddl/overview.ru.md), [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
