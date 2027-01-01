---
title: "05 · Формы и объединение: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 05 · Формы и объединение: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Ось времени в две оси

```python
import numpy as np

rng = np.random.default_rng(7)
sales = rng.integers(0, 10, size=(3, 28))      # 3 products x 28 days
cube = sales.reshape(3, 4, 7)                  # product x week x weekday
print(cube.sum(axis=2))                        # weeks of each product
print(cube.mean(axis=(0, 1)).round(1))         # average weekday

extra = rng.integers(0, 10, size=30)           # 30 days: 4 full weeks and a tail
full = extra[: extra.size // 7 * 7].reshape(-1, 7)
print(full.shape, "dropped days:", extra.size - full.size)
```

```text
[[49 24 33 30]
 [41 38 28 36]
 [32 27 30 39]]
[5.2 4.5 4.  5.  3.7 6.  5.5]
(4, 7) dropped days: 2
```

Ось дней разложена на «неделя × день недели», ось товаров не тронута. Так можно делить любую ось на сомножители, если произведение сохраняется. Неполный хвост отбрасывают явно и сообщают об этом.

## Порядок осей

```python
import numpy as np

cube = np.zeros((3, 4, 7))           # product x week x weekday
print(cube.transpose(1, 0, 2).shape)
print(np.swapaxes(cube, 0, 2).shape)
print(np.moveaxis(cube, 2, 0).shape)
print(cube.T.shape, cube.mT.shape)
print(np.squeeze(np.zeros((1, 3, 1))).shape, np.expand_dims(np.zeros(3), (0, 2)).shape)
```

```text
(4, 3, 7)
(7, 4, 3)
(7, 3, 4)
(7, 4, 3) (3, 7, 4)
(3,) (1, 3, 1)
```

- `transpose(1, 0, 2)` перечисляет, какую прежнюю ось поставить на каждое место.
- `swapaxes` меняет две оси, `moveaxis` переносит одну, сохраняя порядок остальных.
- `.T` разворачивает **все** оси; `.mT` меняет только две последние, как нужно для пачки матриц.

Оси полезно называть в комментарии: `# product x week x weekday`.

## `stack`, `concatenate` и их сокращения

```python
import numpy as np

a, b = np.array([1, 2, 3]), np.array([4, 5, 6])
print(np.concatenate([a, b]), np.hstack([a, b]))
print(np.stack([a, b], axis=0).tolist(), np.stack([a, b], axis=1).tolist())
print(np.vstack([a, b]).shape, np.column_stack([a, b]).shape)
try:
    np.concatenate([np.zeros((2, 3)), np.zeros((2, 4))], axis=0)
except ValueError as error:
    print(error)
```

```text
[1 2 3 4 5 6] [1 2 3 4 5 6]
[[1, 2, 3], [4, 5, 6]] [[1, 4], [2, 5], [3, 6]]
(2, 3) (3, 2)
all the input array dimensions except for the concatenation axis must match exactly, but along dimension 1, the array at index 0 has size 3 and the array at index 1 has size 4
```

| Функция | Для рядов длиной n | Для таблиц |
|---|---|---|
| `concatenate` | один ряд 2n | продлевает `axis` |
| `stack` | таблица `(2, n)` или `(n, 2)` | новая ось |
| `vstack` | `(2, n)` | продлевает `axis=0` |
| `hstack` | один ряд 2n | продлевает `axis=1` |
| `column_stack` | `(n, 2)` | продлевает `axis=1` |

`hstack` для рядов и таблиц ведёт себя по-разному, поэтому в библиотечном коде понятнее `concatenate` и `stack` с явной осью.

## Скользящие окна и дополнение краёв

```python
import numpy as np
from numpy.lib.stride_tricks import sliding_window_view

sold = np.array([3, 5, 0, 2, 4, 9, 7])
windows = sliding_window_view(sold, 3)
print(windows)
print(windows.mean(axis=1).round(2), windows.max(axis=1))
print(np.pad(sold, (2, 0), constant_values=0)[:5], np.pad(sold, 1, mode="edge"))
```

```text
[[3 5 0]
 [5 0 2]
 [0 2 4]
 [2 4 9]
 [4 9 7]]
[2.67 2.33 2.   5.   6.67] [5 5 4 9 9]
[0 0 3 5 0] [3 3 5 0 2 4 9 7 7]
```

`sliding_window_view` показывает все окна без копирования: семь чисел выглядят таблицей 5×3. Результат короче на `окно − 1`; длину сохраняет `np.pad`.

## Повторы и сдвиги

```python
import numpy as np

a = np.array([1, 2, 3])
print(np.repeat(a, 2), np.repeat(a, [3, 0, 1]), np.tile(a, 2))
print(np.roll(a, 1), np.flip(a), np.rot90(np.array([[1, 2], [3, 4]])).tolist())
```

```text
[1 1 2 2 3 3] [1 1 1 3] [1 2 3 1 2 3]
[3 1 2] [3 2 1] [[2, 4], [1, 3]]
```

`repeat` повторяет элементы, `tile` — массив целиком, `roll` сдвигает по кругу.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `reshape` для смены порядка осей | данные перемешаны без ошибки | `transpose`, `moveaxis` |
| `.T` для трёх осей | развёрнуты все | `.mT` или явный `transpose` |
| `np.squeeze` без оси | исчезнет и ось с одним товаром | `squeeze(axis=…)` |
| `roll` как «сдвиг на день» | последний день окажется первым | срезы или `pad` |

## Связанные материалы

- [04 · Broadcasting](../04-broadcasting/overview.ru.md)
- [Соединения и перестройка таблиц в pandas](../../../pandas/modules/07-joins-and-reshaping/overview.ru.md)
- [Временные ряды в pandas](../../../pandas/modules/08-time-series/overview.ru.md)

## Источники

- [numpy.moveaxis](https://numpy.org/doc/stable/reference/generated/numpy.moveaxis.html)
- [numpy.stack](https://numpy.org/doc/stable/reference/generated/numpy.stack.html)
- [sliding_window_view](https://numpy.org/doc/stable/reference/generated/numpy.lib.stride_tricks.sliding_window_view.html)
- [numpy.pad](https://numpy.org/doc/stable/reference/generated/numpy.pad.html)
