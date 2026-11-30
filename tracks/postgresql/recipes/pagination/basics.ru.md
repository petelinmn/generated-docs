---
title: "Пагинация: минимальное решение"
lang: ru
track: postgresql
kind: recipe
doc: basics
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Пагинация: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL-запросы](../../modules/02-sql-queries/basics.ru.md), [индексы](../../modules/05-indexes/basics.ru.md) · **Время:** ~1 ч

Список нужно отдавать страницами. Есть два способа: по смещению (offset) и по ключу (keyset).

## Данные

По три записи на одну минуту, чтобы значения `created_at` повторялись.

```sql
SET timezone = 'UTC';
CREATE TABLE posts (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    created_at timestamptz NOT NULL,
    title text NOT NULL
);
INSERT INTO posts (created_at, title)
SELECT timestamptz '2026-01-01 00:00+00' + (g / 3) * interval '1 minute', 'post ' || g
FROM generate_series(1, 100000) g;
CREATE INDEX posts_created_id ON posts (created_at DESC, id DESC);
ANALYZE posts;
```

## Первая и следующая страница

Порядок обязан быть **полным**: `created_at` повторяется, поэтому добавлен уникальный `id`. Следующая страница начинается строго после последней показанной строки:

```sql
SELECT id, created_at, title FROM posts ORDER BY created_at DESC, id DESC LIMIT 3;

SELECT id, created_at, title FROM posts
WHERE (created_at, id) < ('2026-01-24 03:32+00', 99998)
ORDER BY created_at DESC, id DESC LIMIT 3;
```

```text
   id   |       created_at       |    title
--------+------------------------+-------------
 100000 | 2026-01-24 03:33:00+00 | post 100000
  99999 | 2026-01-24 03:33:00+00 | post 99999
  99998 | 2026-01-24 03:32:00+00 | post 99998

  id   |       created_at       |   title
-------+------------------------+------------
 99997 | 2026-01-24 03:32:00+00 | post 99997
 99996 | 2026-01-24 03:32:00+00 | post 99996
 99995 | 2026-01-24 03:31:00+00 | post 99995
```

Курсором страницы служит пара `(created_at, id)` последней строки.

## Связанные материалы

- [Индексы](../../modules/05-indexes/overview.ru.md)

## Источники

- [LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
- [Row comparison](https://www.postgresql.org/docs/17/functions-comparisons.html)
