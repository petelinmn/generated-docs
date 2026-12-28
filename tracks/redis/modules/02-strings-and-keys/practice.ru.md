---
title: "Практикум: строки и ключи"
lang: ru
track: redis
kind: module
doc: practice
slug: 02-strings-and-keys
part: 1
tags: [redis, string, counter, scan, conditional-write, mset]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Практикум: строки и ключи

🌐 **Русский** · [English](practice.en.md)

Команды над несколькими ключами, части строк, числа, сравнение перед записью и обход ключей через SCAN. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Несколько ключей

```bash
r MSET x 1 y 2
r MGET x y nothing
r MSETNX y 3 z 4              # nothing is written if any key exists
r EXISTS z
r MSETEX 2 a 1 b 2 EX 100
r TTL a
```

```text
OK
1) "1"
2) "2"
3) (nil)
(integer) 0
(integer) 0
(integer) 1
(integer) 100
```

## Часть 2. Части строки

```bash
r APPEND log a
r APPEND log b
r GET log
r SET s "Hello, Redis"
r GETRANGE s 0 4
r GETRANGE s -5 -1
r SETRANGE s 7 World
r GET s
```

```text
(integer) 1
(integer) 2
"ab"
OK
"Hello"
"Redis"
(integer) 12
"Hello, World"
```

## Часть 3. Числа

```bash
r SET i 5
r INCRBY i -2
r DECRBY i 10
r INCRBYFLOAT price 10.50
r INCRBYFLOAT price -0.25
```

```text
OK
(integer) 3
(integer) -7
"10.5"
"10.25"
```

## Часть 4. Сравнить и записать

```bash
r SET token abc
r SET token new IFEQ wrong
r SET token new IFEQ abc
r GET token
r DELEX token IFEQ wrong
r DELEX token IFEQ new
r EXISTS token
```

```text
OK
(nil)
OK
"new"
(integer) 0
(integer) 1
(integer) 0
```

## Часть 5. Обход ключей

`KEYS *` блокирует сервер на всё время обхода; в рабочей системе используют `SCAN`.

```bash
r FLUSHDB
for i in $(seq 1 8); do r SET user:$i x > /dev/null; done
r SCAN 0 MATCH 'user:*' COUNT 3
r --scan --pattern 'user:*' | wc -l
```

```text
OK
1) "9"
2) 1) "user:1"
   2) "user:3"
   3) "user:2"
8
```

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
