---
title: "Квиз: 05 · Формы и объединение"
lang: ru
track: numpy
kind: module
doc: quiz
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Квиз: 05 · Формы и объединение

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Ряд из 28 дней нужно разложить по неделям. Что подходит? (несколько верных)

- A) `a.reshape(4, 7)`
- B) `a.reshape(-1, 7)`
- C) `a.reshape(7, 4)`
- D) `np.split(a, 7)`

<details>
<summary>Ответ</summary>


**A и B.** C кладёт по 4 дня в строку, D делит на 7 частей по 4 дня. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `a.shape == (3, 4)`. Чем `a.reshape(4, 3)` отличается от `a.T`?

- A) ничем
- B) форма одна, порядок чисел разный
- C) `a.T` копирует данные
- D) `reshape` вызовет ошибку

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Найдите ошибку: `np.concatenate(week1, week2)`.

<details>
<summary>Ответ</summary>


Массивы передают одним списком: `np.concatenate([week1, week2])`. Иначе второй массив воспринимается как `axis`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Форма `np.stack([a, b])` для двух массивов `(3, 7)`:

- A) `(6, 7)`
- B) `(3, 14)`
- C) `(2, 3, 7)`
- D) `(3, 7, 2)`

<details>
<summary>Ответ</summary>


**C.** Новая ось по умолчанию первая. D получится при `axis=-1`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 10 элементов нужно поделить на 3 части:

- A) `np.split(a, 3)`
- B) `np.array_split(a, 3)`
- C) `a.reshape(3, -1)`
- D) `a / 3`

<details>
<summary>Ответ</summary>


**B.** A и C требуют деления нацело. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 `cube` — товар × неделя × день недели. Как получить средний день недели по всем товарам?

- A) `cube.mean(axis=2)`
- B) `cube.mean(axis=(0, 1))`
- C) `cube.mean(axis=0)`
- D) `cube.T.mean()`

<details>
<summary>Ответ</summary>


**B.** Исчезают товары и недели. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Пачка матриц `(100, 3, 5)` должна стать `(100, 5, 3)`:

- A) `a.T`
- B) `a.reshape(100, 5, 3)`
- C) `a.mT`
- D) `a.transpose(0, 2, 1)`

<details>
<summary>Ответ</summary>


**C и D.** `a.T` даст `(5, 3, 100)`, B перемешает данные. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем опасен `np.roll(sales, 1)` для «продаж предыдущего дня»?

<details>
<summary>Ответ</summary>


Сдвиг циклический: первым станет последний день. Нужен срез или `pad` со значением «нет данных». → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Чем отличаются `ravel` и `flatten`?

- A) порядком элементов
- B) `flatten` всегда копирует, `ravel` — только при необходимости
- C) `ravel` только для двух осей
- D) ничем

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему `b.T.reshape(-1)` копирует, а `b.reshape(-1)` нет?

<details>
<summary>Ответ</summary>


После транспонирования элементы в порядке чтения лежат в памяти не подряд, одним шагом их не обойти. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Изображение `(H, W, 3)` привели к `(3, H, W)` через `reshape`. Что получилось?

<details>
<summary>Ответ</summary>


Форма верная, данные перемешаны: каждый «канал» собран из значений разных каналов. Нужен `transpose(2, 0, 1)` или `moveaxis(-1, 0)`. → [Экспертная теория](expert.ru.md)


</details>
