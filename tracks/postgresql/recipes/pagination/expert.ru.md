---
title: "Пагинация: масштаб и краевые случаи"
lang: ru
track: postgresql
kind: recipe
doc: expert
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Пагинация: масштаб и краевые случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Развёрнутое условие хуже строкового сравнения

Логически эквивалентная запись через `OR` не становится границей индекса:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM posts
WHERE created_at < '2026-01-12 13:46+00'
   OR (created_at = '2026-01-12 13:46+00' AND id < 50000)
ORDER BY created_at DESC, id DESC LIMIT 20;
```

```text
 Limit (actual rows=20 loops=1)
   ->  Index Scan using posts_created_id on posts (actual rows=20 loops=1)
         Filter: (...)
         Rows Removed by Filter: 50001
```

## Краевые случаи

- **Разные направления** (`a ASC, b DESC`): сравнение строк не подходит; нужен развёрнутый предикат с дополнительным условием по первому столбцу (`a >= x AND (a > x OR ...)`), чтобы индекс имел границу.
- **`NULL` в ключе сортировки:** сравнение даёт неизвестно, и строки пропадают. Делайте столбец `NOT NULL`.
- **Назад:** запрос с `>` и обратной сортировкой, затем разворот на клиенте.
- **Изменяемый ключ** (`updated_at`): строка может переехать между страницами.
- **Произвольный номер страницы:** keyset этого не умеет; решают поиском по дате или ограничением `OFFSET`.

## Приблизительное число строк

```sql
SELECT reltuples::bigint AS estimate FROM pg_class WHERE relname = 'posts';
```

```text
 estimate
----------
   100000
```

Это оценка из статистики, а не точное число, и без учёта `WHERE`.

## Альтернативы

| Способ | Когда |
|---|---|
| keyset | ленты, API, большие таблицы |
| `OFFSET` | маленькие списки с номерами страниц |
| серверный курсор | одна длинная выгрузка в одной транзакции |
| материализованный список id | неизменный снимок результата поиска |

## Вопросы с собеседований

**1. Почему `OFFSET` медленный на дальних страницах?**

<details><summary>Ответ</summary>

Пропущенные строки всё равно вычисляются.

</details>

**2. Зачем уникальный столбец в сортировке?**

<details><summary>Ответ</summary>

Иначе порядок равных строк не определён, и они дублируются или пропадают.

</details>

**3. Подвох: решает ли транзакция проблему сдвига страниц между HTTP-запросами?**

<details><summary>Ответ</summary>

Нет: держать транзакцию между запросами нельзя.

</details>

**4. Что с `NULL`?**

<details><summary>Ответ</summary>

Строковое сравнение с `NULL` не истинно.

</details>

## Связанные материалы

- [EXPLAIN](../../modules/09-performance-explain/overview.ru.md)
- [Дизайн API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [Row comparison](https://www.postgresql.org/docs/17/functions-comparisons.html)
- [pg_class](https://www.postgresql.org/docs/17/catalog-pg-class.html)
