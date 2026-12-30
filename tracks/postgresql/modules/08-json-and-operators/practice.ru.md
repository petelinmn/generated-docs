---
title: "Практикум: JSON и операторы"
lang: ru
track: postgresql
kind: module
doc: practice
slug: 08-json-and-operators
part: 2
tags: [jsonb, json, jsonpath, gin, operators]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Практикум: JSON и операторы

🌐 **Русский** · [English](practice.en.md)

`jsonb`: хранение, извлечение и поиск. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
CREATE TABLE docs (id int PRIMARY KEY, body jsonb NOT NULL);
INSERT INTO docs VALUES
 (1, '{"name":"Pen","price":2,"tags":["office","cheap"],"stock":{"msk":5,"spb":0}}'),
 (2, '{"name":"Book","price":15,"tags":["read"],"stock":{"msk":0}}'),
 (3, '{"name":"Lamp","price":"30","tags":[],"discount":null}');
SQL
```

```text
CREATE TABLE
INSERT 0 3
```

**Проверка:** Три документа.

## Часть 2. json или jsonb

```bash
q -d learn <<'SQL'
SELECT '{"b":1,  "a":2, "b":3}'::json  AS j,    -- {"b":1,  "a":2, "b":3}
       '{"b":1,  "a":2, "b":3}'::jsonb AS jb;   -- {"a": 2, "b": 3}
SQL
```

```text
           j            |        jb
------------------------+------------------
 {"b":1,  "a":2, "b":3} | {"a": 2, "b": 3}
(1 row)
```

**Проверка:** `json` хранит текст как есть, `jsonb` разбирает и убирает дубли ключей.

## Часть 3. Как достать значения

```bash
q -d learn <<'SQL'
SELECT body -> 'name'          AS j,       -- "Pen"    (jsonb)
       body ->> 'name'         AS t,       -- Pen      (text)
       body #>> '{tags,0}'     AS first,   -- office
       body -> 'tags' -> -1    AS last,    -- "cheap"
       body['stock']['msk']    AS msk,     -- 5
       body -> 'nope'          AS missing  -- NULL
FROM docs WHERE id = 1;
SQL
```

```text
   j   |  t  | first  |  last   | msk | missing
-------+-----+--------+---------+-----+---------
 "Pen" | Pen | office | "cheap" | 5   |
(1 row)
```

**Проверка:** `->` даёт jsonb, `->>` — текст.

## Часть 4. Поиск

```bash
q -d learn <<'SQL'
SELECT id FROM docs WHERE body @> '{"tags":["cheap"]}';   -- 1
SELECT id FROM docs WHERE body ? 'discount';              -- 3
SELECT id FROM docs WHERE body -> 'tags' ? 'read';        -- 2
SQL
```

```text
 id
----
  1
(1 row)

 id
----
  3
(1 row)

 id
----
  2
(1 row)
```

**Проверка:** Поиск по содержимому документа.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [JSON и операторы](overview.ru.md)
