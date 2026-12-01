---
title: "Пагинация: минимальное решение"
lang: ru
track: mssql
kind: recipe
doc: basics
slug: pagination
part: 2
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Пагинация: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [запросы T-SQL](../../modules/02-tsql-queries/basics.ru.md), [индексы](../../modules/05-indexes/basics.ru.md)

## OFFSET / FETCH



```sql
CREATE TABLE posts (id int IDENTITY PRIMARY KEY, created datetime2(3) NOT NULL, title nvarchar(50));
INSERT posts (created, title)
SELECT DATEADD(minute, value / 3, '2026-01-01'), CONCAT(N'p', value) FROM GENERATE_SERIES(1, 100000);
CREATE INDEX ix_posts_page ON posts (created DESC, id DESC) INCLUDE (title);

SELECT id FROM posts ORDER BY created DESC, id DESC
OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY;     -- 100000, 99999, 99998
```


`ORDER BY` обязателен и должен быть **однозначным**: добавьте уникальный столбец, иначе строки с равным ключом могут повторяться или пропадать между страницами.

## Источники

- [ORDER BY: OFFSET and FETCH](https://learn.microsoft.com/sql/t-sql/queries/select-order-by-clause-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Пагинация в API на C#](../../../csharp/recipes/pagination-filtering/overview.ru.md)
