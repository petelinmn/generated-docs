---
title: "Проектирование схемы и DDL: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 03-data-modeling-ddl
part: 1
tags: [foreign-key, constraints, dependencies, catalog, migrations]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Проектирование схемы и DDL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [продвинутую теорию](advanced.ru.md).

## Под капотом

Таблицы, столбцы и ограничения — это строки системных каталогов (`pg_class`, `pg_attribute`, `pg_constraint`). `UNIQUE`, `PRIMARY KEY` и `EXCLUDE` реализованы индексами; внешний ключ — внутренними триггерами.

```sql
SELECT conname, contype, confdeltype FROM pg_constraint
WHERE conrelid = 'order_items'::regclass ORDER BY 1;
```

```text
 order_items_order_id_fkey   | f | c
 order_items_pkey            | p |
 order_items_product_id_fkey | f | a
 order_items_quantity_check  | c |
```

`f` — внешний ключ, `p` — первичный, `c` — проверка; действие `c` — cascade, `a` — no action.

Добавление столбца с неизменяющимся значением по умолчанию не переписывает таблицу: значение хранится в каталоге.

```sql
ALTER TABLE products ADD COLUMN active boolean NOT NULL DEFAULT true;
SELECT atthasmissing FROM pg_attribute
WHERE attrelid = 'products'::regclass AND attname = 'active';   -- t
```

Изменяющееся (volatile) значение, например `clock_timestamp()`, потребует перезаписи.

## Блокировки и перезапись при ALTER TABLE

Уровень блокировки, взятой командой, виден в `pg_locks`, пока транзакция открыта:

```sql
BEGIN;
ALTER TABLE t ADD COLUMN note text;
SELECT mode FROM pg_locks WHERE relation = 't'::regclass AND pid = pg_backend_pid();
ROLLBACK;
```

| Команда | Режим | Чтение | Запись |
|---|---|---|---|
| `ADD COLUMN` | `AccessExclusiveLock` | ждёт | ждёт |
| `ADD CONSTRAINT ... CHECK ... NOT VALID` | `AccessExclusiveLock` | ждёт | ждёт |
| `VALIDATE CONSTRAINT` | `ShareUpdateExclusiveLock` | идёт | идёт |
| `CREATE INDEX` | `ShareLock` | идёт | ждёт |

Первые две команды берут самый строгий режим, но держат его недолго: строки они не читают. Опасна не длительность самой работы, а ожидание блокировки и очередь за ним.

Вторая часть цены — перезапись таблицы. Её видно по смене файла:

```sql
SELECT pg_relation_filenode('t');                 -- 16433
ALTER TABLE t ALTER COLUMN code TYPE varchar(20);  -- was varchar(10)
SELECT pg_relation_filenode('t');                 -- 16433
ALTER TABLE t ALTER COLUMN id TYPE bigint;        -- was int
SELECT pg_relation_filenode('t');                 -- 16447
```

Увеличение длины `varchar` меняет только каталог, а `int` → `bigint` переписывает таблицу и все её индексы под `AccessExclusiveLock`. Поэтому тип растущего ключа выбирают заранее.

## Справочник

| Возможность | Синтаксис |
|---|---|
| Составной ключ | `PRIMARY KEY (a, b)`, `FOREIGN KEY (a, b) REFERENCES t` |
| `NULL` как равные в уникальности | `UNIQUE NULLS NOT DISTINCT` |
| Запрет пересечений | `EXCLUDE USING gist (col WITH &&)` |
| Отложенная проверка | `DEFERRABLE INITIALLY DEFERRED` |
| Проверка позже | `NOT VALID`, затем `VALIDATE CONSTRAINT` (для `CHECK` и внешних ключей) |
| Копия структуры | `CREATE TABLE t (LIKE s INCLUDING ALL)` |
| Идемпотентность | `IF NOT EXISTS`, `IF EXISTS` |
| Комментарий | `COMMENT ON TABLE t IS '...'` |

Откладывать можно `UNIQUE`, `PRIMARY KEY`, `EXCLUDE` и внешние ключи; `CHECK` и `NOT NULL` проверяются сразу.

### Отложенный внешний ключ

Дочернюю строку можно вставить раньше родительской в одной транзакции:

```sql
CREATE TABLE tree (id int PRIMARY KEY, parent int REFERENCES tree DEFERRABLE INITIALLY DEFERRED);
BEGIN;
INSERT INTO tree VALUES (2, 1);
INSERT INTO tree VALUES (1, NULL);
COMMIT;                                    -- OK
BEGIN;
INSERT INTO tree VALUES (3, 42);           -- проходит
COMMIT;
-- ERROR:  insert or update on table "tree" violates foreign key constraint "tree_parent_fkey"
```

### Другие виды таблиц и столбцов

| Синтаксис | Смысл |
|---|---|
| `CREATE TEMP TABLE` | видна только своему сеансу и удаляется с ним |
| `CREATE UNLOGGED TABLE` | без WAL: быстрее, но очищается после сбоя |
| `serial`, `bigserial` | старый способ автонумерации; предпочтительны identity |
| `ALTER COLUMN c TYPE t` | сменить тип |
| `ALTER COLUMN c SET DEFAULT v`, `DROP DEFAULT` | значение по умолчанию |
| `ALTER COLUMN c SET NOT NULL`, `DROP NOT NULL` | обязательность |
| `RENAME COLUMN a TO b`, `RENAME TO t` | переименование |

`serial` не мешает вставить номер вручную, и следующая автоматическая вставка может столкнуться с ним:

```sql
CREATE TABLE old_s (id serial PRIMARY KEY);
INSERT INTO old_s VALUES (1);
INSERT INTO old_s DEFAULT VALUES;
-- ERROR:  duplicate key value violates unique constraint "old_s_pkey"
```

`CHECK` видит только проверяемую строку: правила, зависящие от других строк или внешних сервисов, им не выражают.

### Exclusion constraint

```sql
CREATE TABLE room_booking (during tsrange, EXCLUDE USING gist (during WITH &&));
INSERT INTO room_booking VALUES ('[2026-01-01 10:00,2026-01-01 11:00)');
INSERT INTO room_booking VALUES ('[2026-01-01 10:30,2026-01-01 12:00)');
-- ERROR:  conflicting key value violates exclusion constraint "room_booking_during_excl"
```

Чтобы добавить сравнение обычного столбца (`room WITH =`), нужно расширение `btree_gist`; без него:
`ERROR:  data type integer has no default operator class for access method "gist"`.

## Подвохи

### CHECK пропускает NULL

```sql
CREATE TABLE chk (x int CHECK (x > 0));
INSERT INTO chk VALUES (NULL);        -- INSERT 0 1
```

### UNIQUE допускает несколько NULL

```sql
CREATE TABLE u (x int UNIQUE);
INSERT INTO u VALUES (NULL), (NULL);  -- INSERT 0 2
```

### Составной внешний ключ с одним NULL не проверяется

```sql
CREATE TABLE pk (a int, b int, PRIMARY KEY (a, b));
CREATE TABLE fk (a int, b int, FOREIGN KEY (a, b) REFERENCES pk);
INSERT INTO fk VALUES (1, NULL);      -- INSERT 0 1, хотя a = 1 в pk нет
```

Это режим `MATCH SIMPLE` по умолчанию. Помогают `NOT NULL` или `MATCH FULL`.

### Приведение обрезает, а вставка — отказывает

```sql
SELECT 'abcdef'::varchar(3);          -- abc
CREATE TABLE s (v varchar(3));
INSERT INTO s VALUES ('abcd');        -- ERROR:  value too long for type character varying(3)
```

### numeric округляет и переполняется

```sql
SELECT 10.005::numeric(12,2);         -- 10.01
SELECT 1234.5::numeric(5,2);          -- ERROR:  numeric field overflow
```

### timestamp отбрасывает смещение

```sql
SET timezone = 'UTC';
SELECT '2026-01-01 12:00+03'::timestamptz, '2026-01-01 12:00+03'::timestamp;
-- 2026-01-01 09:00:00+00 | 2026-01-01 12:00:00
```

`timestamptz` хранит момент времени (не сам часовой пояс) и показывает его в поясе сеанса; `timestamp` молча игнорирует смещение.

### NOT VALID действует на любое обновление старой строки

```sql
-- в products есть строка с price = 10
ALTER TABLE products ADD CONSTRAINT price_low CHECK (price < 5) NOT VALID;
UPDATE products SET sku = 'A2' WHERE id = 1;
-- ERROR:  new row for relation "products" violates check constraint "price_low"
```

Цена не менялась, но новая версия строки проверяется целиком.

### Представление держит столбец

```sql
CREATE VIEW vo AS SELECT id, email FROM customers;
ALTER TABLE customers ALTER COLUMN email TYPE varchar(200);
-- ERROR:  cannot alter type of a column used by a view or rule
```

## Компромиссы и альтернативы

| Выбор | Плюс | Минус |
|---|---|---|
| суррогатный ключ | стабилен, компактен | нужен отдельный `UNIQUE` на бизнес-ключ |
| естественный ключ | несёт смысл | изменение расходится по ссылкам |
| `bigint` identity | мал и упорядочен | выдаётся сервером, угадываем |
| `uuid` | генерируется где угодно | больше; случайные значения хуже для локальности индекса |
| `jsonb` для атрибутов | гибкость | ограничения и ссылки выразить труднее |

## Вопросы с собеседований

**1. Чем `UNIQUE` отличается от `PRIMARY KEY`?**

<details><summary>Ответ</summary>

Первичный ключ один на таблицу и не допускает `NULL`; `UNIQUE` может быть несколько и по умолчанию допускает много `NULL`.

</details>

**2. Создаётся ли индекс для внешнего ключа?**

<details><summary>Ответ</summary>

Нет, только на стороне, на которую ссылаются (там уже есть `PRIMARY KEY` или `UNIQUE`).

</details>

**3. На что может ссылаться внешний ключ?**

<details><summary>Ответ</summary>

На столбцы первичного ключа или уникального ограничения (или подходящего уникального индекса).

</details>

**4. Подвох: пройдёт ли `NULL` проверку `CHECK (x > 0)`?**

<details><summary>Ответ</summary>

Да: нарушением считается только ложь.

</details>

**5. `RESTRICT` против `NO ACTION`?**

<details><summary>Ответ</summary>

`NO ACTION` может быть отложен до конца транзакции, `RESTRICT` — нет.

</details>

**6. Как добавить ограничение на большую таблицу без долгой блокировки?**

<details><summary>Ответ</summary>

`ADD CONSTRAINT ... NOT VALID`, потом `VALIDATE CONSTRAINT`.

</details>

**7. Как удалить значение enum?**

<details><summary>Ответ</summary>

Напрямую нельзя: создают новый тип и переводят на него столбцы.

</details>

**8. Что хранит `timestamptz`?**

<details><summary>Ответ</summary>

Момент времени в UTC; исходный пояс не сохраняется.

</details>

**9. Как запретить пересекающиеся бронирования?**

<details><summary>Ответ</summary>

Exclusion constraint по диапазону с `&&`; с номером комнаты — плюс `btree_gist`. Проверка в коде не выдерживает конкуренции.

</details>

**10. Подвох: добавление столбца с `DEFAULT` всегда переписывает таблицу?**

<details><summary>Ответ</summary>

Нет, только при volatile-значении.

</details>

**11. Зачем `lock_timeout` в миграции?**

<details><summary>Ответ</summary>

Чтобы ожидающий блокировку `ALTER` не задерживал очередь запросов за собой.

</details>

## Чек-лист code review

- Каждое правило предметной области выражено ограничением, а не только проверкой в приложении.
- У внешних ключей есть индекс там, где по ним соединяют или удаляют родителя.
- `ON DELETE CASCADE` стоит только на строках, не имеющих смысла без родителя.
- Миграция задаёт `lock_timeout`, а ограничения на больших таблицах добавляются через `NOT VALID`.
- Нет изменения типа, переписывающего большую таблицу, без плана.
- Индексы на рабочих таблицах строятся `CONCURRENTLY`, и после этого проверяется `indisvalid`.

## Связанные материалы

- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)
- [06 · Транзакции](../06-transactions/overview.ru.md)

## Источники

- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: CREATE TABLE](https://www.postgresql.org/docs/17/sql-createtable.html)
- [PostgreSQL 17: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL 17: date/time types](https://www.postgresql.org/docs/17/datatype-datetime.html)
- [PostgreSQL 17: btree_gist](https://www.postgresql.org/docs/17/btree-gist.html)
- [PostgreSQL 17: explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html)
