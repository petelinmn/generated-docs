---
title: "Практикум: вероятностные и специальные типы"
lang: ru
track: redis
kind: module
doc: practice
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, geospatial, bloom-filter, probabilistic]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Практикум: вероятностные и специальные типы

🌐 **Русский** · [English](practice.en.md)

HyperLogLog, битовые карты, геоданные и фильтр Блума. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. HyperLogLog: сколько уникальных

```bash
r PFADD visitors alice bob carol
r PFADD visitors alice dave
r PFCOUNT visitors
r PFADD v2 dave erin frank
r PFMERGE all visitors v2
r PFCOUNT all
for i in $(seq 1 100000); do echo "PFADD big u$i"; done | docker exec -i redis-practice redis-cli --pipe | tail -1
r PFCOUNT big                       # about 100000, with an error under 1%
r MEMORY USAGE big
```

```text
(integer) 1
(integer) 1
(integer) 4
(integer) 1
OK
(integer) 6
errors: 0, replies: 100000
(integer) 100425
(integer) 14358
```

## Часть 2. Битовые карты

```bash
r SETBIT active:mon 1 1
r SETBIT active:mon 5 1
r SETBIT active:tue 5 1
r SETBIT active:tue 7 1
r BITCOUNT active:mon
r BITOP AND both active:mon active:tue
r BITCOUNT both
```

```text
(integer) 0
(integer) 0
(integer) 0
(integer) 0
(integer) 2
(integer) 1
(integer) 1
```

## Часть 3. Геоданные

```bash
r GEOADD cities 13.361389 38.115556 Palermo 15.087269 37.502669 Catania
r GEODIST cities Palermo Catania km
r GEOSEARCH cities FROMLONLAT 15 37 BYRADIUS 200 km ASC WITHDIST
```

```text
(integer) 2
"166.2742"
1) 1) "Catania"
   2) "56.4413"
2) 1) "Palermo"
   2) "190.4424"
```

## Часть 4. Фильтр Блума

```bash
r BF.RESERVE seen 0.01 1000
r BF.ADD seen alice
r BF.EXISTS seen alice
r BF.EXISTS seen bob                 # 0 means definitely absent
r BF.MADD seen carol dave
r BF.MEXISTS seen carol nobody
```

```text
OK
(integer) 1
(integer) 1
(integer) 0
1) (integer) 1
2) (integer) 1
1) (integer) 1
2) (integer) 0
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
