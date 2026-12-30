---
title: "Распределённая обработка: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (по документации)"
status: draft
updated: 2026-12-30
---

# Распределённая обработка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL](../../../sql/overview.ru.md): `GROUP BY`, `JOIN` · **Время:** ~3 ч

## О чём этот модуль

«Лавка чая» подключилась к крупному маркетплейсу: 90% заказов теперь приходят от одного «клиента». Расчёт по клиентам на четырёх машинах идёт почти столько же, сколько на одной.

К концу модуля читатель может объяснить, что такое партиции и shuffle, и распознать перекос.

## Модель

Подсчёт голосов по участкам. Каждый участок считает свои бюллетени независимо. Чтобы получить итог по кандидатам, промежуточные протоколы свозят по кандидатам — это самая дорогая часть. Если почти все голоса за одного, его стол завален, а остальные простаивают.

```mermaid
flowchart LR
  P1["partition 1"] --> M1["local work"] --> S["shuffle by key"]
  P2["partition 2"] --> M2["local work"] --> S
  S --> R1["reducer: keys A"]
  S --> R2["reducer: keys B"]
```

## Основные понятия

**Партиция** — часть набора данных, обрабатываемая одной задачей.

**Исполнитель** (executor) — процесс на машине кластера, выполняющий задачи; **драйвер** строит план и раздаёт работу.

**Shuffle** — перераспределение строк по машинам по значению ключа: диск и сеть.

**Перекос** (data skew) — несколько партиций намного больше остальных.

**Соль** (salting) — добавка к ключу, разбивающая горячий ключ на несколько.

**Ленивые вычисления** — преобразования только строят план; выполнение начинается по действию (`count`, `write`).

## Перекос и что с ним делают

Модель на чистом Python: ключи распределяются по четырём работникам по хешу.

```python
from collections import Counter
from zlib import crc32

# 90% of the orders belong to one marketplace account
orders = [("marketplace", 1)] * 90_000 + [(f"shop-{i % 1000}", 1) for i in range(10_000)]
WORKERS = 4

def worker(key):
    return crc32(key.encode()) % WORKERS

load = Counter(worker(key) for key, _ in orders)
print("rows per worker:       ", [load[w] for w in range(WORKERS)])

salted = Counter(worker(f"{key}#{i % 8}") for i, (key, _) in enumerate(orders))
print("with a salted key:     ", [salted[w] for w in range(WORKERS)])

# pre-aggregating on each input part shrinks what has to be moved
parts = [orders[i::WORKERS] for i in range(WORKERS)]
partial = [Counter(key for key, _ in part) for part in parts]
print("rows sent without combine:", len(orders))
print("rows sent with combine:   ", sum(len(c) for c in partial))
```

```text
rows per worker:        [2510, 2490, 92510, 2490]
with a salted key:      [25070, 25070, 24930, 24930]
rows sent without combine: 100000
rows sent with combine:    1004
```

Разбор:

- Один работник получил 92 510 строк из 100 000: он закончит последним, остальные будут ждать.
- С солью горячий ключ превратился в восемь разных, и нагрузка выровнялась. После этого нужна вторая агрегация, чтобы сложить восемь частичных сумм.
- Предварительная агрегация на входных частях сократила пересылку со 100 000 строк до 1004. Движки делают это сами для сумм и счётчиков.

Добавление машин перекос не лечит: все строки одного ключа всё равно попадут в одно место.

## То же в Spark

```python
from pyspark.sql import SparkSession, functions as F

spark = SparkSession.builder.appName("sales").getOrCreate()
orders = spark.read.parquet("lake/orders")
result = (orders.filter(F.col("day") == "2026-03-01")
                .groupBy("customer")
                .agg(F.sum("total").alias("revenue")))
result.write.mode("overwrite").parquet("lake/revenue/day=2026-03-01")
```

> ⚠️ Проверить: код не запускался — для Spark нужна Java, которой нет в проверочной среде.

`filter` и `groupBy` только описывают план. Чтение и shuffle происходят при `write`.

## Когда что использовать

| Ситуация | Инструмент |
|---|---|
| до десятков гигабайт | DuckDB, обычная база |
| аналитика по большим таблицам с SQL | облачное хранилище, [ClickHouse](../../../clickhouse/overview.ru.md) |
| терабайты, сложный код преобразований | Spark |
| непрерывный поток | [потоковые движки](../08-stream-processing/overview.ru.md) |

Распределённость — это накладные расходы и эксплуатация; она окупается только на объёме.

## Попробуйте сами

<details>
<summary>Задайте 16 работников вместо 4.</summary>

Горячий работник всё равно получит свыше 90 000 строк.

</details>

<details>
<summary>Соль на 2 значения вместо 8.</summary>

Горячий ключ разделится пополам — примерно по 47 500 на двух работников: лучше, но неровно.

</details>

<details>
<summary>Замените сумму на медиану.</summary>

Предварительная агрегация перестанет работать: медиану нельзя собрать из медиан частей.

</details>

## Ошибки новичка

- ❌ Spark для гигабайта.
- ❌ `collect()` всего набора в драйвер.
- ❌ Python-функции там, где есть встроенные.
- ❌ Не смотреть на распределение ключей.
- ❌ Записывать тысячи крошечных файлов.

## Итоги

- Параллельность — по партициям.
- Дорогая часть — shuffle.
- Перекос лечат разбиением ключа, а не железом.
- Сначала проверить одну машину.

**Дальше:** что меняется, когда данные не заканчиваются — [модуль 08](../08-stream-processing/overview.ru.md). Виды соединений — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Распределённые системы](../../../distributed-systems/overview.ru.md)

## Источники

- [Spark: RDD programming guide, shuffle](https://spark.apache.org/docs/latest/rdd-programming-guide.html#shuffle-operations)
- [Spark: SQL performance tuning](https://spark.apache.org/docs/latest/sql-performance-tuning.html)
