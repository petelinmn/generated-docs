---
title: "Изменение данных: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Изменение данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 04](../04-aggregation/basics.ru.md) данные читались, теперь они меняются: добавляются, исправляются и удаляются. К концу модуля читатель умеет:

- добавлять строки через `INSERT`, в том числе пачкой и из запроса;
- менять и удалять строки через `UPDATE` и `DELETE` с условием;
- получать результат через `RETURNING`, делать upsert и отменять изменения транзакцией.

## Модель: правка картотеки

`INSERT` кладёт новые карточки, `UPDATE` исправляет графы у выбранных карточек, `DELETE` выбрасывает карточки. Выбор карточек делает `WHERE`, как в `SELECT`: **без `WHERE` меняются все строки**. База проверяет ограничения ([модуль 01](../01-relational-model/basics.ru.md)) при каждом изменении, и нарушившая их команда отклоняется целиком. **Транзакция** (transaction) — группа команд, которая выполняется как одно целое: `BEGIN` открывает, `COMMIT` сохраняет, `ROLLBACK` отменяет всё сделанное внутри. `RETURNING` возвращает затронутые строки, не требуя отдельного `SELECT`.

```mermaid
flowchart LR
  B["BEGIN"] --> C1["INSERT / UPDATE / DELETE"]
  C1 --> CH{"constraints OK?"}
  CH -->|yes| K["COMMIT: saved"]
  CH -->|no| E["error: statement rejected"]
  C1 -.-> R["ROLLBACK: all undone"]
```

## Подготовка

В примерах модуля используется таблица `items` с автоматическим `id` (`GENERATED ALWAYS AS IDENTITY`), уникальным `sku` и обязательными полями; она пуста. Строки в неё добавляют разделы ниже. Сценарий в конце модуля использует отдельную таблицу `stock`.

```sql
CREATE TABLE items (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, sku text NOT NULL UNIQUE, title text NOT NULL,
                    qty int NOT NULL DEFAULT 0, price numeric(8,2) NOT NULL, updated_at timestamptz);
```

## INSERT

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen',10,1.50), ('B2','Book',5,12.00), ('C3','Lamp',2,30.00) RETURNING id, sku;
```

```text
 id | sku
----+-----
  1 | A1
  2 | B2
  3 | C3
(3 rows)
```

Один запрос добавил три строки, `RETURNING` вернул сгенерированные `id`. Пропущенные столбцы получают `DEFAULT`:

```sql
INSERT INTO items (sku, title, price) VALUES ('D4','Cable',3.00) RETURNING *;
```

```text
 id | sku | title | qty | price | updated_at
----+-----+-------+-----+-------+------------
  4 | D4  | Cable |   0 |  3.00 |
(1 row)
```

`qty` стало 0, `updated_at` — `NULL`. Столбец `GENERATED ALWAYS AS IDENTITY` нельзя задать вручную без `OVERRIDING SYSTEM VALUE`:

```sql
INSERT INTO items (id, sku, title, price) VALUES (100,'X','x',1);
```

```text
ERROR:  cannot insert a non-DEFAULT value into column "id"
DETAIL:  Column "id" is an identity column defined as GENERATED ALWAYS.
HINT:  Use OVERRIDING SYSTEM VALUE to override.
```

Нарушение уникальности отвергается:

```sql
INSERT INTO items (sku, title, qty, price) VALUES ('A1','Pen again',1,1.50);
```

```text
ERROR:  duplicate key value violates unique constraint "items_sku_key"
DETAIL:  Key (sku)=(A1) already exists.
```

## UPDATE

```sql
UPDATE items SET qty = qty - 1 WHERE sku = 'B2' RETURNING sku, qty;
```

```text
 sku | qty
-----+-----
 B2  |   4
(1 row)
```

Без `WHERE` меняются все строки:

```sql
UPDATE items SET price = price * 1.1 RETURNING sku, price;
```

```text
 sku | price
-----+-------
 C3  | 33.00
 D4  |  3.30
 A1  |  1.76
 B2  | 13.20
(4 rows)
```

## DELETE

```sql
DELETE FROM items WHERE qty = 0 RETURNING sku;
```

```text
 sku
-----
 D4
(1 row)
```

## Транзакция и откат

```sql
BEGIN;
DELETE FROM items;
SELECT count(*) FROM items;
ROLLBACK;
SELECT count(*) FROM items;
```

```text
 count
-------
     0
(1 row)

 count
-------
     4
(1 row)
```

Внутри транзакции `DELETE` опустошил таблицу (0 строк), `ROLLBACK` вернул данные (4 строки).

## Сценарий: поставка на склад

Склад хранит остатки в таблице `stock`. Поставка приходит во временную таблицу `delivery`: часть товаров уже есть на складе, часть новые. Скрипт принимает поставку одним запросом (upsert), списывает проданное через `UPDATE ... FROM` и показывает, как ограничение и транзакция защищают данные.

```sql
-- A separate table for the scenario: warehouse stock
CREATE TABLE stock (sku text PRIMARY KEY, qty int NOT NULL CHECK (qty >= 0), price numeric(8,2) NOT NULL);
INSERT INTO stock VALUES ('A1', 10, 1.50), ('B2', 5, 12.00), ('C3', 2, 30.00);

-- A delivery arrives in a staging table
CREATE TEMP TABLE delivery (sku text, qty int, price numeric(8,2));
INSERT INTO delivery VALUES ('A1', 20, 1.60), ('D4', 7, 3.00);

-- 1. Upsert: insert a new row or update the existing one
INSERT INTO stock SELECT * FROM delivery
ON CONFLICT (sku) DO UPDATE SET qty = stock.qty + EXCLUDED.qty, price = EXCLUDED.price
RETURNING sku, qty, price;

-- 2. UPDATE ... FROM: a bulk change by data from another table
CREATE TEMP TABLE sold (sku text, n int);
INSERT INTO sold VALUES ('B2', 2), ('C3', 2);
UPDATE stock s SET qty = s.qty - sold.n FROM sold WHERE sold.sku = s.sku RETURNING s.sku, s.qty;

-- 3. A constraint protects the data: selling more than is in stock is rejected
UPDATE stock SET qty = qty - 5 WHERE sku = 'C3';

-- 4. DELETE with RETURNING in a transaction that can be undone
BEGIN;
DELETE FROM stock WHERE qty = 0 RETURNING sku;
ROLLBACK;
SELECT sku, qty FROM stock ORDER BY sku;
```

```text
-- A separate table for the scenario: warehouse stock
CREATE TABLE stock (sku text PRIMARY KEY, qty int NOT NULL CHECK (qty >= 0), price numeric(8,2) NOT NULL);
CREATE TABLE
INSERT INTO stock VALUES ('A1', 10, 1.50), ('B2', 5, 12.00), ('C3', 2, 30.00);
INSERT 0 3
-- A delivery arrives in a staging table
CREATE TEMP TABLE delivery (sku text, qty int, price numeric(8,2));
CREATE TABLE
INSERT INTO delivery VALUES ('A1', 20, 1.60), ('D4', 7, 3.00);
INSERT 0 2
-- 1. Upsert: insert a new row or update the existing one
INSERT INTO stock SELECT * FROM delivery
ON CONFLICT (sku) DO UPDATE SET qty = stock.qty + EXCLUDED.qty, price = EXCLUDED.price
RETURNING sku, qty, price;
 sku | qty | price 
-----+-----+-------
 A1  |  30 |  1.60
 D4  |   7 |  3.00
(2 rows)

INSERT 0 2
-- 2. UPDATE ... FROM: a bulk change by data from another table
CREATE TEMP TABLE sold (sku text, n int);
CREATE TABLE
INSERT INTO sold VALUES ('B2', 2), ('C3', 2);
INSERT 0 2
UPDATE stock s SET qty = s.qty - sold.n FROM sold WHERE sold.sku = s.sku RETURNING s.sku, s.qty;
 sku | qty 
-----+-----
 B2  |   3
 C3  |   0
(2 rows)

UPDATE 2
-- 3. A constraint protects the data: selling more than is in stock is rejected
UPDATE stock SET qty = qty - 5 WHERE sku = 'C3';
ERROR:  new row for relation "stock" violates check constraint "stock_qty_check"
DETAIL:  Failing row contains (C3, -5, 30.00).
-- 4. DELETE with RETURNING in a transaction that can be undone
BEGIN;
BEGIN
DELETE FROM stock WHERE qty = 0 RETURNING sku;
 sku 
-----
 C3
(1 row)

DELETE 1
ROLLBACK;
ROLLBACK
SELECT sku, qty FROM stock ORDER BY sku;
 sku | qty 
-----+-----
 A1  |  30
 B2  |   3
 C3  |   0
 D4  |   7
(4 rows)
```

### Разбор

- Запрос 1: `ON CONFLICT (sku) DO UPDATE` для `A1` прибавил поставку к остатку (10 + 20 = 30) и записал новую цену; `D4` вставлен как новая строка. `EXCLUDED` — строка, которую пытались вставить, `RETURNING` показывает результат сразу.
- Запрос 2: `UPDATE ... FROM sold` изменил две строки одним запросом: `B2` стал 3, `C3` стал 0.
- Запрос 3: у `C3` остаток 0, списание ещё пяти дало бы -5, и ограничение `CHECK (qty >= 0)` отклонило запрос ошибкой; строка не изменилась.
- Запрос 4: `DELETE ... RETURNING` показал, что удалилась бы `C3`, а `ROLLBACK` вернул строку: итоговый `SELECT` содержит все четыре товара.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| добавить несколько строк | один `INSERT` с несколькими наборами значений | цикл из `INSERT` по одной строке |
| вставить или обновить, если ключ есть | `INSERT ... ON CONFLICT DO UPDATE` | `SELECT`, потом `INSERT` или `UPDATE`: гонка между запросами |
| изменить по данным другой таблицы | `UPDATE ... FROM` | цикл в приложении |
| получить сгенерированные значения (`id`) | `RETURNING` | повторный `SELECT` |
| проверить опасное изменение | `BEGIN` ... `ROLLBACK` | выполнять сразу на рабочих данных |
| очистить всю таблицу | `TRUNCATE` | `DELETE` без `WHERE` на больших таблицах |

Сравнение с аналогами: `INSERT ... ON CONFLICT` — особенность PostgreSQL и SQLite; в стандарте SQL и в SQL Server, Oracle для этого служит `MERGE` (в PostgreSQL он есть с версии 15), а в MySQL — `ON DUPLICATE KEY UPDATE` ([диалекты](../15-dialects/basics.ru.md)). В приложении вместо ручных запросов часто работает ORM ([EF Core](../../../entity-framework-core/overview.ru.md)), который генерирует эти же команды; ловушки описаны в [SQL в приложениях](../16-sql-in-applications/basics.ru.md). Подробнее о транзакциях — в [модуле 12](../12-transactions-and-isolation/basics.ru.md).

## Попробуйте сами

1. Что произойдёт, если выполнить `UPDATE stock SET qty = 0` без `WHERE`?
2. Чем `EXCLUDED` в `ON CONFLICT` отличается от `stock`?
3. Что вернёт `SELECT count(*)` внутри транзакции после `DELETE`, а что после `ROLLBACK`?

<details>
<summary>Ответы</summary>

1. Остаток обнулится у всех строк: `WHERE` отбирает строки, а без него изменения касаются всей таблицы. Перед массовым изменением проверяют условие через `SELECT` или выполняют команду в транзакции.
2. `EXCLUDED` — строка, которую пытались вставить (новые значения поставки), `stock` — существующая строка с конфликтом. Поэтому `stock.qty + EXCLUDED.qty` складывает старый остаток и поставку.
3. Внутри транзакции после `DELETE` строк не останется (`0`), после `ROLLBACK` вернутся все (раздел «Транзакция и откат»).

</details>

## Итоги

- `INSERT` добавляет строки (в том числе несколько за раз), пропущенные столбцы получают `DEFAULT`.
- `UPDATE` и `DELETE` без `WHERE` затрагивают все строки.
- `RETURNING` отдаёт затронутые строки без повторного запроса.
- `ON CONFLICT DO UPDATE` — вставка или обновление одним запросом, `UPDATE ... FROM` меняет по данным другой таблицы.
- Ограничения отклоняют недопустимые изменения, `ROLLBACK` отменяет всё внутри транзакции.

**Дальше:** ограничения защищают данные, но их нужно описать. Как создавать таблицы, выбирать типы и задавать ключи и `CHECK` — в [модуле 06](../06-ddl-and-constraints/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Manipulation](https://www.postgresql.org/docs/17/dml.html)
- [PostgreSQL: INSERT](https://www.postgresql.org/docs/17/sql-insert.html)
- [PostgreSQL: MERGE](https://www.postgresql.org/docs/17/sql-merge.html)
- [PostgreSQL: Returning Data From Modified Rows](https://www.postgresql.org/docs/17/dml-returning.html)
