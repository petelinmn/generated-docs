---
title: "SQL-запросы: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 02-sql-queries
part: 1
tags: [query-lifecycle, planner, logical-order, null, window-functions]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# SQL-запросы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [продвинутую теорию](advanced.ru.md) и ту же таблицу `orders`.

## Под капотом

Запрос проходит разбор, переписывание (раскрытие представлений и правил), планирование и выполнение. Смысл запроса определяется логическим порядком обработки:

```mermaid
flowchart LR
    F[FROM / JOIN] --> W[WHERE] --> G[GROUP BY] --> H[HAVING] --> Wn[window] --> S[SELECT] --> D[DISTINCT] --> U[UNION ...] --> O[ORDER BY] --> L[LIMIT]
```

Физически планировщик вправе действовать иначе, если результат тот же:

```sql
EXPLAIN (COSTS OFF)
SELECT customer, sum(amount) FROM orders WHERE status='paid' GROUP BY customer ORDER BY 2;
```

```text
 Sort
   Sort Key: (sum(amount))
   ->  GroupAggregate
         Group Key: customer
         ->  Sort
               Sort Key: customer
               ->  Seq Scan on orders
                     Filter: (status = 'paid'::text)
```

План зависит от объёма данных и статистики.

## Упорядоченные агрегаты

Порядок значений внутри агрегата задаётся в его скобках и не зависит от `ORDER BY` запроса:

```sql
SELECT customer,
       string_agg(id::text, ',' ORDER BY amount DESC NULLS LAST, id) AS ids,
       array_agg(status ORDER BY id) AS statuses
FROM orders GROUP BY customer ORDER BY customer;
```

```text
 customer | ids |    statuses
----------+-----+-----------------
 Ada      | 2,1 | {paid,paid}
 Grace    | 5,6 | {paid,canceled}
 Linus    | 3,4 | {new,new}
```

Медиана, перцентили и мода — агрегаты с `WITHIN GROUP`:

```sql
SELECT round(avg(amount),2) AS avg,
       percentile_cont(0.5) WITHIN GROUP (ORDER BY amount) AS median,
       percentile_disc(0.5) WITHIN GROUP (ORDER BY amount) AS median_disc,
       mode() WITHIN GROUP (ORDER BY amount) AS mode
FROM orders;
-- 51.00 | 40 | 40.00 | 90.00
```

`percentile_cont` интерполирует между соседними значениями и возвращает `double precision` (или `interval`), `percentile_disc` берёт существующее значение исходного типа. `NULL` оба пропускают. Средняя `51.00` выше медианы из-за двух крупных заказов.

## Справочник

| Предложение | Варианты |
|---|---|
| `SELECT` | `*`, выражения, `AS`, `DISTINCT`, `DISTINCT ON (...)` |
| `FROM` | таблицы, подзапросы, функции, `VALUES`, [соединения](../04-joins-and-subqueries/overview.ru.md), `LATERAL`, `TABLESAMPLE` |
| `GROUP BY` | выражения, номера столбцов, `ROLLUP`, `CUBE`, `GROUPING SETS` |
| `WINDOW` | именованные окна |
| `ORDER BY` | `ASC`, `DESC`, `NULLS FIRST`, `NULLS LAST`, номер или имя выходного столбца |
| ограничение | `LIMIT`, `OFFSET`, `FETCH FIRST n ROWS ONLY \| WITH TIES` |
| блокировка | `FOR UPDATE`, `FOR SHARE` ([транзакции](../06-transactions/overview.ru.md)) |

`WITH TIES` возвращает и все строки, равные последней по ключу сортировки:

```sql
SELECT id, amount FROM orders ORDER BY amount DESC NULLS LAST FETCH FIRST 1 ROWS WITH TIES;
-- 5 90.00 | 6 90.00
```

### ROLLUP

```sql
SELECT customer, sum(amount) FROM orders GROUP BY ROLLUP (customer) ORDER BY customer NULLS LAST;
-- Ada 65.00 | Grace 180.00 | Linus 10.00 | NULL 255.00
```

Строка с `NULL` — общий итог. Чтобы отличить его от настоящего `NULL` в данных, есть функция `GROUPING()`.

### GROUPING SETS и CUBE

`GROUPING SETS` перечисляет наборы группировки явно, `ROLLUP (a, b)` даёт наборы `(a, b)`, `(a)`, `()`, а `CUBE (a, b)` — все сочетания.

```sql
SELECT status, customer, count(*) FROM orders
GROUP BY GROUPING SETS ((status), (customer), ());
```

### Рамка окна

| Часть | Варианты |
|---|---|
| режим | `ROWS` (по строкам), `RANGE` (по значениям), `GROUPS` (по группам равных) |
| границы | `UNBOUNDED PRECEDING`, `n PRECEDING`, `CURRENT ROW`, `n FOLLOWING`, `UNBOUNDED FOLLOWING` |
| исключение | `EXCLUDE CURRENT ROW`, `EXCLUDE GROUP`, `EXCLUDE TIES`, `EXCLUDE NO OTHERS` |

```sql
SELECT id, sum(amount) OVER (ORDER BY id ROWS BETWEEN 1 PRECEDING AND CURRENT ROW) FROM orders;
```

### WITH

`WITH имя AS (SELECT ...)` даёт имя подзапросу; подробно в [04](../04-joins-and-subqueries/overview.ru.md).

### Группировка по первичному ключу

Если в `GROUP BY` стоит первичный ключ таблицы, остальные её столбцы можно выводить без агрегата:

```sql
SELECT id, customer, count(*) FROM orders GROUP BY id;         -- работает
SELECT customer, amount FROM orders GROUP BY customer;
-- ERROR:  column "orders.amount" must appear in the GROUP BY clause or be used in an aggregate function
```

## Подвохи

### Псевдоним виден не везде

```sql
SELECT id, amount*2 AS d FROM orders WHERE d > 10;   -- ERROR:  column "d" does not exist
SELECT amount*2 AS d FROM orders ORDER BY d;         -- работает
SELECT amount*2 AS d FROM orders ORDER BY d+1;       -- ERROR:  column "d" does not exist
```

`WHERE` выполняется раньше `SELECT`. `ORDER BY` понимает выходное имя только само по себе, не внутри выражения.

### Рамка окна по умолчанию объединяет равные значения

```sql
SELECT id, amount,
       sum(amount) OVER (ORDER BY amount) AS range_sum,
       sum(amount) OVER (ORDER BY amount, id ROWS UNBOUNDED PRECEDING) AS rows_sum
FROM orders WHERE amount IS NOT NULL ORDER BY amount, id;
```

```text
 id | amount | range_sum | rows_sum
----+--------+-----------+----------
  3 |  10.00 |     10.00 |    10.00
  1 |  25.00 |     35.00 |    35.00
  2 |  40.00 |     75.00 |    75.00
  5 |  90.00 |    255.00 |   165.00
  6 |  90.00 |    255.00 |   255.00
```

С `ORDER BY` рамка по умолчанию — `RANGE UNBOUNDED PRECEDING`: до текущей строки включая все равные ей. По той же причине `last_value(id) OVER (ORDER BY id)` возвращает `id` текущей строки, а не последней в разделе.

### Агрегат над пустым набором

```sql
SELECT sum(amount), count(*), count(amount) FROM orders WHERE false;
-- NULL | 0 | 0
```

### Целочисленное деление

```sql
SELECT 7/2, 7/2.0;   -- 3 | 3.5000000000000000
```

### Оконные функции нельзя в WHERE

```sql
SELECT id FROM orders WHERE row_number() OVER () = 1;
-- ERROR:  window functions are not allowed in WHERE
```

## Компромиссы и альтернативы

| Задача | Варианты |
|---|---|
| первая строка группы | `DISTINCT ON` (коротко, только PostgreSQL); `row_number()` в подзапросе (переносимо, легко взять N) |
| несколько условных счётчиков | `FILTER`; `sum(CASE ...)` переносимее |
| пагинация | `OFFSET` — произвольная страница; keyset — стабильная скорость, только «дальше/назад» |

## Вопросы с собеседований

**1. Чем `WHERE` отличается от `HAVING`?**

<details><summary>Ответ</summary>

`WHERE` фильтрует строки до группировки, `HAVING` — группы после неё.

</details>

**2. В каком логическом порядке обрабатывается запрос?**

<details><summary>Ответ</summary>

`FROM`, `WHERE`, `GROUP BY`, `HAVING`, оконные функции, `SELECT`, `DISTINCT`, наборы, `ORDER BY`, `LIMIT`.

</details>

**3. `count(*)` против `count(col)`?**

<details><summary>Ответ</summary>

Первый считает строки, второй пропускает `NULL`.

</details>

**4. Чему равна `sum` пустого набора?**

<details><summary>Ответ</summary>

`NULL`; нужен `coalesce(sum(x), 0)`. `count` даёт 0.

</details>

**5. Подвох: почему нарастающий итог одинаков в двух соседних строках?**

<details><summary>Ответ</summary>

Ключи сортировки равны, а рамка `RANGE` включает все равные строки. Нужна `ROWS` и однозначный порядок.

</details>

**6. Как взять самый дорогой заказ каждого клиента?**

<details><summary>Ответ</summary>

`DISTINCT ON (customer)` с `ORDER BY customer, amount DESC NULLS LAST` или `row_number()` с фильтром снаружи.

</details>

**7. Почему `OFFSET` на дальних страницах медленный?**

<details><summary>Ответ</summary>

Пропускаемые строки всё равно вычисляются.

</details>

**8. `rank`, `dense_rank`, `row_number`?**

<details><summary>Ответ</summary>

1,1,3; 1,1,2; 1,2,3.

</details>

**9. `EXCEPT` против `EXCEPT ALL`?**

<details><summary>Ответ</summary>

`EXCEPT` убирает повторы, `ALL` вычитает по количеству вхождений.

</details>

**10. Подвох: можно ли выбрать неагрегированный столбец, не указанный в `GROUP BY`?**

<details><summary>Ответ</summary>

Да, если сгруппировано по первичному ключу его таблицы.

</details>

**11. Где оказываются `NULL` при `ORDER BY x DESC`?**

<details><summary>Ответ</summary>

В начале; меняется через `NULLS LAST`.

</details>

## Чек-лист code review

- У запроса с `LIMIT` есть `ORDER BY`, однозначный до последней строки.
- Фильтры по времени записаны полуоткрытым интервалом.
- `NOT IN` не получает подзапрос, способный вернуть `NULL`: такой запрос не вернёт ни строки.
- Значения пользователя передаются параметрами, а в `LIKE` дополнительно экранируются.
- Нет `SELECT *` там, где код зависит от набора и порядка столбцов.
- `DISTINCT` не прячет размножение строк соединением.

## Связанные материалы

- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)
- [05 · Индексы](../05-indexes/overview.ru.md)

## Источники

- [PostgreSQL 17: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL 17: table expressions, grouping sets](https://www.postgresql.org/docs/17/queries-table-expressions.html)
- [PostgreSQL 17: window function calls](https://www.postgresql.org/docs/17/sql-expressions.html)
- [PostgreSQL 17: aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
