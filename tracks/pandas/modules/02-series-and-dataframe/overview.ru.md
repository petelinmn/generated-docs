---
title: "02 · Series и DataFrame"
lang: ru
track: pandas
kind: module
doc: overview
slug: 02-series-and-dataframe
part: 1
levels: [1, 2, 3, 4]
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Series и DataFrame

🌐 **Русский** · [English](overview.en.md)

> `DataFrame` — таблица с именованными столбцами разных типов и индексом строк; `Series` — один такой столбец с тем же индексом.

## Коротко

Модуль про две основные структуры pandas: как они устроены, как создаются и почему операции выравниваются по меткам, а не по позициям.

## Ключевые идеи

- У `DataFrame` есть индекс строк и имена столбцов.
- Столбец — это `Series` со своим `dtype`.
- Арифметика совмещает данные по меткам индекса.
- Несовпавшие метки дают пропуск.
- Производный объект ведёт себя как копия (copy-on-write).

## Минимальный пример

```python
import pandas as pd

sales = pd.DataFrame(
    {"product": ["Sencha", "Assam", "Gyokuro"], "price": [500, 400, 900], "qty": [3, 5, 1]})
sales["revenue"] = sales["price"] * sales["qty"]
print(sales)
print(sales.sort_values("revenue", ascending=False).head(2))
print("total:", sales["revenue"].sum())
```

```text
   product  price  qty  revenue
0   Sencha    500    3     1500
1    Assam    400    5     2000
2  Gyokuro    900    1      900
  product  price  qty  revenue
1   Assam    400    5     2000
0  Sencha    500    3     1500
total: 4400
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| таблица до нескольких гигабайт в памяти | pandas |
| чистые числовые матрицы | [NumPy](../01-numpy-arrays/overview.ru.md) |
| данные больше памяти | база данных или [Polars](../../overview.ru.md) с ленивыми запросами |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | таблица, столбец, индекс, первые операции |
| [2. Продвинутая теория](advanced.ru.md) | выравнивание по индексу, типы столбцов, `assign`, `apply` |
| [3. Экспертная теория](expert.ru.md) | copy-on-write, MultiIndex, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 02-series-and-dataframe level 5` |
| 6. Тесты | пока не создан — `/learn pandas 02-series-and-dataframe level 6` |

## Связанные материалы

- [01 · Массивы NumPy](../01-numpy-arrays/overview.ru.md)
- [Анализ данных на Python](../../../python/modules/21-data-analysis/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [12 · Связь с другими инструментами (NumPy)](../../../numpy/modules/12-interop/overview.ru.md)
