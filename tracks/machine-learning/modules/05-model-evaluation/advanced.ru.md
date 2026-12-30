---
title: "Оценка моделей: продвинутая теория"
lang: ru
track: machine-learning
kind: module
doc: advanced
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Оценка моделей: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## F-мера

`F1 = 2PR / (P + R)` — гармоническое среднее; `Fβ` придаёт полноте вес в `β` раз больше.

## ROC против PR

| Кривая | Оси | Когда |
|---|---|---|
| ROC | TPR против FPR | общая способность упорядочивать |
| PR | precision против recall | редкий положительный класс |

Базовый уровень PR-кривой — доля положительных, поэтому при 2% значение 0,2 уже в десять раз лучше случайного.

## Калибровка

Модель откалибрована, если среди объектов с оценкой 0,3 положительных около 30%. Проверяют `calibration_curve`, исправляют `CalibratedClassifierCV`.

## Разбиения

| Класс | Для чего |
|---|---|
| `StratifiedKFold` | сохраняет доли классов |
| `GroupKFold` | объекты одной группы не расходятся |
| `TimeSeriesSplit` | обучение только на прошлом |

## Порог автоматически

`TunedThresholdClassifierCV` подбирает порог под заданную метрику кросс-валидацией.

## Лучшие практики

- Зафиксировать метрику до экспериментов.
- Смотреть метрики по срезам: города, новые покупатели.
- Разбирать вручную десяток ошибок.

## Частые ошибки

- ❌ Передискретизация до разбиения: копии попадают в проверку.
- ❌ Усреднять метрики классов, не сказав как (macro, weighted).

## Связанные материалы

- [ML в эксплуатации](../12-ml-in-production/overview.ru.md)

## Источники

- [scikit-learn: Probability calibration](https://scikit-learn.org/stable/modules/calibration.html)
- [scikit-learn: Tuning the decision threshold](https://scikit-learn.org/stable/modules/classification_threshold.html)
