---
title: "Upsert: для production"
lang: ru
track: mssql
kind: recipe
doc: advanced
slug: upsert
part: 2
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Upsert: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## MERGE

`MERGE` объединяет обновление и вставку, но сама по себе не защищает от гонки: добавьте `HOLDLOCK`.


```sql
MERGE counters WITH (HOLDLOCK) AS t
USING (VALUES ('a', 1)) AS s(name, hits) ON t.name = s.name
WHEN MATCHED THEN UPDATE SET hits = t.hits + s.hits
WHEN NOT MATCHED THEN INSERT (name, hits) VALUES (s.name, s.hits)
OUTPUT $action, inserted.hits;
```

`$action` сообщает, что произошло.

## Пакет строк

Источник `MERGE` должен быть уникален по ключу: дубликаты в источнике при вставке дают нарушение ключа (2627). Агрегируйте заранее:


```sql
DECLARE @in TABLE (name varchar(20), hits int);
INSERT @in VALUES ('z', 1), ('z', 1);

MERGE counters WITH (HOLDLOCK) AS t
USING (SELECT name, SUM(hits) AS hits FROM @in GROUP BY name) AS s ON t.name = s.name
WHEN MATCHED THEN UPDATE SET hits = t.hits + s.hits
WHEN NOT MATCHED THEN INSERT (name, hits) VALUES (s.name, s.hits);
```

## Повторы

Блокировка диапазонов может приводить к взаимным блокировкам — повторяйте вызов после 1205.

## Источники

- [MERGE](https://learn.microsoft.com/sql/t-sql/statements/merge-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Программирование](../../modules/07-programmability/overview.ru.md)
