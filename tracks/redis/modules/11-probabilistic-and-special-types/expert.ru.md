---
title: "Вероятностные и специальные типы: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, bitfield, geospatial, geohash, bloom-filter, cuckoo-filter, count-min-sketch, top-k, t-digest, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Вероятностные и специальные типы: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория · **Время:** ~3 ч

Все примеры запущены на Redis 8.12.2 и redis-py 8.2.0.

## Справочник

### HyperLogLog

| Команда | Что делает | Замечание |
|---|---|---|
| `PFADD key [element ...]` | добавляет элементы | возвращает 1, если оценка могла измениться, иначе 0 |
| `PFCOUNT key [key ...]` | оценка числа уникальных | с несколькими ключами считает по объединению, не меняя ключи |
| `PFMERGE dest [source ...]` | объединяет в `dest` | несуществующие источники считаются пустыми |
| `PFDEBUG`, `PFSELFTEST` | отладочные | `PFDEBUG ENCODING key` показывает `sparse`/`dense` |

### Битовые карты и `BITFIELD`

| Команда | Что делает |
|---|---|
| `SETBIT key offset 0\|1`, `GETBIT key offset` | один бит; возвращают прежнее/текущее значение |
| `BITCOUNT key [start end [BYTE\|BIT]]` | число единиц; границы по умолчанию в байтах |
| `BITPOS key bit [start [end [BYTE\|BIT]]]` | позиция первого бита со значением |
| `BITOP AND\|OR\|XOR\|NOT\|DIFF\|DIFF1\|ANDOR\|ONE dest key [key ...]` | побитовая операция в `dest`; возвращает длину результата в байтах |
| `BITRANGEINTARRAY key start end [BYTE\|BIT] [LIMIT n] [ZEROS]` | номера установленных (или сброшенных) битов, Redis 8.12 |
| `BITFIELD key GET\|SET\|INCRBY type offset [value] … [OVERFLOW WRAP\|SAT\|FAIL]` | целые произвольной ширины; `type` — `i1…i64` или `u1…u63` |
| `BITFIELD_RO key GET type offset` | то же, только чтение |

### Гео

| Команда | Замечание |
|---|---|
| `GEOADD key [NX\|XX] [CH] lon lat member ...` | долгота −180…180, широта ≈ ±85,05 |
| `GEOPOS`, `GEODIST key a b [m\|km\|ft\|mi]`, `GEOHASH` | отсутствующий член даёт `nil` |
| `GEOSEARCH key FROMMEMBER\|FROMLONLAT BYRADIUS\|BYBOX … [ASC\|DESC] [COUNT n [ANY]] [WITHCOORD] [WITHDIST] [WITHHASH]` | основной поиск |
| `GEOSEARCHSTORE dest src … [STOREDIST]` | результат в сортированное множество |
| `GEORADIUS`, `GEORADIUSBYMEMBER` (+`_RO`) | устаревшие формы |

### Фильтры, счётчики, Top-K, t-digest

| Структура | Основные команды | Ключевые параметры |
|---|---|---|
| Bloom | `BF.RESERVE/ADD/MADD/EXISTS/MEXISTS/INSERT/INFO/CARD/SCANDUMP/LOADCHUNK` | ошибка, ёмкость, `EXPANSION`, `NONSCALING` |
| Cuckoo | `CF.RESERVE/ADD/ADDNX/INSERT/INSERTNX/EXISTS/MEXISTS/COUNT/DEL/INFO/SCANDUMP/LOADCHUNK/COMPACT` | ёмкость, `BUCKETSIZE`, `MAXITERATIONS`, `EXPANSION` |
| Count-Min | `CMS.INITBYDIM/INITBYPROB/INCRBY/QUERY/MERGE/INFO` | ширина и глубина, либо ошибка и вероятность |
| Top-K | `TOPK.RESERVE/ADD/INCRBY/QUERY/COUNT/LIST/INFO` | `k`, ширина, глубина, затухание |
| t-digest | `TDIGEST.CREATE/ADD/RESET/MERGE/MIN/MAX/QUANTILE/CDF/RANK/REVRANK/BYRANK/BYREVRANK/TRIMMED_MEAN/INFO` | `COMPRESSION` |

> ⚠️ Проверить: полный перечень подкоманд сверен по документации redis.io, но не каждая из них запускалась. Запускались те, что показаны в примерах.

Типы ключей в `TYPE`: Bloom — `MBbloom--`, Cuckoo — `MBbloomCF`, CMS — `CMSk-TYPE`, Top-K — `TopK-TYPE`, t-digest — `TDIS-TYPE`. HyperLogLog и битовые карты — обычные `string`, гео-индекс — `zset`.

## Внутреннее устройство

### HyperLogLog — строка с заголовком

Ключ HLL — **обычная строка**, начинающаяся с магического слова `HYLL`:

```text
> PFADD h a b
> GETRANGE h 0 3
"HYLL"
> PFDEBUG ENCODING h
"sparse"
> STRLEN h
(integer) 24
```

Для двух элементов строка занимает 24 байта. Это «разреженное» представление, в котором хранятся только ненулевые регистры. Когда оно превышает `hll-sparse-max-bytes` (по умолчанию `3000`), Redis переходит к «плотному»: 16 384 регистра по 6 бит, то есть 12 288 байт плюс 16 байт заголовка. Это и есть 12 304 байта из [продвинутой теории](advanced.ru.md#погрешность-и-память-hyperloglog).

Из-за строкового представления:

- Испорченный или чужой ключ даёт ошибку `WRONGTYPE Key is not a valid HyperLogLog string value.` Это проверка заголовка, а не типа ключа:

```text
> SET s hello
> PFADD s x
(error) WRONGTYPE Key is not a valid HyperLogLog string value.
> PFCOUNT s
(error) WRONGTYPE Key is not a valid HyperLogLog string value.
```

- HLL можно копировать, сохранять и переносить как строку (`DUMP`/`RESTORE`, `GET`/`SET`), но писать в него обычными строковыми командами нельзя.
- Стандартная погрешность около 0,81% (из документации Redis) — это статистика по многим запускам, а в единичном измерении она может выйти за пределы; в нашем замере — 0,70%, 0,89%, 0,53%.

### Битовая карта — строка, растущая по требованию

`SETBIT` по смещению автоматически **дополняет строку нулями** до нужной длины. Смещение 100 даёт 13 байт; максимальное смещение — 2³²−1, и бит на таком смещении выделит 512 МБ:

```text
> SETBIT big 100 1
> STRLEN big
(integer) 13
> GETBIT big 5000
(integer) 0
> STRLEN big
(integer) 13
```

`GETBIT` за пределами строки возвращает 0 и ничего не выделяет. Значение бита — только 0 или 1:

```text
> SETBIT k 0 2
(error) ERR bit is not an integer or out of range
```

### Гео-индекс — сортированное множество с геохешем в счёте

`GEOADD` кладёт точку в **сортированное множество**, а счётом служит 52-битный геохеш (целое, помещающееся в `double`):

```text
> GEOADD g 13.36 38.11 p
> TYPE g
zset
> ZSCORE g p
"3479099943497504"
> GEOHASH g p
1) "sqc8b18qyd0"
> GEOPOS g p nobody
1) 1) "13.35999995470047"
   2) "38.11000028671503"
2) (nil)
```

Следствия:

- Координаты хранятся с квантованием: записали 13.36 / 38.11, прочитали 13.35999995… / 38.11000028… (разница порядка 10⁻⁷ градуса).
- Все команды `Z*` работают на гео-ключе, но ничто не мешает записать в него обычный член.

Если записать обычный член `ZADD g 1 zz`, `GEOPOS` декодирует его счёт как геохеш и возвращает бессмысленные координаты:

```text
> ZADD g 1 zz
> GEOPOS g zz
1) 1) "-179.99999731779099"
   2) "-85.05112497791825"
```

### Фильтры, CMS, Top-K, t-digest — отдельные типы

Это типы с собственными структурами данных: их нельзя читать строковыми командами, а `TYPE` возвращает внутреннее имя.

**Bloom.** `BF.INFO` показывает слои:

```text
> BF.ADD bfd x
> BF.INFO bfd
Capacity: 100 · Size: 240 · Number of filters: 1 · Number of items inserted: 1 · Expansion rate: 2
```

Если фильтр заполнен, по умолчанию добавляется новый слой с увеличенной в `Expansion rate` раз ёмкостью. Запрос проверяет слои, поэтому с ростом их числа он дорожает. `NONSCALING` запрещает расширение (ошибка `non scaling filter is full` на 101-м элементе при ёмкости 100).

**Cuckoo.** Хранит отпечатки элементов в корзинах (`Bucket size: 2`, `Max iterations: 20`):

```text
> CF.RESERVE cfd 100
> CF.INFO cfd
Size: 184 · Number of buckets: 64 · Number of filters: 1 · Number of items inserted: 0 · Number of items deleted: 0 · Bucket size: 2 · Expansion rate: 1 · Max iterations: 20
```

Удаление работает по отпечатку: если у двух элементов одинаковый отпечаток в одной корзине, удаление одного может «выкинуть» другой.

**Count-Min Sketch.** Таблица счётчиков `depth × width`; `CMS.INITBYPROB 0.001 0.01` даёт `width: 2000`, `depth: 7`, `cell_size: 4`. Каждый элемент увеличивает по одной ячейке в каждой строке, а запрос берёт **минимум**, поэтому ошибка только в сторону завышения.

**Top-K.** Реализация на основе счётчиков с затуханием (`decay`). `TOPK.INFO t` для `TOPK.RESERVE t 2` вернул `k: 2, width: 8, depth: 7, decay: 0.9`.

**t-digest.** Хранит сжатые «центроиды»; `TDIGEST.INFO` показывает `Compression`, `Capacity`, число объединённых и необъединённых узлов и наблюдений.

## Подвохи

### 1. `PFADD` возвращает не число добавленных

```text
> PFADD h a b
(integer) 1
> PFADD h a
(integer) 0
> PFADD h
(integer) 0
> PFADD nokey
(integer) 1
> EXISTS nokey
(integer) 1
```

Результат 1 означает «внутреннее состояние изменилось». `PFADD` без элементов на существующем ключе возвращает 0, а на несуществующем **создаёт** пустой HLL и возвращает 1.

### 2. `PFCOUNT` на отсутствующем ключе — 0, `PFMERGE` не ругается

```text
> PFCOUNT nope
(integer) 0
> PFMERGE m h nope
OK
> PFCOUNT m
(integer) 2
```

Опечатка в имени ключа не вызывает ошибки: HLL молча считается пустым.

### 3. Многоключевой `PFCOUNT` дороже обычного

`PFCOUNT h h2` вернул 3 (объединение `{a, b}` и `{b, c}`) и не изменил ключи: оценка считается слиянием регистров на лету. Для частых запросов по окну заранее выполните `PFMERGE` в отдельный ключ и считайте по нему.

### 4. `BITOP ONE` — это не «любой из»

Для `a = {1, 5, 9}`, `b = {5, 7}`, `c = {1, 7}` результат `BITOP ONE` — только `{9}`: бит стоит ровно в одной карте. Биты 1, 5 и 7 есть сразу в двух.

### 5. Границы `BITCOUNT` — в байтах

`BITCOUNT a 0 0` — первые 8 бит, а не один бит. Для побитовых границ укажите `BIT`.

### 6. Нет `BF.DEL`

```text
> BF.DEL bfd x
(error) ERR unknown command 'BF.DEL', with args beginning with: 'bfd' 'x'
```

Удалять из фильтра Блума нельзя; нужен фильтр кукушки (`CF.DEL`) или пересборка.

### 7. `BF.RESERVE` на существующем ключе

```text
> BF.RESERVE bfd 0.01 100
(error) ERR item exists
```

Фильтр, автоматически созданный первым `BF.ADD`, имеет параметры по умолчанию (ёмкость 100, ошибка 1%). Если вы забыли `BF.RESERVE`, исправить это можно только удалением ключа.

### 8. `CF.DEL` для отсутствующего элемента

```text
> CF.DEL cfd never
(integer) 0
```

Если у чужого элемента совпадёт отпечаток, `CF.DEL` для «не добавленного» элемента может удалить именно его. Вызывайте `CF.DEL` только для элементов, которые точно были добавлены.

### 9. `TOPK.ADD` возвращает вытесненные элементы

```text
> TOPK.RESERVE t 2
> TOPK.ADD t a b c
1) (nil)
2) (nil)
3) "a"
```

Результат — не «принят/нет», а список вытесненных из топа (или `nil`). Здесь добавление `c` вытеснило `a`.

### 10. Пустой t-digest возвращает `nan`

```text
> TDIGEST.CREATE td
> TDIGEST.QUANTILE td 0.5
1) "nan"
> TDIGEST.QUANTILE td 1.5
(error) T-Digest: quantile should be in [0,1]
```

Квантиль вне [0, 1] — ошибка, а у пустого дайджеста — `nan`. Это значение нужно обработать на клиенте.

### 11. `CMS.INITBYDIM` на существующем ключе

```text
> CMS.INITBYDIM m1 100 3
> CMS.INITBYDIM m2 200 3
(error) CMS: key already exists
```

(во втором вызове `m2` уже существовал). `CMS.INITBYDIM` не перезаписывает ключ. Структуры CMS и Top-K также нельзя прочитать строковыми командами: они имеют собственные типы `CMSk-TYPE` и `TopK-TYPE`.

### 12. Гео-ключ — просто zset

`GEOPOS` на члене, добавленном `ZADD`, вернёт бессмысленные координаты (см. выше), а `GEOADD` с широтой за пределами ±85,05 даст ошибку `invalid longitude,latitude pair`.

## Компромиссы и альтернативы

| Задача | Точное решение | Приблизительное | Выбор |
|---|---|---|---|
| Уникальные | `SET` (300× больше памяти, как в замере) | HyperLogLog (12 КБ) | HLL, если допустима ошибка ~1% и не нужен список |
| Были ли | `SET`, битовая карта | Bloom, Cuckoo | Bloom — только добавление; Cuckoo — удаление и счёт |
| Сколько раз | `HASH`/`ZSET` счётчики | CMS | CMS для огромного числа ключей, ошибка только вверх |
| Топ | `ZSET` с `ZINCRBY` | Top-K | Top-K при огромном алфавите |
| Квантили | хранить все значения | t-digest | t-digest для задержек |
| Близость | `GEOSEARCH` | — | точный по индексу |

Битовые карты экономны только для плотных числовых идентификаторов. Для разреженных пространств (UUID, большие числа) используйте множества или HLL.

## Вопросы с собеседований

<details>
<summary>1. Сколько памяти занимает HyperLogLog и от чего это зависит?</summary>

Не более 12 304 байт (16 384 регистра по 6 бит плюс заголовок 16 байт) вне зависимости от числа элементов. Для малого числа элементов используется разреженное представление, которое меньше (в замере 1 910 байт для 1000 элементов); переход к плотному происходит при превышении `hll-sparse-max-bytes` (3000 по умолчанию). Подробнее: [внутреннее устройство](#внутреннее-устройство).
</details>

<details>
<summary>2. Почему `PFADD` вернул 0 — значит ли это, что элемент не добавлен?</summary>

Нет. 0 означает, что оценка кардинальности не изменилась (элемент уже учтён, либо не повлиял на регистры). Для HLL нельзя узнать, добавлен ли конкретный элемент.
</details>

<details>
<summary>3. Как посчитать уникальных за неделю, если у вас HLL на каждый день?</summary>

`PFCOUNT d1 d2 … d7` считает по объединению без изменения ключей; либо `PFMERGE week d1 … d7` и затем `PFCOUNT week`. Складывать дневные оценки нельзя: один пользователь учтётся несколько раз.
</details>

<details>
<summary>4. Как найти пользователей, активных и вчера, и сегодня, при миллионе пользователей?</summary>

Битовая карта на день (бит по идентификатору) и `BITOP AND dest day1 day2`, затем `BITCOUNT dest` для числа или `BITRANGEINTARRAY` (8.12) для списка идентификаторов. С HLL это невозможно: он не поддерживает пересечения.
</details>

<details>
<summary>5. Чем `BITCOUNT key 0 0` отличается от `BITCOUNT key 0 0 BIT`?</summary>

Первое считает единицы в первом **байте** (биты 0–7), второе — только в бите 0. Единица измерения по умолчанию — байт.
</details>

<details>
<summary>6. Что делают режимы `OVERFLOW` у `BITFIELD`?</summary>

`WRAP` (по умолчанию) переходит через границу типа (для `u8` 250 + 10 = 4), `SAT` упирается в максимум (255), `FAIL` не меняет значение и возвращает `nil`.
</details>

<details>
<summary>7. Как устроено хранение гео-данных и что из этого следует?</summary>

Это сортированное множество, где счёт — 52-битный геохеш. Следствия: можно использовать `Z*`-команды, `TYPE` вернёт `zset`, координаты квантуются (чтение даёт значения с точностью порядка 10⁻⁷ градуса), а запись обычного члена через `ZADD` портит гео-данные.
</details>

<details>
<summary>8. Чем `GEOSEARCH` лучше `GEORADIUS`?</summary>

Он заменяет устаревшие `GEORADIUS` и `GEORADIUSBYMEMBER`, умеет искать по прямоугольнику (`BYBOX`) и по центру в виде члена или координат, а `GEOSEARCHSTORE` сохраняет результат (с `STOREDIST` — расстояния).
</details>

<details>
<summary>9. Что такое ложное срабатывание фильтра Блума и бывают ли ложные отрицания?</summary>

Фильтр может ответить «возможно есть» для отсутствующего элемента (в замере 0,52% при заданных 1%), но «точно нет» всегда верно: ложных отрицаний нет. Поэтому положительный ответ нужно перепроверять в основном хранилище.
</details>

<details>
<summary>10. Что случится, если добавить в Bloom-фильтр больше элементов, чем ёмкость?</summary>

По умолчанию добавляется новый слой (`Number of filters` растёт, ёмкость увеличивается в `Expansion rate` раз): память и время запроса растут. С `NONSCALING` фильтр отвечает ошибкой `non scaling filter is full`.
</details>

<details>
<summary>11. Когда выбрать Cuckoo вместо Bloom?</summary>

Когда нужно удалять элементы (`CF.DEL`) или учитывать повторные добавления (`CF.COUNT`). Цена — больше памяти и риск ошибочного удаления, если вызвать `CF.DEL` для не добавленного элемента.
</details>

<details>
<summary>12. Почему Count-Min Sketch только завышает счёт?</summary>

Разные элементы могут попасть в одну ячейку и увеличить её сумму, поэтому каждая ячейка не меньше истинного счёта. Запрос берёт минимум по строкам, чтобы выбрать наименее загрязнённую ячейку, но занизить результат невозможно.
</details>

<details>
<summary>13. Что вернёт `TOPK.ADD` и как узнать, что элемент в топе?</summary>

`TOPK.ADD` возвращает для каждого элемента вытесненный элемент или `nil`. Проверить наличие в топе — `TOPK.QUERY` (1/0), весь список — `TOPK.LIST [WITHCOUNT]`. Счёт приблизителен.
</details>

<details>
<summary>14. Для чего t-digest и что значит `TDIGEST.CDF`?</summary>

Для оценки квантилей потока (например, p99 задержки) в ограниченной памяти. `QUANTILE` — значение по доле, `CDF` — доля наблюдений не больше значения. Параметр `COMPRESSION` уравновешивает точность и память.
</details>

## Шпаргалка

```text
PFADD h x · PFCOUNT h [h2…] · PFMERGE dest h1 h2
SETBIT k off 1 · BITCOUNT k [s e [BIT]] · BITOP AND|OR|XOR|NOT|DIFF|DIFF1|ANDOR|ONE dest k…
BITFIELD k OVERFLOW SAT INCRBY u8 0 10 · BITRANGEINTARRAY k 0 -1 BIT
GEOADD g lon lat m · GEOSEARCH g FROMLONLAT x y BYRADIUS 5 km ASC WITHDIST
BF.RESERVE b 0.01 1000 [NONSCALING] · BF.ADD/EXISTS · CF.ADD/DEL/COUNT
CMS.INITBYDIM k w d · CMS.INCRBY k a 1 · CMS.QUERY · TOPK.RESERVE k 3 50 3 0.9
TDIGEST.CREATE k · TDIGEST.ADD k v… · TDIGEST.QUANTILE k 0.99
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); проверка знаний: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [04 · Сортированные множества](../04-sorted-sets/overview.ru.md) (гео — это zset); [13 · Производительность и память](../13-performance-and-memory/overview.ru.md).
- [Вероятностные структуры в алгоритмах](../../../algorithms/modules/15-probabilistic-structures/overview.ru.md).

## Источники

- [PFADD](https://redis.io/docs/latest/commands/pfadd/), [PFCOUNT](https://redis.io/docs/latest/commands/pfcount/), [PFMERGE](https://redis.io/docs/latest/commands/pfmerge/)
- [BITOP](https://redis.io/docs/latest/commands/bitop/), [BITCOUNT](https://redis.io/docs/latest/commands/bitcount/), [BITFIELD](https://redis.io/docs/latest/commands/bitfield/), [BITRANGEINTARRAY](https://redis.io/docs/latest/commands/bitrangeintarray/)
- [GEOADD](https://redis.io/docs/latest/commands/geoadd/), [GEOSEARCH](https://redis.io/docs/latest/commands/geosearch/), [GEOSEARCHSTORE](https://redis.io/docs/latest/commands/geosearchstore/)
- [Bloom filter](https://redis.io/docs/latest/develop/data-types/probabilistic/bloom-filter/), [Cuckoo filter](https://redis.io/docs/latest/develop/data-types/probabilistic/cuckoo-filter/), [Count-min sketch](https://redis.io/docs/latest/develop/data-types/probabilistic/count-min-sketch/), [Top-K](https://redis.io/docs/latest/develop/data-types/probabilistic/top-k/), [t-digest](https://redis.io/docs/latest/develop/data-types/probabilistic/t-digest/)
