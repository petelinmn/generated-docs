---
title: "Свёртки и последовательности"
lang: ru
track: machine-learning
kind: module
doc: overview
slug: 10-convolutions-and-sequences
part: 3
levels: [1, 2, 3, 4]
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Свёртки и последовательности

🌐 **Русский** · [English](overview.en.md)

## Коротко

Обычный слой связывает каждый вход с каждым выходом и ничего не знает о соседстве и порядке. Свёртки используют соседство пикселей, а механизм внимания позволяет каждому элементу последовательности учитывать остальные.

## Ключевые идеи

- Свёртка — один маленький фильтр, скользящий по всей картинке.
- Общие веса — в разы меньше параметров.
- Внимание смешивает представления по сходству.
- Без позиций внимание не различает порядок.

## Минимальный пример

```python
weights = softmax(Q @ K.T / np.sqrt(d))
output = weights @ V
```

## Когда это нужно

- ✅ Картинки, звук, тексты, ряды событий.
- ❌ Обычные таблицы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | свёртка, общие веса, внимание, позиции |
| [2. Продвинутая теория](advanced.ru.md) | архитектуры CNN, рекуррентные сети, блок трансформера |
| [3. Экспертная теория](expert.ru.md) | сложность внимания, маски, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn machine-learning 10-convolutions-and-sequences level 5` |
| 6. Тесты | ещё не создан — `/learn machine-learning 10-convolutions-and-sequences level 6` |

## Связанные материалы

- Раньше: [09 · Нейросети](../09-neural-networks/overview.ru.md)
- Дальше: [11 · Рекомендации и временные ряды](../11-recommendations-and-time-series/overview.ru.md)
- [LLM](../../../llm/overview.ru.md)
