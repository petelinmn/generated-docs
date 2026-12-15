---
title: "Колоночное хранение: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Колоночное хранение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сжатие: сила колоночной раскладки

Столбец состоит из значений одного типа, часто похожих друг на друга, и поэтому сжимается намного лучше строки. Классические кодировки:

- **Кодирование длин серий** (run-length encoding, RLE): подряд идущие одинаковые значения заменяются парой «значение, число повторов».
- **Словарное кодирование** (dictionary encoding): различные значения собираются в словарь, а в столбце хранятся короткие номера.
- **Дельта-кодирование** (delta encoding): хранится первое значение и разности соседних — они малы и упаковываются в несколько бит.

```python
import math, zlib, struct, random

def rle(values):
    out = []
    for v in values:
        if out and out[-1][0] == v:
            out[-1][1] += 1
        else:
            out.append([v, 1])
    return out

def dictionary(values):
    d = sorted(set(values)); index = {v: i for i, v in enumerate(d)}
    bits = max(1, math.ceil(math.log2(len(d))))
    return d, [index[v] for v in values], bits

def delta(values):
    ds = [values[0]] + [b - a for a, b in zip(values, values[1:])]
    bits = max(1, max(abs(x) for x in ds[1:]).bit_length() + 1)         # +1 sign bit
    return ds, bits

def raw_bytes(values, fmt="q"):
    return struct.pack(f"<{len(values)}{fmt}", *values)
```

Как они работают на малых данных:

```python
# (functions from above)
vals = ["a", "a", "a", "b", "b", "c", "a", "a"]
runs = rle(vals)
print(runs)
print("decoded:", [v for v, n in runs for _ in range(n)] == vals)
d_, codes, bits = dictionary(["NL", "DE", "NL", "FR", "DE"])
print(d_, codes, "bits per code:", bits)
print(delta([100, 102, 103, 103, 107]))
```

```text
[['a', 3], ['b', 2], ['c', 1], ['a', 2]]
decoded: True
['DE', 'FR', 'NL'] [2, 0, 2, 1, 0] bits per code: 2
([100, 2, 1, 0, 4], 4)
```

А теперь на 100 000 значений, в сравнении с обычным `zlib` над «сырым» столбцом (размеры кодированных вариантов — оценки по формулам из кода, а не готовые файлы):

```python
# (functions from above)
random.seed(7)
N = 100_000
status = sorted(random.choice(["new", "paid", "shipped", "returned"]) for _ in range(N))   # sorted, 4 values
country = [random.choice(["NL", "DE", "FR", "US", "GB", "PL", "SE", "ES"]) for _ in range(N)]   # unsorted, 8 values
ts = [1_700_000_000 + i * 2 + random.randint(0, 1) for i in range(N)]                    # increasing timestamps

raw_s = "".join(s.ljust(8) for s in status).encode()                  # fixed-width text, 8 bytes per value
print("status  raw:", len(raw_s), " rle:", len(rle(status)) * 12, " dictionary:", N * dictionary(status)[2] // 8 + 40, " zlib(raw):", len(zlib.compress(raw_s)))
raw_c = "".join(s.ljust(8) for s in country).encode()
dc = dictionary(country)
print("country raw:", len(raw_c), " rle:", len(rle(country)) * 12, " dictionary:", N * dc[2] // 8 + 50, " zlib(raw):", len(zlib.compress(raw_c)))
ds, bits = delta(ts)
print("ts      raw:", N * 8, " delta+bitpack:", N * bits // 8 + 8, f"({bits} bits per value)", " zlib(raw):", len(zlib.compress(raw_bytes(ts))))
print("rle runs in status:", len(rle(status)), " in country:", len(rle(country)))
```

```text
status  raw: 800000  rle: 48  dictionary: 25040  zlib(raw): 4323
country raw: 800000  rle: 1050072  dictionary: 37550  zlib(raw): 65637
ts      raw: 800000  delta+bitpack: 37508 (3 bits per value)  zlib(raw): 151716
rle runs in status: 4  in country: 87506
```

- **`status`** (4 значения, столбец **отсортирован**): RLE дал всего 4 серии, ≈ 48 байт против 800 000. Отсортированный столбец сжимается более чем в 16 000 раз.
- **`country`** (8 значений, **не отсортирован**): RLE оказался **хуже** сырых данных (1 050 072 байт, 87 506 серий): серии короткие. Словарь с 3-битными кодами даёт 37 550 байт — в 21 раз меньше сырых.
- **`ts`** (возрастающие метки времени): разности занимают 3 бита против 64, ≈ 37 508 байт вместо 800 000.

Вывод: выбор кодировки зависит от данных, а порядок строк влияет на сжатие. Поэтому колоночные базы дают выбрать ключ сортировки: сортировка по низкокардинальному столбцу превращает его в несколько длинных серий. Хорошая особенность кодированных данных: многие операции работают без распаковки (например, фильтр по словарному коду сравнивает числа, а не строки).

## Поздняя материализация

Запрос `SELECT sum(price * qty) WHERE country = 'NL'` затрагивает три столбца. Можно собрать строки сразу (ранняя материализация) или фильтровать по одному столбцу и подтягивать остальные только для подходящих позиций (поздняя материализация):

```python
import random
random.seed(1)
N = 200_000
country = [random.choice(["NL", "DE", "FR", "US", "GB", "PL", "SE", "ES"]) for _ in range(N)]
price = [random.randint(1, 100) for _ in range(N)]
qty = [random.randint(1, 5) for _ in range(N)]

# SELECT sum(price * qty) WHERE country = 'NL'
# early materialization: build whole rows first, then filter (touches every column of every row)
touched_early = 0
total_early = 0
for i in range(N):
    row = (country[i], price[i], qty[i]); touched_early += 3
    if row[0] == "NL":
        total_early += row[1] * row[2]

# late materialization: filter one column into a selection vector, fetch the others only for the survivors
sel = [i for i, c in enumerate(country) if c == "NL"]; touched_late = N
total_late = sum(price[i] * qty[i] for i in sel); touched_late += 2 * len(sel)
assert total_early == total_late
print("matching rows:", len(sel), " values read, early:", touched_early, " late:", touched_late)
```

```python
import random
random.seed(1)
N = 200_000
country = [random.choice(["NL", "DE", "FR", "US", "GB", "PL", "SE", "ES"]) for _ in range(N)]
price = [random.randint(1, 100) for _ in range(N)]
qty = [random.randint(1, 5) for _ in range(N)]

# SELECT sum(price * qty) WHERE country = 'NL'
# early materialization: build whole rows first, then filter (touches every column of every row)
touched_early = 0
total_early = 0
for i in range(N):
    row = (country[i], price[i], qty[i]); touched_early += 3
    if row[0] == "NL":
        total_early += row[1] * row[2]

# late materialization: filter one column into a selection vector, fetch the others only for the survivors
sel = [i for i, c in enumerate(country) if c == "NL"]; touched_late = N
total_late = sum(price[i] * qty[i] for i in sel); touched_late += 2 * len(sel)
assert total_early == total_late
print("matching rows:", len(sel), " values read, early:", touched_early, " late:", touched_late)
```

```text
matching rows: 24919  values read, early: 600000  late: 249838
```

Совпало 24 919 строк из 200 000. Ранний вариант прочитал 600 000 значений (3 × 200 000), поздний — 249 838: весь `country` и по два значения для совпавших позиций. Результат фильтра хранится как **вектор выборки** (selection vector) — список номеров строк; последующие операторы работают с этим списком. Чем избирательнее условие, тем больше экономия.

## Векторизованное выполнение

Колонки удобно обрабатывать **пачками**: оператор получает массив из тысячи значений и применяет к нему простой цикл ([модуль 05](../05-query-execution/advanced.ru.md)). Это снижает накладные расходы на вызов функций и позволяет процессору использовать SIMD-инструкции и кеш. Вместе со сжатием и поздней материализацией это объясняет, почему аналитика на колоночных системах идёт на порядки быстрее.

## Цена колоночной раскладки

- **Запись**. Вставка одной строки — запись в каждый столбец. Поэтому колоночные базы принимают данные **пачками** и пишут неизменяемые блоки, а изменения и удаления обрабатываются позже слиянием блоков (как в [LSM-дереве](../03-lsm/basics.ru.md)).
- **Точечные запросы**. Достать целую строку дороже, чем в строчной базе (проверено подсчётом на модели).
- **Обновление**. Изменение одного значения в сжатом блоке требует пересобрать блок.

> ⚠️ Проверить: утверждения о том, как конкретные системы (ClickHouse, Parquet, Vertica и др.) принимают данные, хранят блоки и обрабатывают изменения, основаны на документации и литературе (Stonebraker и др., 2005; Abadi и др., 2008); в этом модуле запуском проверены только модели и страницы PostgreSQL.

## Гибриды и выбор

Системы на границе: строки группируются в блоки, внутри блока значения хранятся по столбцам (формат PAX; Parquet — группы строк, внутри которых столбцы); «горячие» данные — в строчном виде, «холодные» — в колоночном; расширения PostgreSQL добавляют колоночные таблицы. Выбор:

| Нагрузка | Хранение |
|---|---|
| много коротких чтений и записей по ключу, транзакции | строчное |
| агрегаты по большим объёмам, мало столбцов из многих, пакетная загрузка | колоночное |
| смешанная | гибрид или две системы с репликацией данных из одной в другую |

## Чек-лист эксплуатации

- Не используйте `SELECT *` в аналитических запросах: каждый лишний столбец — лишнее чтение.
- Выбирайте ключ сортировки по часто фильтруемым низкокардинальным столбцам.
- Загружайте данные крупными пачками, а не по строке.
- Не храните в колоночной базе то, что часто обновляют по одной строке.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [ClickHouse: MergeTree table engine](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [Apache Parquet: File Format (documentation)](https://parquet.apache.org/docs/file-format/)
- [Apache Parquet: Encodings](https://parquet.apache.org/docs/file-format/data-pages/encodings/)
- Abadi, Madden, Hachem. Column-Stores vs. Row-Stores: How Different Are They Really?, SIGMOD 2008
- Stonebraker et al. C-Store: A Column-oriented DBMS, VLDB 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
