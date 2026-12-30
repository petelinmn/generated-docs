---
title: "Признаки и конвейеры: базовая теория"
lang: ru
track: machine-learning
kind: module
doc: basics
slug: 08-feature-engineering-and-pipelines
part: 2
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Признаки и конвейеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-data-preparation/overview.ru.md), [модуль 04](../04-linear-models/overview.ru.md), [модуль 05](../05-model-evaluation/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В базе «Лавки чая» есть дата первого заказа. Покупатели, пришедшие в выходные, возвращаются намного чаще — но для модели дата лишь растущее число, и эту закономерность она не видит.

К концу модуля читатель может превратить сырые столбцы в полезные признаки, собрать подготовку и модель в один конвейер и подобрать настройку без самообмана.

## Модель

Конвейер — технологическая линия: сырьё входит с одного конца, проходит одни и те же станки в одном порядке и выходит предсказанием. Неважно, учебная это партия или рабочая.

```mermaid
flowchart LR
  R["raw frame"] --> F["add features"] --> P["ColumnTransformer: scale, encode"] --> M["model"]
```

## Основные понятия

**Построение признаков** (feature engineering) — вычисление новых столбцов из имеющихся: день недели из даты, средний чек из суммы и числа заказов, дни с последнего действия.

**Конвейер** (`Pipeline`) — список шагов; `fit` обучает их по очереди, `predict` прогоняет объект через все.

**`ColumnTransformer`** — разные преобразования разным столбцам.

**Гиперпараметр** — настройка, задаваемая до обучения: сила регуляризации, глубина дерева. Обучение её не подбирает.

**Поиск по сетке** (grid search) — перебор значений с кросс-валидацией для каждого. Имя параметра внутри конвейера пишется как `шаг__параметр`.

## Дата как признак

```python
import numpy as np
import pandas as pd
from sklearn.compose import ColumnTransformer
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import GridSearchCV, train_test_split
from sklearn.pipeline import Pipeline
from sklearn.preprocessing import FunctionTransformer, OneHotEncoder, StandardScaler

# Buyers whose first order was at a weekend return far more often
rng = np.random.default_rng(8)
n = 3000
df = pd.DataFrame({
    "first_order": pd.Timestamp("2026-01-01") + pd.to_timedelta(rng.integers(0, 364, n), unit="D"),
    "city": rng.choice(["Riga", "Tartu", "Vilnius"], n),
    "basket": rng.uniform(5, 40, n).round(2),
})
weekend = df["first_order"].dt.day_of_week >= 5
y = (rng.random(n) < np.where(weekend, 0.8, 0.25)).astype(int)
X_tr, X_te, y_tr, y_te = train_test_split(df, y, random_state=0)

def add_parts(frame):
    date = frame["first_order"]
    return frame.assign(day_number=date.dt.day_of_year, weekday=date.dt.day_name())

def build(numeric, categories):
    return Pipeline([
        ("parts", FunctionTransformer(add_parts)),
        ("prepare", ColumnTransformer([
            ("num", StandardScaler(), numeric),
            ("cat", OneHotEncoder(handle_unknown="ignore"), categories),
        ])),
        ("model", LogisticRegression()),
    ])

raw = build(["basket", "day_number"], ["city"]).fit(X_tr, y_tr)
rich = build(["basket", "day_number"], ["city", "weekday"]).fit(X_tr, y_tr)
print(f"date as a number: {raw.score(X_te, y_te):.3f}")
print(f"with day of week: {rich.score(X_te, y_te):.3f}")

grid = {"model__alpha": [0.1, 1, 10, 100, 1000]}
search = GridSearchCV(build(["basket", "day_number"], ["city", "weekday"]), grid, cv=5)
search.fit(X_tr, y_tr)
print("best:", search.best_params_, f"cv {search.best_score_:.3f}, test {search.score(X_te, y_te):.3f}")
```

```text
date as a number: 0.597
with day of week: 0.767
best: {'model__alpha': 0.1} cv 0.764, test 0.767
```

Разбор:

- С датой в виде номера дня — 0,597: почти не лучше ответа самым частым классом. Линейная модель не может выразить «каждые пять дней из семи одно, два — другое».
- С днём недели — 0,767. Данные те же, алгоритм тот же, изменилось только представление.
- Выше не получить: в данных заложено 80% и 25% возвращений, остальное случайность.
- Поиск по сетке выбрал `alpha` по кросс-валидации обучающей части; качество на тесте (0,767) согласуется с ней (0,764).
- Функция `add_parts` стоит первым шагом конвейера, поэтому при работе на вход подаётся та же сырая таблица.

## Откуда брать идеи

| Источник | Примеры |
|---|---|
| даты | день недели, месяц, часы, дни с события |
| история | число, сумма, среднее за 30 дней |
| отношения | чек = сумма / заказы, доля возвратов |
| знание предметной области | праздники, сезон сборов чая |
| разбор ошибок модели | что общего у промахов |

Для агрегатов по истории важно брать только то, что было **до** момента предсказания.

## Подбор настроек

| Способ | Когда |
|---|---|
| `GridSearchCV` | 1–2 параметра, мало значений |
| `RandomizedSearchCV` | много параметров или непрерывные диапазоны |
| `HalvingGridSearchCV` | дорогое обучение (экспериментальный) |

Обычно признаки дают больше, чем тонкая настройка.

## Когда что использовать

Конвейер нужен всегда, когда модель будет применяться к новым данным. Деревьям нужны те же календарные признаки, но не масштабирование. Если признаки требуются многим моделям, их считают в хранилище признаков или в [SQL](../../../sql/overview.ru.md).

## Попробуйте сами

<details>
<summary>Добавьте <code>weekend</code> как отдельный признак 0/1 вместо дня недели.</summary>

Качество останется около 0,767: именно это деление и заложено в данные.

</details>

<details>
<summary>Замените модель на <code>HistGradientBoostingClassifier</code> с номером дня.</summary>

Дерево найдёт часть порогов по номеру дня, но 104 выходных за год по порогам описать трудно: результат будет хуже, чем с днём недели.

</details>

<details>
<summary>Уберите <code>handle_unknown</code> и подайте город «Narva».</summary>

Предсказание завершится ошибкой.

</details>

## Ошибки новичка

- ❌ Считать признаки вне конвейера и повторять их вручную при работе.
- ❌ Подбирать настройки по тесту.
- ❌ Агрегаты, включающие будущие события.
- ❌ Искать идеальную сетку вместо изучения ошибок.

## Итоги

- Представление данных решает, что модель способна увидеть.
- Конвейер связывает признаки, подготовку и модель.
- Настройки — по кросс-валидации, тест — в конце.

**Дальше:** можно ли поручить построение признаков самой модели — [модуль 09](../09-neural-networks/overview.ru.md). Свои преобразователи — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [SQL: оконные функции](../../../sql/overview.ru.md)

## Источники

- [scikit-learn: Pipelines and composite estimators](https://scikit-learn.org/stable/modules/compose.html)
- [scikit-learn: Tuning hyper-parameters](https://scikit-learn.org/stable/modules/grid_search.html)
- [pandas: Time series](https://pandas.pydata.org/docs/user_guide/timeseries.html)
