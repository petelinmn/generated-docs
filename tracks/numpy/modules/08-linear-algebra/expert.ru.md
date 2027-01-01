---
title: "08 · Линейная алгебра: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 08-linear-algebra
part: 2
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 08 · Линейная алгебра: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Разложения

```python
import numpy as np

a = np.array([[4.0, 1.0], [1.0, 3.0]])
values, vectors = np.linalg.eigh(a)
print(values.round(3), np.allclose(vectors @ np.diag(values) @ vectors.T, a))
print(np.linalg.cholesky(a).round(3).tolist())
q, r = np.linalg.qr(a)
print(np.allclose(q @ r, a), np.allclose(q.T @ q, np.eye(2)))

table = np.outer([1.0, 2.0, 3.0], [250.0, 90.0]) + 1
u, s, vt = np.linalg.svd(table, full_matrices=False)
print(s.round(2))
best = s[0] * np.outer(u[:, 0], vt[0])             # the best table of rank 1
print(np.abs(table - best).max().round(2))
```

```text
[2.382 4.618] True
[[2.0, 0.0], [0.5, 1.658]]
True True
[9.9624e+02 3.9000e-01]
0.32
```

| Функция | Разложение | Применение |
|---|---|---|
| `cholesky` | `L @ L.T` для положительно определённых | генерация связанных величин, быстрые системы |
| `qr` | ортогональная × треугольная | наименьшие квадраты |
| `eigh` / `eig` | собственные значения: симметричные / любые | главные компоненты, колебания |
| `svd` | `U · S · Vᵀ` для любых матриц | сжатие, шумоподавление, псевдообратная |
| `pinv`, `matrix_rank`, `cond` | построены на SVD | вырожденные системы, диагностика |

Последние две строки вывода: таблица почти одного ранга, одна компонента SVD восстанавливает её с малой ошибкой. Для симметричных матриц берут `eigh`: быстрее и без мнимых остатков.

## Справочник

| Группа | Функции |
|---|---|
| произведения | `@`, `matmul`, `dot`, `vdot`, `vecdot`, `matvec`, `vecmat`, `inner`, `outer`, `tensordot`, `einsum`, `kron`, `cross`, `multi_dot`, `matrix_power` |
| уравнения | `solve`, `lstsq`, `inv`, `pinv`, `tensorsolve` |
| числа матрицы | `det`, `slogdet`, `trace`, `norm`, `cond`, `matrix_rank` |
| спектр | `eig`, `eigh`, `eigvals`, `eigvalsh`, `svd`, `svdvals` |

## Обусловленность

```python
import numpy as np

good = np.array([[2.0, 1.0], [1.0, 3.0]])
bad = np.array([[1.0, 1.0], [1.0, 1.0 + 1e-10]])
print(f"{np.linalg.cond(good):.1f} {np.linalg.cond(bad):.1e}")

print("right side for (1, 1):", np.linalg.solve(bad, np.array([2.0, 2.0 + 1e-10])).round(1))
print("shifted right side:", np.linalg.solve(bad, np.array([2.0, 2.0 + 2e-10])).round(1))
try:
    np.linalg.solve(np.array([[1.0, 2.0], [2.0, 4.0]]), np.ones(2))
except np.linalg.LinAlgError as error:
    print(error)
```

```text
2.6 4.0e+10
right side for (1, 1): [1. 1.]
shifted right side: [0. 2.]
Singular matrix
```

**Число обусловленности** показывает, во сколько раз ошибка данных усиливается в решении. При 10¹⁰ из пятнадцати верных цифр остаётся около пяти. Ничтожный сдвиг правой части изменил решение с (1, 1) на (0, 2). Вырожденная матрица даёт `LinAlgError`, а почти вырожденная — уверенный неверный ответ без ошибки.

Определитель для проверки не годится: он зависит от масштаба. `det` матрицы `0.1 * np.eye(20)` равен 10⁻²⁰, хотя матрица идеальна.

## Порядок умножения

```python
import numpy as np

a, b, v = np.ones((1000, 1000)), np.ones((1000, 1000)), np.ones(1000)
left = 1000**3 + 1000**2               # (a @ b) @ v
right = 2 * 1000**2                    # a @ (b @ v)
print(left // right, "times fewer multiplications")
print(np.allclose((a @ b) @ v, a @ (b @ v)))
print(np.linalg.multi_dot([a, b, v]).shape)
```

```text
500 times fewer multiplications
True
(1000,)
```

Результат одинаков, а работы в сотни раз меньше, если сначала умножить на вектор. `multi_dot` выбирает порядок сам.

Произведения дробных матриц выполняет библиотека BLAS (в сборках с PyPI — OpenBLAS) в несколько потоков. Для целых типов BLAS не используется, поэтому умножение больших целых матриц намного медленнее. Число потоков ограничивает `OPENBLAS_NUM_THREADS` или `threadpoolctl`.

## Подвохи форм и типов

```python
import numpy as np

v = np.array([1, 2, 3])
print(v @ v, np.outer(v, v).shape, (v[:, None] @ v[None, :]).shape)
m = np.arange(6).reshape(2, 3)
print((m @ v).shape, (m.T @ np.array([1, 1])).shape)
print(np.dot(np.ones((2, 3, 4)), np.ones((5, 4, 6))).shape)
print(np.array([True, True]) @ np.array([True, True]))
big = np.array([2**62, 2**62])
print(big @ np.array([1, 1]))
```

```text
14 (3, 3) (3, 3)
(2,) (3,)
(2, 3, 5, 6)
True
-9223372036854775808
```

- Ряд не бывает строкой или столбцом: `v @ v` — число. Матрицу даёт `outer` или явные оси.
- `np.dot` для многомерных массивов сочетает все оси подряд — форма `(2, 3, 5, 6)`; `@` совместил бы их как пачку.
- Для `bool` сложение — это «или»: вместо 2 получилось `True`.
- Целые переполняются и здесь.

## Вопросы с собеседований

<details>
<summary>Чем `*` отличается от `@`?</summary>


`*` — поэлементно, `@` — матричное произведение: сумма по общей оси.


</details>

<details>
<summary>Почему не стоит вычислять обратную матрицу?</summary>


Решение системы через LU-разложение требует меньше операций и теряет меньше точности. Обратная нужна редко, когда важны сами её элементы.


</details>

<details>
<summary>Сложность умножения матриц n×n?</summary>


O(n³) для обычного алгоритма; BLAS уменьшает константу, а не степень.


</details>

<details>
<summary>Что такое метод наименьших квадратов?</summary>


Поиск коэффициентов, при которых сумма квадратов отклонений минимальна, когда уравнений больше неизвестных.


</details>

<details>
<summary>О чём говорит большое число обусловленности?</summary>


Решение неустойчиво: малая ошибка входа сильно меняет результат. Часто причина — похожие признаки или разный масштаб.


</details>

<details>
<summary>Когда `eigh`, а когда `eig`?</summary>


`eigh` — для симметричных (эрмитовых): вещественные значения по возрастанию. `eig` — для произвольных, результат может быть комплексным.


</details>

<details>
<summary>Для чего SVD?</summary>


Приближение матрицы меньшим рангом, псевдообратная, ранг, метод главных компонент.


</details>

<details>
<summary>Что делает `einsum("bij,bjk->bik", a, b)`?</summary>


Перемножает матрицы попарно внутри пачки — то же, что `a @ b`.


</details>

<details>
<summary>Чем `np.dot` отличается от `@`?</summary>


Для одной и двух осей результат одинаков. Для большего числа `dot` перебирает все сочетания, `@` совмещает пачки. `@` не принимает числа.


</details>

<details>
<summary>Почему процесс занял все ядра при `a @ b`?</summary>


BLAS многопоточен. При параллельных процессах число потоков ограничивают, иначе они мешают друг другу.


</details>

## Чек-лист code review

- Вместо `inv(a) @ b` стоит `solve` или `lstsq`.
- Оси подписаны, `.T` не подставлен наугад.
- Для симметричных матриц вызван `eigh`.
- Проверены ранг и обусловленность там, где данные приходят извне.
- Большие целые матрицы переведены в `float64` или помечены как медленные.
- Цепочки произведений начинаются с вектора.

## Связанные материалы

- [04 · Broadcasting](../04-broadcasting/overview.ru.md)
- [Линейные модели](../../../machine-learning/modules/04-linear-models/overview.ru.md)
- [Минимум математики для машинного обучения](../../../machine-learning/modules/02-math-minimum/overview.ru.md)

## Источники

- [Linear algebra](https://numpy.org/doc/stable/reference/routines.linalg.html)
- [numpy.linalg.svd](https://numpy.org/doc/stable/reference/generated/numpy.linalg.svd.html)
- [numpy.linalg.cond](https://numpy.org/doc/stable/reference/generated/numpy.linalg.cond.html)
- [numpy.dot](https://numpy.org/doc/stable/reference/generated/numpy.dot.html)
