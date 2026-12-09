---
title: "Упражнения: упорядоченные множества"
lang: ru
track: redis
kind: module
doc: exercises
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, zset, leaderboard]
status: draft
updated: 2026-12-09
---

# Упражнения: упорядоченные множества

🌐 **Русский** · [English](exercises.en.md)

> Выполняйте команды в `redis-cli` в контейнере `redis:8` (см. [обзор трека](../../overview.ru.md)). Сначала попробуйте сами; подсказки и решения — под спойлерами. Начинайте с `FLUSHALL` в одноразовом экземпляре.

## 1. Два лучших и моё место

Добавьте alice 100, bob 250, carol 175. Покажите двух лучших с оценками и место carol от вершины вместе с её оценкой.

<details><summary>Подсказка</summary>

`ZRANGE … REV WITHSCORES` и `ZREVRANK … WITHSCORE`. См. [чтение по позиции](basics.ru.md#чтение-по-позиции).

</details>

<details><summary>Решение</summary>

```text
> ZADD board 100 alice 250 bob 175 carol
(integer) 3
> ZRANGE board 0 1 REV WITHSCORES
1) "bob"
2) "250"
3) "carol"
4) "175"
> ZREVRANK board carol WITHSCORE
1) (integer) 1
2) "175"
```

Места считаются с 0, поэтому carol вторая.

</details>

## 2. Рекорд, который не падает

Начните с alice на 100. Запишите новый результат 120, затем худший 90 и покажите сохранённую оценку.

<details><summary>Подсказка</summary>

`ZADD` с `GT` и `CH`, чтобы видеть, изменилось ли что-то. См. [параметры `ZADD`](advanced.ru.md#параметры-zadd).

</details>

<details><summary>Решение</summary>

```text
> ZADD board 100 alice
(integer) 1
> ZADD board GT CH 120 alice
(integer) 1
> ZADD board GT CH 90 alice
(integer) 0
> ZSCORE board alice
"120"
```

Первый результат поднял оценку (1 изменение), второй проигнорирован (0 изменений). Если `alice` осталась от прошлого упражнения, сначала выполните `FLUSHALL`.

</details>

## 3. Автодополнение по префиксу

Сохраните имена anna, andrew, bob, alice, carl и выведите те, что начинаются с `an`.

<details><summary>Подсказка</summary>

Все оценки 0 и `ZRANGE … BYLEX` с `[an` и `(ao`. См. [режимы диапазона](advanced.ru.md#режимы-диапазона-zrange).

</details>

<details><summary>Решение</summary>

```text
> ZADD names 0 anna 0 andrew 0 bob 0 alice 0 carl
(integer) 5
> ZRANGE names [an (ao BYLEX
1) "andrew"
2) "anna"
```

`(ao` — первая строка после всех строк, начинающихся с `an`, так что диапазон покрывает ровно этот префикс.

</details>

## 4. Запросы за последнюю минуту

Запишите запросы r1 в момент 1000, r2 в 1010 и r3 в 1065. В момент 1065 должны учитываться только запросы новее 1005 (окно 60 секунд). Отбросьте старые и посчитайте остальные.

<details><summary>Подсказка</summary>

`ZREMRANGEBYSCORE key -inf cutoff`, затем `ZCARD`. См. [скользящее окно](advanced.ru.md#ограничение-частоты-скользящим-окном).

</details>

<details><summary>Решение</summary>

```text
> ZADD rl 1000 r1 1010 r2 1065 r3
(integer) 3
> ZREMRANGEBYSCORE rl -inf 1005
(integer) 1
> ZCARD rl
(integer) 2
```

В настоящем ограничителе эти шаги выполняются атомарно (модуль 07), а ключу задают TTL, равный окну.

</details>
