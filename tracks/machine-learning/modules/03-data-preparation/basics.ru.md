---
title: "Подготовка данных: базовая теория"
lang: ru
track: machine-learning
kind: module
doc: basics
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Подготовка данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-what-is-machine-learning/overview.ru.md), [модуль 02](../02-math-minimum/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Выгрузка покупателей «Лавки чая» выглядит не как в учебнике: у кого-то нет возраста, кому-то 230 лет, «Riga» и «riga » считаются разными городами. Модель либо откажется работать, либо выучит мусор.

К концу модуля читатель может найти проблемы в таблице, заполнить пропуски, закодировать категории, отмасштабировать числа и не допустить утечки из проверочных данных.

## Модель: кухня перед готовкой

Продукты перебирают, моют и режут одинаково. Важно и второе: рецепт составляют, пробуя только то, что уже куплено, а не будущие поставки.

```mermaid
flowchart LR
  R["raw table"] --> S["split train / test"]
  S --> F["fit preparation on train"]
  F --> T["transform train"]
  F --> U["transform test the same way"]
```

## Основные понятия

**Пропуск** (missing value) — значения нет. В pandas это `NaN`. Причины разные: не спросили, не захотели отвечать, сломалась выгрузка. Причина сама может быть сигналом.

**Заполнение** (imputation) — замена пропуска числом: медианой, самым частым значением или предсказанием по другим столбцам.

**Выброс** (outlier) — значение далеко от остальных. Бывает ошибкой (возраст 230) и бывает настоящим (оптовый заказ). Ошибки исправляют, настоящие редкости не выбрасывают молча.

**Категориальный признак** — значение из списка: город, сорт. Модели нужны числа.

**One-hot encoding** — отдельный столбец 0/1 на каждое значение. Так не появляется ложного порядка «Рига < Таллин < Вильнюс».

**Масштабирование** — приведение чисел к сравнимому размаху. Стандартизация вычитает среднее и делит на стандартное отклонение.

**Преобразователь** (transformer) в scikit-learn — объект с двумя действиями: `fit` запоминает нужные числа (медиану, список городов), `transform` применяет их.

**Конвейер** (pipeline) — цепочка преобразователей и модели, которая ведёт себя как одна модель.

## Разбор таблицы

```python
import numpy as np
import pandas as pd
from sklearn.impute import SimpleImputer
from sklearn.preprocessing import OneHotEncoder, StandardScaler

df = pd.DataFrame({
    "city": ["Riga", "Tartu", "riga ", "Vilnius", "Tartu"],
    "age": [31, np.nan, 45, 29, 230],
    "basket": [12.5, 18.0, np.nan, 14.0, 16.5],
})
print(df.isna().sum().to_dict())

df["city"] = df["city"].str.strip().str.title()
df.loc[~df["age"].between(14, 110), "age"] = np.nan  # impossible values become missing
df["age_missing"] = df["age"].isna().astype(int)

num = SimpleImputer(strategy="median").fit_transform(df[["age", "basket"]])
num = StandardScaler().fit_transform(num)
enc = OneHotEncoder(handle_unknown="ignore", sparse_output=False).fit(df[["city"]])

print(df.to_string(index=False))
print("columns:", enc.get_feature_names_out().tolist())
print("scaled mean:", np.round(num.mean(axis=0), 2), "std:", np.round(num.std(axis=0), 2))
print("unknown city:", enc.transform(pd.DataFrame({"city": ["Narva"]}))[0])
```

```text
{'city': 0, 'age': 1, 'basket': 1}
   city  age  basket  age_missing
   Riga 31.0    12.5            0
  Tartu  NaN    18.0            1
   Riga 45.0     NaN            0
Vilnius 29.0    14.0            0
  Tartu  NaN    16.5            1
columns: ['city_Riga', 'city_Tartu', 'city_Vilnius']
scaled mean: [0. 0.] std: [1. 1.]
unknown city: [0. 0. 0.]
```

Что здесь происходит и почему:

- `isna().sum()` показывает один пропуск в возрасте и один в чеке. Возраст 230 в этот счёт не попал: формально значение есть.
- `str.strip().str.title()` склеил `riga ` и `Riga`. Без этого получилось бы два города.
- Невозможный возраст превращён в пропуск, а не в среднее: выдумывать значение сразу незачем.
- Столбец `age_missing` сохраняет факт пропуска: после заполнения медианой его иначе не восстановить.
- После стандартизации среднее 0, отклонение 1: признаки сравнимы.
- Незнакомый город «Narva» при `handle_unknown="ignore"` даёт строку из нулей. Без этой настройки предсказание упало бы с ошибкой.

## Утечка через подготовку

Самая коварная ошибка — когда подготовка видит ответы или тестовые данные. Здесь 100 строк, 5000 случайных столбцов и случайные ответы: честное качество может быть только около 0,5.

```python
import numpy as np
from sklearn.feature_selection import SelectKBest, f_classif
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import cross_val_score
from sklearn.pipeline import make_pipeline

# 100 rows, 5000 random columns, random labels: an honest score must be about 0.5
rng = np.random.default_rng(0)
X = rng.normal(size=(100, 5000))
y = rng.integers(0, 2, 100)

X_leaked = SelectKBest(f_classif, k=20).fit_transform(X, y)  # sees all labels
leaked = cross_val_score(LogisticRegression(), X_leaked, y, cv=5).mean()
honest = cross_val_score(make_pipeline(SelectKBest(f_classif, k=20), LogisticRegression()), X, y, cv=5).mean()
print(f"selection before splitting: {leaked:.2f}")
print(f"selection inside the pipeline: {honest:.2f}")
```

```text
selection before splitting: 0.85
selection inside the pipeline: 0.48
```

Отбор «лучших» 20 столбцов по всей таблице выбрал те, что случайно совпали с ответами, включая ответы проверочных строк. Оценка 0,85 — чистая иллюзия. Когда отбор внутри конвейера выполняется заново на каждой обучающей части, получается честные 0,48. Числа в скобках `cv=5` означают кросс-валидацию — пять разных разбиений ([модуль 05](../05-model-evaluation/overview.ru.md)).

То же относится к медиане, среднему и списку категорий: `fit` — только на обучающей части.

## Что чем делать

| Ситуация | Приём |
|---|---|
| мало пропусков в числе | медиана и флаг пропуска |
| пропуски в категории | отдельное значение «unknown» |
| категорий немного | one-hot |
| категорий тысячи | объединить редкие или кодировать по цели (осторожно с утечкой) |
| числа с длинным хвостом (суммы) | логарифм |
| линейная модель, расстояния, нейросеть | масштабировать обязательно |
| деревья и ансамбли | масштабирование не нужно |

## Когда что использовать

Для разового взгляда достаточно pandas. Всё, что должно повторяться при предсказании, оформляют преобразователями внутри конвейера: тогда при работе применяются ровно те же медианы и списки, что и при обучении.

## Попробуйте сами

<details>
<summary>Уберите <code>str.strip().str.title()</code>.</summary>

Появится лишний столбец `city_riga ` — модель будет считать это отдельным городом.

</details>

<details>
<summary>Увеличьте <code>k</code> в отборе с 20 до 200.</summary>

Честная оценка останется на уровне угадывания (в прогоне — 0,40), а «утёкшая» вырастет до 0,99: мусор не становится сигналом.

</details>

<details>
<summary>Замените медиану на среднее при наличии возраста 230.</summary>

Заполненные значения сместятся вверх: среднее чувствительно к выбросам.

</details>

## Ошибки новичка

- ❌ `fit_transform` на всей таблице до разбиения.
- ❌ Кодировать города числами 1, 2, 3 для линейной модели.
- ❌ Удалять все строки с пропусками, не посмотрев, кто это.
- ❌ Готовить данные в ноутбуке одним способом, а в работе — другим.

## Итоги

- Сначала осмотр: типы, пропуски, невозможные значения, дубликаты.
- Факт пропуска полезно сохранить.
- Категории — one-hot, числа — масштаб по необходимости.
- `fit` только на обучающей части, лучше внутри конвейера.

**Дальше:** данные готовы — пора разобраться, что внутри простейших моделей: [модуль 04](../04-linear-models/overview.ru.md). Даты и `ColumnTransformer` — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [SQL](../../../sql/overview.ru.md)

## Источники

- [scikit-learn: Preprocessing](https://scikit-learn.org/stable/modules/preprocessing.html)
- [scikit-learn: Imputation](https://scikit-learn.org/stable/modules/impute.html)
- [scikit-learn: Data leakage](https://scikit-learn.org/stable/common_pitfalls.html#data-leakage)
