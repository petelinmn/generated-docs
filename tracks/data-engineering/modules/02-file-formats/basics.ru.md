---
title: "Форматы файлов: базовая теория"
lang: ru
track: data-engineering
kind: module
doc: basics
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# Форматы файлов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-data-pipelines/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Сырой слой «Лавки чая» растёт: каждый день выгрузка заказов. В [прошлом модуле](../01-data-pipelines/basics.ru.md) говорилось, что сырые данные нужно сохранять; теперь вопрос — в каком виде. От этого зависят счёт за хранение, скорость пересчёта и то, не превратится ли почтовый индекс `01234` в число `1234`.

К концу модуля читатель может выбрать формат под задачу и объяснить, чем строчное хранение отличается от колоночного.

## Модель

Строчный формат — стопка анкет: чтобы узнать всё об одном человеке, берут один лист, а чтобы посчитать средний возраст, перелистывают все. Колоночный — картотека, где отдельно лежат все возрасты и отдельно все города.

```mermaid
flowchart TB
  subgraph row["row layout: CSV, JSON Lines, Avro"]
    R["id1 city1 total1 | id2 city2 total2"]
  end
  subgraph col["column layout: Parquet, ORC"]
    C["id1 id2 | city1 city2 | total1 total2"]
  end
```

## Основные понятия

**Сериализация** — превращение значений в памяти в байты файла или сообщения и обратно.

**Схема** — описание полей и их типов.

**Самоописываемый формат** — схема лежит в самом файле.

**CSV** — строки с разделителями. Всё — текст; кавычки, переносы и разделители внутри значений — вечный источник ошибок.

**JSON Lines** — по одному объекту JSON на строку. Есть вложенность и различие чисел и строк, но имена полей повторяются в каждой строке, а дат и точных десятичных чисел нет.

**Avro** — двоичный строчный формат со схемой. Распространён в потоках событий.

**Parquet** — двоичный колоночный формат. Файл разделён на **группы строк** (row groups), внутри каждой значения лежат по столбцам, и для них сохранена статистика: минимум, максимум, число пропусков.

**Сжатие** — zstd, snappy, gzip: меньше места за счёт процессора.

## Одни данные, четыре формата

Сто тысяч заказов записаны четырьмя способами.

```python
import csv, json, os, tempfile
import pyarrow as pa
import pyarrow.parquet as pq
from fastavro import parse_schema, reader, writer

n = 100_000
cities = ["Riga", "Tartu", "Vilnius"]
rows = [{"id": i, "city": cities[i % 3], "total": (i * 37 % 5000) / 100} for i in range(n)]
os.chdir(tempfile.mkdtemp())

with open("orders.csv", "w", newline="") as f:
    w = csv.DictWriter(f, ["id", "city", "total"]); w.writeheader(); w.writerows(rows)
with open("orders.jsonl", "w") as f:
    f.writelines(json.dumps(r) + "\n" for r in rows)
schema = parse_schema({"type": "record", "name": "Order", "fields": [
    {"name": "id", "type": "long"}, {"name": "city", "type": "string"}, {"name": "total", "type": "double"}]})
with open("orders.avro", "wb") as f:
    writer(f, schema, rows, codec="deflate")
pq.write_table(pa.Table.from_pylist(rows), "orders.parquet", compression="zstd", row_group_size=25_000)

for name in ["orders.csv", "orders.jsonl", "orders.avro", "orders.parquet"]:
    print(f"{name:15} {os.path.getsize(name) / 1024:7.0f} KB")

meta = pq.ParquetFile("orders.parquet").metadata
print("row groups:", meta.num_row_groups)
for i in range(meta.num_row_groups):
    s = meta.row_group(i).column(0).statistics
    print(f"  group {i}: id from {s.min} to {s.max}")

with open("orders.csv") as f:
    print("CSV value type:", type(next(csv.DictReader(f))["total"]).__name__)
print("Parquet column types:", [str(t) for t in pq.read_schema("orders.parquet").types])
```

```text
orders.csv         1848 KB
orders.jsonl       4680 KB
orders.avro         609 KB
orders.parquet      384 KB
row groups: 4
  group 0: id from 0 to 24999
  group 1: id from 25000 to 49999
  group 2: id from 50000 to 74999
  group 3: id from 75000 to 99999
CSV value type: str
Parquet column types: ['int64', 'string', 'double']
```

Разбор:

- JSON Lines самый большой: имена `id`, `city`, `total` повторены сто тысяч раз.
- CSV меньше, но без сжатия и без типов.
- Avro и Parquet в несколько раз компактнее: двоичные значения и сжатие.
- Parquet разбит на четыре группы, и в каждой известны границы `id`. Запросу `id = 80000` достаточно прочитать последнюю группу.
- Из CSV сумма вернулась строкой `str`: тип придётся угадывать или задавать при чтении.

Сравнение размеров неравное: у текстовых файлов сжатие не включалось. Сжатый gzip CSV тоже сильно уменьшится, но останется без типов и не позволит читать один столбец.

## Почему колоночный быстрее для анализа

Запрос `SELECT city, sum(total) FROM orders GROUP BY city` использует два столбца из многих. Из Parquet читаются только они (projection pushdown), а группы, не подходящие под условие `WHERE`, пропускаются по статистике (predicate pushdown). Однотипные значения рядом ещё и сжимаются лучше.

Обратная сторона: дописать одну строку в Parquet нельзя — файл пишется целиком. Поэтому поток по одному событию сначала накапливают.

## Когда что использовать

| Задача | Формат | Почему не другой |
|---|---|---|
| обмен с людьми, Excel | CSV | двоичный не откроют |
| ответы API, логи | JSON Lines | вложенность, дозапись |
| события в очереди | Avro, Protobuf | компактно, схема, эволюция |
| аналитика, озеро данных | Parquet | чтение столбцов |
| изменяемые данные | база данных или [табличный формат](../09-data-lake-and-lakehouse/overview.ru.md) | файлы не редактируют |

## Ловушки CSV

| Что | Что происходит |
|---|---|
| `01234` | читается числом, ведущий ноль теряется |
| `1,5` и `1.5` | зависит от локали |
| пустая строка | пропуск или пустая строка? |
| перенос внутри значения | «строк» становится больше |
| кодировка | кириллица превращается в мусор |

## Попробуйте сами

<details>
<summary>Уберите <code>compression="zstd"</code> у Parquet.</summary>

Файл станет больше. Колоночная раскладка и словарное кодирование всё равно дают выигрыш над CSV.

</details>

<details>
<summary>Перемешайте строки перед записью.</summary>

Границы `id` в каждой группе покроют почти весь диапазон, и пропускать группы станет нечего.

</details>

<details>
<summary>Поставьте <code>row_group_size=100</code>.</summary>

Групп станет 1000: служебные данные раздуют файл, а чтение замедлится.

</details>

## Ошибки новичка

- ❌ CSV как формат долгого хранения.
- ❌ Читать весь Parquet ради двух столбцов.
- ❌ Много крошечных файлов.
- ❌ Не задавать типы при чтении CSV.
- ❌ Хранить деньги в `double`.

## Итоги

- Строчные форматы — для передачи, колоночные — для анализа.
- Схема избавляет от угадывания типов.
- Порядок строк влияет на пропуск групп.
- Parquet не редактируют, а переписывают.

**Дальше:** как разложить данные по таблицам, чтобы отвечать на вопросы бизнеса — [модуль 03](../03-data-warehouse-modeling/overview.ru.md). Изменение схем — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [Apache Parquet: File format](https://parquet.apache.org/docs/file-format/)
- [Apache Avro: Specification](https://avro.apache.org/docs/current/specification/)
- [PyArrow: Reading and writing Parquet](https://arrow.apache.org/docs/python/parquet.html)
