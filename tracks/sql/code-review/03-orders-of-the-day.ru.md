---
title: "03 · Заказы за день с постраничной выдачей"
lang: ru
track: sql
kind: code-review
doc: task
slug: 03-orders-of-the-day
part: 3
tags: [code-review]
versions: "SQLite 3.53 (Python sqlite3); the ideas apply to PostgreSQL 17"
status: draft
updated: 2026-12-16
---


# 03 · Заказы за день с постраничной выдачей 🔴

🌐 **Русский** · [English](03-orders-of-the-day.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Запрос для страницы «Заказы за день», в таблице десятки миллионов строк. Таблицы:

```sql
customers(id, name)
orders(id, customer_id, total_cents, created_at)   -- created_at: текст 'YYYY-MM-DDTHH:MM:SS'
CREATE INDEX idx_orders_created ON orders (created_at, id);
```

Требования:

- Заказы одного дня (`:day`, `'2026-01-15'`), новые первыми, с именем клиента.
- Запрос использует индекс по `created_at`, а не читает всю таблицу.
- Страницы по `:size` строк; пока пользователь листает, появляются новые заказы, но на следующей странице нет повторов и пропусков.

## Код

`orders_of_the_day.sql`:

```sql
SELECT o.id, c.name, o.total_cents, o.created_at
FROM orders o, customers c
WHERE o.customer_id = c.id AND substr(o.created_at, 1, 10) = :day
ORDER BY o.created_at DESC
LIMIT :size OFFSET :offset;
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 3 · важно · функция над индексируемым столбцом**

Индекс построен по значениям `created_at`, а условие сравнивает `substr(created_at, 1, 10)`, поэтому планировщик не может найти диапазон в индексе и читает всю таблицу (`SCAN`). Условие должно быть диапазоном по самому столбцу: `created_at >= :day AND created_at < date(:day, '+1 day')`.

**Комментарий к PR:** «Условие должно быть диапазоном по столбцу»

</details>

<details><summary>Проблема 2</summary>

**Строка 4 · важно · сортировка не однозначна**

Заказы с одинаковым `created_at` выводятся в произвольном порядке, и граница страницы может пройти между ними. Для листания по ключу порядок должен быть полным: добавь уникальный столбец (`o.id DESC`), совпадающий с ключом страницы и с индексом.

**Комментарий к PR:** «Добавь `o.id` в сортировку»

</details>

<details><summary>Проблема 3</summary>

**Строка 5 · важно · страницы через `OFFSET`**

`OFFSET n` заставляет базу прочитать и отбросить `n` строк, поэтому глубокие страницы медленные. И пока пользователь листает, вставка нового заказа сдвигает всё: последняя строка страницы 1 повторяется на странице 2. Нужна «постраничность по ключу»: условие `(created_at, id) < (последнее значение)` вместо смещения.

**Комментарий к PR:** «Нужен keyset вместо `OFFSET`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 2.** Соединение через запятую и условие в `WHERE` — старый синтаксис, но он равен `INNER JOIN`, и результат тот же. Это замечание о стиле, а не об ошибке.

</details>

<details><summary>Замечания вне счёта</summary>

Явный `JOIN ... ON` читается лучше и не даёт случайно получить декартово произведение. Первую страницу с «пустым» курсором лучше выразить отдельной веткой запроса, чем значением `9999-…`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/orders_of_the_day.sql](code/fixed/orders_of_the_day.sql), [code/tests/test_orders_of_the_day.py](code/tests/test_orders_of_the_day.py).

```bash
cd tracks/sql/code-review/code
python -m pytest tests/test_orders_of_the_day.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Индексы](../modules/10-indexes/overview.ru.md)
- [Планы запросов](../modules/11-query-plans/overview.ru.md)
- [SQL в приложениях](../modules/16-sql-in-applications/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [PostgreSQL: Index scans and ranges](https://www.postgresql.org/docs/17/indexes-types.html)
- [SQLite: Query planning, EXPLAIN QUERY PLAN](https://www.sqlite.org/eqp.html)
- [Use The Index, Luke: Paging through results](https://use-the-index-luke.com/sql/partial-results/fetch-next-page)

</details>
