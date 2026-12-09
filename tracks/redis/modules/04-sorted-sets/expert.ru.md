---
title: "Упорядоченные множества: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, zset, listpack, skiplist, precision, zrange]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Упорядоченные множества: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~2,5 ч

Все выводы получены на Redis 8.12.2 (`redis:8`) в `redis-cli`.

## Справочник

| Команда | Что делает | Примечания |
|---|---|---|
| `ZADD key [NX\|XX] [GT\|LT] [CH] [INCR] score member ...` | добавляет / обновляет | флаги перед первой оценкой; ответ — новые элементы (`CH`: изменённые) |
| `ZINCRBY key n member` | прибавляет к оценке | создаёт элемент |
| `ZSCORE`, `ZMSCORE` | оценка одного / нескольких | `nil` для неизвестных |
| `ZRANK`, `ZREVRANK key m [WITHSCORE]` | позиция | `WITHSCORE` с 7.2 |
| `ZCARD`, `ZCOUNT key min max`, `ZLEXCOUNT key min max` | размеры | `ZCOUNT` принимает `(` и `-inf`/`+inf` |
| `ZRANGE key a b [BYSCORE\|BYLEX] [REV] [LIMIT o n] [WITHSCORES]` | читает диапазон | заменяет `ZREVRANGE`, `ZRANGEBYSCORE`, `ZREVRANGEBYSCORE`, `ZRANGEBYLEX`, `ZREVRANGEBYLEX` (устарели с 6.2) |
| `ZRANGESTORE dst src a b [options]` | диапазон в новый ключ | возвращает размер |
| `ZREM`, `ZREMRANGEBYRANK`, `ZREMRANGEBYSCORE`, `ZREMRANGEBYLEX` | удаляют | число удалённых |
| `ZPOPMIN`, `ZPOPMAX key [count]` | удаляют крайние | плоский ответ `member score ...` |
| `BZPOPMIN`, `BZPOPMAX key ... timeout` | блокирующие формы | ответ `key member score` |
| `ZMPOP`, `BZMPOP numkeys key ... MIN\|MAX [COUNT n]` | извлекают из первого непустого множества | вложенный ответ |
| `ZUNION`, `ZINTER`, `ZDIFF numkeys key ... [WEIGHTS ...] [AGGREGATE SUM\|MIN\|MAX] [WITHSCORES]` | объединяют | обычные множества дают оценку 1 |
| `ZUNIONSTORE`, `ZINTERSTORE`, `ZDIFFSTORE dst ...` | объединяют в ключ | возвращают размер |
| `ZINTERCARD numkeys key ... [LIMIT n]` | размер пересечения | |
| `ZRANDMEMBER key [count [WITHSCORES]]` | случайные элементы | отрицательный `count` допускает повторы |
| `ZSCAN key cursor [MATCH] [COUNT]` | обход | гарантии как у `SCAN` |
| `ZMOVE src dst MIN\|MAX\|BYSCORE a b [COUNT n]` (8.12) | переносит крайние элементы или диапазон оценок, сохраняя оценки | атомарно; опустевший источник удаляется |
| `ZMOVEMEMBER src dst [NX\|XX] MEMBERS n m ...` (8.12) | переносит названные элементы, сохраняя оценки | `NX`: только отсутствующие в `dst`; `XX`: только присутствующие |
| `BZMOVE src dst MIN\|MAX timeout [COUNT n]` (8.12) | блокирующий `ZMOVE` | |

`ZMOVE` и `ZMOVEMEMBER` отвечают парами `member score` перенесённого или `nil`, если ничего не перенесено:

```text
> ZMOVE delayed running MIN COUNT 1
1) 1) "job:b"
   2) "1050"
> ZMOVEMEMBER delayed dst NX MEMBERS 1 job:c
1) 1) "job:c"
   2) "1200"
> ZMOVEMEMBER delayed dst NX MEMBERS 1 nothere
(nil)
```

## Внутреннее устройство

| Размер | Кодировка | Переключение |
|---|---|---|
| малый | `listpack` | больше `zset-max-listpack-entries` (128) элементов или элемент длиннее `zset-max-listpack-value` (64 байта) |
| большой | `btree` на Redis 8.12.2 | — |

```text
zset 128 members  listpack     zset 129 members  btree
member 64 bytes   listpack     member 65 bytes   btree
200 members trimmed to 4   -> still btree
```

Документация `OBJECT ENCODING` по-прежнему называет большую кодировку `skiplist` — так отвечают старые версии; на сервере 8.12.2, использованном здесь, показывалось `btree`. В любом случае контракт один: порядок по `(score, member)`, вставка, удаление и ранг за O(log N), диапазон из M элементов — O(log N + M). В форме `listpack` всё O(N), но N не больше 128. Как хеши и множества, большое упорядоченное множество в нашем тесте не вернулось к компактной форме после уменьшения (200 элементов, обрезанных до 4, остались `btree`).

Оценки — числа с плавающей точкой двойной точности IEEE 754. Целое точно до 2^53 (9 007 199 254 740 992); выше соседние целые сливаются:

```text
> ZADD big 9007199254740993 x
(integer) 1
> ZSCORE big x
"9007199254740992"
> ZADD big 9007199254740992 y
(integer) 1
> ZRANGE big 0 -1 WITHSCORES
1) "x"
2) "9007199254740992"
3) "y"
4) "9007199254740992"
```

Две разные оценки стали равными, и `x`, `y` упорядочены по имени. Отметки времени в миллисекундах (около 1,8·10^12) безопасны; в наносекундах (около 1,8·10^18) — нет.

## Подвохи

### 1. `ZADD` возвращает новые элементы, а не изменения

```text
> ZADD board 300 alice
(integer) 0
```

Оценка изменилась, а ответ всё равно `0`. Добавьте `CH`, чтобы считать изменения.

### 2. Флаги идут перед оценками

```text
> ZADD k 1 a NX
(error) ERR syntax error
> ZADD k 1 a INCR
(error) ERR syntax error
```

Конфликтующие флаги отвергаются явно: `NX` с `XX`, `GT` или `LT`, `GT` с `LT`, и `INCR` с более чем одной парой (`ERR INCR option supports a single increment-element pair`).

### 3. `REV` с `BYSCORE` меняет границы местами

```text
> ZADD k 1 a 2 b 3 c
(integer) 3
> ZRANGE k 1 3 BYSCORE REV
(empty array)
> ZRANGE k 3 1 BYSCORE REV
1) "c"
2) "b"
3) "a"
```

С `REV` первая граница — **максимум**, вторая — **минимум**. Диапазоны рангов с `REV` устроены иначе: индексы считаются с конца, так что `ZRANGE k 0 1 REV` даёт два наибольших, а `ZRANGE k 2 0 REV` пуст.

### 4. `LIMIT` требует `BYSCORE` или `BYLEX`

```text
> ZRANGE g 0 -1 LIMIT 0 1
(error) ERR syntax error, LIMIT is only supported in combination with either BYSCORE or BYLEX
```

### 5. Бесконечность показывается без знака, NaN отвергается

```text
> ZADD k +inf top
(integer) 1
> ZSCORE k top
"inf"
> ZADD z nan x
(error) ERR value is not a valid float
```

`-inf` и `+inf` — допустимые оценки (и границы); `nan` — нет.

### 6. `BYLEX` для элементов с разными оценками не определён

Лексикографический режим предполагает одну оценку у всех элементов. При смешанных оценках результат бессмыслен, так что для автодополнения держите отдельное упорядоченное множество (все оценки 0).

### 7. Объединение с обычным множеством даёт всем элементам оценку 1

```text
> SADD sset x y
(integer) 2
> ZUNION 2 math sset WITHSCORES
 1) "x"
 2) "1"
 3) "y"
 4) "1"
 5) "cy"
 6) "70"
 ...
```

Агрегат по умолчанию — сумма, а неупорядоченное множество даёт 1 за элемент (умноженное на его вес).

### 8. Формы пустого результата различаются

```text
> ZPOPMIN nokey
(empty array)
> ZMPOP 1 math MAX
1) "math"
2) 1) 1) "bob"
      2) "90"
```

`ZPOPMIN` отвечает плоским списком `member score`, `ZMPOP` — ключом и затем вложенным списком пар. Разбирайте их по-разному.

## Компромиссы и альтернативы

| Нужно | Упорядоченное множество | Альтернатива |
|---|---|---|
| Рейтинг | `ZADD`, `ZREVRANGE` | `ORDER BY` в базе с индексом (не для горячих частых обновлений) |
| Отложенные задачи | оценка = время запуска | потоки и планировщик; таблица в базе |
| Ограничение частоты | скользящее окно на `ZADD`/`ZREMRANGEBYSCORE` | `INCR` с фиксированным окном; token bucket в скрипте |
| Временной ряд | оценка = отметка времени | Redis Time Series (модуль 12) |
| Гео-поиск | `GEOADD` (модуль 11) построен на упорядоченном множестве | |
| Точные большие целые как ключи | не подходит | кодировать в строку с `BYLEX` или использовать базу |

## Вопросы с собеседований

<details><summary>1. В каком порядке идут элементы с равными оценками?</summary>

По байтам элемента, по возрастанию. Порядок детерминирован, но это не порядок вставки.

</details>

<details><summary>2. Какова сложность `ZADD`, `ZRANK` и `ZRANGE`?</summary>

`ZADD` и `ZRANK` — O(log N); `ZRANGE` — O(log N + M) для M возвращаемых элементов.

</details>

<details><summary>3. Почему упорядоченное множество не может точно хранить отметки времени в наносекундах?</summary>

Оценки — double: целые точны только до 2^53. Наносекунды с начала эпохи (около 1,8·10^18) выходят за этот предел, и соседние значения сливаются.

</details>

<details><summary>4. Как сделать таблицу лидеров, где оценка игрока может только расти?</summary>

`ZADD board GT score player`. `GT` игнорирует меньшую оценку существующего элемента и всё равно добавляет новые.

</details>

<details><summary>5. Что вернёт `ZADD key 5 a`, если `a` есть с оценкой 3?</summary>

`0`: нового элемента нет. С `CH` будет `1` (изменён).

</details>

<details><summary>6. Как листать таблицу лидеров по позиции и по оценке?</summary>

По позиции: `ZRANGE board start stop REV`. По оценке: `ZRANGE board max min BYSCORE REV LIMIT offset count` (обратите внимание на порядок границ при `REV`).

</details>

<details><summary>7. Как построить ограничитель частоты со скользящим окном?</summary>

На пользователя — упорядоченное множество идентификаторов запросов с оценкой-временем: `ZREMRANGEBYSCORE` убирает записи старше окна, `ZCARD` считает остальные, `ZADD` записывает запрос; всё атомарно в скрипте или транзакции, с TTL, равным окну.

</details>

<details><summary>8. Как построить отложенную очередь?</summary>

Оценка = время запуска. Рабочие читают `ZRANGE q -inf now BYSCORE LIMIT 0 n` и забирают через `ZREM` (задачу выполняет тот, кому вернулось `1`), либо используют `ZMOVE` (8.12), чтобы атомарно перенести в множество «выполняется».

</details>

<details><summary>9. Что требует `BYLEX`?</summary>

Одинаковую оценку у всех элементов; тогда порядок лексикографический, а границы записываются как `[a`, `(a`, `-`, `+`.

</details>

<details><summary>10. Как `ZUNION` и `ZINTER` объединяют оценки?</summary>

Суммированием, если не указан `AGGREGATE MIN|MAX`; `WEIGHTS` сначала умножает каждый вход. Обычное множество даёт 1 за элемент.

</details>

<details><summary>11. Почему `ZRANGE k 1 3 BYSCORE REV` ничего не возвращает?</summary>

С `REV` первая граница — максимум, так что диапазон «от 1 вниз до 3» пуст. Пишите `ZRANGE k 3 1 BYSCORE REV`.

</details>

<details><summary>12. Чем упорядоченное множество отличается от списка или множества для задачи «топ N»?</summary>

Список упорядочен по вставке и не ищет по оценке; у множества нет порядка. Упорядоченное множество держит порядок по оценке при изменении данных и отвечает на запросы ранга и диапазона за O(log N).

</details>

<details><summary>13. Что происходит с ключом, когда удалён последний элемент?</summary>

Ключ исчезает, как любая коллекция, вместе со своим TTL.

</details>

## Шпаргалка

```text
ZADD k [NX|XX] [GT|LT] [CH] [INCR] s m ...      ZINCRBY k n m      ZSCORE  ZMSCORE
ZRANGE k a b [BYSCORE|BYLEX] [REV] [LIMIT o n] [WITHSCORES]       ZRANK/ZREVRANK k m [WITHSCORE]
ZCOUNT k min max   ZREM   ZPOPMIN/ZPOPMAX   BZPOPMIN   ZMPOP   ZMOVE (8.12)
ZUNION|ZINTER|ZDIFF n k... [WEIGHTS] [AGGREGATE]   ...STORE   ZINTERCARD
bounds: 5  (5  -inf  +inf  [a  (a  -  +
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md). Дальше: [05 · Кеширование](../05-caching/overview.ru.md).
- [13 · Производительность и память](../13-performance-and-memory/overview.ru.md); [15 · Внутреннее устройство](../15-internals/overview.ru.md); [11 · Вероятностные и особые типы](../11-probabilistic-and-special-types/overview.ru.md).

## Источники

- [Команды Redis: упорядоченные множества](https://redis.io/docs/latest/commands/?group=sorted-set)
- [`ZADD`](https://redis.io/docs/latest/commands/zadd/), [`ZRANGE`](https://redis.io/docs/latest/commands/zrange/), [`OBJECT ENCODING`](https://redis.io/docs/latest/commands/object-encoding/)
- [Число двойной точности IEEE 754](https://en.wikipedia.org/wiki/Double-precision_floating-point_format)
- Вывод `COMMAND DOCS` на Redis 8.12.2 для `ZMOVE`, `ZMOVEMEMBER`, `BZMOVE`
