---
title: "Нейросети: продвинутая теория"
lang: ru
track: machine-learning
kind: module
doc: advanced
slug: 09-neural-networks
part: 2
tags: [machine-learning, neural-networks, backpropagation, optimizer, regularization]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Нейросети: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Активации и выходы

| Задача | Выход | Ошибка |
|---|---|---|
| два класса | сигмоида | binary cross-entropy |
| много классов | softmax | cross-entropy |
| регрессия | без активации | MSE |

В скрытых слоях чаще всего `ReLU` и родственные (`GELU`): градиент не затухает на положительной стороне.

## Оптимизаторы

| Метод | Идея |
|---|---|
| SGD | шаг по градиенту мини-пакета |
| momentum | накапливать направление |
| Adam | свой масштаб шага для каждого веса |
| AdamW | Adam с отдельным затуханием весов |

## Расписание темпа

Темп уменьшают по ходу обучения, часто с разогревом в начале.

## Нормализация

Batch normalization и layer normalization выравнивают распределения внутри сети и стабилизируют обучение.

## Перенос обучения

Берут сеть, обученную на большом наборе, и дообучают последние слои: нужно на порядки меньше данных.

## Лучшие практики

- Сначала переобучить один мини-пакет — проверка кода.
- Смотреть кривые ошибки на обучении и проверке.
- Фиксировать seed и сообщать разброс.

## Частые ошибки

- ❌ Dropout включён при предсказании.
- ❌ Двойной softmax: в сеть и в функцию ошибки.

## Связанные материалы

- [Оценка моделей](../05-model-evaluation/overview.ru.md)

## Источники

- [PyTorch: torch.optim](https://docs.pytorch.org/docs/stable/optim.html)
- [PyTorch: CrossEntropyLoss](https://docs.pytorch.org/docs/stable/generated/torch.nn.CrossEntropyLoss.html)
