---
title: "Квиз: 06 · Типы данных"
lang: ru
track: numpy
kind: module
doc: quiz
slug: 06-dtypes
part: 2
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Квиз: 06 · Типы данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `np.array([250], dtype=np.uint8) + np.array([10], dtype=np.uint8)`:

- A) `[260]`
- B) `[4]`
- C) `[255]`
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** 260 − 256. Насыщения до 255 нет, ошибки тоже. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `np.array([2.9, -2.9]).astype(int)`:

- A) `[3 -3]`
- B) `[2 -3]`
- C) `[2 -2]`
- D) ошибка

<details>
<summary>Ответ</summary>


**C.** Дробная часть отбрасывается в сторону нуля. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как проверить, что дробные числа равны?

- A) `a == b`
- B) `np.isclose(a, b)`
- C) `a is b`
- D) `np.equal(a, b)`

<details>
<summary>Ответ</summary>


**B.** D — то же, что `==`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Сколько памяти займут миллион значений `float32`?

- A) 4 МБ
- B) 8 МБ
- C) 32 МБ
- D) 1 МБ

<details>
<summary>Ответ</summary>


**A.** 32 бита — это 4 байта. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 В каком типе хранить суммы заказов?

<details>
<summary>Ответ</summary>


В целых копейках, `int64`: сложение точное. `float64` хранит `0.1` приближённо, и ошибка накапливается. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Какой тип у `float32_array * 2.5` в NumPy 2?

- A) `float32`
- B) `float64`
- C) `object`
- D) зависит от значения

<details>
<summary>Ответ</summary>


**A.** Число Python слабое и принимает тип массива. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 А у `float32_array * np.float64(2.5)`?

- A) `float32`
- B) `float64`

<details>
<summary>Ответ</summary>


**B.** Скаляр NumPy имеет собственный тип. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `a = np.array(["tea"]); a[0] = "coffee"`. Что в `a`?

- A) `coffee`
- B) `cof`
- C) ошибка
- D) `tea`

<details>
<summary>Ответ</summary>


**B.** Тип `<U3` вмещает три символа. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Как получить месяц из массива `datetime64[D]` для группировки?

- A) `dates.month`
- B) `dates.astype("datetime64[M]")`
- C) `dates % 12`
- D) `np.month(dates)`

<details>
<summary>Ответ</summary>


**B.** A есть в pandas, не в NumPy. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Номера заказов около 10¹⁷ сложили в `float64`. Что случится?

<details>
<summary>Ответ</summary>


`float64` различает не все целые больше 2⁵³ ≈ 9·10¹⁵: соседние номера совпадут. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `np.abs(np.int8 массив со значением -128)`:

- A) `[128]`
- B) `[127]`
- C) `[-128]`
- D) ошибка

<details>
<summary>Ответ</summary>


**C.** +128 не помещается в `int8`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Прочитанные из сетевого файла числа выглядят как `738263040` вместо `300`. Причина?

<details>
<summary>Ответ</summary>


Неверный порядок байтов: файл в big-endian. Нужен `dtype=">i4"`. → [Экспертная теория](expert.ru.md)


</details>
