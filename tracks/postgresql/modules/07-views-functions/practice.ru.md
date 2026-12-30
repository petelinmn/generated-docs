---
title: "Практикум: Представления и функции"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 07-views-functions
part: 2
tags: [view, materialized-view, plpgsql, stored-procedure, trigger]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: Представления и функции

🌐 **Русский** · [English](practice.en.md)

Представления и функции SQL. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
CREATE TABLE products (
    id int PRIMARY KEY, name text NOT NULL,
    price numeric(10,2) NOT NULL, active boolean NOT NULL DEFAULT true
);
INSERT INTO products VALUES (1,'Pen',2,true), (2,'Book',15,true), (3,'Lamp',30,false);
SQL
```

```text
CREATE TABLE
INSERT 0 3
```

**Проверка:** Таблица товаров.

## Часть 2. Представления

```bash
q -d learn <<'SQL'
CREATE VIEW active_products AS
    SELECT id, name, price, active FROM products WHERE active;

SELECT id, name FROM active_products ORDER BY id;   -- 1 Pen | 2 Book
SQL
```

```text
CREATE VIEW
 id | name
----+------
  1 | Pen
  2 | Book
(2 rows)
```

**Проверка:** Представление показывает только активные товары.

## Часть 3. SQL-функции

```bash
q -d learn <<'SQL'
CREATE FUNCTION price_with_tax(price numeric, rate numeric DEFAULT 0.2) RETURNS numeric
LANGUAGE sql IMMUTABLE
RETURN round(price * (1 + rate), 2);

SELECT price_with_tax(10), price_with_tax(10, rate => 0.1);   -- 12.00 | 11.00
SQL
```

```text
CREATE FUNCTION
 price_with_tax | price_with_tax
----------------+----------------
          12.00 |          11.00
(1 row)
```

**Проверка:** Параметр со значением по умолчанию.

## Часть 4. Функции, возвращающие строки

```bash
q -d learn <<'SQL'
CREATE FUNCTION cheaper_than(limit_price numeric) RETURNS TABLE (id int, price numeric)
LANGUAGE sql STABLE AS $$
    SELECT id, price FROM products WHERE price < limit_price
$$;

SELECT * FROM cheaper_than(20) ORDER BY id;
SQL
```

```text
CREATE FUNCTION
 id | price
----+-------
  1 |  2.00
  2 | 15.00
(2 rows)
```

**Проверка:** Функция возвращает таблицу.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [Представления и функции](overview.ru.md)
