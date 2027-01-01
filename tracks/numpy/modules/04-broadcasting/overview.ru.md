---
title: "04 · Broadcasting"
lang: ru
track: numpy
kind: module
doc: overview
slug: 04-broadcasting
part: 1
levels: [1, 2, 3, 4]
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 04 · Broadcasting

🌐 **Русский** · [English](overview.en.md)

> Broadcasting — правило, по которому NumPy совмещает массивы разных размеров: строка или столбец «повторяется» вдоль таблицы без копирования.

## Коротко

Модуль объясняет, почему таблицу можно умножить на столбец цен, как читать ошибку `could not be broadcast together` и как избежать случаев, когда ошибки нет, а ответ неверный.

## Ключевые идеи

- Формы сравниваются с конца: размеры должны совпасть, или один из них равен 1.
- Недостающие оси слева считаются равными 1.
- Ось длиной 1 как будто повторяется нужное число раз.
- Столбец из одномерного массива делают записью `a[:, np.newaxis]`.
- Квадратная таблица опасна: строка и столбец подходят к ней одинаково.

## Минимальный пример

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])   # 3 products x 4 days
price = np.array([250, 90, 400])                               # 3 products

print(sales * price[:, np.newaxis])
```

```text
[[ 750 1250    0  500]
 [  90    0  360  540]
 [2800  800  800  400]]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| умножить строки или столбцы таблицы на разные числа | broadcasting |
| таблица «каждый с каждым» | broadcasting или `outer` |
| совмещение по названию, а не по месту | [pandas](../../../pandas/modules/07-joins-and-reshaping/overview.ru.md) |
| умножение матриц | `@` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | правило совмещения форм, столбец и строка, частые ошибки |
| [2. Продвинутая теория](advanced.ru.md) | таблица «каждый с каждым», нормализация, расстояния, блоки вместо большой памяти |
| [3. Экспертная теория](expert.ru.md) | нулевой шаг, `broadcast_to`, сигнатуры gufunc, скрытые ошибки формы, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn numpy 04-broadcasting level 5` |
| 6. Тесты | пока не создан — `/learn numpy 04-broadcasting level 6` |

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Подготовка данных](../../../machine-learning/modules/03-data-preparation/overview.ru.md)
- [Соединения и перестройка таблиц в pandas](../../../pandas/modules/07-joins-and-reshaping/overview.ru.md)
