---
title: "03 · Страница неотгруженных заказов"
lang: ru
track: postgresql
kind: code-review
doc: task
slug: 03-unshipped-orders-page
part: 3
tags: [code-review]
versions: "PostgreSQL 17 (postgres:17-alpine), psycopg 3"
status: draft
updated: 2026-12-16
---


# 03 · Страница неотгруженных заказов 🔴

🌐 **Русский** · [English](03-unshipped-orders-page.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Запрос для страницы «Заказы, которые ещё не отгружены» в админке. Таблицы (в `orders` миллионы строк):

```sql
orders(id bigint PK, created_at timestamptz, total numeric, note text)   -- индекс по created_at
shipments(id, order_id bigint)     -- order_id допускает NULL (старые записи); индекс по order_id
```

Требования:

- Заказы **за выбранный день**, у которых нет ни одной отгрузки; новые сверху.
- Страницы по 50 заказов; пока админ листает, приходят новые заказы, и ничего не должно повторяться или теряться.
- Запрос работает по индексу, а не читает таблицу целиком. Нужны только `id`, `created_at` и `total`.

Для первой страницы приложение передаёт `after_created = 'infinity'` и `after_id = 9223372036854775807`; для следующей — ключ последней строки предыдущей страницы.

## Код

`unshipped_orders_page.sql`:

```sql
SELECT *
FROM orders o
WHERE date_trunc('day', o.created_at) = %(day)s
  AND o.id NOT IN (SELECT s.order_id FROM shipments s)
ORDER BY o.created_at DESC
OFFSET %(offset)s
LIMIT 50;
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер, 2 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 1 · мелочь · `SELECT *` тянет лишнее**

Требование — только `id`, `created_at`, `total`. Колонка `note` бывает длинной (она хранится в TOAST, но читается и отправляется клиенту), а при добавлении колонок запрос начнёт возвращать новые данные без вашего ведома. Перечисли колонки.

**Комментарий к PR:** «Перечисли нужные колонки»

</details>

<details><summary>Проблема 2</summary>

**Строка 3 · важно · функция над индексируемой колонкой**

Индекс построен по `created_at`, а условие сравнивает `date_trunc('day', created_at)`: планировщик не может подставить это в индекс, и по миллионам строк идёт фильтр. Условие должно быть диапазоном по самой колонке: `created_at >= $day AND created_at < $day + interval '1 day'`. (Альтернатива — индекс по выражению, но диапазон проще и не плодит индексы.)

**Комментарий к PR:** «Перепиши условие диапазоном по `created_at`»

</details>

<details><summary>Проблема 3</summary>

**Строка 4 · блокер · `NOT IN` с подзапросом, где бывает `NULL`**

В `shipments.order_id` есть `NULL` (старые записи, это сказано в требованиях). Тогда `o.id NOT IN (..., NULL)` для любого заказа даёт «неизвестно», и страница пустая: ни один неотгруженный заказ не найден. Для «нет связанных строк» пиши `NOT EXISTS (SELECT 1 FROM shipments s WHERE s.order_id = o.id)`: он не боится `NULL` и использует индекс по `order_id`.

**Комментарий к PR:** «Блокер: замени `NOT IN` на `NOT EXISTS`»

</details>

<details><summary>Проблема 4</summary>

**Строка 6 · важно · `OFFSET` и неустойчивая сортировка**

Пока админ листает, приходят новые заказы: смещение сдвигается, и последняя строка первой страницы повторяется на второй (а при удалении строки теряются). К тому же `OFFSET n` читает и отбрасывает `n` строк, то есть каждая следующая страница дороже. А при равных `created_at` порядок строк не определён. Нужна keyset-пагинация: уникальный ключ сортировки `(created_at, id)` и условие `(created_at, id) < (последний ключ)`.

**Комментарий к PR:** «Нужна keyset-пагинация по `(created_at, id)`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 7.** `LIMIT` вместе с `ORDER BY` — правильный способ ограничить страницу; проблема только в `OFFSET` и неоднозначной сортировке, но не в самом `LIMIT`. А `ORDER BY created_at DESC` с индексом по `created_at` позволяет остановиться после 50 строк.

</details>

<details><summary>Замечания вне счёта</summary>

Составной индекс `(created_at DESC, id DESC)` ускорил бы keyset-запрос ещё больше; но существующего индекса по `created_at` достаточно для первого варианта.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/unshipped_orders_page.sql](code/fixed/unshipped_orders_page.sql), [code/tests/test_unshipped_orders_page.py](code/tests/test_unshipped_orders_page.py).

```bash
cd tracks/postgresql/code-review/code
uv run pytest tests/test_unshipped_orders_page.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Соединения и подзапросы](../modules/04-joins-and-subqueries/overview.ru.md)
- [Индексы](../modules/05-indexes/overview.ru.md)
- [Производительность и EXPLAIN](../modules/09-performance-explain/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [PostgreSQL: Subquery expressions (NOT IN)](https://www.postgresql.org/docs/17/functions-subquery.html#FUNCTIONS-SUBQUERY-NOTIN)
- [PostgreSQL: Row constructor comparison](https://www.postgresql.org/docs/17/functions-comparisons.html#ROW-WISE-COMPARISON)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)

</details>
