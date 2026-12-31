---
title: "06 · Группировки: продвинутая теория"
lang: ru
track: pandas
kind: module
doc: advanced
slug: 06-groupby
part: 2
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Группировки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## `transform`, накопление, фильтр групп

```python
from data import sales

total = sales.groupby("city")["revenue"].transform("sum")
print(total.tolist())
sales["share"] = (sales["revenue"] / total).round(2)
print(sales[["city", "revenue", "share"]].head(3))

sales["running"] = sales.groupby("city")["revenue"].cumsum()
sales["previous"] = sales.groupby("city")["revenue"].shift()
print(sales[["city", "revenue", "running", "previous"]])

big = sales.groupby("product").filter(lambda g: g["quantity"].sum() > 10)
print(big["product"].unique().tolist())
best = sales.loc[sales.groupby("city")["revenue"].idxmax(), ["city", "product", "revenue"]]
print(best)
```

```bash
python transform.py
```

```text
[6600, 2100, 6600, 6600, 2100, 2100]
     city  revenue  share
0  Moscow     2250   0.34
1   Kazan      900   0.43
2  Moscow     1200   0.18
     city  revenue  running  previous
0  Moscow     2250     2250       NaN
1   Kazan      900      900       NaN
2  Moscow     1200     3450    2250.0
3  Moscow     3150     6600    1200.0
4   Kazan      900     1800     900.0
5   Kazan      300     2100     900.0
['sencha']
     city product  revenue
1   Kazan  sencha      900
3  Moscow  sencha     3150
```

- `transform("sum")` повторяет итог группы в каждой её строке: удобно для долей и отклонений.
- `cumsum` и `shift` считают внутри группы в порядке строк, поэтому сначала сортируют по времени.
- `filter` оставляет или отбрасывает группы целиком.
- `idxmax` даёт метку строки с наибольшим значением в каждой группе.

## Ключи группировки

```python
import pandas as pd

frame = pd.DataFrame({"kind": ["green", None, "green"], "n": [1, 2, 3]})
print(frame.groupby("kind")["n"].sum().to_dict())
print(frame.groupby("kind", dropna=False)["n"].sum().to_dict())

frame["kind"] = pd.Categorical(frame["kind"], categories=["black", "green"])
print(frame.groupby("kind")["n"].sum().to_dict())
print(frame.groupby("kind", observed=False)["n"].sum().to_dict())

numbers = pd.DataFrame({"k": ["b", "a", "b"], "n": [1, 2, 3]})
print(numbers.groupby("k")["n"].sum().index.tolist(), numbers.groupby("k", sort=False)["n"].sum().index.tolist())
print(numbers.groupby("k").size().to_dict(), numbers.groupby("k")["n"].count().to_dict())
```

```bash
python keys.py
```

```text
{'green': 4}
{'green': 4, nan: 2}
{'green': 4}
{'black': 0, 'green': 4}
['a', 'b'] ['b', 'a']
{'a': 1, 'b': 2} {'a': 1, 'b': 2}
```

- Строки с пропуском в ключе по умолчанию отбрасываются: суммы перестают сходиться с общей.
- У категориального ключа группы без строк не выводятся (`observed=True` по умолчанию в pandas 3).
- Ключи сортируются; `sort=False` сохраняет порядок появления.

## Связанные материалы

- [Очистка данных](../05-cleaning/overview.ru.md)
- [Агрегация в SQL](../../../sql/modules/04-aggregation/overview.ru.md)
- [Оконные функции](../../../sql/modules/08-window-functions/overview.ru.md)

## Источники

- [Transformation](https://pandas.pydata.org/docs/user_guide/groupby.html#transformation)
- [Filtration](https://pandas.pydata.org/docs/user_guide/groupby.html#filtration)
- [NA group handling](https://pandas.pydata.org/docs/user_guide/groupby.html#groupby-dropna)
