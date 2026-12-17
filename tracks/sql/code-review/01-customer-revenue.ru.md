---
title: "01 · Отчёт по выручке клиентов"
lang: ru
track: sql
kind: code-review
doc: task
slug: 01-customer-revenue
part: 1
tags: [code-review]
versions: "SQLite 3.53 (Python sqlite3); the ideas apply to PostgreSQL 17"
status: draft
updated: 2026-12-16
---


# 01 · Отчёт по выручке клиентов 🟢

🌐 **Русский** · [English](01-customer-revenue.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Запрос для отчёта в панели менеджера. Таблицы:

```sql
customers(id, name, deleted_at)         -- deleted_at IS NULL: клиент активен
orders(id, customer_id, status, total_cents)   -- status: 'new', 'paid', 'cancelled'
```

Требования:

- Для **каждого** активного клиента: число оплаченных заказов (`paid_orders`) и выручка по ним (`revenue`, в копейках).
- Клиент без оплаченных заказов остаётся в отчёте: `0` и `0`.
- Сортировка: сначала большая выручка, при равной — по имени.

## Код

`customer_revenue.sql`:

```sql
SELECT c.id, c.name, COUNT(*) AS paid_orders, SUM(o.total_cents) AS revenue
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.status = 'paid' AND c.deleted_at IS NULL
GROUP BY c.id
ORDER BY revenue DESC;
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 1 блокер, 1 важная и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 1 · важно · `COUNT(*)` и `SUM` для клиентов без заказов**

После исправления соединения строка клиента без заказов состоит из одного набора с `NULL`: `COUNT(*)` посчитает её как один заказ, а `SUM` вернёт `NULL` вместо `0`. Считай `COUNT(o.id)` (считает только непустые значения) и оборачивай сумму в `COALESCE(..., 0)`.

**Комментарий к PR:** «`COUNT(o.id)` и `COALESCE(SUM(...), 0)`»

</details>

<details><summary>Проблема 2</summary>

**Строка 4 · блокер · условие по правой таблице превращает `LEFT JOIN` во внутреннее соединение**

Для клиента без оплаченных заказов столбцы `o.*` равны `NULL`, и `o.status = 'paid'` для такой строки не истинно: клиент исчезает из отчёта, хотя требование — оставить его с нулями. Условие по внешней таблице относится к `ON`, а условие по основной таблице (`c.deleted_at`) остаётся в `WHERE`.

**Комментарий к PR:** «Блокер: фильтр по `orders` — в `ON`»

</details>

<details><summary>Проблема 3</summary>

**Строка 6 · мелочь · порядок при равной выручке не определён**

Строки с одинаковой выручкой выводятся в любом порядке, и отчёт «мигает» между запусками. Добавь второй ключ по требованию (`c.name`), а лучше уникальный (`c.id`) в конце.

**Комментарий к PR:** «Добавь второй ключ сортировки»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 5.** Группировка по `c.id` при выборе `c.name` допустима: `id` — первичный ключ, и PostgreSQL, и SQLite знают, что имя функционально зависит от него. Добавление `c.name` в исправленный вариант нужно для переносимости.

</details>

<details><summary>Замечания вне счёта</summary>

Для крупной таблицы заказов нужен индекс по `(customer_id, status)`; без него соединение читает всю таблицу. Деньги в целых копейках — верное решение.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/customer_revenue.sql](code/fixed/customer_revenue.sql), [code/tests/test_customer_revenue.py](code/tests/test_customer_revenue.py).

```bash
cd tracks/sql/code-review/code
python -m pytest tests/test_customer_revenue.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Соединения (JOIN)](../modules/03-joins/overview.ru.md)
- [Агрегация](../modules/04-aggregation/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [PostgreSQL: Joined tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-FROM)
- [PostgreSQL: Aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [SQLite: LEFT JOIN](https://www.sqlite.org/lang_select.html#fromclause)

</details>
