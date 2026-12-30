---
title: "Практикум: MVCC и VACUUM"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: MVCC и VACUUM

🌐 **Русский** · [English](practice.en.md)

Версии строк, `xmin`/`xmax` и очистка. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Версии строки

```bash
q -d learn <<'SQL'
CREATE TABLE orders (id int PRIMARY KEY, status text NOT NULL, total numeric NOT NULL)
  WITH (autovacuum_enabled = false);  -- only for the experiment
INSERT INTO orders VALUES (1,'new',500),(2,'new',700);
SELECT ctid, xmin, xmax, * FROM orders ORDER BY id;
UPDATE orders SET status='paid' WHERE id=1;
SELECT ctid, xmin, xmax, * FROM orders ORDER BY id;
SQL
```

```text
CREATE TABLE
INSERT 0 2
 ctid  | xmin | xmax | id | status | total
-------+------+------+----+--------+-------
 (0,1) |  741 |    0 |  1 | new    |   500
 (0,2) |  741 |    0 |  2 | new    |   700
(2 rows)

UPDATE 1
 ctid  | xmin | xmax | id | status | total
-------+------+------+----+--------+-------
 (0,3) |  742 |    0 |  1 | paid   |   500
 (0,2) |  741 |    0 |  2 | new    |   700
(2 rows)
```

**Проверка:** После `UPDATE` у строки новое место и новый `xmin`.

```bash
q -d learn <<'SQL'
CREATE EXTENSION pageinspect;
SELECT lp, t_xmin, t_xmax, t_ctid FROM heap_page_items(get_raw_page('orders',0));
SQL
```

```text
CREATE EXTENSION
 lp | t_xmin | t_xmax | t_ctid
----+--------+--------+--------
  1 |    741 |    742 | (0,3)
  2 |    741 |      0 | (0,2)
  3 |    742 |      0 | (0,3)
(3 rows)
```

**Проверка:** Старая версия всё ещё лежит на странице.

## Часть 2. Распухание и VACUUM

```bash
q -d learn <<'SQL'
CREATE TABLE stock (id int PRIMARY KEY, qty int NOT NULL, note text NOT NULL)
  WITH (autovacuum_enabled = false);
INSERT INTO stock SELECT g, 0, repeat('x',50) FROM generate_series(1,100000) g;
VACUUM ANALYZE stock;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 9096 kB
UPDATE stock SET qty = qty + 1;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 18 MB
VACUUM stock;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 18 MB
UPDATE stock SET qty = qty + 1;
SELECT pg_size_pretty(pg_relation_size('stock'));  -- 18 MB
SQL
```

```text
CREATE TABLE
INSERT 0 100000
VACUUM
 pg_size_pretty
----------------
 9096 kB
(1 row)

UPDATE 100000
 pg_size_pretty
----------------
 18 MB
(1 row)

VACUUM
 pg_size_pretty
----------------
 18 MB
(1 row)

UPDATE 100000
 pg_size_pretty
…
```

**Проверка:** `VACUUM` не уменьшил файл, но освобождённое место использовано повторно.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [MVCC и VACUUM](overview.ru.md)
