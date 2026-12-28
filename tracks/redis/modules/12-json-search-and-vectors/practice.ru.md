---
title: "Практикум: JSON, поиск и векторы"
lang: ru
track: redis
kind: module
doc: practice
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, secondary-index, full-text-search]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Практикум: JSON, поиск и векторы

🌐 **Русский** · [English](practice.en.md)

Документы JSON, индекс для поиска по хешам и ближайшие соседи по векторам. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер запускается в своём контейнере `redis-practice` без открытых портов, команды выполняет `redis-cli` внутри него. Ключ `--no-raw` сохраняет тот же вид ответов, что и в интерактивной консоли.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name redis-practice redis:8 > /dev/null
r() { docker exec -i redis-practice redis-cli --no-raw "$@"; }
until r PING > /dev/null 2>&1; do sleep 1; done; r PING
```

```text
PONG
```

## Часть 1. JSON

```bash
r JSON.SET user:1 '$' '{"name":"Ann","age":30,"tags":["a","b"],"addr":{"city":"Paris","zip":"75"}}'
r JSON.GET user:1 '$.name'
r JSON.GET user:1 '$.addr.city' '$.age'
r JSON.NUMINCRBY user:1 '$.age' 1
r JSON.ARRAPPEND user:1 '$.tags' '"c"'
r JSON.DEL user:1 '$.addr.zip'
r JSON.GET user:1
r TYPE user:1
```

```text
OK
"[\"Ann\"]"
"{\"$.age\":[30],\"$.addr.city\":[\"Paris\"]}"
"[31]"
1) (integer) 3
(integer) 1
"{\"name\":\"Ann\",\"age\":31,\"tags\":[\"a\",\"b\",\"c\"],\"addr\":{\"city\":\"Paris\"}}"
ReJSON-RL
```

## Часть 2. Поиск

```bash
r HSET p:1 name "red phone" price 200 city Paris
r HSET p:2 name "blue phone" price 350 city Rome
r HSET p:3 name "red chair" price 40 city Paris
r FT.CREATE idx ON HASH PREFIX 1 p: SCHEMA name TEXT price NUMERIC SORTABLE city TAG
sleep 1
r FT.SEARCH idx phone RETURN 1 name
r FT.SEARCH idx '@city:{Paris} @price:[0 100]' RETURN 2 name price
r FT.AGGREGATE idx '*' GROUPBY 1 @city REDUCE COUNT 0 AS n SORTBY 2 @city ASC
```

```text
(integer) 3
(integer) 3
(integer) 3
OK
1) (integer) 2
2) "p:2"
3) 1) "name"
   2) "blue phone"
4) "p:1"
5) 1) "name"
   2) "red phone"
1) (integer) 1
2) "p:3"
3) 1) "name"
   2) "red chair"
   3) "price"
   4) "40"
1) (integer) 2
2) 1) "city"
   2) "Paris"
...
   2) "Rome"
   3) "n"
   4) "1"
```

## Часть 3. Векторы

```bash
r FT.CREATE vec ON HASH PREFIX 1 v: SCHEMA emb VECTOR FLAT 6 TYPE FLOAT32 DIM 2 DISTANCE_METRIC COSINE
add() { docker exec redis-practice sh -c "printf '$2' | redis-cli -x HSET v:$1 emb" ; }
add cat '\000\000\200\077\000\000\000\000'      # (1, 0) as two FLOAT32
add dog '\146\146\146\077\315\314\314\075'      # (0.9, 0.1)
add car '\000\000\000\000\000\000\200\077'      # (0, 1)
sleep 1
docker exec redis-practice sh -c "printf '\000\000\200\077\000\000\000\000' | redis-cli --no-raw -x FT.SEARCH vec '*=>[KNN 2 @emb \$q AS d]' SORTBY d RETURN 1 d DIALECT 2 PARAMS 2 q"
```

```text
OK
1
1
1
1) (integer) 2
2) "v:cat"
3) 1) "d"
   2) "0"
4) "v:dog"
5) 1) "d"
   2) "0.00611627101898"
```

**Проверка:** ближайшие к вектору `(1, 0)` — `cat` и `dog`.

## Убрать за собой

```bash
docker rm -f -v redis-practice
```

```text
redis-practice
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
