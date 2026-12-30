---
title: "Практикум: Безопасность"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: Безопасность

🌐 **Русский** · [English](practice.en.md)

Роли и права: от схемы до таблицы и будущих объектов. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Роли

```bash
q -d learn <<'SQL'
CREATE DATABASE app;
\c app
CREATE ROLE app_read NOLOGIN;
CREATE ROLE alice LOGIN PASSWORD 'alice-pass';
GRANT app_read TO alice;

CREATE SCHEMA shop;
CREATE TABLE shop.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
INSERT INTO shop.orders VALUES (1, 'acme', 10), (2, 'globex', 20);
SQL
```

```text
CREATE DATABASE
You are now connected to database "app" as user "postgres".
CREATE ROLE
CREATE ROLE
GRANT ROLE
CREATE SCHEMA
CREATE TABLE
INSERT 0 2
```

**Проверка:** База `app`, роли и таблица.

## Часть 2. Привилегии по уровням

```bash
q -d app <<'SQL'
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT USAGE ON SCHEMA shop TO app_read;
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT SELECT ON ALL TABLES IN SCHEMA shop TO app_read;
SET ROLE alice;
SELECT count(*) FROM shop.orders;
DELETE FROM shop.orders;
RESET ROLE;
SQL
```

```text
SET
ERROR:  permission denied for schema shop
LINE 1: SELECT * FROM shop.orders;
                      ^
RESET
GRANT
SET
ERROR:  permission denied for table orders
RESET
GRANT
SET
 count
-------
     2
(1 row)

ERROR:  permission denied for table orders
RESET
```

**Проверка:** Нужны и `USAGE` на схему, и право на таблицу.

## Часть 3. Будущие таблицы

```bash
q -d app <<'SQL'
CREATE TABLE shop.later (id int);
SET ROLE alice; SELECT * FROM shop.later; RESET ROLE;

ALTER DEFAULT PRIVILEGES IN SCHEMA shop GRANT SELECT ON TABLES TO app_read;
CREATE TABLE shop.later2 (id int);
SET ROLE alice; SELECT count(*) FROM shop.later2; RESET ROLE;
SQL
```

```text
CREATE TABLE
SET
ERROR:  permission denied for table later
RESET
ALTER DEFAULT PRIVILEGES
CREATE TABLE
SET
 count
-------
     0
(1 row)

RESET
```

**Проверка:** Права по умолчанию действуют только на таблицы, созданные после них.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [Безопасность](overview.ru.md)
