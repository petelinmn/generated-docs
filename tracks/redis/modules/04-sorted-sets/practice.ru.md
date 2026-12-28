---
title: "Практикум: упорядоченные множества"
lang: ru
track: redis
kind: module
doc: practice
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, zset, score, rank]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Практикум: упорядоченные множества

🌐 **Русский** · [English](practice.en.md)

Таблица лидеров - очки, место, диапазоны по рангу и по счёту. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Добавить и изменить очки

```bash
r ZADD board 100 alice 250 bob 175 carol
r ZADD board 300 alice
r ZSCORE board alice
r ZINCRBY board 10 carol
r ZADD board 90 dave
r ZCARD board
```

```text
(integer) 3
(integer) 0
"300"
"185"
(integer) 1
(integer) 4
```

## Часть 2. Ранги и диапазоны

```bash
r ZRANGE board 0 -1
r ZRANGE board 0 1 REV WITHSCORES       # top two
r ZRANK board alice
r ZREVRANK board alice
r ZRANGE board 100 300 BYSCORE
r ZCOUNT board '(100' '(300'            # "(" excludes the boundary
```

```text
1) "dave"
2) "carol"
3) "bob"
4) "alice"
1) "alice"
2) "300"
3) "bob"
4) "250"
(integer) 3
(integer) 0
1) "carol"
2) "bob"
3) "alice"
(integer) 2
```

## Часть 3. Удаление

```bash
r ZREM board carol nope
r ZPOPMIN board
r ZPOPMAX board
r ZRANGE board 0 -1 WITHSCORES
```

```text
(integer) 1
1) "dave"
2) "90"
1) "alice"
2) "300"
1) "bob"
2) "250"
```

## Часть 4. Скользящее окно

Время здесь - счёт элемента: старые записи удаляются по диапазону счёта.

```bash
r ZADD hits 1000 a 1005 b 1055 c 1065 d
r ZREMRANGEBYSCORE hits -inf 1005
r ZCARD hits                             # requests within the last 60 seconds
```

```text
(integer) 4
(integer) 2
(integer) 2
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
