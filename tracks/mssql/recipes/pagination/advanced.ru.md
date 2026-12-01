---
title: "Пагинация: для production"
lang: ru
track: mssql
kind: recipe
doc: advanced
slug: pagination
part: 2
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Пагинация: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Цена большого OFFSET

Пропущенные строки всё равно читаются. На стенде: `OFFSET 0` — 3 логических чтения, `OFFSET 90000` — 382.

## Keyset pagination

Передавайте ключ последней показанной строки:



```sql
DECLARE @c datetime2(3), @i int;
SELECT @c = created, @i = id FROM posts
ORDER BY created DESC, id DESC OFFSET 89999 ROWS FETCH NEXT 1 ROWS ONLY;   -- stands for "last seen row"

SELECT TOP (3) id FROM posts
WHERE created <= @c AND (created < @c OR id < @i)
ORDER BY created DESC, id DESC;           -- 10000, 9999, 9998 with 3 logical reads
```


Условие `created <= @c` даёт индексу границу поиска, вторая часть разрешает равные значения. Сравнения кортежей `(a, b) < (x, y)` в T-SQL нет.

Клиенту отдавайте непрозрачный курсор (закодированные значения ключа) и ограничивайте размер страницы.

## Источники

- [Pagination](https://learn.microsoft.com/ef/core/querying/pagination)

## Связанные материалы

- [Производительность](../../modules/09-performance-plans/overview.ru.md)
