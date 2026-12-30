---
title: "Практикум: Резервные копии и восстановление"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: Резервные копии и восстановление

🌐 **Русский** · [English](practice.en.md)

Логические копии: выгрузка, восстановление и роли. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер запускается в отдельном контейнере `pg-practice` без открытых портов, а команды выполняет `psql` внутри него.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash на Windows: не переписывать пути внутри контейнеров
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
```

```text
server is ready
```

## Часть 1. Выгрузить и восстановить

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
createdb -U postgres shop
psql -U postgres -d shop -c "CREATE TABLE c (id int PRIMARY KEY, name text);
  CREATE TABLE o (id int PRIMARY KEY, c int REFERENCES c);
  INSERT INTO c VALUES (1,'a'),(2,'b'); INSERT INTO o VALUES (1,1)"

pg_dump -U postgres -d shop -f /tmp/shop.sql        # plain SQL
pg_dump -U postgres -Fc -d shop -f /tmp/shop.dump   # custom format

createdb -U postgres restored
pg_restore -U postgres -d restored /tmp/shop.dump
psql -U postgres -d restored -c "SELECT count(*) FROM c"
EOF
```

```text
CREATE TABLE
CREATE TABLE
INSERT 0 2
INSERT 0 1
 count
-------
     2
(1 row)
```

**Проверка:** В восстановленной базе две строки.

## Часть 2. Что внутри дампа

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
grep -c '^COPY' /tmp/shop.sql
pg_restore -l /tmp/shop.dump | grep -E 'TABLE|CONSTRAINT' | sed 's/^[0-9]*; [0-9]* [0-9]* //'
EOF
```

```text
2
TABLE public c postgres
TABLE public o postgres
TABLE DATA public c postgres
TABLE DATA public o postgres
CONSTRAINT public c c_pkey postgres
CONSTRAINT public o o_pkey postgres
FK CONSTRAINT public o o_c_fkey postgres
```

**Проверка:** Оглавление custom-формата позволяет восстанавливать выборочно.

## Часть 3. Восстановление из SQL

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
createdb -U postgres restored_sql
psql -U postgres -d restored_sql -X -v ON_ERROR_STOP=1 --single-transaction -f /tmp/shop.sql
psql -U postgres -d restored_sql -X -v ON_ERROR_STOP=1 --single-transaction -f /tmp/shop.sql 2>&1 | grep ERROR
EOF
```

```text
SET
SET
SET
SET
SET
SET
 set_config
------------

(1 row)

SET
SET
SET
SET
SET
SET
CREATE TABLE
ALTER TABLE
CREATE TABLE
ALTER TABLE
COPY 2
…
```

**Проверка:** Первый раз успех; повторно — ошибка «already exists», и из-за `--single-transaction` ничего не меняется.

## Часть 4. Ошибка и восстановление одной таблицы

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
psql -U postgres -d shop -X -c "DELETE FROM o"
pg_restore -U postgres -d shop --data-only --table=o /tmp/shop.dump
psql -U postgres -d shop -X -c "SELECT count(*) FROM o"
EOF
```

```text
DELETE 1
 count
-------
     1
(1 row)
```

**Проверка:** Строка вернулась.

## Часть 5. Роли не входят в дамп базы

```bash
docker exec -i pg-practice sh -c 'exec sh 2>&1' <<'EOF'
psql -U postgres -X -c "CREATE ROLE shopper LOGIN"
pg_dumpall -U postgres --globals-only -f /tmp/globals.sql
grep 'shopper' /tmp/globals.sql
EOF
```

```text
CREATE ROLE
CREATE ROLE shopper;
ALTER ROLE shopper WITH NOSUPERUSER INHERIT NOCREATEROLE NOCREATEDB LOGIN NOREPLICATION NOBYPASSRLS;
```

**Проверка:** Роли выгружает `pg_dumpall --globals-only`.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [Резервные копии и восстановление](overview.ru.md)
