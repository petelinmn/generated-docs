---
title: "SQL-запросы: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 02-sql-queries
part: 1
tags: [sql, select, where, group-by, having, order-by, limit]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# SQL-запросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы PostgreSQL](../01-postgresql-basics/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-postgresql-basics/basics.ru.md) была создана таблица покупателей. Магазину нужны ответы на вопросы: какие заказы дороже 30, сколько заказов у каждого покупателя, кто принёс больше всего выручки. Эти вопросы формулируются запросами `SELECT`. К концу модуля читатель умеет:

- выбирать столбцы и строки по условию, сортировать результат и ограничивать его размер;
- считать количество, сумму и среднее по группам;
- отличать условие `WHERE` от `HAVING`;
- понимать, как значение `NULL` влияет на сравнения и агрегаты.

## Модель: запрос — конвейер из шагов

Запрос выполняется не в том порядке, в котором написан. Сначала сервер выбирает таблицу (`FROM`), затем отбрасывает строки по условию (`WHERE`), потом собирает оставшиеся в группы (`GROUP BY`), считает по каждой группе агрегаты, отбрасывает ненужные группы (`HAVING`), вычисляет выражения списка `SELECT`, сортирует (`ORDER BY`) и в конце ограничивает размер (`LIMIT`). Отсюда правило: `WHERE` не видит агрегатов, потому что групп ещё нет. **`NULL`** — не значение, а отметка «неизвестно»: любое сравнение с ним даёт не «истина» и не «ложь», а «неизвестно», и строка не проходит условие. **Агрегатная функция** сворачивает набор строк в одно значение: `count`, `sum`, `avg`, `min`, `max`.

Аналогия: запрос — работа бухгалтера с папкой счетов: сначала достать папку, отложить лишние счета, разложить остальные по стопкам, посчитать каждую стопку, выбросить мелкие стопки и только затем записать итоги в отчёт.

```mermaid
flowchart LR
  F[FROM: pick the table] --> W[WHERE: filter rows]
  W --> G[GROUP BY: make groups]
  G --> A[aggregates per group]
  A --> H[HAVING: filter groups]
  H --> S[SELECT: compute columns]
  S --> O[ORDER BY]
  O --> L[LIMIT / OFFSET]
```

## Данные для примеров

Все результаты модуля получены на PostgreSQL 17.11 с этой таблицей. У заказа 4 сумма неизвестна (`NULL`).

```sql
CREATE TABLE orders (
    id int PRIMARY KEY, customer text NOT NULL,
    amount numeric(10,2), status text NOT NULL, created date NOT NULL);
INSERT INTO orders VALUES
    (1,'Ada',25,'paid','2026-01-05'),     (2,'Ada',40,'paid','2026-01-20'),
    (3,'Linus',10,'new','2026-02-01'),    (4,'Linus',NULL,'new','2026-02-03'),
    (5,'Grace',90,'paid','2026-02-10'),   (6,'Grace',90,'canceled','2026-03-01');
```

## SELECT, WHERE, ORDER BY

```sql
SELECT id, customer, amount
FROM orders
WHERE amount >= 30
ORDER BY amount DESC, id;
```

```text
 id | customer | amount
----+----------+--------
  5 | Grace    |  90.00
  6 | Grace    |  90.00
  2 | Ada      |  40.00
```

`SELECT` перечисляет столбцы и выражения, `FROM` называет источник, `WHERE` оставляет строки, для которых условие истинно, `ORDER BY` задаёт порядок. Без `ORDER BY` порядок строк не гарантирован. Второй ключ (`id`) делает порядок однозначным при равных суммах.

| Условие | Пример |
|---|---|
| сравнение | `amount >= 30`, `status <> 'new'` |
| диапазон (концы включены) | `created BETWEEN '2026-01-20' AND '2026-02-10'` |
| список | `customer IN ('Ada','Grace')` |
| шаблон | `customer LIKE 'A%'`, без учёта регистра `ILIKE 'a%'` |
| отсутствие значения | `amount IS NULL` |
| связки | `AND`, `OR`, `NOT`; `AND` связывает сильнее `OR` |

## Агрегаты и группы

```sql
SELECT customer, count(*), count(amount), sum(amount), round(avg(amount),2) AS avg
FROM orders GROUP BY customer ORDER BY customer;
```

```text
 customer | count | count |  sum   |  avg
----------+-------+-------+--------+-------
 Ada      |     2 |     2 |  65.00 | 32.50
 Grace    |     2 |     2 | 180.00 | 90.00
 Linus    |     2 |     1 |  10.00 | 10.00
```

`count(*)` считает строки, `count(amount)` — только значения не `NULL`; `sum` и `avg` тоже пропускают `NULL`.

`WHERE` фильтрует строки до группировки, `HAVING` — готовые группы:

```sql
SELECT customer, sum(amount) AS total
FROM orders
WHERE status = 'paid'
GROUP BY customer
HAVING sum(amount) >= 50
ORDER BY total DESC;
-- Grace 90.00 | Ada 65.00
```

## Ограничение вывода

```sql
SELECT id FROM orders ORDER BY id LIMIT 2 OFFSET 2;        -- 3, 4
SELECT id FROM orders WHERE id > 2 ORDER BY id LIMIT 2;    -- 3, 4
```

Первый вариант вычисляет и отбрасывает пропускаемые строки, поэтому дальние страницы дорожают. Второй (keyset-пагинация) продолжает с последнего увиденного ключа и может использовать индекс.

## Сценарий: отчёт о выручке

Скрипт использует таблицу `orders` из раздела «Данные для примеров» (временную, чтобы не оставлять следов в базе). Он показывает ловушку с `NULL`, различие `count(*)` и `count(amount)`, отчёт о выручке по покупателям, ошибку агрегата в `WHERE` и приоритет `AND` над `OR`. Результаты получены на PostgreSQL 17.12:

`report.sql`:

```sql
CREATE TEMP TABLE orders (
    id int PRIMARY KEY, customer text NOT NULL,
    amount numeric(10,2), status text NOT NULL, created date NOT NULL);
INSERT INTO orders VALUES
    (1,'Ada',25,'paid','2026-01-05'),     (2,'Ada',40,'paid','2026-01-20'),
    (3,'Linus',10,'new','2026-02-01'),    (4,'Linus',NULL,'new','2026-02-03'),
    (5,'Grace',90,'paid','2026-02-10'),   (6,'Grace',90,'canceled','2026-03-01');

-- the NULL trap: amount = NULL never matches
SELECT count(*) AS eq_null FROM orders WHERE amount = NULL;
SELECT count(*) AS is_null FROM orders WHERE amount IS NULL;

-- count(*) versus count(amount)
SELECT count(*) AS rows, count(amount) AS with_amount, sum(amount) AS total FROM orders;

-- the report: revenue per customer from paid orders, at least 50
SELECT customer, count(*) AS orders, sum(amount) AS revenue
FROM orders
WHERE status = 'paid'
GROUP BY customer
HAVING sum(amount) >= 50
ORDER BY revenue DESC;

-- an aggregate in WHERE is an error
SELECT customer FROM orders WHERE sum(amount) > 50 GROUP BY customer;

-- AND binds tighter than OR
SELECT id FROM orders WHERE status = 'new' OR status = 'paid' AND amount > 30 ORDER BY id;
SELECT id FROM orders WHERE (status = 'new' OR status = 'paid') AND amount > 30 ORDER BY id;
```

```text
CREATE TEMP TABLE orders (
    id int PRIMARY KEY, customer text NOT NULL,
    amount numeric(10,2), status text NOT NULL, created date NOT NULL);
CREATE TABLE
INSERT INTO orders VALUES
    (1,'Ada',25,'paid','2026-01-05'),     (2,'Ada',40,'paid','2026-01-20'),
    (3,'Linus',10,'new','2026-02-01'),    (4,'Linus',NULL,'new','2026-02-03'),
    (5,'Grace',90,'paid','2026-02-10'),   (6,'Grace',90,'canceled','2026-03-01');
INSERT 0 6

-- the NULL trap: amount = NULL never matches
SELECT count(*) AS eq_null FROM orders WHERE amount = NULL;
 eq_null 
---------
       0
(1 row)

SELECT count(*) AS is_null FROM orders WHERE amount IS NULL;
 is_null 
---------
       1
(1 row)


-- count(*) versus count(amount)
SELECT count(*) AS rows, count(amount) AS with_amount, sum(amount) AS total FROM orders;
 rows | with_amount | total  
------+-------------+--------
    6 |           5 | 255.00
(1 row)


-- the report: revenue per customer from paid orders, at least 50
SELECT customer, count(*) AS orders, sum(amount) AS revenue
FROM orders
WHERE status = 'paid'
GROUP BY customer
HAVING sum(amount) >= 50
ORDER BY revenue DESC;
 customer | orders | revenue 
----------+--------+---------
 Grace    |      1 |   90.00
 Ada      |      2 |   65.00
(2 rows)


-- an aggregate in WHERE is an error
SELECT customer FROM orders WHERE sum(amount) > 50 GROUP BY customer;

-- AND binds tighter than OR
SELECT id FROM orders WHERE status = 'new' OR status = 'paid' AND amount > 30 ORDER BY id;
ERROR:  aggregate functions are not allowed in WHERE
LINE 1: SELECT customer FROM orders WHERE sum(amount) > 50 GROUP BY ...
                                          ^
 id 
----
  2
  3
  4
  5
(4 rows)

SELECT id FROM orders WHERE (status = 'new' OR status = 'paid') AND amount > 30 ORDER BY id;
 id 
----
  2
  5
(2 rows)
```

### Разбор

- `amount = NULL` нашёл 0 строк, а `amount IS NULL` — одну: сравнение с `NULL` даёт «неизвестно», и строка отбрасывается. Для проверки на отсутствие значения нужен `IS NULL`.
- `count(*)` насчитал 6 строк, а `count(amount)` — 5: `NULL` не учитывается агрегатами по столбцу. Сумма `255.00` — это сумма пяти известных значений.
- Отчёт: из оплаченных заказов (`WHERE status = 'paid'`) собраны группы по покупателям, оставлены группы с выручкой от 50 (`HAVING`), порядок по убыванию выручки. Grace — 1 заказ на 90.00, Ada — 2 заказа на 65.00; Linus отброшен на шаге `WHERE`.
- `sum(amount)` в `WHERE` — ошибка `aggregate functions are not allowed in WHERE`: на этом шаге групп ещё нет.
- Без скобок `status = 'new' OR status = 'paid' AND amount > 30` читается как `new OR (paid AND amount > 30)` и возвращает заказы 2, 3, 4, 5; со скобками — только 2 и 5.

## Когда использовать запросы в базе, а не в коде

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сумма, количество, среднее по группам | `GROUP BY` и агрегаты в запросе | загрузить таблицу и считать в приложении |
| отбор по условию | `WHERE` (с индексом — [модуль 05](../05-indexes/basics.ru.md)) | фильтрация в коде после полной выборки |
| постраничный вывод | отбор по ключу (`WHERE id > …`) | `OFFSET` для глубоких страниц |
| условия по нескольким таблицам | соединения ([модуль 04](../04-joins-and-subqueries/basics.ru.md)) | несколько запросов и склейка в коде |
| сложная бизнес-логика с внешними вызовами | код приложения | хранимые процедуры для всего |

Сравнение с аналогами: те же шаги работают в других реляционных базах ([трек SQL](../../../sql/overview.ru.md)); в языке запросов к коллекциям (LINQ, списковые выражения [Python](../../../python/overview.ru.md)) `where`, `group by` и агрегаты тоже есть, но `NULL` с трёхзначной логикой — особенность SQL.

## Попробуйте сами

1. Выполните `SELECT id, amount FROM orders ORDER BY amount DESC LIMIT 2`. Где окажется заказ с `NULL`?
2. Сравните `customer LIKE 'a%'` и `customer ILIKE 'a%'`. Сколько строк найдёт каждое условие?
3. Чем отличается `avg(amount)` от `sum(amount) / count(*)`?

<details>
<summary>Ответы</summary>

1. Первым: при сортировке по убыванию `NULL` считается самым большим и идёт в начале (результат: заказ 4 и заказ 5). Чтобы убрать, нужен `WHERE amount IS NOT NULL` или `NULLS LAST`.
2. `LIKE` найдёт 0 строк (регистр различается), `ILIKE` — 2 (обе строки Ada) (проверено запуском).
3. `avg` делит на число известных значений (255 / 5 = 51.00), а `sum / count(*)` — на число всех строк (255 / 6 = 42.50).

</details>

## Ошибки новичка

- ❌ `amount = NULL` → ✅ `amount IS NULL`.
- ❌ Агрегат в `WHERE` → ✅ в `HAVING`.
- ❌ `LIMIT` без `ORDER BY` → ✅ однозначная сортировка.
- ❌ `a OR b AND c` без скобок → ✅ расставить скобки.
- ❌ Двойные кавычки для строки → ✅ строки в одинарных.
- ❌ Выгрузить всю таблицу и суммировать в коде приложения → ✅ фильтровать и агрегировать в запросе.

## Итоги

- Порядок выполнения: `FROM`, `WHERE`, `GROUP BY`, агрегаты, `HAVING`, `SELECT`, `ORDER BY`, `LIMIT`.
- `WHERE` отбирает строки до группировки, `HAVING` — группы после; агрегаты в `WHERE` недопустимы.
- `NULL` означает «неизвестно»: проверка — `IS NULL`; агрегаты по столбцу его пропускают, `count(*)` считает все строки.
- Без `ORDER BY` порядок не гарантирован; `LIMIT` без сортировки даёт случайный набор; `AND` связывает сильнее `OR`.
- Фильтровать и считать лучше в запросе, а не в коде приложения.

**Дальше:** заказы пока хранят имя покупателя текстом, что порождает дубли и опечатки. Как разложить данные по связанным таблицам с ограничениями, — в [модуле 03](../03-data-modeling-ddl/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Соединения и подзапросы](../04-joins-and-subqueries/overview.ru.md)

## Источники

- [PostgreSQL 17: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL 17: queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL 17: aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
