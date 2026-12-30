---
title: "Практикум: Основы PostgreSQL"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 01-postgresql-basics
part: 1
tags: [postgresql, architecture, client-server, database, schema, table, psql]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: Основы PostgreSQL

🌐 **Русский** · [English](practice.en.md)

Схема, таблица и путь поиска в psql. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Первая таблица

```bash
q -d learn <<'SQL'
CREATE SCHEMA app;
CREATE TABLE app.users (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL
);
INSERT INTO app.users (name) VALUES ('Ada'), ('Linus') RETURNING *;
SQL
```

```text
CREATE SCHEMA
CREATE TABLE
 id | name
----+-------
  1 | Ada
  2 | Linus
(2 rows)

INSERT 0 2
```

**Проверка:** В схеме `app` есть таблица с двумя строками.

```bash
q -d learn <<'SQL'
SELECT * FROM users;
-- ERROR:  relation "users" does not exist
SELECT * FROM app.users;   -- работает
SQL
```

```text
ERROR:  relation "users" does not exist
LINE 1: SELECT * FROM users;
                      ^
 id | name
----+-------
  1 | Ada
  2 | Linus
(2 rows)
```

**Проверка:** Без схемы имя не находится, пока схема не в `search_path`.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [Основы PostgreSQL](overview.ru.md)
