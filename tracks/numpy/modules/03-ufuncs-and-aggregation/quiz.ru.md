---
title: "Квиз: 03 · Операции и агрегаты"
lang: ru
track: numpy
kind: module
doc: quiz
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Квиз: 03 · Операции и агрегаты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Форма `sales` — `(3 товара, 7 дней)`. Как получить продажи каждого товара за неделю?

- A) `sales.sum()`
- B) `sales.sum(axis=0)`
- C) `sales.sum(axis=1)`
- D) `sales.sum(axis=7)`

<details>
<summary>Ответ</summary>


**C.** Исчезает ось дней. B даёт итог по дням, A — одно число, D — ошибку. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что вернёт `np.array([3, 9, 4]).argmax()`?

- A) 9
- B) 1
- C) 2
- D) `[9]`

<details>
<summary>Ответ</summary>


**B.** Номер, а не значение. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `np.array([1.0, np.nan, 3.0]).sum()`:

- A) `4.0`
- B) `nan`
- C) ошибка
- D) `0.0`

<details>
<summary>Ответ</summary>


**B.** Пропуск распространяется на результат; 4.0 даст `nansum`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как найти пропуски?

- A) `a == np.nan`
- B) `a is np.nan`
- C) `np.isnan(a)`
- D) `a == None`

<details>
<summary>Ответ</summary>


**C.** `nan` не равен даже себе. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Нужен поэлементный максимум двух массивов:

- A) `np.max(a, b)`
- B) `np.maximum(a, b)`
- C) `max(a, b)`
- D) `a.max(b)`

<details>
<summary>Ответ</summary>


**B.** В A и D второй аргумент — ось, C вызовет ошибку об истинности массива. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем полезен `keepdims=True`?

- A) ускоряет сумму
- B) оставляет свёрнутую ось длиной 1, и итог можно делить на таблицу
- C) сохраняет тип
- D) запрещает копирование

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `counts = np.array([1, 2]); counts *= 1.5`. Что произойдёт?

- A) `[1.5 3.]`
- B) `[1 3]`
- C) `UFuncTypeError`
- D) `[1 2]`

<details>
<summary>Ответ</summary>


**C.** Дробный результат нельзя записать в целый массив. Это подкласс `TypeError`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Три магазина, средние чеки 100, 200, 300, заказов 1, 1 и 8. Общий средний чек?

- A) 200
- B) 270
- C) 300
- D) 60

<details>
<summary>Ответ</summary>


**B.** (100 + 200 + 2400) / 10. Среднее от средних (A) не учитывает число заказов. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Что не так: `np.divide(a, b, where=b > 0)`?

<details>
<summary>Ответ</summary>


Нет `out`: места, где условие ложно, останутся неинициализированными. Нужно `out=np.zeros_like(a, dtype=float)`. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Почему `series.std()` в pandas больше `array.std()`?

<details>
<summary>Ответ</summary>


pandas делит на n − 1 (`ddof=1`), NumPy — на n (`ddof=0`). → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Что вернёт `np.array([7, 4]) // np.array([0, 2])`?

- A) ошибку `ZeroDivisionError`
- B) `[inf 2]`
- C) `[0 2]` и предупреждение
- D) `[nan 2]`

<details>
<summary>Ответ</summary>


**C.** У целых нет `inf` и `nan`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему `sum()` миллиона чисел `0.1` точнее цикла `for`?

<details>
<summary>Ответ</summary>


NumPy складывает попарно: каждое число участвует примерно в log n сложениях вместо n, и ошибка округления растёт медленнее. → [Экспертная теория](expert.ru.md)


</details>
