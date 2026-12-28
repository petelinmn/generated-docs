---
title: "Практикум: сохранение на диск"
lang: ru
track: redis
kind: module
doc: practice
slug: 06-persistence
part: 2
tags: [redis, persistence, rdb, aof, save, bgsave]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Практикум: сохранение на диск

🌐 **Русский** · [English](practice.en.md)

Снимки RDB, журнал AOF и что переживает внезапную остановку сервера. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. RDB

```bash
r CONFIG GET save
r SET a 1
r SET b 2
r BGSAVE; sleep 1
docker exec redis-practice redis-cli INFO persistence | grep -E '^rdb_(last_bgsave_status|changes_since_last_save)'
docker exec redis-practice ls -l /data | awk 'NR>1 {print $5, $NF}'
```

```text
1) "save"
2) "3600 1 300 100 60 10000"
OK
OK
Background saving started
rdb_changes_since_last_save:0
rdb_last_bgsave_status:ok
104 dump.rdb
```

## Часть 2. Внезапная остановка без AOF

```bash
r SET c 3                                 # written after the snapshot
docker kill redis-practice > /dev/null; docker start redis-practice > /dev/null; sleep 2
r MGET a b c
```

```text
OK
1) "1"
2) "2"
3) (nil)
```

**Проверка:** `c` потерян: он появился после последнего снимка.

## Часть 3. AOF

```bash
r CONFIG SET appendonly yes
r CONFIG GET appendfsync
r SET e 5
r INCR counter
sleep 2                                    # everysec: the log is flushed once a second
docker kill redis-practice > /dev/null
docker start redis-practice > /dev/null; sleep 2
docker exec redis-practice sh -c 'ls /data /data/appendonlydir'
```

```text
OK
1) "appendfsync"
2) "everysec"
OK
(integer) 1
/data:
appendonlydir
dump.rdb

/data/appendonlydir:
appendonly.aof.1.base.rdb
appendonly.aof.1.incr.aof
appendonly.aof.manifest
```

Настройка, сделанная через `CONFIG SET`, не переживает перезапуск: сервер снова стартует без AOF и читает RDB.

## Часть 4. AOF при запуске

```bash
docker rm -f -v redis-practice > /dev/null
docker run -d --name redis-practice redis:8 redis-server --appendonly yes > /dev/null; sleep 2
r SET e 5; r INCR counter; sleep 2
docker kill redis-practice > /dev/null; docker start redis-practice > /dev/null; sleep 2
r MGET e counter
docker exec redis-practice sh -c 'tail -n 12 /data/appendonlydir/*.incr.aof' | tr -d '\r' | paste -sd' ' -
```

```text
OK
(integer) 1
1) "5"
2) "1"
*3 $3 SET $1 e $1 5 *2 $4 INCR $7 counter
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
