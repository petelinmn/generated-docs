---
title: "Практикум: Соединения и подзапросы"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 04-joins-and-subqueries
part: 1
tags: [join, subquery, cte, lateral, set-operations]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: Соединения и подзапросы

🌐 **Русский** · [English](practice.en.md)

Соединения таблиц, подзапросы и CTE. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер запускается в отдельном контейнере `pg-practice` без открытых портов, а команды выполняет `psql` внутри него. Функция `q` передаёт SQL из терминала в `psql`.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash на Windows: не переписывать пути внутри контейнеров
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
q() { docker exec -i pg-practice sh -c 'exec psql -U postgres -X "$@" 2>&1' psql "$@"; }
```

```text
server is ready
```

## Часть 1. Данные для примеров

```bash
q -d learn <<'SQL'
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int, amount numeric(10,2) NOT NULL);
INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
INSERT INTO orders VALUES (10,1,50),(11,1,70),(12,2,20),(13,NULL,5);
SQL
```

```text
CREATE TABLE
CREATE TABLE
INSERT 0 3
INSERT 0 4
```

**Проверка:** Клиенты и заказы созданы.

## Часть 2. Типы соединений

```bash
q -d learn <<'SQL'
SELECT c.name, o.amount FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
-- Ann 50.00 | Ann 70.00 | Bob 20.00

SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
-- Ann 50.00 | Ann 70.00 | Bob 20.00 | Eve NULL
SQL
```

```text
 name | amount
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |  20.00
(3 rows)

 name | amount
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |  20.00
 Eve  |
(4 rows)
```

**Проверка:** `LEFT JOIN` сохранил клиента без заказов.

```bash
q -d learn <<'SQL'
SELECT c.name, o.id AS order_id
FROM customers c FULL JOIN orders o ON o.customer_id = c.id
ORDER BY c.id, o.id;
-- Ann 10 | Ann 11 | Bob 12 | Eve NULL | NULL 13
SQL
```

```text
 name | order_id
------+----------
 Ann  |       10
 Ann  |       11
 Bob  |       12
 Eve  |
      |       13
(5 rows)
```

**Проверка:** `FULL JOIN` показал и клиента без заказов, и заказ без клиента.

## Часть 3. ON, USING и псевдонимы таблиц

```bash
q -d learn <<'SQL'
CREATE TABLE employees (id int PRIMARY KEY, name text, manager_id int);
INSERT INTO employees VALUES (1,'Root',NULL),(2,'Mid',1),(3,'Leaf',2);

SELECT e.name, m.name AS manager
FROM employees e LEFT JOIN employees m ON m.id = e.manager_id
ORDER BY e.id;
-- Root NULL | Mid Root | Leaf Mid
SQL
```

```text
CREATE TABLE
INSERT 0 3
 name | manager
------+---------
 Root |
 Mid  | Root
 Leaf | Mid
(3 rows)
```

**Проверка:** Таблица соединена сама с собой.

## Часть 4. Есть ли связанная строка

```bash
q -d learn <<'SQL'
-- customers that have orders: Ann, Bob (each once)
SELECT name FROM customers c
WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);

-- customers without orders: Eve
SELECT name FROM customers c
WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
SQL
```

```text
 name
------
 Ann
 Bob
(2 rows)

 name
------
 Eve
(1 row)
```

**Проверка:** `EXISTS` и `NOT EXISTS`.

## Часть 5. WITH: имя для шага

```bash
q -d learn <<'SQL'
WITH totals AS (
    SELECT customer_id, sum(amount) AS total FROM orders GROUP BY customer_id
)
SELECT c.name, t.total
FROM customers c JOIN totals t ON t.customer_id = c.id
WHERE t.total > 30;
-- Ann 120.00
SQL
```

```text
 name | total
------+--------
 Ann  | 120.00
(1 row)
```

**Проверка:** CTE считает суммы, запрос отбирает.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [Соединения и подзапросы](overview.ru.md)
