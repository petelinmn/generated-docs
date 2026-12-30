---
title: "Деревья и ансамбли"
lang: ru
track: machine-learning
kind: module
doc: overview
slug: 06-trees-and-ensembles
part: 2
levels: [1, 2, 3, 4]
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Деревья и ансамбли

🌐 **Русский** · [English](overview.en.md)

## Коротко

Решающее дерево — цепочка вопросов «больше или меньше порога». Одно дерево понятно, но неустойчиво; ансамбли из сотен деревьев — случайный лес и градиентный бустинг — обычно лучший выбор для табличных данных.

## Ключевые идеи

- Дерево само находит пороги и взаимодействия.
- Без ограничения глубины оно запоминает выборку.
- Лес усредняет независимые деревья и снижает разброс.
- Бустинг добавляет деревья, исправляющие ошибки предыдущих.
- Важность признаков измеряют перестановкой.

## Минимальный пример

```python
from sklearn.ensemble import HistGradientBoostingClassifier
model = HistGradientBoostingClassifier().fit(X_train, y_train)
```

## Когда это нужно

- ✅ Табличные данные с порогами и взаимодействиями.
- ❌ Картинки, звук, свободный текст; экстраполяция тренда.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | решающее дерево, переобучение, лес и бустинг, важность признаков |
| [2. Продвинутая теория](advanced.ru.md) | настройки ансамблей, категории и пропуски, объяснение предсказаний |
| [3. Экспертная теория](expert.ru.md) | как строятся разбиения, внешние библиотеки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn machine-learning 06-trees-and-ensembles level 5` |
| 6. Тесты | ещё не создан — `/learn machine-learning 06-trees-and-ensembles level 6` |

## Связанные материалы

- Раньше: [05 · Оценка моделей](../05-model-evaluation/overview.ru.md)
- Дальше: [07 · Обучение без учителя](../07-unsupervised-learning/overview.ru.md)
