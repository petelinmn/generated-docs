---
title: "Упражнения: 03 · Загрузка и сохранение"
lang: ru
track: pandas
kind: module
doc: exercises
slug: 03-loading-data
part: 1
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 03 · Загрузка и сохранение

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Свой формат

**Задача:** прочитайте строку с разделителем `|`, десятичной запятой и пропуском `-`.

<details>
<summary>Подсказка</summary>


`sep`, `decimal`, `na_values`.


</details>

<details>
<summary>Решение</summary>


```python
df = pd.read_csv(StringIO("name|price\nSencha|500,5\nAssam|-\n"), sep="|", decimal=",", na_values=["-"])
```


</details>

## 2. Проверка схемы

**Задача:** функция загрузки, сохраняющая ведущие нули в `id` и падающая, если нет нужного столбца.

<details>
<summary>Подсказка</summary>


`dtype` и сравнение множеств имён.


</details>

<details>
<summary>Решение</summary>


```python
from io import StringIO

import pandas as pd

EXPECTED = {"id": "str", "amount": "int64"}


def load(source):
    df = pd.read_csv(source, dtype=EXPECTED)
    missing = set(EXPECTED) - set(df.columns)
    if missing:
        raise ValueError(f"missing columns: {sorted(missing)}")
    return df


print(load(StringIO("id,amount\n007,10\n")).to_dict("records"))
try:
    load(StringIO("id,total\n1,10\n"))
except ValueError as error:
    print(error)
```

```text
[{'id': '007', 'amount': 10}]
missing columns: ['amount']
```


</details>

## 3. Конвертация в Parquet

**Задача:** преобразуйте большой CSV в Parquet по частям, чтобы не держать всё в памяти.

<details>
<summary>Подсказка</summary>


`chunksize` и запись каждой порции отдельным файлом.


</details>

<details>
<summary>Решение</summary>


```python
from pathlib import Path

Path("out").mkdir(exist_ok=True)
with pd.read_csv("big.csv", chunksize=100_000) as reader:
    for number, chunk in enumerate(reader):
        chunk.to_parquet(f"out/part-{number:05}.parquet", index=False)

data = pd.read_parquet("out")  # reads the whole folder
```

Типы в порциях должны совпадать — задайте `dtype`.


</details>

## 4. Отчёт в Excel

**Задача:** запишите по листу на каждый город.

<details>
<summary>Подсказка</summary>


`ExcelWriter` и `groupby`.


</details>

<details>
<summary>Решение</summary>


```python
with pd.ExcelWriter("report.xlsx") as writer:
    for city, part in sales.groupby("city"):
        part.to_excel(writer, sheet_name=city[:31], index=False)
```

Имя листа Excel ограничено 31 символом.


</details>
