---
title: "05 · Формы и объединение"
lang: ru
track: numpy
kind: module
doc: overview
slug: 05-reshaping
part: 2
levels: [1, 2, 3, 4]
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 05 · Формы и объединение

🌐 **Русский** · [English](overview.en.md)

> Одни и те же числа можно прочитать как ряд дней или как таблицу недель. `reshape` меняет разметку, `transpose` — порядок осей, `concatenate` склеивает.

## Коротко

Модуль о перестройке массивов: разложить ряд по неделям, поменять строки и столбцы местами, добавить итоги, разбить на части.

## Ключевые идеи

- `reshape` сохраняет порядок чисел и их количество, меняет только размеры.
- `-1` в одном из размеров вычисляется автоматически.
- Транспонирование переставляет оси; `reshape` с теми же размерами даёт другое.
- `concatenate` продлевает существующую ось, `stack` добавляет новую.
- `reshape` и `transpose` обычно не копируют данные.

## Минимальный пример

```python
import numpy as np

log = np.arange(1, 15)               # 14 days in a row
weeks = log.reshape(2, 7)            # 2 weeks x 7 days
print(weeks)
print("by week:", weeks.sum(axis=1), "by weekday:", weeks.sum(axis=0))
```

```text
[[ 1  2  3  4  5  6  7]
 [ 8  9 10 11 12 13 14]]
by week: [28 77] by weekday: [ 9 11 13 15 17 19 21]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| ряд в таблицу периодов | `reshape` |
| строки ↔ столбцы | `.T`, `transpose` |
| склеить файлы или недели | `concatenate`, один раз |
| сводная таблица по ключам | [pandas](../../../pandas/modules/07-joins-and-reshaping/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `reshape`, транспонирование, склейка и разбиение |
| [2. Продвинутая теория](advanced.ru.md) | итоги по неделям, порядок осей, `stack` против `concatenate`, скользящие окна |
| [3. Экспертная теория](expert.ru.md) | когда `reshape` копирует, порядок C и F, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn numpy 05-reshaping level 5` |
| 6. Тесты | пока не создан — `/learn numpy 05-reshaping level 6` |

## Связанные материалы

- [04 · Broadcasting](../04-broadcasting/overview.ru.md)
- [Соединения и перестройка таблиц в pandas](../../../pandas/modules/07-joins-and-reshaping/overview.ru.md)
- [Временные ряды в pandas](../../../pandas/modules/08-time-series/overview.ru.md)
