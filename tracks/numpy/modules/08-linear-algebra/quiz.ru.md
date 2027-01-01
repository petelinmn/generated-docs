---
title: "Квиз: 08 · Линейная алгебра"
lang: ru
track: numpy
kind: module
doc: quiz
slug: 08-linear-algebra
part: 2
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Квиз: 08 · Линейная алгебра

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Форма `(4, 3) @ (3, 5)`:

- A) `(4, 5)`
- B) `(3, 3)`
- C) `(4, 3, 5)`
- D) ошибка

<details>
<summary>Ответ</summary>


**A.** Внутренние размеры исчезают. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Чему равно `np.array([1, 2, 3]) @ np.array([10, 20, 30])`?

- A) `[10 40 90]`
- B) 140
- C) матрица 3×3
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** 10 + 40 + 90. A — результат `*`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как решить систему `A x = b`?

- A) `b / A`
- B) `np.linalg.solve(A, b)`
- C) `A @ b`
- D) `np.solve(b, A)`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 `sales` — дни × товары `(7, 3)`, `price` — `(3,)`. Как получить выручку по дням?

- A) `sales @ price`
- B) `price @ sales`
- C) `sales * price`
- D) `sales.T @ price`

<details>
<summary>Ответ</summary>


**A.** C оставит товары отдельно, в B и D размеры 3 и 7 не совпадают. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему `solve` сообщил `Singular matrix`?

<details>
<summary>Ответ</summary>


Уравнения зависимы: одно повторяет другое, и единственного решения нет. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 100 наблюдений, 3 коэффициента. Что использовать?

- A) `solve`
- B) `lstsq`
- C) `inv`
- D) `det`

<details>
<summary>Ответ</summary>


**B.** `solve` и `inv` требуют квадратной матрицы. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что вычисляет `np.einsum("ij,ij->i", a, b)`?

- A) произведение матриц
- B) сумму произведений по каждой строке
- C) след
- D) поэлементное произведение

<details>
<summary>Ответ</summary>


**B.** Буква `j` исчезла — по ней идёт сумма. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `a` — `(50, 4, 4)`, `b` — `(50, 4, 4)`. Форма `a @ b`?

- A) `(50, 50, 4, 4)`
- B) `(50, 4, 4)`
- C) `(4, 4)`
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** Первая ось — пачка. A похоже на поведение `np.dot`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Косинусное сходство двух покупателей равно 0. Что это значит?

<details>
<summary>Ответ</summary>


У них нет общих товаров: векторы перпендикулярны. О количестве покупок это не говорит. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Число обусловленности матрицы 10¹². Чего ждать от `solve` с `float64`?

- A) ошибки
- B) около трёх-четырёх верных цифр
- C) точного ответа
- D) нулей

<details>
<summary>Ответ</summary>


**B.** Из 15–16 цифр теряется примерно 12. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Как быстрее вычислить `A @ B @ v` для больших квадратных матриц?

<details>
<summary>Ответ</summary>


`A @ (B @ v)`: два умножения на вектор стоят O(n²), а `A @ B` — O(n³). → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему умножение двух матриц `int64` 2000×2000 намного медленнее, чем `float64`?

<details>
<summary>Ответ</summary>


BLAS работает только с дробными типами; для целых NumPy использует простой цикл в одном потоке. → [Экспертная теория](expert.ru.md)


</details>
