---
title: "Практикум: транзакции и скрипты"
lang: ru
track: redis
kind: module
doc: practice
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, multi-exec, watch, lua, eval]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Практикум: транзакции и скрипты

🌐 **Русский** · [English](practice.en.md)

MULTI/EXEC, ошибки в транзакции, оптимистическая блокировка WATCH и атомарные Lua-скрипты. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. MULTI и EXEC

Транзакция принадлежит соединению, поэтому команды подаются в один запуск `redis-cli`.

```bash
printf 'MULTI\nSET a 1\nINCR a\nGET a\nEXEC\n' | r
printf 'MULTI\nSET f 1\nDISCARD\nGET f\n' | r
```

```text
OK
QUEUED
QUEUED
QUEUED
1) OK
2) (integer) 2
3) "2"
OK
QUEUED
OK
(nil)
```

## Часть 2. Ошибки

```bash
printf 'MULTI\nSET d 1\nFOOBAR\nSET e 2\nEXEC\nGET d\n' | r        # an unknown command cancels everything
printf 'MULTI\nSET b 1\nLPUSH b x\nSET c 3\nEXEC\nGET c\n' | r     # a runtime error does not roll back
```

```text
OK
QUEUED
(error) ERR unknown command 'FOOBAR'
QUEUED
(error) EXECABORT Transaction discarded because of previous errors.
(nil)
OK
QUEUED
QUEUED
QUEUED
1) OK
2) (error) WRONGTYPE Operation against a key holding the wrong kind of value
3) OK
"3"
```

## Часть 3. WATCH

```bash
r SET balance 100
( printf 'WATCH balance\nGET balance\n'; sleep 2; printf 'MULTI\nSET balance 60\nEXEC\n' ) | r &
sleep 1; r SET balance 150; wait
r GET balance
```

```text
OK
OK
"100"
OK
OK
QUEUED
(nil)
"150"
```

**Проверка:** `EXEC` вернул `(nil)`: ключ изменил другой клиент, и транзакция не выполнилась.

## Часть 4. Lua

```bash
r EVAL "return {KEYS[1], ARGV[1], ARGV[2]}" 1 mykey a1 a2
r SET lock owner1
UNLOCK="if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end"
r EVAL "$UNLOCK" 1 lock intruder
r EVAL "$UNLOCK" 1 lock owner1
r SET lock owner1
r SCRIPT LOAD "$UNLOCK"
r EVALSHA "$(docker exec redis-practice redis-cli SCRIPT LOAD "$UNLOCK")" 1 lock owner1
```

```text
1) "mykey"
2) "a1"
3) "a2"
OK
(integer) 0
(integer) 1
OK
"d02e481a9c91ceec59c5822a58a49d5d5d7ac80b"
(integer) 1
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
