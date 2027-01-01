---
title: "11 · Производительность"
lang: ru
track: numpy
kind: module
doc: overview
slug: 11-performance
part: 3
levels: [1, 2, 3, 4]
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# 11 · Производительность

🌐 **Русский** · [English](overview.en.md)

> Быстрый код NumPy — это мало вызовов на много чисел. Сначала измерение, потом изменение.

## Коротко

Модуль о том, как найти медленное место и ускорить его: убрать цикл Python, не плодить временные массивы, обрабатывать частями, а неизбежный цикл скомпилировать.

## Ключевые идеи

- Цикл по элементам массива медленнее цикла по списку и намного медленнее операции над массивом.
- Время измеряют, а не угадывают.
- Каждое действие в формуле создаёт временный массив.
- Большую промежуточную таблицу разбивают на части.
- Если шаг зависит от предыдущего, помогает Numba.

## Минимальный пример

```python
import numpy as np

count = np.array([3, 5, 2])
price = np.array([250.0, 90.0, 400.0])

total = 0.0
for i in range(len(count)):                        # slow: a Python step per element
    total += count[i] * price[i]
print(total, count @ price)                        # fast: one call for the whole array
```

```text
2000.0 2000.0
```

## Когда использовать и когда нет

| Ситуация | Что делать |
|---|---|
| расчёт занимает миллисекунды и вызывается редко | ничего |
| цикл по миллиону элементов | операция над массивом |
| цикл с зависимостью от прошлого шага | Numba, Cython |
| не хватает памяти | обработка частями |
| часы счёта на матрицах | GPU: CuPy, PyTorch, JAX |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | измерение, циклы и операции над массивом, выбор функции |
| [2. Продвинутая теория](advanced.ru.md) | временные массивы, `out=`, обработка частями, приёмы без циклов |
| [3. Экспертная теория](expert.ru.md) | Numba, профилирование, потоки, примеры code review, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn numpy 11-performance level 5` |
| 6. Тесты | пока не создан — `/learn numpy 11-performance level 6` |

## Связанные материалы

- [03 · Функции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [10 · Устройство массива](../10-memory-model/overview.ru.md)
- [Производительность pandas](../../../pandas/modules/10-performance-and-memory/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
