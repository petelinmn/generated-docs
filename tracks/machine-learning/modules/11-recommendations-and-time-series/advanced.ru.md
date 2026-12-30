---
title: "Рекомендации и временные ряды: продвинутая теория"
lang: ru
track: machine-learning
kind: module
doc: advanced
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Рекомендации и временные ряды: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Матричные разложения

Каждому покупателю и товару сопоставляют короткий вектор; оценка — их скалярное произведение. Обучают на наблюдаемых ячейках (ALS, SGD). При неявной обратной связи (покупки, не оценки) пустая ячейка — не «не нравится».

## Метрики ранжирования

| Метрика | Что |
|---|---|
| precision@k, recall@k | попадания в первых k |
| MRR | место первого попадания |
| NDCG@k | учитывает порядок |

## Скользящая проверка

`TimeSeriesSplit` обучает на прошлом и проверяет на следующем отрезке несколько раз. Горизонт проверки равен горизонту применения.

## Горизонт прогноза

Для прогноза на 7 дней вперёд лаг 1 недоступен: либо лаги не короче горизонта, либо рекурсивный прогноз, накапливающий ошибку.

## Лучшие практики

- Разделять по времени и в рекомендациях.
- Прогнозировать интервал, а не только число.
- Смотреть на разнообразие выдачи.

## Частые ошибки

- ❌ Скользящее среднее, включающее текущий день.
- ❌ Рекомендовать только хиты.

## Связанные материалы

- [Оценка моделей](../05-model-evaluation/overview.ru.md)

## Источники

- [scikit-learn: NDCG](https://scikit-learn.org/stable/modules/generated/sklearn.metrics.ndcg_score.html)
- [Forecasting: Principles and Practice](https://otexts.com/fpp3/)
