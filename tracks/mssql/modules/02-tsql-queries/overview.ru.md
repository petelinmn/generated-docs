---
title: "Запросы T-SQL"
lang: ru
track: mssql
kind: module
doc: overview
slug: 02-tsql-queries
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Запросы T-SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

Запросы T-SQL выбирают, фильтруют, сортируют и агрегируют строки; окна и CTE решают более сложные задачи.

## Ключевые идеи

- `TOP` и `OFFSET ... FETCH` с `ORDER BY`.
- `NULL` — неизвестно; в сортировке по возрастанию первый.
- `WHERE` до группировки, `HAVING` после.
- Окна не сворачивают строки.

## Минимальный пример

```sql
CREATE TABLE sales (customer nvarchar(20), amount int);
INSERT INTO sales VALUES (N'ann', 5), (N'ann', 7), (N'bob', 1);
SELECT customer, SUM(amount) AS total FROM sales GROUP BY customer ORDER BY total DESC;
```

## Когда применять, а когда нет

- ✅ Любое чтение данных.
- ❌ Построчная обработка курсором там, где хватает одного запроса.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `SELECT`, `TOP`, `NULL`, группировка |
| [2. Продвинутая теория](advanced.ru.md) | окна, CTE, множества |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn mssql 02-tsql-queries level 5` |
| 6. Тесты | ещё не созданы — `/learn mssql 02-tsql-queries level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [основы](../01-mssql-basics/overview.ru.md)
- То же в других треках: [PostgreSQL: запросы](../../../postgresql/modules/02-sql-queries/overview.ru.md)
