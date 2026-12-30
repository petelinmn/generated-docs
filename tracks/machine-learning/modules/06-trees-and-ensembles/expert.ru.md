---
title: "Деревья и ансамбли: экспертная теория"
lang: ru
track: machine-learning
kind: module
doc: expert
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Деревья и ансамбли: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Выбор разбиения

Дерево жадно перебирает признаки и пороги и берёт разбиение с наибольшим снижением неоднородности: Gini `1 − Σp²` или энтропии, для регрессии — дисперсии. Жадность не гарантирует лучшее дерево.

## Гистограммы

Значения раскладывают в корзины (до 255), и пороги ищут по ним: это намного быстрее на больших данных.

## Бустинг как спуск

Каждое дерево приближает антиградиент ошибки по текущим предсказаниям; для MSE это просто остатки.

## Внешние библиотеки

XGBoost, LightGBM и CatBoost — распространённые реализации бустинга с собственными оптимизациями, работой с категориями и GPU.

## Out-of-bag

Каждое дерево леса не видит около трети строк; `oob_score=True` оценивает качество по ним без отдельной выборки.

## Подвохи

- Небольшое изменение данных может полностью перестроить одно дерево.
- Вероятности леса смещены к середине, бустинга — к краям при большом числе деревьев.
- Временной тренд дерево не продолжит.
- Идентификатор в признаках позволяет запомнить строки.
- Коррелированные признаки искажают важности.

## Компромиссы

Точность против объяснимости и размера модели; сотни деревьев медленнее формулы и занимают память.

## Code review

Плохо:

```python
model = RandomForestClassifier().fit(X, y)          # X contains customer_id
top = model.feature_importances_.argmax()
```

Замечания: идентификатор среди признаков; важность по обучению; нет проверки.

Лучше:

```python
model = RandomForestClassifier(min_samples_leaf=5, random_state=0).fit(X_train.drop(columns="customer_id"), y_train)
imp = permutation_importance(model, X_test.drop(columns="customer_id"), y_test, n_repeats=10, random_state=0)
```

## Чек-лист code review

- Нет ли идентификаторов и утечек?
- Ограничены ли деревья?
- Как выбрано число деревьев бустинга?
- Чем измерена важность?

## Вопросы с собеседований

**1. Почему дерево переобучается?**

<details><summary>Ответ</summary>

Может делить до одного объекта в листе.

</details>

**2. Лес против бустинга?**

<details><summary>Ответ</summary>

Параллельное усреднение против последовательного исправления.

</details>

**3. Нужен ли масштаб деревьям?**

<details><summary>Ответ</summary>

Нет.

</details>

**4. Что такое Gini?**

<details><summary>Ответ</summary>

Мера неоднородности вершины.

</details>

**5. Зачем случайные признаки в лесу?**

<details><summary>Ответ</summary>

Чтобы деревья были менее похожи.

</details>

**6. Что делает `learning_rate`?**

<details><summary>Ответ</summary>

Уменьшает вклад каждого дерева.

</details>

**7. Переобучается ли лес от числа деревьев?**

<details><summary>Ответ</summary>

Нет, качество выходит на плато.

</details>

**8. Что такое out-of-bag?**

<details><summary>Ответ</summary>

Оценка на строках, не попавших в дерево.

</details>

**9. Как измерить важность?**

<details><summary>Ответ</summary>

Перестановкой на отложенных данных.

</details>

**10. Может ли дерево экстраполировать?**

<details><summary>Ответ</summary>

Нет.

</details>

**11. Почему потолок в примере около 0,9?**

<details><summary>Ответ</summary>

10% ответов перевёрнуты случайно.

</details>

## Шпаргалка

- Таблица → бустинг/лес → ограничить деревья → важность перестановкой.

## Связанные материалы

- [Оценка моделей](../05-model-evaluation/overview.ru.md)

## Источники

- [XGBoost: Introduction to Boosted Trees](https://xgboost.readthedocs.io/en/stable/tutorials/model.html)
- [LightGBM: Features](https://lightgbm.readthedocs.io/en/stable/Features.html)
