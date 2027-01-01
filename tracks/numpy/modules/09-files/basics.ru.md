---
title: "09 · Файлы: базовая теория"
lang: ru
track: numpy
kind: module
doc: basics
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 09 · Файлы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [массивы](../01-arrays/overview.ru.md), [типы](../06-dtypes/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Расчёт продаж занимает минуту, а нужен он каждый день. Результат стоит сохранить, а исходные числа — прочитать из файла, который прислал магазин. После модуля читатель умеет:

- сохранять один и несколько массивов;
- читать и писать таблицы CSV;
- выбирать формат под задачу.

## Модель: коробка с этикеткой

В памяти массив — это числа и описание: тип и форма. Файл `.npy` хранит и то и другое: коробка с этикеткой. Открыв её, NumPy точно знает, что внутри. Текстовый файл — те же числа, переписанные от руки: прочесть может любой, но тип и форму придётся угадывать.

```mermaid
flowchart LR
  A["массив<br/>int64, 2×3"] -->|np.save| B[".npy<br/>этикетка + байты"]
  A -->|np.savetxt| C[".csv<br/>только текст"]
  B -->|np.load| D["тот же массив"]
  C -->|np.loadtxt| E["float64, если<br/>не указать тип"]
```

## Один массив и несколько

`np.save("sales.npy", sales)` и `np.load("sales.npy")` — пара для одного массива. Для нескольких есть архив:

```python
import numpy as np

sales = np.array([[3, 5, 0], [1, 0, 4]])
price = np.array([250.0, 90.0, 400.0])
np.savez("shop.npz", sales=sales, price=price)

with np.load("shop.npz") as shop:
    print(shop.files)
    print(shop["sales"] @ shop["price"])
```

```text
['sales', 'price']
[1200. 1850.]
```

- Имена аргументов `sales=` и `price=` стали именами внутри архива; список имён — в `files`.
- Массив читается с диска в момент обращения `shop["sales"]`.
- `with` закрывает файл. На Windows незакрытый архив нельзя удалить или перезаписать.

## Таблица CSV

```python
from pathlib import Path

import numpy as np

Path("sales.csv").write_text("day,tea,cup\n1,3,5\n2,1,0\n3,4,2\n", encoding="utf-8")

table = np.loadtxt("sales.csv", delimiter=",", skiprows=1, dtype=np.int64)
print(table)
tea = np.loadtxt("sales.csv", delimiter=",", skiprows=1, usecols=1)
print(tea)

np.savetxt("total.csv", table[:, 1:].sum(axis=1), fmt="%d", header="total", comments="")
print(Path("total.csv").read_text().split())
```

```text
[[1 3 5]
 [2 1 0]
 [3 4 2]]
[3. 1. 4.]
['total', '8', '1', '6']
```

- `skiprows=1` пропускает заголовок: `loadtxt` ждёт только числа.
- Тип указан явно. Без `dtype` получится `float64`, как у `tea`.
- `usecols` читает нужные столбцы.
- При записи `fmt="%d"` задаёт вид числа, `comments=""` убирает знак `#` перед заголовком.

## Когда использовать

**Подходит:** промежуточные результаты, обучающие выборки, числовые таблицы без пропусков, показания приборов.

**Не подходит, лучше взять другое:**

- в таблице есть текст, даты, пропуски → [pandas](../../../pandas/overview.ru.md);
- файл читают программы на других языках → Parquet или CSV;
- данные часто меняются по частям → база данных.

| Формат | Тип и форма | Размер | Читают другие программы |
|---|---|---|---|
| `.npy` | сохраняются | как в памяти | редко |
| `.npz` | сохраняются | как в памяти или сжат | редко |
| CSV | теряются | обычно больше | почти все |
| Parquet | типы столбцов сохраняются | сжат | многие |

## Попробуйте сами

<details>
<summary>Что больше: `.npy` или текст? Теряется ли точность в тексте?</summary>


```python
from pathlib import Path

import numpy as np

numbers = np.random.default_rng(1).random(100_000)
np.save("numbers.npy", numbers)
np.savetxt("numbers.txt", numbers)
np.savetxt("short.txt", numbers, fmt="%.3f")
for name in ("numbers.npy", "numbers.txt", "short.txt"):
    print(name, Path(name).stat().st_size)
print(np.array_equal(np.loadtxt("numbers.txt"), numbers))
print(np.array_equal(np.loadtxt("short.txt"), numbers))
```

```text
numbers.npy 800128
numbers.txt 2600000
short.txt 700000
True
False
```

Дробное число занимает 8 байт в `.npy` и около 25 символов в тексте с форматом по умолчанию `%.18e`. Этот формат точность сохраняет, а `%.3f` — нет.


</details>

<details>
<summary>Что будет, если сохранить в `sales.npy` второй раз?</summary>


Файл молча перезапишется. Предупреждения нет, поэтому в имя часто добавляют дату.


</details>

<details>
<summary>Уберите `skiprows=1` в примере с CSV. Что произойдёт?</summary>


`ValueError`: слово `day` не превращается в число.


</details>

## Ошибки новичка

- ❌ Хранить промежуточный расчёт в CSV → ✅ `np.save`.
- ❌ `np.loadtxt` на файле с пропусками → ✅ `genfromtxt` или pandas.
- ❌ Забыть `delimiter=","` → ✅ по умолчанию разделитель — пробелы.
- ❌ Не закрыть `.npz` → ✅ `with np.load(...)`.

## Итоги

- `.npy` и `.npz` сохраняют тип и форму, текст — нет.
- `loadtxt` читает ровные числовые таблицы.
- Для таблиц с текстом и пропусками берут pandas.

**Дальше:** что на самом деле лежит в памяти и почему транспонирование мгновенно — [модуль 10](../10-memory-model/overview.ru.md).

## Связанные материалы

- [06 · Типы данных](../06-dtypes/overview.ru.md)
- [pandas](../../../pandas/overview.ru.md)

## Источники

- [Input and output](https://numpy.org/doc/stable/reference/routines.io.html)
- [numpy.savez](https://numpy.org/doc/stable/reference/generated/numpy.savez.html)
- [numpy.loadtxt](https://numpy.org/doc/stable/reference/generated/numpy.loadtxt.html)
