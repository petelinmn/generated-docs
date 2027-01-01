---
title: "12 · Связь с другими инструментами"
lang: ru
track: numpy
kind: module
doc: overview
slug: 12-interop
part: 3
levels: [1, 2, 3, 4]
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# 12 · Связь с другими инструментами

🌐 **Русский** · [English](overview.en.md)

> Массив NumPy — общий язык библиотек данных. Главный вопрос на границе: копируется ли память.

## Коротко

Модуль о том, как массивы переходят в pandas, Arrow, SciPy, JSON и C-код, что при этом теряется и как писать функции, которые принимают разные входные данные.

## Ключевые идеи

- `to_numpy()` отдаёт столбец pandas; в pandas 3 он только для чтения.
- Таблица со смешанными типами превращается в медленный массив объектов.
- Arrow отдаёт числа без копии, если нет пропусков.
- `np.asarray` в начале функции принимает списки, столбцы и массивы.
- Общий код для NumPy и GPU-библиотек пишут по стандарту Array API.

## Минимальный пример

```python
import numpy as np
import pandas as pd

sales = pd.DataFrame({"product": ["tea", "cup"], "count": [3, 5], "price": [250.0, 90.0]})
total = sales["count"].to_numpy() * sales["price"].to_numpy()
print(type(total).__name__, total)
```

```text
ndarray [750. 450.]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| таблица с подписями и разными типами | pandas, Polars |
| числовой расчёт над столбцами | NumPy |
| обмен между языками и процессами | Arrow, Parquet |
| GPU и обучение моделей | PyTorch, JAX, CuPy |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | pandas, списки, графики: когда копируется память |
| [2. Продвинутая теория](advanced.ru.md) | Arrow, SciPy, протокол буфера, функции для любых входных данных |
| [3. Экспертная теория](expert.ru.md) | стандарт Array API, DLPack, `__array_ufunc__`, C, переход на NumPy 2, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn numpy 12-interop level 5` |
| 6. Тесты | пока не создан — `/learn numpy 12-interop level 6` |

## Связанные материалы

- [10 · Устройство массива](../10-memory-model/overview.ru.md)
- [Series и DataFrame](../../../pandas/modules/02-series-and-dataframe/overview.ru.md)
- [Polars](../../../pandas/modules/11-polars/overview.ru.md)
- [Подготовка данных](../../../machine-learning/modules/03-data-preparation/overview.ru.md)
