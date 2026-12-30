---
title: "Линейные модели: экспертная теория"
lang: ru
track: machine-learning
kind: module
doc: expert
slug: 04-linear-models
part: 1
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Линейные модели: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Решатели

| Задача | Метод |
|---|---|
| наименьшие квадраты | разложение матрицы |
| lasso, elastic net | покоординатный спуск |
| логистическая | `lbfgs` (по умолчанию), `saga`, `liblinear`, `newton-cholesky` |
| потоковые данные | `SGDClassifier` с `partial_fit` |

## Вероятностный смысл

MSE соответствует нормальному шуму, MAE — лапласову, log loss — распределению Бернулли. Ridge — нормальное априорное распределение весов, lasso — лапласово.

## Почему lasso даёт нули

Ограничение по модулям имеет углы на осях, и минимум часто попадает в угол, где часть весов равна нулю.

## Предположения

Для предсказания нужна подходящая форма зависимости; для доверительных интервалов — ещё независимость и постоянный разброс остатков. scikit-learn интервалов не выдаёт, для них берут `statsmodels`.

## Подвохи

- Идеально разделимые классы без регуляризации дают бесконечные веса.
- Мультиколлинеарность делает веса неустойчивыми.
- R² растёт при добавлении любого признака на обучающих данных.
- `ConvergenceWarning` чаще всего лечится масштабированием.
- Свободный член обычно не штрафуют.

## Компромиссы

Простота и объяснимость против гибкости. На табличных данных с порогами ансамбли часто точнее, но линейную модель легче проверить и перенести в SQL.

## Code review

Плохо:

```python
model = LogisticRegression(alpha=1e-9).fit(df, y)
important = df.columns[model.coef_[0].argmax()]
```

Замечания: регуляризация фактически выключена без причины; «важность» по немасштабированному весу, отрицательные веса потеряны.

Лучше:

```python
model = make_pipeline(StandardScaler(), LogisticRegression()).fit(df, y)
weights = pd.Series(model[-1].coef_[0], index=df.columns).sort_values(key=abs, ascending=False)
```

## Чек-лист code review

- Масштабированы ли признаки?
- Подобрана ли сила регуляризации не по тесту?
- Есть ли предупреждения о сходимости?
- Корректно ли читаются веса?

## Вопросы с собеседований

**1. Почему «регрессия» классифицирует?**

<details><summary>Ответ</summary>

Она регрессирует логарифм шансов.

</details>

**2. L1 против L2?**

<details><summary>Ответ</summary>

L1 обнуляет веса, L2 уменьшает.

</details>

**3. Что такое R²?**

<details><summary>Ответ</summary>

Доля объяснённого разброса.

</details>

**4. Как читать вес логистической модели?**

<details><summary>Ответ</summary>

`exp(w)` — множитель шансов на единицу признака.

</details>

**5. Что такое `C` в старом коде?**

<details><summary>Ответ</summary>

Обратная сила регуляризации, `1/alpha`; с 1.10 устарел.

</details>

**6. Что такое мультиколлинеарность?**

<details><summary>Ответ</summary>

Сильно связанные признаки; веса неустойчивы.

</details>

**7. MSE или MAE?**

<details><summary>Ответ</summary>

MAE устойчивее к выбросам.

</details>

**8. Может ли R² быть отрицательным?**

<details><summary>Ответ</summary>

Да, на новых данных.

</details>

**9. Зачем свободный член?**

<details><summary>Ответ</summary>

Чтобы прямая не обязана была проходить через ноль.

</details>

**10. Граница решения логистической регрессии?**

<details><summary>Ответ</summary>

Гиперплоскость `w·x + b = 0`.

</details>

**11. Как смоделировать нелинейность?**

<details><summary>Ответ</summary>

Добавить преобразованные признаки.

</details>

## Шпаргалка

- Масштаб → Ridge/LogisticRegression → подбор `alpha` → чтение весов.

## Связанные материалы

- [Нейросети](../09-neural-networks/overview.ru.md)

## Источники

- [scikit-learn: LogisticRegression](https://scikit-learn.org/stable/modules/generated/sklearn.linear_model.LogisticRegression.html)
- [scikit-learn: Ridge](https://scikit-learn.org/stable/modules/generated/sklearn.linear_model.Ridge.html)
