---
title: "Проектирование схемы: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Проектирование схемы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DDL и ограничения](../06-ddl-and-constraints/basics.ru.md), [реляционная модель](../01-relational-model/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 06](../06-ddl-and-constraints/basics.ru.md) ограничения изучались по одному, а в [модуле 01](../01-relational-model/basics.ru.md) — реляционная модель. Теперь они собираются в схему. К концу модуля читатель умеет:

- находить в плоской таблице аномалии обновления, вставки и удаления;
- разбивать данные на таблицы, связывать их ключами и оформлять связь «многие ко многим»;
- переносить правила предметной области в ограничения схемы.

## Модель: каждый факт в одном месте

**Проектирование схемы** — выбор таблиц, ключей и ограничений так, чтобы каждый факт хранился в **одном месте**, а недопустимые состояния были невозможны. Аналогия — картотека библиотеки: адрес читателя записан в одной карточке читателя, а в карточках выдачи стоит только номер читателя; при переезде исправляют одну карточку. Процесс разбиения плоской таблицы на связанные называется **нормализацией** (normalization). Исключение — осознанное дублирование исторического факта (цена на момент заказа).

```mermaid
erDiagram
  CUSTOMERS ||--o{ ORDERS : places
  ORDERS ||--|{ ORDER_ITEMS : contains
  PRODUCTS ||--o{ ORDER_ITEMS : "is in"
```

## Подготовка

Все примеры выполняются подряд в пустой базе данных PostgreSQL 17 через `psql`: таблицы создаются в самих примерах, дополнительной подготовки не нужно. Таблицы сценария (`accounts`, `plans`, `subscriptions`) отдельные и с таблицами разделов не пересекаются.

## Проблема плоской таблицы

Все данные заказа в одной таблице:

```sql
CREATE TABLE orders_flat (order_id int, customer_name text, customer_email text, product text, price numeric(8,2), qty int);
INSERT INTO orders_flat VALUES (1,'Ann','ann@x.com','Pen',1.50,10),(1,'Ann','ann@x.com','Book',12.00,1),(2,'Ann','ann@x.com','Pen',1.50,3),(3,'Bob','bob@x.com','Lamp',30.00,1);
```

Email Ann повторяется в трёх строках. Обновим его в одной строке:

```sql
UPDATE orders_flat SET customer_email = 'ann@new.com' WHERE order_id = 1 AND product = 'Pen';
SELECT DISTINCT customer_name, customer_email FROM orders_flat ORDER BY 1, 2;
```

```text
 customer_name | customer_email
---------------+----------------
 Ann           | ann@new.com
 Ann           | ann@x.com
 Bob           | bob@x.com
(3 rows)
```

Теперь у Ann два разных email: **аномалия обновления** (update anomaly). Дублирование приводит и к аномалиям вставки (нельзя завести клиента без заказа) и удаления (удалив последний заказ, теряем клиента).

## Нормализация

Решение — разнести сущности по таблицам и связать внешними ключами (нормальные формы подробно — в [модуле 01](../01-relational-model/advanced.ru.md)):

```sql
CREATE TABLE customers (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL, email text NOT NULL UNIQUE);
CREATE TABLE products (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL UNIQUE, price numeric(8,2) NOT NULL CHECK (price >= 0));
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NOT NULL REFERENCES customers(id), placed date NOT NULL DEFAULT current_date);
CREATE TABLE order_items (order_id int NOT NULL REFERENCES orders(id) ON DELETE CASCADE, product_id int NOT NULL REFERENCES products(id), qty int NOT NULL CHECK (qty > 0), unit_price numeric(8,2) NOT NULL, PRIMARY KEY (order_id, product_id));
CREATE INDEX ON order_items (product_id);
INSERT INTO customers (name, email) VALUES ('Ann','ann@x.com'),('Bob','bob@x.com');
INSERT INTO products (name, price) VALUES ('Pen',1.50),('Book',12.00),('Lamp',30.00);
INSERT INTO orders VALUES (1,1,'2026-01-10'),(2,1,'2026-01-11'),(3,2,'2026-01-12');
INSERT INTO order_items VALUES (1,1,10,1.50),(1,2,1,12.00),(2,1,3,1.50),(3,3,1,30.00);
```

Теперь email хранится один раз:

```sql
UPDATE customers SET email = 'ann@new.com' WHERE name = 'Ann';
SELECT c.name, c.email, o.id AS order_id, p.name AS product, i.qty, i.unit_price FROM customers c JOIN orders o ON o.customer_id = c.id JOIN order_items i ON i.order_id = o.id JOIN products p ON p.id = i.product_id ORDER BY o.id, p.id;
```

```text
 name |    email    | order_id | product | qty | unit_price
------+-------------+----------+---------+-----+------------
 Ann  | ann@new.com |        1 | Pen     |  10 |       1.50
 Ann  | ann@new.com |        1 | Book    |   1 |      12.00
 Ann  | ann@new.com |        2 | Pen     |   3 |       1.50
 Bob  | bob@x.com   |        3 | Lamp    |   1 |      30.00
(4 rows)
```

Заметьте столбец `unit_price` в `order_items`: это **снимок цены** на момент заказа. Если взять цену из `products`, то после изменения цены итоги старых заказов «поплывут»:

```sql
UPDATE products SET price = 2.00 WHERE name = 'Pen';
SELECT o.id, sum(i.qty * i.unit_price) AS total_snapshot, sum(i.qty * p.price) AS total_if_current FROM orders o JOIN order_items i ON i.order_id = o.id JOIN products p ON p.id = i.product_id GROUP BY o.id ORDER BY o.id;
```

```text
 id | total_snapshot | total_if_current
----+----------------+------------------
  1 |          27.00 |            32.00
  2 |           4.50 |             6.00
  3 |          30.00 |            30.00
(3 rows)
```

`total_snapshot` — правильный итог (27,00 при заказе), `total_if_current` — искажённый. Это пример разумного дублирования: исторический факт не должен меняться вслед за справочником.

Ключи и ссылки защищают целостность:

```sql
INSERT INTO order_items VALUES (1, 1, 5, 1.50);
```

```text
ERROR:  duplicate key value violates unique constraint "order_items_pkey"
DETAIL:  Key (order_id, product_id)=(1, 1) already exists.
```

```sql
INSERT INTO orders VALUES (9, 99, '2026-02-01');
```

```text
ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "customers".
```

## Связь «многие ко многим»

Студент проходит много курсов, на курсе много студентов. Нужна таблица-связка; её составной первичный ключ запрещает дубли, а столбцы связи (`grade`) описывают сам факт участия:

```sql
CREATE TABLE students (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE courses (id int PRIMARY KEY, title text NOT NULL);
CREATE TABLE enrollments (student_id int REFERENCES students(id) ON DELETE CASCADE, course_id int REFERENCES courses(id) ON DELETE CASCADE, grade int CHECK (grade BETWEEN 1 AND 5), PRIMARY KEY (student_id, course_id));
INSERT INTO students VALUES (1,'Ann'),(2,'Bob'); INSERT INTO courses VALUES (10,'SQL'),(20,'Go');
INSERT INTO enrollments VALUES (1,10,5),(1,20,4),(2,10,3);
```

```sql
SELECT s.name, count(*) AS courses, round(avg(e.grade), 2) AS avg_grade FROM students s JOIN enrollments e ON e.student_id = s.id GROUP BY s.name ORDER BY s.name;
```

```text
 name | courses | avg_grade
------+---------+-----------
 Ann  |       2 |      4.50
 Bob  |       1 |      3.00
(2 rows)
```

```sql
INSERT INTO enrollments VALUES (1,10,2);
```

```text
ERROR:  duplicate key value violates unique constraint "enrollments_pkey"
DETAIL:  Key (student_id, course_id)=(1, 10) already exists.
```

## Соглашения об именах

| Что | Соглашение |
|---|---|
| Таблицы и столбцы | `snake_case`, без пробелов и регистра в кавычках |
| Таблица | существительное, чаще множественное число (`orders`) |
| Первичный ключ | `id` или `<таблица>_id` — единообразно по всей схеме |
| Внешний ключ | `<сущность>_id` (`customer_id`) |
| Время | `created_at`, `updated_at`, `deleted_at` (`timestamptz`) |
| Логические | `is_active`, `has_...` или просто `active` |
| Ограничения и индексы | явные имена: `orders_customer_id_fkey`, `accounts_email_active` |

## Сценарий: подписки и правила в самой схеме

Три приёма, которые переносят правила предметной области из приложения в схему: уникальность только среди «живых» записей при мягком удалении, справочник с внешним ключом и запрет пересекающихся периодов. Для запрета пересечений нужно расширение `btree_gist`.

```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;

-- 1. Soft delete: an email must be unique only among live accounts
CREATE TABLE accounts (
  id         int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  email      text NOT NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  deleted_at timestamptz
);
CREATE UNIQUE INDEX accounts_email_live ON accounts (lower(email)) WHERE deleted_at IS NULL;
INSERT INTO accounts (email) VALUES ('ann@x.com');
INSERT INTO accounts (email) VALUES ('ANN@x.com');
UPDATE accounts SET deleted_at = now() WHERE email = 'ann@x.com';
INSERT INTO accounts (email) VALUES ('ann@x.com');
SELECT id, email, deleted_at IS NOT NULL AS deleted FROM accounts ORDER BY id;

-- 2. A fixed set of values and a business rule in the schema
CREATE TABLE plans (code text PRIMARY KEY, monthly_price numeric(8,2) NOT NULL CHECK (monthly_price >= 0));
INSERT INTO plans VALUES ('free', 0), ('pro', 9.90);
CREATE TABLE subscriptions (
  id         int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  account_id int NOT NULL REFERENCES accounts(id),
  plan       text NOT NULL REFERENCES plans(code),
  period     daterange NOT NULL,
  EXCLUDE USING gist (account_id WITH =, period WITH &&)
);
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'free', '[2026-01-01,2026-03-01)');
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'pro', '[2026-02-01,2026-04-01)');
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'pro', '[2026-03-01,2026-04-01)');
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'gold', '[2026-05-01,2026-06-01)');

-- 3. The schema answers the question without application code
SELECT a.email, s.plan, lower(s.period) AS starts, upper(s.period) AS ends
FROM subscriptions s JOIN accounts a ON a.id = s.account_id
WHERE s.period @> DATE '2026-03-15'
ORDER BY s.id;
```

```text
CREATE EXTENSION IF NOT EXISTS btree_gist;
CREATE EXTENSION
-- 1. Soft delete: an email must be unique only among live accounts
CREATE TABLE accounts (
  id         int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  email      text NOT NULL,
  created_at timestamptz NOT NULL DEFAULT now(),
  deleted_at timestamptz
);
CREATE TABLE
CREATE UNIQUE INDEX accounts_email_live ON accounts (lower(email)) WHERE deleted_at IS NULL;
CREATE INDEX
INSERT INTO accounts (email) VALUES ('ann@x.com');
INSERT 0 1
INSERT INTO accounts (email) VALUES ('ANN@x.com');
ERROR:  duplicate key value violates unique constraint "accounts_email_live"
DETAIL:  Key (lower(email))=(ann@x.com) already exists.
UPDATE accounts SET deleted_at = now() WHERE email = 'ann@x.com';
UPDATE 1
INSERT INTO accounts (email) VALUES ('ann@x.com');
INSERT 0 1
SELECT id, email, deleted_at IS NOT NULL AS deleted FROM accounts ORDER BY id;
 id |   email   | deleted 
----+-----------+---------
  1 | ann@x.com | t
  3 | ann@x.com | f
(2 rows)

-- 2. A fixed set of values and a business rule in the schema
CREATE TABLE plans (code text PRIMARY KEY, monthly_price numeric(8,2) NOT NULL CHECK (monthly_price >= 0));
CREATE TABLE
INSERT INTO plans VALUES ('free', 0), ('pro', 9.90);
INSERT 0 2
CREATE TABLE subscriptions (
  id         int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  account_id int NOT NULL REFERENCES accounts(id),
  plan       text NOT NULL REFERENCES plans(code),
  period     daterange NOT NULL,
  EXCLUDE USING gist (account_id WITH =, period WITH &&)
);
CREATE TABLE
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'free', '[2026-01-01,2026-03-01)');
INSERT 0 1
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'pro', '[2026-02-01,2026-04-01)');
ERROR:  conflicting key value violates exclusion constraint "subscriptions_account_id_period_excl"
DETAIL:  Key (account_id, period)=(3, [2026-02-01,2026-04-01)) conflicts with existing key (account_id, period)=(3, [2026-01-01,2026-03-01)).
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'pro', '[2026-03-01,2026-04-01)');
INSERT 0 1
INSERT INTO subscriptions (account_id, plan, period) VALUES (3, 'gold', '[2026-05-01,2026-06-01)');
ERROR:  insert or update on table "subscriptions" violates foreign key constraint "subscriptions_plan_fkey"
DETAIL:  Key (plan)=(gold) is not present in table "plans".
-- 3. The schema answers the question without application code
SELECT a.email, s.plan, lower(s.period) AS starts, upper(s.period) AS ends
FROM subscriptions s JOIN accounts a ON a.id = s.account_id
WHERE s.period @> DATE '2026-03-15'
ORDER BY s.id;
   email   | plan |   starts   |    ends    
-----------+------+------------+------------
 ann@x.com | pro  | 2026-03-01 | 2026-04-01
(1 row)
```

### Разбор

- Раздел 1: частичный уникальный индекс `WHERE deleted_at IS NULL` по `lower(email)` отклонил `ANN@x.com` как дубликат живой записи, а после мягкого удаления тот же адрес зарегистрировался снова. Идентификатор 2 пропущен: неудавшаяся вставка израсходовала значение последовательности, и пропуски в идентификаторах — норма.
- Раздел 2: первая подписка добавлена. Вторая пересекается с ней по датам, и исключающее ограничение (`EXCLUDE USING gist`) отклонило её с сообщением `conflicting key value violates exclusion constraint`. Подписка, начинающаяся 1 марта, не пересекается: верхняя граница `)` исключается, а нижняя `[` включается. Тариф `gold` отклонён внешним ключом на справочник `plans`.
- Раздел 3: оператор `@>` («содержит») отвечает на вопрос «какая подписка действует 15 марта» без приложения: подходит только `pro`.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| данные меняются, нужна согласованность | нормализованная схема (3НФ) | одна плоская таблица |
| исторический факт (цена в заказе, адрес доставки) | копия значения в строке заказа | ссылка на изменяемый справочник |
| связь «многие ко многим» | таблица связи с составным ключом | массив идентификаторов в столбце |
| фиксированный набор значений | справочник с внешним ключом или `CHECK` | произвольный текст без проверки |
| «мягкое» удаление | частичный уникальный индекс по живым строкам | обычный `UNIQUE`: запретит повторную регистрацию |
| правило «периоды не пересекаются» | `EXCLUDE USING gist` | проверка в приложении: гонки |
| аналитика, чтение важнее записи | денормализованная витрина (см. [расширенные запросы](../14-advanced-queries/basics.ru.md)) | нормализация до предела |

Сравнение с аналогами: Нормализованная схема — выбор по умолчанию для транзакционных систем. В документных базах ([MongoDB](../../../mongodb/overview.ru.md)) данные чаще вкладывают в один документ и дублируют: чтение быстрее, но обновление дубликатов ложится на приложение. Для аналитики схему намеренно денормализуют (звезда, широкие таблицы; см. [ClickHouse](../../../clickhouse/overview.ru.md)). Нормальные формы подробно разобраны в [модуле 01](../01-relational-model/advanced.ru.md), типы и ограничения — в [модуле 06](../06-ddl-and-constraints/basics.ru.md). ORM ([модуль 16](../16-sql-in-applications/basics.ru.md)) генерирует схему по классам, но решение о ключах и ограничениях остаётся за разработчиком.

## Попробуйте сами

1. Почему обычный `UNIQUE (email)` мешает мягкому удалению аккаунтов?
2. Зачем в `order_items` хранится `unit_price`, если цена есть в `products`?
3. Какой объект нужен для связи «многие ко многим» и где хранится оценка студента за курс?

<details>
<summary>Ответы</summary>

1. Удалённая строка остаётся в таблице и занимает адрес навсегда; частичный уникальный индекс `WHERE deleted_at IS NULL` проверяет только живые строки (раздел 1 сценария).
2. Это снимок цены на момент заказа: итог старых заказов не должен меняться вместе со справочником (раздел «Нормализация»).
3. Таблица связи с составным первичным ключом; оценка — её столбец, потому что описывает пару «студент — курс» (раздел «Многие ко многим»).

</details>

## Итоги

- Плоская таблица порождает аномалии обновления, вставки и удаления; нормализация хранит каждый факт один раз.
- Таблицы связываются первичными и внешними ключами; ограничения не дают сохранить неверные данные.
- Связь «многие ко многим» оформляется таблицей связи с составным ключом.
- Историческое значение (цена в заказе) копируется намеренно.
- Правила предметной области (уникальность живых строк, непересекающиеся периоды) выражаются ограничениями и индексами.

**Дальше:** схема готова, но запросы бывают сложнее соединений и группировок. Продвинутые приёмы — в [модуле 14](../14-advanced-queries/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Range Types](https://www.postgresql.org/docs/17/rangetypes.html)
- [PostgreSQL: JSON Types](https://www.postgresql.org/docs/17/datatype-json.html)
- [PostgreSQL: ltree](https://www.postgresql.org/docs/17/ltree.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
