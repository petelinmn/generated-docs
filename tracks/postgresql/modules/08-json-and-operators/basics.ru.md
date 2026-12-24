---
title: "JSON и операторы: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 08-json-and-operators
part: 2
tags: [jsonb, json, jsonpath, gin, operators]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# JSON и операторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** `SELECT`, `WHERE` · **Время:** ~2 ч

## О чём этот модуль

В [модуле 03](../03-data-modeling-ddl/basics.ru.md) данные разложены по столбцам с жёсткими типами. У некоторых сущностей набор свойств разный: у ручки есть теги и остатки по складам, у лампы — скидка, у книги — другой набор. Хранить такие свойства отдельными столбцами неудобно, и PostgreSQL предлагает тип `jsonb`. К концу модуля читатель умеет:

- выбирать между `json` и `jsonb`;
- извлекать значения операторами `->`, `->>`, `#>>` и обращением по ключу;
- искать по содержимому операторами `@>` и `?` и ускорять поиск индексом GIN;
- знать типичные ловушки: сравнение с текстом, числа в виде строк, JSON-`null`.

## Модель: документ внутри столбца

**JSON** — текстовый формат для вложенных данных: объекты, массивы, строки, числа, `true`/`false`, `null`. Тип **`jsonb`** хранит документ в разобранном двоичном виде: не сохраняет пробелы и порядок ключей, но не разбирает текст при каждом обращении и поддерживает индексы. **Оператор** — символ вместо вызова функции: `->` достаёт значение по ключу или номеру как `jsonb`, `->>` — как текст, `@>` проверяет «содержит ли документ такой фрагмент», `?` — «есть ли такой ключ». Столбцы `jsonb` подходят для гибких данных; то, что нужно фильтровать, соединять и защищать ограничениями, остаётся обычными столбцами.

Аналогия: ячейка таблицы, в которую положена папка с бумагами. Вынимать нужную бумагу можно по ярлыку, но проверить всё содержимое «на глаз» уже нельзя, как и поставить на бумаги ограничения таблицы.

```mermaid
flowchart LR
  D[(docs.body jsonb)] -->|"->  key"| J[jsonb value]
  D -->|"->>  key"| T[text value]
  J -->|"->>  or cast"| N[numeric: ::numeric]
  D -->|"@>  fragment / ?  key"| W[WHERE filter]
  W -->|GIN index| FAST[fast search]
```

## Данные для примеров

Все результаты получены на PostgreSQL 17.11. Каждый пример начинается с этих данных. Обратите внимание: в документе 3 цена записана строкой.

```sql
CREATE TABLE docs (id int PRIMARY KEY, body jsonb NOT NULL);
INSERT INTO docs VALUES
 (1, '{"name":"Pen","price":2,"tags":["office","cheap"],"stock":{"msk":5,"spb":0}}'),
 (2, '{"name":"Book","price":15,"tags":["read"],"stock":{"msk":0}}'),
 (3, '{"name":"Lamp","price":"30","tags":[],"discount":null}');
```

## json или jsonb

```sql
SELECT '{"b":1,  "a":2, "b":3}'::json  AS j,    -- {"b":1,  "a":2, "b":3}
       '{"b":1,  "a":2, "b":3}'::jsonb AS jb;   -- {"a": 2, "b": 3}
```

| | `json` | `jsonb` |
|---|---|---|
| Хранится как | входной текст | двоичная структура |
| Пробелы, порядок ключей, дубли ключей | сохраняются | не сохраняются; побеждает последний дубль |
| Обработка | разбирается каждый раз | без повторного разбора |
| Индексация содержимого | нет операторов GIN | GIN |

Берите `jsonb`, если не нужно сохранить текст в точности как получен.

## Как достать значения

```sql
SELECT body -> 'name'          AS j,       -- "Pen"    (jsonb)
       body ->> 'name'         AS t,       -- Pen      (text)
       body #>> '{tags,0}'     AS first,   -- office
       body -> 'tags' -> -1    AS last,    -- "cheap"
       body['stock']['msk']    AS msk,     -- 5
       body -> 'nope'          AS missing  -- NULL
FROM docs WHERE id = 1;
```

`->` оставляет результат в `jsonb`, поэтому можно спускаться дальше; `->>` заканчивается на `text`. `#>` и `#>>` принимают путь.

## Поиск

```sql
SELECT id FROM docs WHERE body @> '{"tags":["cheap"]}';   -- 1
SELECT id FROM docs WHERE body ? 'discount';              -- 3
SELECT id FROM docs WHERE body -> 'tags' ? 'read';        -- 2
```

## Сценарий: документы товаров

Скрипт хранит три карточки товаров в схеме `m08`: у ручки цена числом, у лампы — строкой `"30"` и `null` в поле скидки. Он показывает различие `json` и `jsonb`, извлечение значений, ловушки сравнения и приведения типов, поиск и эффект GIN-индекса на таблице в 100 000 документов. Результаты получены на PostgreSQL 17.12:

`json.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m08 CASCADE;
CREATE SCHEMA m08;
SET search_path = m08;
CREATE TABLE docs (id int PRIMARY KEY, body jsonb NOT NULL);
INSERT INTO docs VALUES
 (1, '{"name":"Pen","price":2,"tags":["office","cheap"],"stock":{"msk":5,"spb":0}}'),
 (2, '{"name":"Book","price":15,"tags":["read"],"stock":{"msk":0}}'),
 (3, '{"name":"Lamp","price":"30","tags":[],"discount":null}');

-- json keeps the text, jsonb normalizes it
SELECT '{"b":1,  "a":2, "b":3}'::json AS j, '{"b":1,  "a":2, "b":3}'::jsonb AS jb;

-- getting values out: -> keeps jsonb, ->> gives text
SELECT body -> 'name' AS j, body ->> 'name' AS t, body #>> '{tags,0}' AS first_tag,
       body -> 'tags' -> -1 AS last_tag, body['stock']['msk'] AS msk, body -> 'nope' AS missing
FROM docs WHERE id = 1;

-- the comparison trap: jsonb 'Pen' is not the text Pen
SELECT id FROM docs WHERE body -> 'name' = 'Pen';
SELECT id FROM docs WHERE body ->> 'name' = 'Pen';

-- price is a number in documents 1 and 2 and a string in document 3
SELECT id, jsonb_typeof(body -> 'price') AS price_type, (body ->> 'price')::numeric AS price FROM docs ORDER BY id;
SELECT id FROM docs WHERE (body ->> 'price')::numeric > 10 ORDER BY id;

-- JSON null is not SQL NULL
SELECT id, body -> 'discount' IS NULL AS sql_null, body ->> 'discount' IS NULL AS text_null,
       jsonb_typeof(body -> 'discount') AS kind FROM docs ORDER BY id;

-- searching: containment, key existence, array element
SELECT id FROM docs WHERE body @> '{"tags":["cheap"]}';
SELECT id FROM docs WHERE body ? 'discount';
SELECT id FROM docs WHERE body -> 'tags' ? 'read';

-- a GIN index serves the search on a bigger table
CREATE TABLE big (id int PRIMARY KEY, body jsonb NOT NULL);
INSERT INTO big SELECT i, jsonb_build_object('kind', 'k' || (i % 500), 'tags', jsonb_build_array('t' || (i % 7))) FROM generate_series(1, 100000) i;
ANALYZE big;
SET max_parallel_workers_per_gather = 0;
EXPLAIN (COSTS OFF) SELECT id FROM big WHERE body @> '{"kind":"k42"}';
CREATE INDEX big_body_gin ON big USING gin (body);
ANALYZE big;
EXPLAIN (COSTS OFF) SELECT id FROM big WHERE body @> '{"kind":"k42"}';
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m08 CASCADE;
DROP SCHEMA
CREATE SCHEMA m08;
CREATE SCHEMA
SET search_path = m08;
SET
CREATE TABLE docs (id int PRIMARY KEY, body jsonb NOT NULL);
CREATE TABLE
INSERT INTO docs VALUES
 (1, '{"name":"Pen","price":2,"tags":["office","cheap"],"stock":{"msk":5,"spb":0}}'),
 (2, '{"name":"Book","price":15,"tags":["read"],"stock":{"msk":0}}'),
 (3, '{"name":"Lamp","price":"30","tags":[],"discount":null}');
INSERT 0 3
-- json keeps the text, jsonb normalizes it
SELECT '{"b":1,  "a":2, "b":3}'::json AS j, '{"b":1,  "a":2, "b":3}'::jsonb AS jb;
           j            |        jb        
------------------------+------------------
 {"b":1,  "a":2, "b":3} | {"a": 2, "b": 3}
(1 row)

-- getting values out: -> keeps jsonb, ->> gives text
SELECT body -> 'name' AS j, body ->> 'name' AS t, body #>> '{tags,0}' AS first_tag,
       body -> 'tags' -> -1 AS last_tag, body['stock']['msk'] AS msk, body -> 'nope' AS missing
FROM docs WHERE id = 1;
   j   |  t  | first_tag | last_tag | msk | missing 
-------+-----+-----------+----------+-----+---------
 "Pen" | Pen | office    | "cheap"  | 5   | 
(1 row)

-- the comparison trap: jsonb 'Pen' is not the text Pen
SELECT id FROM docs WHERE body -> 'name' = 'Pen';
ERROR:  invalid input syntax for type json
LINE 1: SELECT id FROM docs WHERE body -> 'name' = 'Pen';
                                                   ^
DETAIL:  Token "Pen" is invalid.
CONTEXT:  JSON data, line 1: Pen
SELECT id FROM docs WHERE body ->> 'name' = 'Pen';
 id 
----
  1
(1 row)

-- price is a number in documents 1 and 2 and a string in document 3
SELECT id, jsonb_typeof(body -> 'price') AS price_type, (body ->> 'price')::numeric AS price FROM docs ORDER BY id;
 id | price_type | price 
----+------------+-------
  1 | number     |     2
  2 | number     |    15
  3 | string     |    30
(3 rows)

SELECT id FROM docs WHERE (body ->> 'price')::numeric > 10 ORDER BY id;
 id 
----
  2
  3
(2 rows)

-- JSON null is not SQL NULL
SELECT id, body -> 'discount' IS NULL AS sql_null, body ->> 'discount' IS NULL AS text_null,
       jsonb_typeof(body -> 'discount') AS kind FROM docs ORDER BY id;
 id | sql_null | text_null | kind 
----+----------+-----------+------
  1 | t        | t         | 
  2 | t        | t         | 
  3 | f        | t         | null
(3 rows)

-- searching: containment, key existence, array element
SELECT id FROM docs WHERE body @> '{"tags":["cheap"]}';
 id 
----
  1
(1 row)

SELECT id FROM docs WHERE body ? 'discount';
 id 
----
  3
(1 row)

SELECT id FROM docs WHERE body -> 'tags' ? 'read';
 id 
----
  2
(1 row)

-- a GIN index serves the search on a bigger table
CREATE TABLE big (id int PRIMARY KEY, body jsonb NOT NULL);
CREATE TABLE
INSERT INTO big SELECT i, jsonb_build_object('kind', 'k' || (i % 500), 'tags', jsonb_build_array('t' || (i % 7))) FROM generate_series(1, 100000) i;
INSERT 0 100000
ANALYZE big;
ANALYZE
SET max_parallel_workers_per_gather = 0;
SET
EXPLAIN (COSTS OFF) SELECT id FROM big WHERE body @> '{"kind":"k42"}';
                  QUERY PLAN                  
----------------------------------------------
 Seq Scan on big
   Filter: (body @> '{"kind": "k42"}'::jsonb)
(2 rows)

CREATE INDEX big_body_gin ON big USING gin (body);
CREATE INDEX
ANALYZE big;
ANALYZE
EXPLAIN (COSTS OFF) SELECT id FROM big WHERE body @> '{"kind":"k42"}';
                       QUERY PLAN                       
--------------------------------------------------------
 Bitmap Heap Scan on big
   Recheck Cond: (body @> '{"kind": "k42"}'::jsonb)
   ->  Bitmap Index Scan on big_body_gin
         Index Cond: (body @> '{"kind": "k42"}'::jsonb)
(4 rows)
```

### Разбор

- `json` вернул текст как есть, `jsonb` — нормализованный документ: пробелы убраны, дубликат ключа `b` заменён последним значением.
- `->` вернул `"Pen"` как `jsonb` (с кавычками), `->>` — текст `Pen`; `#>>` ходит по пути, отрицательный индекс `-1` берёт последний элемент массива; отсутствующий ключ даёт `NULL`.
- `body -> 'name' = 'Pen'` — ошибка: справа `Pen` читается как `jsonb`, а это не корректный JSON (строка в JSON пишется в двойных кавычках). Для сравнения с текстом нужен `->>`.
- Цена у третьего документа — строка: `jsonb_typeof` показывает `string`, и сравнение выполняется после приведения `::numeric`. Значение, не являющееся числом, вызвало бы ошибку приведения для всего запроса.
- JSON-`null` отличается от отсутствия ключа: `body -> 'discount' IS NULL` ложно только у документа 3, у которого `jsonb_typeof` — `null`; `->>` возвращает SQL-`NULL` в обоих случаях.
- `@>`, `?` и `-> … ?` нашли документы 1, 3 и 2 соответственно.
- На 100 000 документов поиск `@>` без индекса — `Seq Scan`, а после `GIN` — `Bitmap Index Scan`.

## Когда что использовать

| Данные | Подходит | Не подходит, лучше |
|---|---|---|
| свойства разной структуры, которые читают целиком | `jsonb` | отдельный столбец на каждое свойство |
| поля, по которым фильтруют, соединяют и проверяют ограничениями | обычные столбцы | `jsonb`: нет внешних ключей и типов |
| поиск по содержимому документа | `jsonb` + GIN-индекс | `json`: нельзя индексировать |
| точный текст документа должен сохраниться | `json` или `text` | `jsonb`: нормализует |
| полнотекстовый поиск и ранжирование | специализированный поиск ([OpenSearch](../../../opensearch/overview.ru.md)) | операторы `jsonb` |

Сравнение с аналогами: документные базы (MongoDB и подобные) хранят документы как основную модель, а PostgreSQL сочетает их со строгими таблицами и транзакциями. Для параметров запроса и ответов API те же структуры описывают [структурированные ответы моделей](../../../llm/modules/04-structured-output/basics.ru.md).

## Попробуйте сами

1. Сравните `body -> 'name' = '"Pen"'` (с двойными кавычками внутри строки). Что вернётся?
2. Измените цену первого документа функцией `jsonb_set(body, '{price}', '3')`. Изменится ли строка в таблице?
3. Что произойдёт при `(body ->> 'price')::numeric`, если в одном документе цена — `"abc"`?

<details>
<summary>Ответы</summary>

1. Строка с документом 1: справа корректный JSON-литерал `"Pen"` (проверено запуском).
2. Нет: `SELECT jsonb_set(…)` возвращает новый документ (в примере `3` против прежнего `2`); изменить строку можно только `UPDATE docs SET body = jsonb_set(…)`.
3. Весь запрос завершится ошибкой `invalid input syntax for type numeric: "abc"`: приведение выполняется для каждой проверяемой строки. Поэтому числовые поля, по которым фильтруют, лучше держать обычными столбцами.

</details>

## Ошибки новичка

- ❌ `body -> 'name' = 'Pen'` → ✅ `body ->> 'name' = 'Pen'` для сравнения текста.
- ❌ Сравнивать числа как текст → ✅ приводить: `(body ->> 'price')::numeric`.
- ❌ Складывать всё в одну колонку `jsonb` → ✅ для устойчивых важных полей — колонки.
- ❌ Ждать сохранения порядка ключей в `jsonb` → ✅ он не сохраняется.

## Итоги

- `jsonb` хранит документ в разобранном виде, поддерживает индексы и не сохраняет пробелы и порядок ключей; `json` хранит текст как есть.
- `->` возвращает `jsonb`, `->>` — текст; для сравнения с текстом и приведения чисел берут `->>`.
- JSON-`null` не то же самое, что отсутствие ключа; число в виде строки требует приведения типа.
- `@>` и `?` ищут по содержимому; GIN-индекс заменяет `Seq Scan` на `Bitmap Index Scan`.
- Стабильные и важные поля остаются обычными столбцами с типами и ограничениями.

**Дальше:** запросы к любым данным становятся медленными, когда растёт нагрузка. Как найти причину по плану выполнения, — в [модуле 09](../09-performance-explain/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [PostgreSQL 17: типы JSON](https://www.postgresql.org/docs/17/datatype-json.html)
- [PostgreSQL 17: функции и операторы JSON](https://www.postgresql.org/docs/17/functions-json.html)
