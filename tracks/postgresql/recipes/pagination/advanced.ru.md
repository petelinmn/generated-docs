---
title: "Пагинация: для production"
lang: ru
track: postgresql
kind: recipe
doc: advanced
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Пагинация: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблица — из [минимального решения](basics.ru.md).

## Почему не OFFSET

Сервер вычисляет и выбрасывает все пропущенные строки:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM posts ORDER BY created_at DESC, id DESC LIMIT 20 OFFSET 50000;

EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM posts WHERE (created_at, id) < ('2026-01-12 13:46+00', 50000)
ORDER BY created_at DESC, id DESC LIMIT 20;
```

```text
 Limit (actual rows=20 loops=1)
   ->  Index Scan using posts_created_id on posts (actual rows=50020 loops=1)

 Limit (actual rows=20 loops=1)
   ->  Index Scan using posts_created_id on posts (actual rows=20 loops=1)
         Index Cond: (ROW(created_at, id) < ROW('2026-01-12 13:46:00+00'::timestamp with time zone, 50000))
```

## Пропуски и повторы

При `OFFSET` новая строка сдвигает всё, и на второй странице повторяются записи с первой:

```sql
BEGIN;
SELECT id FROM posts ORDER BY created_at DESC, id DESC LIMIT 3;
INSERT INTO posts (created_at, title) VALUES ('2027-01-01+00', 'new');
SELECT id FROM posts ORDER BY created_at DESC, id DESC LIMIT 3 OFFSET 3;
ROLLBACK;
```

```text
   id
--------
 100000
  99999
  99998

  id
-------
 99998
 99997
 99996
```

`99998` показана дважды. Курсор по ключу этого не делает: он привязан к значению, а не к номеру.

## Курсор в API

- Отдавайте непрозрачную строку (например, base64 от JSON с `created_at` и `id`), а не номера столбцов.
- Проверяйте декодированные значения и передавайте их параметрами.
- Ограничивайте размер страницы на сервере.
- Для «есть ли следующая» запрашивайте `limit + 1`.

## Keyset вместе с фильтром

Индекс по сортировке не помогает фильтру: сервер идёт по нему и отбрасывает чужие строки. 20 записей одного автора из 100:

```text
индекс (created_at DESC, id DESC):
  Index Scan   Filter: (author = 7)   Rows Removed by Filter: 1974
индекс (author, created_at DESC, id DESC):
  Index Only Scan   Index Cond: (author = 7)
```

Столбцы фильтра по равенству ставят в начало индекса, за ними — ключ сортировки. Каждый часто используемый набор фильтров требует своего индекса, поэтому набор фильтров в API ограничивают.

## Частые ошибки

- ❌ Сортировка по неуникальному столбцу → ✅ добавить ключ.
- ❌ Индекс не совпадает с сортировкой → ✅ те же столбцы и направления.
- ❌ `count(*)` на каждую страницу → ✅ он читает всю выборку; нужна ли точная цифра?

## Источники

- [Indexes and ORDER BY](https://www.postgresql.org/docs/17/indexes-ordering.html)
- [LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
