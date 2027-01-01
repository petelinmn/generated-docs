---
title: "Линейные модели"
lang: ru
track: machine-learning
kind: module
doc: overview
slug: 04-linear-models
part: 1
levels: [1, 2, 3, 4]
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Линейные модели

🌐 **Русский** · [English](overview.en.md)

## Коротко

Линейная модель складывает признаки с весами. Для числа это линейная регрессия, для вероятности класса — логистическая. Модели просты, быстры, объяснимы и служат первой точкой сравнения.

## Ключевые идеи

- Предсказание — взвешенная сумма плюс свободный член.
- Вес показывает, как меняется ответ при росте признака на единицу.
- Логистическая регрессия пропускает сумму через сигмоиду.
- Регуляризация сдерживает большие веса.

## Минимальный пример

```python
from sklearn.linear_model import LinearRegression, LogisticRegression
```

## Когда это нужно

- ✅ Первая модель, объяснимость, мало данных.
- ❌ Сложные взаимодействия без построения признаков.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | линейная и логистическая регрессия, обучение спуском, чтение весов |
| [2. Продвинутая теория](advanced.ru.md) | регуляризация, взаимодействия признаков, многоклассовый случай |
| [3. Экспертная теория](expert.ru.md) | решатели, предположения, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn machine-learning 04-linear-models level 5` |
| 6. Тесты | ещё не создан — `/learn machine-learning 04-linear-models level 6` |

## Связанные материалы

- Раньше: [02 · Математический минимум](../02-math-minimum/overview.ru.md), [03 · Подготовка данных](../03-data-preparation/overview.ru.md)
- Дальше: [05 · Оценка моделей](../05-model-evaluation/overview.ru.md)
- [08 · Линейная алгебра (NumPy)](../../../numpy/modules/08-linear-algebra/overview.ru.md)
