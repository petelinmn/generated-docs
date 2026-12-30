---
title: "Рекомендации и временные ряды: базовая теория"
lang: ru
track: machine-learning
kind: module
doc: basics
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Рекомендации и временные ряды: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-math-minimum/overview.ru.md), [модуль 05](../05-model-evaluation/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

«Лавка чая» хочет показывать «вам также понравится» и заранее знать, сколько заказов упаковывать в субботу. Обычная схема «строка — признаки — ответ» здесь требует изменений: в первом случае данные — таблица «кто что купил», во втором строки связаны во времени.

К концу модуля читатель может построить простые рекомендации и прогноз и проверить их честно.

## Модель

Рекомендация по похожести — продавец, помнящий: «кто берёт сенчу, часто берёт матчу». Прогноз ряда — пекарь: «по субботам берут больше, и в целом спрос понемногу растёт».

```mermaid
flowchart LR
  H["purchase matrix"] --> S["item similarity"] --> R["recommend unseen"]
  T["daily series"] --> L["lags, calendar"] --> F["forecast"]
```

## Основные понятия

**Матрица взаимодействий** — строки покупатели, столбцы товары, в ячейке факт покупки или оценка. Обычно почти вся пустая.

**Коллаборативная фильтрация** — рекомендации по поведению многих людей, без описаний товаров.

**Косинусное сходство** — угол между столбцами: 1 — покупают одни и те же.

**Холодный старт** — новый товар или человек без истории.

**Временной ряд** — значения, упорядоченные по времени.

**Тренд и сезонность** — долгое направление и повторяющийся узор.

**Лаг** — значение ряда некоторое время назад, используемое как признак.

**MAE** — средняя абсолютная ошибка в тех же единицах.

## Рекомендации

```python
import numpy as np

teas = ["sencha", "matcha", "assam", "earl grey", "mint"]
# Rows are buyers, 1 means "bought"
R = np.array([
    [1, 1, 0, 0, 0],
    [1, 1, 0, 0, 1],
    [1, 0, 0, 0, 1],
    [0, 0, 1, 1, 0],
    [0, 0, 1, 1, 1],
    [1, 1, 0, 0, 0],
], dtype=float)

norm = R / np.linalg.norm(R, axis=0)
similarity = norm.T @ norm
print("similar to sencha:", {teas[i]: round(float(similarity[0, i]), 2) for i in np.argsort(-similarity[0])[1:4]})

def recommend(bought, top=2):
    scores = similarity @ bought
    scores[bought > 0] = -np.inf
    return [teas[i] for i in np.argsort(-scores)[:top]]

print("for a sencha buyer:", recommend(np.array([1.0, 0, 0, 0, 0])))
print("popular:", [teas[i] for i in np.argsort(-R.sum(axis=0))[:2]])
```

```text
similar to sencha: {'matcha': 0.87, 'mint': 0.58, 'assam': 0.0}
for a sencha buyer: ['matcha', 'mint']
popular: ['sencha', 'matcha']
```

Разбор:

- Сенчу покупают вместе с матчей (0,87) и мятой (0,58); с ассамом общих покупателей нет (0).
- Покупателю сенчи предложены матча и мята.
- «Популярное» — базовое решение: одно и то же всем. Оно нужно и для новичков без истории.
- Уже купленное исключается из выдачи.

## Прогноз

```python
import numpy as np
from sklearn.linear_model import LinearRegression

# Daily orders: growth, a weekly pattern and noise
rng = np.random.default_rng(11)
t = np.arange(400)
week = np.array([0, -5, -3, 0, 8, 20, 12])
y = 50 + 0.1 * t + week[t % 7] + rng.normal(0, 4, len(t))

lags = [1, 7, 14]
rows = np.arange(14, len(t))
X = np.column_stack([y[rows - l] for l in lags] + [rows])
target = y[rows]
split = len(rows) - 60  # the last 60 days are the future

model = LinearRegression().fit(X[:split], target[:split])
mae = lambda p: np.mean(np.abs(p - target[split:]))
print(f"yesterday's value:   MAE {mae(X[split:, 0]):.2f}")
print(f"same day last week:  MAE {mae(X[split:, 1]):.2f}")
print(f"model on lags:       MAE {mae(model.predict(X[split:])):.2f}")
```

```text
yesterday's value:   MAE 8.70
same day last week:  MAE 3.83
model on lags:       MAE 3.82
```

Разбор:

- «Как вчера» ошибается на 8,7: в ряду сильный недельный узор.
- «Как неделю назад» — 3,83.
- Модель на лагах и номере дня — 3,82: почти ничего не добавила. В данные заложен шум с разбросом 4, и меньше этого не получить.
- Последние 60 дней отложены как «будущее»: случайное разбиение позволило бы подсмотреть соседние дни.

Сложная модель, не обогнавшая простую, — частый и полезный результат.

## Когда что использовать

| Задача | Начать с | Дальше |
|---|---|---|
| мало данных о покупках | популярное, правила | item-item |
| много взаимодействий | item-item | матричные разложения, нейросети |
| новые товары | признаки товара | гибридные модели |
| короткий регулярный ряд | сезонный наивный прогноз | экспоненциальное сглаживание, ARIMA |
| много рядов и внешних факторов | лаги и [бустинг](../06-trees-and-ensembles/overview.ru.md) | специализированные модели |

## Попробуйте сами

<details>
<summary>Уберите строку <code>scores[bought &gt; 0] = -np.inf</code>.</summary>

Первой рекомендацией станет уже купленная сенча.

</details>

<details>
<summary>Увеличьте шум ряда с 4 до 15.</summary>

Все три ошибки вырастут, и различия между подходами станут меньше; модель, усредняющая несколько лагов, выиграет у наивных.

</details>

<details>
<summary>Замените отложенные 60 дней на случайные 60.</summary>

Оценка станет оптимистичнее и перестанет соответствовать прогнозу будущего.

</details>

## Ошибки новичка

- ❌ Случайное разбиение временного ряда.
- ❌ Не сравнивать с «популярным» и «как неделю назад».
- ❌ Оценивать рекомендации только по кликам на уже популярное.
- ❌ Использовать в прогнозе значения, которых в тот момент ещё не будет.

## Итоги

- Похожесть товаров даёт первые рекомендации.
- Холодный старт решают популярным и признаками.
- Ряд проверяют на будущем.
- Наивный прогноз — обязательная точка сравнения.

**Дальше:** модель готова — как она живёт в работе, [модуль 12](../12-ml-in-production/overview.ru.md). Метрики ранжирования — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Redis для выдачи](../../../redis/overview.ru.md)

## Источники

- [scikit-learn: Time-related feature engineering](https://scikit-learn.org/stable/auto_examples/applications/plot_cyclical_feature_engineering.html)
- [scikit-learn: TimeSeriesSplit](https://scikit-learn.org/stable/modules/generated/sklearn.model_selection.TimeSeriesSplit.html)
- [Google: Recommendation systems](https://developers.google.com/machine-learning/recommendation)
