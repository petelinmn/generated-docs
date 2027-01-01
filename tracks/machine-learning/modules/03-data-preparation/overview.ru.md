---
title: "Подготовка данных"
lang: ru
track: machine-learning
kind: module
doc: overview
slug: 03-data-preparation
part: 1
levels: [1, 2, 3, 4]
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Подготовка данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Модели принимают только числа без дыр. Подготовка данных превращает сырую таблицу в такой вид так, чтобы не потерять смысл и не подсмотреть в проверочную часть.

## Ключевые идеи

- Сначала посмотреть на данные, потом чинить.
- Пропуск — тоже информация.
- Категории кодируют числами без выдуманного порядка.
- Всё, что вычисляется по данным, вычисляется только по обучающей части.

## Минимальный пример

```python
make_pipeline(SimpleImputer(strategy="median"), StandardScaler(), model)
```

## Когда это нужно

- ✅ Всегда перед обучением.
- ❌ «Чистить» так, что из данных исчезают трудные случаи.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пропуски, выбросы, категории, масштабирование, разбиение |
| [2. Продвинутая теория](advanced.ru.md) | механизмы пропусков, даты и тексты, ColumnTransformer |
| [3. Экспертная теория](expert.ru.md) | утечки, высокая кардинальность, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn machine-learning 03-data-preparation level 5` |
| 6. Тесты | ещё не создан — `/learn machine-learning 03-data-preparation level 6` |

## Связанные материалы

- Раньше: [02 · Математический минимум](../02-math-minimum/overview.ru.md)
- Дальше: [04 · Линейные модели](../04-linear-models/overview.ru.md)
- [pandas в треке Python](../../../python/overview.ru.md)
- [12 · Надёжные конвейеры (pandas)](../../../pandas/modules/12-reliable-pipelines/overview.ru.md)
- [12 · Связь с другими инструментами (NumPy)](../../../numpy/modules/12-interop/overview.ru.md)
