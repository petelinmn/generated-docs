---
title: "Практикум: как устроен Redis"
lang: ru
track: redis
kind: module
doc: practice
slug: 15-internals
part: 3
tags: [redis, internals, resp, event-loop, expiry, embstr]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Практикум: как устроен Redis

🌐 **Русский** · [English](practice.en.md)

Кодировки значений и пороги их смены, потоки сервера и постепенное удаление просроченных ключей. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Кодировки

```bash
r SET n 123;  r OBJECT ENCODING n
r SET s hello; r OBJECT ENCODING s
r SET l "$(printf 'x%.0s' $(seq 1 60))"; r OBJECT ENCODING l
r HSET h a 1; r OBJECT ENCODING h
r SADD ints 1 2 3; r OBJECT ENCODING ints
r ZADD z 1 a; r OBJECT ENCODING z
r RPUSH q a b c; r OBJECT ENCODING q
```

```text
OK
"int"
OK
"embstr"
OK
"raw"
(integer) 1
"listpack"
(integer) 3
"intset"
(integer) 1
"listpack"
(integer) 3
"listpack"
```

## Часть 2. Пороги

```bash
r CONFIG GET hash-max-listpack-entries
r CONFIG GET hash-max-listpack-value
r HSET h long "$(printf 'x%.0s' $(seq 1 65))"
r OBJECT ENCODING h                  # a long value turns the listpack into a hashtable
r SADD ints abc; r OBJECT ENCODING ints
```

```text
1) "hash-max-listpack-entries"
2) "512"
1) "hash-max-listpack-value"
2) "64"
(integer) 1
"hashtable"
(integer) 1
"listpack"
```

## Часть 3. Потоки и цикл событий

```bash
docker exec redis-practice redis-cli CONFIG GET io-threads
docker exec redis-practice redis-cli INFO server | grep -E '^(redis_version|process_id|hz)'
docker exec redis-practice sh -c 'cat /proc/1/task/*/comm' | sort | uniq -c
```

```text
io-threads
1
redis_version:8.12.2
process_id:1
hz:10
      1 bio_aof
      1 bio_close_file
      1 bio_lazy_free
      2 jemalloc_bg_thd
      1 redis-server
```

## Часть 4. Просроченные ключи

```bash
for i in $(seq 1 1000); do echo "SET t:$i x PX 100"; done | docker exec -i redis-practice redis-cli --pipe | tail -1
sleep 3
r DBSIZE
docker exec redis-practice redis-cli INFO stats | grep '^expired_keys'
```

```text
errors: 0, replies: 1000
(integer) 7
expired_keys:1000
expired_keys_active:1000
```

**Проверка:** ключи удалены без обращения к ним: сервер периодически проверяет выборку ключей со сроком.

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
