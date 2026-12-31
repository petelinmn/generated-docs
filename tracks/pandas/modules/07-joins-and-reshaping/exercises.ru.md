---
title: "Упражнения: 07 · Соединения и форма таблиц"
lang: ru
track: pandas
kind: module
doc: exercises
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Упражнения: 07 · Соединения и форма таблиц

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Данные — `data.py`.

## 1. Чай, который не покупают

**Задача:** найдите сорта из прайса, которых нет в заказах.

<details>
<summary>Подсказка</summary>


Нужны строки слева без пары.


</details>

<details>
<summary>Решение</summary>


Переменная `never` в решении задачи 2: `how="left_anti"`.


</details>

## 2. Отчёт с итогами

**Задача:** постройте таблицу «покупатель × чай» с суммами и итогами по краям.

<details>
<summary>Решение</summary>


```python
from data import orders, teas

never = teas.merge(orders, on="tea", how="left_anti")
print("never ordered:", never["tea"].tolist())
report = (
    orders.merge(teas, on="tea", validate="many_to_one")
    .assign(total=lambda t: t["packs"] * t["price"])
    .pivot_table(index="customer", columns="tea", values="total", aggfunc="sum", fill_value=0, margins=True)
)
print(report)
```

```bash
python ex.py
```

```text
never ordered: ['matcha']
tea       assam  sencha   All
customer                     
anna          0     900   900
boris       300       0   300
zoe           0     450   450
All         300    1350  1650
```

`inner` здесь отбросил олонг: в отчёте об этом нужно написать.


</details>

## 3. Сверка двух выгрузок

**Задача:** есть вчерашний и сегодняшний прайс. Найдите новые, удалённые и изменившиеся сорта.

<details>
<summary>Решение</summary>


```python
both = old.merge(new, on="tea", how="outer", suffixes=("_old", "_new"), indicator=True, validate="one_to_one")
added = both[both["_merge"] == "right_only"]
removed = both[both["_merge"] == "left_only"]
changed = both[(both["_merge"] == "both") & (both["price_old"] != both["price_new"])]
```


</details>
