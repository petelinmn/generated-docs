---
title: "Практикум: SQL-запросы"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 02-sql-queries
part: 1
tags: [sql, select, where, group-by, having, order-by, limit, aggregates]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: SQL-запросы

🌐 **Русский** · [English](practice.en.md)

Отбор, агрегаты, группы и постраничный вывод. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
CREATE TABLE orders (
    id int PRIMARY KEY, customer text NOT NULL,
    amount numeric(10,2), status text NOT NULL, created date NOT NULL);
INSERT INTO orders VALUES
    (1,'Ada',25,'paid','2026-01-05'),     (2,'Ada',40,'paid','2026-01-20'),
    (3,'Linus',10,'new','2026-02-01'),    (4,'Linus',NULL,'new','2026-02-03'),
    (5,'Grace',90,'paid','2026-02-10'),   (6,'Grace',90,'canceled','2026-03-01');
SQL
```

```text
CREATE TABLE
INSERT 0 6
```

**Проверка:** Таблица из шести заказов.

## Часть 2. SELECT, WHERE, ORDER BY

```bash
q -d learn <<'SQL'
SELECT id, customer, amount
FROM orders
WHERE amount >= 30
ORDER BY amount DESC, id;
SQL
```

```text
 id | customer | amount
----+----------+--------
  5 | Grace    |  90.00
  6 | Grace    |  90.00
  2 | Ada      |  40.00
(3 rows)
```

**Проверка:** Три самых крупных заказа.

## Часть 3. Агрегаты и группы

```bash
q -d learn <<'SQL'
SELECT customer, count(*), count(amount), sum(amount), round(avg(amount),2) AS avg
FROM orders GROUP BY customer ORDER BY customer;
SQL
```

```text
 customer | count | count |  sum   |  avg
----------+-------+-------+--------+-------
 Ada      |     2 |     2 |  65.00 | 32.50
 Grace    |     2 |     2 | 180.00 | 90.00
 Linus    |     2 |     1 |  10.00 | 10.00
(3 rows)
```

**Проверка:** `count(amount)` не считает NULL.

```bash
q -d learn <<'SQL'
SELECT customer, sum(amount) AS total
FROM orders
WHERE status = 'paid'
GROUP BY customer
HAVING sum(amount) >= 50
ORDER BY total DESC;
-- Grace 90.00 | Ada 65.00
SQL
```

```text
 customer | total
----------+-------
 Grace    | 90.00
 Ada      | 65.00
(2 rows)
```

**Проверка:** `HAVING` отбирает группы.

## Часть 4. Ограничение вывода

```bash
q -d learn <<'SQL'
SELECT id FROM orders ORDER BY id LIMIT 2 OFFSET 2;        -- 3, 4
SELECT id FROM orders WHERE id > 2 ORDER BY id LIMIT 2;    -- 3, 4
SQL
```

```text
 id
----
  3
  4
(2 rows)

 id
----
  3
  4
(2 rows)
```

**Проверка:** Оба способа дают вторую страницу.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [SQL-запросы](overview.ru.md)
