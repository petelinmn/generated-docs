---
title: "10 · Производительность и память: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 10-performance-and-memory
part: 3
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Производительность и память: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [массивы NumPy](../01-numpy-arrays/basics.ru.md), [загрузка данных](../03-loading-data/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Отчёт за день считался мгновенно, а за год — десять минут, и ноутбук жалуется на память. Чаще всего новый компьютер не нужен. К концу модуля читатель умеет:

- найти медленное место замером;
- заменить цикл действием над столбцом;
- уменьшить таблицу в разы типами.

## Модель: конвейер и разносчик

Столбец в памяти — лента одинаковых коробок. NumPy и Arrow обрабатывают ленту целиком готовой машиной. Цикл `for` — разносчик: берёт коробку, распаковывает в объект Python, думает, что с ней делать, упаковывает и идёт за следующей. Сама работа мала, вся цена — в хождении. **Тип** столбца — размер коробки: число от 1 до 19 не требует восьми байт.

```mermaid
flowchart LR
  M[measure] --> Q{what is slow?}
  Q -->|loop or apply| V[columns at once]
  Q -->|memory| T[narrow types, fewer columns]
  Q -->|reading| P[Parquet]
```

## Подготовка

```bash
python -m pip install pandas pyarrow
```

Файл `data.py` создаёт миллион продаж в двух форматах:

```python
import numpy as np
import pandas as pd

rng = np.random.default_rng(1)
n = 1_000_000
sales = pd.DataFrame({
    "tea": rng.choice(["sencha", "assam", "oolong", "matcha"], n),
    "city": rng.choice(["Riga", "Porto", "Turin"], n),
    "packs": rng.integers(1, 20, n),
    "price": rng.integers(300, 900, n).astype(float),
})
sales.to_parquet("sales.parquet")
sales.to_csv("sales.csv", index=False)
```

## Циклы и столбцы

```python
import time

import numpy as np
import pandas as pd

sales = pd.read_parquet("sales.parquet")


def measure(title, function, rows):
    started = time.perf_counter()
    function(sales.head(rows))
    spent = (time.perf_counter() - started) * 1e9 / rows
    print(f"{title:10} {spent:8.1f} ns per row")


def total(row):
    return row["packs"] * row["price"] * (0.9 if row["packs"] >= 10 else 1)


measure("iterrows", lambda t: [total(row) for _, row in t.iterrows()], 20_000)
measure("apply", lambda t: t.apply(total, axis=1), 20_000)
measure("itertuples", lambda t: [r.packs * r.price * (0.9 if r.packs >= 10 else 1) for r in t.itertuples()], 200_000)
measure("vectors", lambda t: t["packs"] * t["price"] * np.where(t["packs"] >= 10, 0.9, 1), 1_000_000)
```

```bash
python loops.py
```

```text
iterrows    29681.7 ns per row
apply        9792.8 ns per row
itertuples   3300.7 ns per row
vectors        14.8 ns per row
```

Разбор:

- `iterrows` создаёт `Series` на каждую строку — худший способ.
- `apply(axis=1)` выглядит современно, но внутри тот же цикл.
- `np.where` выбирает множитель для всего столбца сразу.
- Числа даны на одну строку: у медленных способов строк взято меньше.

Числа зависят от компьютера, порядок — нет.

## Память

```python
import pandas as pd

sales = pd.read_parquet("sales.parquet")


def megabytes(frame):
    return (frame.memory_usage(deep=True, index=False) / 1e6).round(1).to_dict()


print("before:", megabytes(sales), sales.dtypes.astype(str).to_dict())
small = sales.assign(
    tea=sales["tea"].astype("category"),
    city=sales["city"].astype("category"),
    packs=pd.to_numeric(sales["packs"], downcast="integer"),
    price=sales["price"].astype("float32"),
)
print("after: ", megabytes(small), small.dtypes.astype(str).to_dict())
```

```bash
python data.py
python memory.py
```

```text
before: {'tea': 13.8, 'city': 12.7, 'packs': 8.0, 'price': 8.0} {'tea': 'str', 'city': 'str', 'packs': 'int64', 'price': 'float64'}
after:  {'tea': 1.0, 'city': 1.0, 'packs': 1.0, 'price': 4.0} {'tea': 'category', 'city': 'category', 'packs': 'int8', 'price': 'float32'}
```

- `memory_usage(deep=True)` показывает настоящий размер, вместе с текстом.
- `category` хранит каждое название один раз, а в строках — короткие номера.
- `downcast` подобрал наименьший целый тип.
- `float32` вдвое меньше, но хранит около семи значащих цифр: для денег не годится.

## Чтение

```python
import os
import time

import pandas as pd


def measure(title, function):
    started = time.perf_counter()
    result = function()
    print(f"{title:28} {time.perf_counter() - started:5.2f} s", result)


print("csv", os.path.getsize("sales.csv") // 1_000_000, "MB, parquet", os.path.getsize("sales.parquet") // 1_000_000, "MB")
measure("read_csv", lambda: pd.read_csv("sales.csv").shape)
measure("read_csv, engine=pyarrow", lambda: pd.read_csv("sales.csv", engine="pyarrow").shape)
measure("read_parquet", lambda: pd.read_parquet("sales.parquet").shape)
measure("read_parquet, two columns", lambda: pd.read_parquet("sales.parquet", columns=["tea", "packs"]).shape)
measure("read_parquet with a filter", lambda: pd.read_parquet("sales.parquet", filters=[("packs", ">=", 18)]).shape)
```

```bash
python read.py
```

```text
csv 21 MB, parquet 2 MB
read_csv                      0.08 s (1000000, 4)
read_csv, engine=pyarrow      0.05 s (1000000, 4)
read_parquet                  0.09 s (1000000, 4)
read_parquet, two columns     0.03 s (1000000, 2)
read_parquet with a filter    0.04 s (105395, 4)
```

- Parquet сжат и хранит типы: не нужно гадать, что число, а что дата.
- Лежит он по столбцам, поэтому два столбца читаются быстрее четырёх.
- `filters` отбрасывает строки при чтении.

## Когда использовать

| Критерий | Столбцы | `itertuples` | `apply(axis=1)` | Numba |
|---|---|---|---|---|
| скорость | высокая | низкая | очень низкая | высокая |
| сложная логика по шагам | трудно | да | да | да |
| новая зависимость | нет | нет | нет | да |

## Попробуйте сами

<details>
<summary>Прочитайте CSV с `dtype={"tea": "category", "city": "category"}`.</summary>


Таблица сразу займёт меньше: широкие столбцы не создаются вовсе.


</details>

<details>
<summary>Замерьте `sales["packs"].apply(lambda p: p * 2)` и `sales["packs"] * 2`.</summary>


Первый медленнее в десятки раз: функция вызвана миллион раз.


</details>

## Ошибки новичка

- ❌ Ускорять наугад → ✅ `time.perf_counter()` или `%timeit`.
- ❌ `iterrows` для расчётов → ✅ действия над столбцами.
- ❌ Добавлять строки в таблицу по одной → ✅ список словарей и одна таблица.
- ❌ Читать все сто столбцов → ✅ `columns=[...]`.

## Итоги

- Цена цикла — в распаковке каждой строки.
- Типы уменьшают память в разы.
- Parquet лучше CSV для промежуточных файлов.

**Дальше:** библиотека, которая сама переставляет шаги и занимает все ядра, — [модуль 11](../11-polars/overview.ru.md).

## Связанные материалы

- [Массивы NumPy](../01-numpy-arrays/overview.ru.md)
- [Загрузка и сохранение](../03-loading-data/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
- [Форматы файлов](../../../data-engineering/modules/02-file-formats/overview.ru.md)

## Источники

- [Enhancing performance](https://pandas.pydata.org/docs/user_guide/enhancingperf.html)
- [Scaling to large datasets](https://pandas.pydata.org/docs/user_guide/scale.html)
