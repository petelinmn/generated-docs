---
title: "Упражнения: Подготовка данных"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Упражнения: Подготовка данных

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Осмотр

**Задача:** вывести для `DataFrame` число пропусков, число дубликатов и диапазон числовых столбцов.

**Ожидаемый результат:** три сводки.

<details><summary>Подсказка</summary>

`isna`, `duplicated`, `describe`.

</details>

<details><summary>Решение</summary>

```python
import pandas as pd
df = pd.DataFrame({"age": [31, 31, None, 230], "city": ["Riga", "Riga", "Tartu", "Tartu"]})
print(df.isna().sum().to_dict())
print(int(df.duplicated().sum()))
print(df.describe().loc[["min", "max"]])
```

</details>

## 2. 🟡 Конвейер

**Задача:** собрать обработку столбцов `age`, `basket`, `city` и модель.

**Ожидаемый результат:** `fit` и `predict` работают на `DataFrame` с пропусками и новым городом.

<details><summary>Подсказка</summary>

`ColumnTransformer`.

</details>

<details><summary>Решение</summary>

```python
import numpy as np, pandas as pd
from sklearn.compose import ColumnTransformer
from sklearn.impute import SimpleImputer
from sklearn.linear_model import LogisticRegression
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import OneHotEncoder, StandardScaler

train = pd.DataFrame({"age": [31, np.nan, 45, 29], "basket": [12, 18, 9, 30], "city": ["Riga", "Tartu", "Riga", "Tartu"]})
prepare = ColumnTransformer([
    ("num", make_pipeline(SimpleImputer(strategy="median"), StandardScaler()), ["age", "basket"]),
    ("cat", OneHotEncoder(handle_unknown="ignore"), ["city"]),
])
model = make_pipeline(prepare, LogisticRegression()).fit(train, [0, 1, 0, 1])
print(model.predict(pd.DataFrame({"age": [np.nan], "basket": [25], "city": ["Narva"]})))
```

</details>

## 3. 🔴 Поймать утечку

**Задача:** изменить пример с отбором признаков так, чтобы сравнить «утёкшую» и честную оценку для `k` из `[5, 20, 100]`.

**Ожидаемый результат:** честная около 0,5 при любом `k`.

<details><summary>Подсказка</summary>

Цикл по `k`.

</details>

<details><summary>Решение</summary>

```python
for k in (5, 20, 100):
    leaked = cross_val_score(LogisticRegression(), SelectKBest(f_classif, k=k).fit_transform(X, y), y, cv=5).mean()
    honest = cross_val_score(make_pipeline(SelectKBest(f_classif, k=k), LogisticRegression()), X, y, cv=5).mean()
    print(k, round(leaked, 2), round(honest, 2))
```

</details>
