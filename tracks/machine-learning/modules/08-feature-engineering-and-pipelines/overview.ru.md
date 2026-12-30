---
title: "Признаки и конвейеры"
lang: ru
track: machine-learning
kind: module
doc: overview
slug: 08-feature-engineering-and-pipelines
part: 2
levels: [1, 2, 3, 4]
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Признаки и конвейеры

🌐 **Русский** · [English](overview.en.md)

## Коротко

Модель видит только то, что лежит в столбцах. Построение признаков переводит знание о задаче в новые столбцы, а конвейер гарантирует, что при обучении и работе они считаются одинаково.

## Ключевые идеи

- Хороший признак часто важнее алгоритма.
- Конвейер — одна модель со всей подготовкой.
- Настройки подбирают кросс-валидацией на обучающей части.
- Признак должен быть доступен в момент предсказания.

## Минимальный пример

```python
GridSearchCV(pipeline, {"model__alpha": [0.1, 1, 10]}, cv=5)
```

## Когда это нужно

- ✅ Табличные задачи, особенно с датами, суммами и историей.
- ❌ Сотни признаков без гипотезы и проверки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | построение признаков, Pipeline и ColumnTransformer, подбор настроек |
| [2. Продвинутая теория](advanced.ru.md) | свои преобразователи, отбор признаков, случайный поиск |
| [3. Экспертная теория](expert.ru.md) | утечки в агрегатах, устройство конвейера, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn machine-learning 08-feature-engineering-and-pipelines level 5` |
| 6. Тесты | ещё не создан — `/learn machine-learning 08-feature-engineering-and-pipelines level 6` |

## Связанные материалы

- Раньше: [03 · Подготовка данных](../03-data-preparation/overview.ru.md), [05 · Оценка моделей](../05-model-evaluation/overview.ru.md)
- Дальше: [09 · Нейросети](../09-neural-networks/overview.ru.md)
