---
title: "Рекомендации и временные ряды"
lang: ru
track: machine-learning
kind: module
doc: overview
slug: 11-recommendations-and-time-series
part: 3
levels: [1, 2, 3, 4]
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Рекомендации и временные ряды

🌐 **Русский** · [English](overview.en.md)

## Коротко

Две частые задачи со своей спецификой. Рекомендации — что предложить конкретному человеку по истории покупок. Временные ряды — сколько чего будет завтра, когда порядок наблюдений важен.

## Ключевые идеи

- Похожие товары покупают одни и те же люди.
- Новый товар и новый покупатель — отдельная проблема.
- Временной ряд проверяют только на будущем.
- Простой прогноз «как неделю назад» — сильное базовое решение.

## Минимальный пример

```python
similarity = normalized.T @ normalized
```

## Когда это нужно

- ✅ Витрина, письма, планирование запасов.
- ❌ Прогноз далеко вперёд без понимания причин изменений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | item-item рекомендации, холодный старт, прогноз по лагам и сезонности |
| [2. Продвинутая теория](advanced.ru.md) | матричные разложения, метрики ранжирования, скользящая проверка |
| [3. Экспертная теория](expert.ru.md) | смещения, двухэтапные системы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn machine-learning 11-recommendations-and-time-series level 5` |
| 6. Тесты | ещё не создан — `/learn machine-learning 11-recommendations-and-time-series level 6` |

## Связанные материалы

- Раньше: [05 · Оценка моделей](../05-model-evaluation/overview.ru.md), [08 · Признаки и конвейеры](../08-feature-engineering-and-pipelines/overview.ru.md)
- Дальше: [12 · ML в эксплуатации](../12-ml-in-production/overview.ru.md)
- [08 · Временные ряды (pandas)](../../../pandas/modules/08-time-series/overview.ru.md)
