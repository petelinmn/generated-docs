---
title: "Квиз: 01 · Массивы NumPy"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 01 · Массивы NumPy

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `np.array([1, 2]) * 2`:

- A) `[1, 2, 1, 2]`
- B) `[2 4]`
- C) ошибка
- D) `6`

<details>
<summary>Ответ</summary>


**B.** Повторение — поведение списков. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Массив формы `(3, 4)`, `a.sum(axis=0).shape`:

- A) `(3,)`
- B) `(4,)`
- C) `()`
- D) `(3, 4)`

<details>
<summary>Ответ</summary>


**B.** Исчезает измерение 0. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как выбрать положительные элементы?

- A) `a[a > 0]`
- B) `a.filter(> 0)`
- C) `a if a > 0`
- D) `a.positive()`

<details>
<summary>Ответ</summary>


**A.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Сколько `dtype` у массива?

- A) по одному на элемент
- B) один
- C) по одному на строку
- D) ни одного

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Формы `(2, 3)` и `(2,)` при сложении:

- A) `(2, 3)`
- B) ошибка
- C) `(2, 2)`
- D) `(6,)`

<details>
<summary>Ответ</summary>


**B.** С конца сравниваются 3 и 2. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 `v = a[1:4]; v[0] = 9`. Что с `a`?

- A) не изменится
- B) `a[1]` станет 9
- C) ошибка
- D) `a[0]` станет 9

<details>
<summary>Ответ</summary>


**B.** Срез — представление. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что возвращает `argsort`?

- A) отсортированные значения
- B) позиции в порядке сортировки
- C) максимум
- D) копию массива

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `np.array([120], dtype=np.int8) * 2`:

<details>
<summary>Ответ</summary>


`[-16]`: переполнение без ошибки. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 `ints = np.array([1, 2]); ints[0] = 7.9` даст:

<details>
<summary>Ответ</summary>


`[7 2]`: дробная часть отброшена. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что вернёт `np.array([1.0, np.nan]).mean()`?

<details>
<summary>Ответ</summary>


`nan`; для пропуска используют `np.nanmean`. → [Экспертная теория](expert.ru.md)


</details>
