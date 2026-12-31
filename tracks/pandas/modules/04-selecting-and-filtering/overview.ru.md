---
title: "04 · Выбор и фильтрация"
lang: ru
track: pandas
kind: module
doc: overview
slug: 04-selecting-and-filtering
part: 1
levels: [1, 2, 3, 4]
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Выбор и фильтрация

🌐 **Русский** · [English](overview.en.md)

> Из таблицы берут столбцы по именам, строки по меткам (`loc`), позициям (`iloc`) или условию.

## Коротко

Модуль разбирает выбор строк и столбцов, булевы маски, присваивание и правило copy-on-write.

## Ключевые идеи

- `df["a"]` — `Series`, `df[["a"]]` — `DataFrame`.
- `loc` выбирает по меткам и включает конец среза; `iloc` — по позициям и не включает.
- Условие даёт маску из `True` и `False`.
- Условия соединяют `&`, `|`, `~` и берут в скобки.
- Меняют таблицу одним обращением: `df.loc[mask, column] = value`.

## Минимальный пример

```python
import pandas as pd

sales = pd.DataFrame(
    {
        "product": ["sencha", "assam", "puer", "longjing", "gunpowder"],
        "kind": ["green", "black", "dark", "green", "green"],
        "price": [450, 300, 900, 650, 250],
        "sold": [12, 30, 4, 7, 19],
    },
    index=["p1", "p2", "p3", "p4", "p5"],
)
```

```python
from shop import sales

mask = sales["price"] < 500
print(mask.tolist())
print(sales.loc[mask, "product"].tolist())
both = sales[(sales["kind"] == "green") & (sales["price"] < 500)]
print(both["product"].tolist())
print(sales.loc[~sales["kind"].isin(["green", "black"]), "product"].tolist())
try:
    sales[sales["price"] > 300 and sales["sold"] > 5]
except ValueError as error:
    print(str(error).split(".")[0])
```

```bash
python mask.py
```

```text
[True, True, False, False, True]
['sencha', 'assam', 'gunpowder']
['sencha', 'gunpowder']
['puer']
The truth value of a Series is ambiguous
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| по меткам и условию | `loc` |
| по номеру строки | `iloc` |
| одно значение в цикле | `at`, `iat` (а лучше без цикла) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `[]`, `loc`, `iloc`, маски, присваивание |
| [2. Продвинутая теория](advanced.ru.md) | copy-on-write, `query`, `isin`, `between`, сортировка |
| [3. Экспертная теория](expert.ru.md) | выравнивание по индексу, `at`, `where`, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 04-selecting-and-filtering level 5` |
| 6. Тесты | пока не создан — `/learn pandas 04-selecting-and-filtering level 6` |

## Связанные материалы

- [Series и DataFrame](../02-series-and-dataframe/overview.ru.md)
- [Очистка данных](../05-cleaning/overview.ru.md)
- [SELECT в SQL](../../../sql/modules/02-select/overview.ru.md)
- [11 · Polars (pandas)](../11-polars/overview.ru.md)
