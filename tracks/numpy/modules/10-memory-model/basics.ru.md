---
title: "10 · Устройство массива: базовая теория"
lang: ru
track: numpy
kind: module
doc: basics
slug: 10-memory-model
part: 3
tags: [numpy, memory-layout, strides, cache]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 10 · Устройство массива: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [индексация](../02-indexing/overview.ru.md), [формы](../05-reshaping/overview.ru.md), [типы](../06-dtypes/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Транспонирование таблицы в гигабайт занимает микросекунду, а выбор строк списком — заметное время. Изменение среза меняет исходный массив, а изменение результата маски — нет. За этими правилами стоит одно устройство. После модуля читатель умеет:

- объяснить, что хранит массив;
- отличить представление от копии и проверить это;
- не держать в памяти лишнее.

## Модель: лента и инструкция

Память компьютера — длинная лента ячеек. Таблица 3×4 записана на ней одной строкой: сначала первый магазин, потом второй, потом третий. Рядом лежит маленькая **инструкция**: «чисел три строки по четыре; до следующей строки — 32 байта, до соседнего столбца — 8».

```mermaid
flowchart TB
  subgraph H["описание"]
    direction LR
    S["shape (3, 4)"] --- T["dtype int64"] --- R["strides (32, 8)"]
  end
  H --> M["лента: 0 1 2 3 | 4 5 6 7 | 8 9 10 11"]
```

Эти расстояния называются **шагами** (strides): сколько байтов пройти, чтобы сдвинуться на единицу по каждой оси.

## Шаги

```python
import numpy as np

sales = np.arange(12, dtype=np.int64).reshape(3, 4)   # 3 shops x 4 days
print("table      ", sales.strides)
print("every 2nd  ", sales[:, ::2].strides)
print("one column ", sales[:, 1].strides)
print("reversed   ", sales[::-1].strides)
row, column = 2, 1
offset = row * sales.strides[0] + column * sales.strides[1]
print(offset, sales.ravel()[offset // 8], sales[row, column])
```

```text
table       (32, 8)
every 2nd   (32, 16)
one column  (32,)
reversed    (-32, 8)
72 9 9
```

- Соседнее число в строке — через 8 байт, соседняя строка — через 4 · 8 = 32.
- «Каждый второй день» — та же лента с шагом 16. Копировать ничего не нужно.
- Один столбец — шаг 32: числа берутся через три.
- Обратный порядок — отрицательный шаг.
- Последняя строка вывода показывает, как NumPy находит элемент: номер × шаг по каждой оси, сумма — смещение 72 байта, то есть элемент ленты с индексом 9.

Транспонирование из обзора просто меняет шаги местами: `(32, 8)` → `(8, 32)`.

## Представление и копия

**Представление** (view) — новое описание той же ленты. **Копия** — новая лента.

```python
import numpy as np

sales = np.arange(12).reshape(3, 4)
checks = {
    "slice": sales[1:],
    "transpose": sales.T,
    "reshape": sales.reshape(4, 3),
    "list of rows": sales[[0, 2]],
    "mask": sales[sales > 3],
    "flatten": sales.flatten(),
}
for name, result in checks.items():
    print(f"{name:13}", "view" if np.shares_memory(sales, result) else "copy")
```

```text
slice         view
transpose     view
reshape       view
list of rows  copy
mask          copy
flatten       copy
```

Правило: если результат можно описать формой и постоянными шагами, получится представление. Строки 0 и 2 можно было бы описать шагом, но список в общем случае произвольный — `[0, 2, 1]` шагом не описать, поэтому список и маска всегда копируют.

## Маленький срез держит большой массив

```python
import numpy as np

year = np.zeros((365, 100_000))
monday = year[0]
print(monday.nbytes, monday.base.nbytes)           # the whole year is alive
monday = year[0].copy()
print(monday.nbytes, monday.base)
```

```text
800000 292000000
800000 None
```

`monday` занимает 800 КБ, но через `base` не даёт освободить весь год — 292 МБ. Если от большого массива нужен кусочек, его копируют.

## Когда использовать

**Подходит:** представления — для чтения и правки части данных без расхода памяти; копия — если данные дальше живут отдельно.

**Не подходит, лучше взять другое:**

- данные не помещаются в память → [отображение файла](../09-files/overview.ru.md);
- столбцы разных типов → [pandas](../../../pandas/overview.ru.md): каждый столбец — отдельная лента.

| Структура | Как лежит | Следствие |
|---|---|---|
| массив NumPy | числа подряд | быстрый счёт, фиксированный размер |
| список Python | ссылки на разбросанные объекты | гибко, но медленно и много памяти |
| список списков | ссылки на списки ссылок | строки разной длины |
| таблица pandas, Arrow | столбцы подряд | быстрые операции по столбцам |

## Попробуйте сами

<details>
<summary>Какие шаги у `a[::3]`, `a[::-1]` и у таблиц 2×3 и 3×2 для `int32`?</summary>


```python
import numpy as np

a = np.arange(6, dtype=np.int32)
print(a.strides, a[::3].strides, a[::-1].strides)
print(a.reshape(2, 3).strides, a.reshape(3, 2).strides)
print(np.broadcast_to(a, (4, 6)).strides)
```

```text
(4,) (12,) (-4,)
(12, 4) (8, 4)
(0, 4)
```

У `broadcast_to` первый шаг равен нулю: одна строка «повторена» четыре раза без копирования. Так устроен [broadcasting](../04-broadcasting/overview.ru.md).


</details>

<details>
<summary>`b = a[1:]; b[0] = 100`. Изменится ли `a`? А если `b = a[1:] + 0`?</summary>


В первом случае — да: это представление. Сложение создаёт новый массив, поэтому во втором — нет.


</details>

<details>
<summary>Почему `sales.reshape(4, 3)` не копирует, а `sales.T.reshape(12)` копирует?</summary>


Для 4×3 достаточно других шагов по той же ленте. Числа транспонированной таблицы в нужном порядке идут скачками, которые одним шагом не описать.


</details>

## Ошибки новичка

- ❌ Менять срез, считая его копией → ✅ `.copy()`, если нужны отдельные данные.
- ❌ Проверять через `a is b` → ✅ `np.shares_memory(a, b)`.
- ❌ Хранить крошечные срезы огромных массивов → ✅ копировать их.
- ❌ Копировать всё «на всякий случай» → ✅ это время и память.

## Итоги

- Массив — лента чисел и описание: форма, тип, шаги.
- Срез, `T` и обычно `reshape` меняют описание; список и маска копируют.
- Представление удерживает исходные данные.

**Дальше:** как использовать это, чтобы ускорить расчёт, — [модуль 11](../11-performance/overview.ru.md).

## Связанные материалы

- [02 · Индексация](../02-indexing/overview.ru.md)
- [05 · Формы и объединение](../05-reshaping/overview.ru.md)
- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)

## Источники

- [Internal organization of NumPy arrays](https://numpy.org/doc/stable/dev/internals.html)
- [Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
- [ndarray.strides](https://numpy.org/doc/stable/reference/generated/numpy.ndarray.strides.html)
