---
title: "12 · Связь с другими инструментами: базовая теория"
lang: ru
track: numpy
kind: module
doc: basics
slug: 12-interop
part: 3
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# 12 · Связь с другими инструментами: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [типы](../06-dtypes/overview.ru.md), [устройство массива](../10-memory-model/overview.ru.md), основы [pandas](../../../pandas/modules/02-series-and-dataframe/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Таблица продаж живёт в pandas, формула написана на NumPy, результат уходит в JSON для сайта. На каждой границе данные могут скопироваться, сменить тип или перестать изменяться. После модуля читатель умеет:

- брать числа из pandas и возвращать их обратно;
- отдавать результаты обычному Python;
- предвидеть копирование и смену типа.

## Модель: общий склад и разные витрины

pandas, SciPy, scikit-learn и Matplotlib работают с одним складом — блоком чисел в памяти. Каждая библиотека добавляет свою витрину: подписи, графики, алгоритмы. Если формат чисел подходит, библиотеки передают ключ от склада (без копии). Если нет — перевозят товар в новое помещение (копия).

```mermaid
flowchart TB
  M["числа в памяти"]
  P["pandas: подписи, даты"] --- M
  S["SciPy, scikit-learn: алгоритмы"] --- M
  G["Matplotlib: графики"] --- M
  A["Arrow: обмен"] --- M
  J["JSON, списки Python"] -. "всегда копия" .- M
```

## pandas → NumPy → pandas

```python
import numpy as np
import pandas as pd

sales = pd.DataFrame({"count": [3, 5, 2], "price": [250.0, 90.0, 400.0]})
table = sales.to_numpy()
print(table.dtype, table.shape)                    # one common type for all columns

count = sales["count"].to_numpy()
print(np.shares_memory(count, sales["count"]), count.flags.writeable)
editable = sales["count"].to_numpy(copy=True)
editable[0] = 100
print(sales["count"].tolist())

result = pd.DataFrame(table * 2, columns=sales.columns)
print(result)
```

```text
float64 (3, 2)
True False
[3, 5, 2]
   count  price
0    6.0  500.0
1   10.0  180.0
2    4.0  800.0
```

- Из таблицы с целыми и дробными столбцами получился `float64` — общий тип для всех.
- Один столбец отдан без копии, но **только для чтения**: pandas 3 защищает таблицу от скрытых изменений. Чтобы менять, нужен `copy=True`.
- Обратно массив превращается в таблицу с теми же названиями столбцов.

Названия строк и столбцов в массив не попадают. Если порядок строк изменится, связь с подписями потеряется.

## Смешанные типы и пропуски

```python
import pandas as pd

sales = pd.DataFrame({"product": ["tea", "cup"], "count": [3, 5]})
print(sales.to_numpy().dtype)                      # references to Python objects
gaps = pd.Series([3, None, 5], dtype="Int64")
print(gaps.to_numpy(dtype="float64", na_value=float("nan")))
```

```text
object
[ 3. nan  5.]
```

Текст и числа вместе дают `object` — массив ссылок, на котором NumPy медленный и многое не умеет. Сначала выбирают числовые столбцы. Целые с пропусками переводят в `float64`, где пропуск — `nan`.

## Обычный Python и JSON

```python
import json

import numpy as np

stock = np.array([7, 3, 9])
try:
    json.dumps({"stock": stock})
except TypeError as error:
    print(error)
print(json.dumps({"stock": stock.tolist(), "total": int(stock.sum())}))
print(type(stock[0]).__name__, type(stock.tolist()[0]).__name__, type(stock[0].item()).__name__)
```

```text
Object of type ndarray is not JSON serializable
{"stock": [7, 3, 9], "total": 19}
int64 int int
```

`json`, драйверы баз и многие библиотеки не знают чисел NumPy. `tolist()` превращает массив в список, `item()` — одно число.

## Когда использовать

**Подходит:** тяжёлая формула над несколькими столбцами, алгоритм из SciPy, передача признаков в модель.

**Не подходит, лучше взять другое:**

- операция уже есть в pandas и работает по столбцу → оставить pandas: подписи сохранятся;
- данные идут в другую программу → Parquet или Arrow.

| Переход | Копия | Что теряется |
|---|---|---|
| числовой столбец → `to_numpy()` | обычно нет | подписи строк |
| таблица разных типов → `to_numpy()` | да | типы столбцов |
| массив → `DataFrame` | да, в pandas 3 по умолчанию | — |
| массив → список | да | тип, скорость |

## Попробуйте сами

<details>
<summary>Примените `np.sqrt` прямо к столбцу pandas. Что вернётся?</summary>


```python
import numpy as np
import pandas as pd

series = pd.Series([1.0, 4.0, 9.0], index=["tea", "cup", "pot"])
print(np.sqrt(series))
print(type(np.sqrt(series)).__name__, type(np.sqrt(series.to_numpy())).__name__)
```

```text
tea    1.0
cup    2.0
pot    3.0
dtype: float64
Series ndarray
```

pandas сам обрабатывает функции NumPy и сохраняет подписи. `to_numpy()` нужен, только если подписи мешают или важна скорость.


</details>

<details>
<summary>Попробуйте изменить `count[0] = 100` без `copy=True`.</summary>


`ValueError: assignment destination is read-only`.


</details>

## Ошибки новичка

- ❌ `df.to_numpy()` для таблицы с текстом → ✅ `df.select_dtypes("number").to_numpy()`.
- ❌ `df.values` → ✅ `to_numpy()`: намерение и копирование видны явно.
- ❌ Складывать массивы двух таблиц с разным порядком строк → ✅ сначала соединить по ключу.
- ❌ Класть `np.int64` в JSON → ✅ `int(...)` или `tolist()`.

## Итоги

- На границе библиотек проверяют три вещи: копию, тип, подписи.
- Числа отдаются без копии, смешанные таблицы — нет.
- Наружу, в JSON и базы, идут обычные типы Python.

**Дальше:** трек NumPy завершён. Таблицы — в треке [pandas](../../../pandas/overview.ru.md), модели — в треке [машинного обучения](../../../machine-learning/overview.ru.md).

## Связанные материалы

- [10 · Устройство массива](../10-memory-model/overview.ru.md)
- [Series и DataFrame](../../../pandas/modules/02-series-and-dataframe/overview.ru.md)
- [Polars](../../../pandas/modules/11-polars/overview.ru.md)
- [Подготовка данных](../../../machine-learning/modules/03-data-preparation/overview.ru.md)

## Источники

- [DataFrame.to_numpy](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.to_numpy.html)
- [pandas: Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
- [Interoperability with NumPy](https://numpy.org/doc/stable/user/basics.interoperability.html)
