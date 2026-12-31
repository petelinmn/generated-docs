---
title: "04 · Выбор и фильтрация: продвинутая теория"
lang: ru
track: pandas
kind: module
doc: advanced
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Выбор и фильтрация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Copy-on-write

С pandas 3.0 это единственный режим. Выборка может временно разделять память с источником, но копируется при первом изменении.

```python
import warnings

from shop import sales

with warnings.catch_warnings(record=True) as caught:
    warnings.simplefilter("always")
    sales[sales["price"] > 500]["sold"] = 0
print(sales["sold"].tolist())
print(caught[0].category.__name__)

prices = sales["price"]
prices.iloc[0] = 1
print(prices.iloc[0], sales.loc["p1", "price"])
```

```bash
python chained.py
```

```text
[12, 30, 4, 7, 19]
ChainedAssignmentError
1 450
```

- **Цепочка присваивания** (`df[mask]["col"] = ...`) не меняет ничего: значение записывается во временный объект. pandas предупреждает об этом.
- Изменение `prices` не затронуло таблицу.
- Прежние `SettingWithCopyWarning` и «защитные» `.copy()` больше не нужны.

## Другие способы выбора

```python
from shop import sales

limit = 500
print(sales.query("kind == 'green' and price < @limit")["product"].tolist())
print(sales[sales["price"].between(300, 650)]["product"].tolist())
print(sales.sort_values(["kind", "price"], ascending=[True, False])["product"].tolist())
print(sales.nlargest(2, "sold")["product"].tolist())
print(sales.filter(like="pri", axis=1).columns.tolist())
print(sales.select_dtypes("number").columns.tolist())
```

```bash
python query.py
```

```text
['sencha', 'gunpowder']
['sencha', 'assam', 'longjing']
['assam', 'puer', 'longjing', 'sencha', 'gunpowder']
['assam', 'gunpowder']
['price']
['price', 'sold']
```

`query` принимает условие строкой, `@` подставляет переменную Python. Строку из пользовательского ввода в `query` передавать нельзя: это выражение, а не данные.

## Связанные материалы

- [Series и DataFrame](../02-series-and-dataframe/overview.ru.md)
- [Очистка данных](../05-cleaning/overview.ru.md)
- [SELECT в SQL](../../../sql/modules/02-select/overview.ru.md)

## Источники

- [Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
- [The query() method](https://pandas.pydata.org/docs/user_guide/indexing.html#the-query-method)
- [Sorting](https://pandas.pydata.org/docs/user_guide/basics.html#sorting)
