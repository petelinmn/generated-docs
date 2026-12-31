---
title: "Упражнения: 05 · Очистка данных"
lang: ru
track: pandas
kind: module
doc: exercises
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 05 · Очистка данных

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файлы `raw.py` и `clean.py` — из [базовой теории](basics.ru.md).

## 1. Заполнить цену по товару

**Задача:** замените пропущенную цену медианой по тому же товару.

<details>
<summary>Подсказка</summary>


`groupby(...).transform("median")` ([модуль 06](../06-groupby/basics.ru.md)).


</details>

<details>
<summary>Решение</summary>


```python
from clean import orders

typical = orders.groupby("product")["price"].transform("median")
filled = orders["price"].fillna(typical)
print(dict(zip(orders["order_id"], filled)))
```

```bash
python ex1.py
```

```text
{1: 450.0, 2: 300.0, 3: 900.0, 4: 450.0, 5: 300.0}
```


</details>

## 2. Проверки

**Задача:** функция, возвращающая список проблем очищенной таблицы.

<details>
<summary>Подсказка</summary>


`duplicated().any()`, `isna().any()`.


</details>

<details>
<summary>Решение</summary>


```python
from clean import orders


def problems(frame):
    found = []
    if frame["order_id"].duplicated().any():
        found.append("duplicate ids")
    if (frame["quantity"] <= 0).any():
        found.append("bad quantity")
    if frame["price"].isna().any():
        found.append("missing price")
    return found


print(problems(orders))
```

```bash
python ex2.py
```

```text
['missing price']
```


</details>

## 3. Флаг заполнения

**Задача:** заполняя пропуски, сохраните информацию о том, где они были.

<details>
<summary>Решение</summary>


```python
orders["price_missing"] = orders["price"].isna()
orders["price"] = orders["price"].fillna(orders["price"].median())
```

Флаг создают **до** заполнения.


</details>
