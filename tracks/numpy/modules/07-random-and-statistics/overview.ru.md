---
title: "07 · Случайные числа и статистика"
lang: ru
track: numpy
kind: module
doc: overview
slug: 07-random-and-statistics
part: 2
levels: [1, 2, 3, 4]
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 07 · Случайные числа и статистика

🌐 **Русский** · [English](overview.en.md)

> `default_rng(seed)` создаёт воспроизводимую случайность, а `sort`, `median` и `quantile` описывают распределение точнее одного среднего.

## Коротко

Модуль о двух вещах, которые обычно нужны вместе: как описать набор чисел и как сыграть в «что будет, если» на случайных данных.

## Ключевые идеи

- Случайные числа берут из генератора `np.random.default_rng(seed)`; одинаковый `seed` даёт одинаковые числа.
- `integers`, `random`, `normal`, `poisson`, `choice` покрывают большинство задач.
- Медиана и квантили устойчивы к выбросам, среднее — нет.
- `argsort` возвращает порядок, которым можно переставить связанные массивы.
- Тысяча случайных недель отвечает на вопрос о запасе без формул.

## Минимальный пример

```python
import numpy as np

rng = np.random.default_rng(seed=42)
demand = rng.poisson(lam=5, size=(1000, 7))       # 1000 possible weeks
week = demand.sum(axis=1)
print("average:", week.mean().round(1))
print("95% of weeks need at most:", np.quantile(week, 0.95))
```

```text
average: 35.2
95% of weeks need at most: 45.0
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| выборки, моделирование, разбиение данных | `numpy.random` |
| пароли, токены | модуль `secrets` |
| проверка гипотез, подбор распределений | `scipy.stats` |
| отчёт по столбцам таблицы | [`describe` в pandas](../../../pandas/modules/02-series-and-dataframe/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | генератор, выборки, сортировка, медиана и квантили |
| [2. Продвинутая теория](advanced.ru.md) | моделирование спроса, бутстреп, гистограмма, подсчёт уникальных, корреляция |
| [3. Экспертная теория](expert.ru.md) | независимые потоки, `SeedSequence`, `partition`, методы квантиля, справочник, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn numpy 07-random-and-statistics level 5` |
| 6. Тесты | пока не создан — `/learn numpy 07-random-and-statistics level 6` |

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Минимум математики для машинного обучения](../../../machine-learning/modules/02-math-minimum/overview.ru.md)
- [Сортировки](../../../algorithms/modules/05-sorting/overview.ru.md)
