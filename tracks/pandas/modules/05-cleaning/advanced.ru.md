---
title: "05 · Очистка данных: продвинутая теория"
lang: ru
track: pandas
kind: module
doc: advanced
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Очистка данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Поведение пропусков

```python
import numpy as np
import pandas as pd

prices = pd.Series([450, None, 900])
print(prices.dtype, prices.tolist())
print(prices.sum(), prices.mean(), prices.count(), len(prices))
print(prices.sum(min_count=3))
print(np.nan == np.nan, pd.isna(np.nan))

whole = pd.Series([450, None, 900], dtype="Int64")
print(whole.dtype, whole.tolist())
print((whole > 500).tolist())

print(prices.fillna(prices.median()).tolist())
print(prices.ffill().tolist())
print(prices.interpolate().tolist())
```

```bash
python missing.py
```

```text
float64 [450.0, nan, 900.0]
1350.0 675.0 2 3
nan
False True
Int64 [450, <NA>, 900]
[False, <NA>, True]
[450.0, 675.0, 900.0]
[450.0, 450.0, 900.0]
[450.0, 675.0, 900.0]
```

- `sum` и `mean` пропускают пропуски; `count` считает только заполненные. `min_count` требует минимум значений.
- `NaN` не равен самому себе, поэтому проверяют `isna`.
- `Int64` с большой буквы — целый тип с пропусками (`pd.NA`); сравнение с ним тоже даёт `<NA>`.
- `ffill` повторяет предыдущее значение, `interpolate` вычисляет промежуточное — это осмысленно для рядов по времени.

## Типы, категории, даты

```python
import pandas as pd

text = pd.Series(["1", "2", "x"])
try:
    text.astype(int)
except ValueError as error:
    print("ValueError:", error)
print(pd.to_numeric(text, errors="coerce").tolist())

kinds = pd.Series(["green", "black", "green"] * 10_000)
category = kinds.astype("category")
print(kinds.dtype, category.dtype, category.cat.categories.tolist())
print(category.memory_usage(deep=True) < kinds.memory_usage(deep=True) / 5)

size = pd.Categorical(["large", "small"], categories=["small", "large"], ordered=True)
print(pd.Series(size).sort_values().tolist())

dates = pd.to_datetime(pd.Series(["05.01.2026", "31.01.2026"]), format="%d.%m.%Y")
print(dates.dt.month.tolist(), dates.dt.day_name().tolist())
```

```bash
python types_demo.py
```

```text
ValueError: invalid literal for int() with base 10: 'x'
[1.0, 2.0, nan]
str category ['black', 'green']
True
['small', 'large']
[1, 1] ['Monday', 'Saturday']
```

- `category` хранит каждое значение один раз и коды: экономит память при повторах и задаёт порядок.
- Формат даты указывают явно: иначе `05.01` можно прочитать двояко.

## Дубликаты по ключу

```python
from raw import raw

print(raw.duplicated(subset=["order_id"], keep=False).sum())
print(raw.drop_duplicates(subset=["product"], keep="last")["order_id"].tolist())
normal = raw["product"].str.strip().str.lower()
print(raw.assign(product=normal).drop_duplicates(subset=["product"])["product"].tolist())
print(normal.value_counts().to_dict())
```

```bash
python keys.py
```

```text
2
[1, 2, 3, 4, 5]
['sencha', 'assam', 'puer']
{'sencha': 2, 'assam': 2, 'puer': 2}
```

`subset` задаёт, что считать повтором, `keep` — какую строку оставить.

## Связанные материалы

- [Выбор и фильтрация](../04-selecting-and-filtering/overview.ru.md)
- [Группировки](../06-groupby/overview.ru.md)
- [Инженерия данных](../../../data-engineering/overview.ru.md)

## Источники

- [Nullable integer data type](https://pandas.pydata.org/docs/user_guide/integer_na.html)
- [Categorical data](https://pandas.pydata.org/docs/user_guide/categorical.html)
- [to_datetime](https://pandas.pydata.org/docs/reference/api/pandas.to_datetime.html)
