---
title: "Упорядоченные множества: основы"
lang: ru
track: redis
kind: module
doc: basics
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, zset, score, rank]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Упорядоченные множества: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Хеши, списки и множества](../03-hashes-lists-and-sets/overview.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Множество говорит, кто в нём есть. Упорядоченное множество говорит ещё и в каком порядке, и поддерживает этот порядок за вас. Таблице лидеров игры, «десяти последним публикациям» и «задачам, срок которых наступил» нужна коллекция, отсортированная по числу, с быстрой вставкой и быстрым чтением диапазонов. Делать это списком или сортировкой в базе на каждый запрос медленно; упорядоченное множество делает это постепенно.

## Добавление элементов

`ZADD key score member [score member ...]` добавляет элементы. Как и `SADD`, команда возвращает число **новых** элементов; обновление оценки существующего не считается:

```text
> ZADD board 100 alice 250 bob 175 carol
(integer) 3
> ZADD board 300 alice
(integer) 0
> ZSCORE board alice
"300"
> ZMSCORE board carol nobody
1) "175"
2) (nil)
> ZCARD board
(integer) 3
```

`ZINCRBY` атомарно прибавляет к оценке и при необходимости создаёт элемент:

```text
> ZINCRBY board 10 carol
"185"
> ZINCRBY board 5 newbie
"5"
```

## Чтение по позиции

`ZRANGE key start stop` возвращает элементы от наименьшей оценки вверх. Индексы включительно; `-1` — последний. `WITHSCORES` добавляет оценки, а `REV` меняет порядок, так что вершина таблицы лидеров — это `ZRANGE board 0 2 REV`:

```text
> ZADD board 90 dave
(integer) 1
> ZRANGE board 0 -1
1) "newbie"
2) "dave"
3) "carol"
4) "bob"
5) "alice"
> ZRANGE board 0 1 REV WITHSCORES
1) "alice"
2) "300"
3) "bob"
4) "250"
```

`ZRANK` возвращает позицию от наименьшей оценки (0 — первый), `ZREVRANK` — от наибольшей; для неизвестного элемента оба отвечают `(nil)`:

```text
> ZRANK board alice
(integer) 4
> ZREVRANK board alice
(integer) 0
> ZRANK board nobody
(nil)
```

Элементы с равными оценками упорядочиваются по байтам элемента, поэтому порядок всегда детерминирован.

## Чтение по оценке

Добавьте `BYSCORE` и вместо позиций задайте границы оценок. Граница включительна, если не начинается с `(`; `-inf` и `+inf` — открытые концы. `ZCOUNT` считает, ничего не возвращая:

```text
> ZRANGE board 100 300 BYSCORE
1) "carol"
2) "bob"
3) "alice"
> ZRANGE board (100 +inf BYSCORE LIMIT 0 2 WITHSCORES
1) "carol"
2) "185"
3) "bob"
4) "250"
> ZCOUNT board (100 (300
(integer) 2
```

Примеры на этой странице выполняются в одной сессии над одним `board`, поэтому `carol` равна 185 после `ZINCRBY`.

## Удаление

```text
> ZREM board carol nope
(integer) 1
> ZPOPMIN board
1) "newbie"
2) "5"
> ZPOPMAX board
1) "alice"
2) "300"
```

`ZREM` возвращает, сколько элементов реально удалено. `ZPOPMIN`/`ZPOPMAX` удаляют и возвращают наименьший или наибольший (несколько — с числом). `ZREMRANGEBYRANK` и `ZREMRANGEBYSCORE` удаляют целый диапазон. Как и у других коллекций, ключ исчезает, когда уходит последний элемент.

## Частые ошибки новичков

- ❌ Передавать `member score` вместо `score member` → ✅ оценка идёт первой.
- ❌ Ждать от `ZADD` числа изменённых оценок → ✅ он возвращает новые элементы (добавьте `CH`, чтобы считать изменения).
- ❌ `ZRANGE board 0 2` для топ-3 → ✅ это три наименьших; добавьте `REV`.
- ❌ Нечисловая оценка → ✅ `ERR value is not a valid float`.

## Связанные материалы

- Назад: [03 · Хеши, списки и множества](../03-hashes-lists-and-sets/overview.ru.md). Дальше: [продвинутая теория](advanced.ru.md).

## Источники

- [Redis sorted sets](https://redis.io/docs/latest/develop/data-types/sorted-sets/)
- [`ZADD`](https://redis.io/docs/latest/commands/zadd/), [`ZRANGE`](https://redis.io/docs/latest/commands/zrange/)
