---
title: "Квиз: 02 · Series и DataFrame"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 02-series-and-dataframe
part: 1
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 02 · Series и DataFrame

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое `df["price"]`?

- A) строка
- B) `Series`
- C) список
- D) `DataFrame`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `df.sort_values("price")` без присваивания:

- A) отсортирует `df`
- B) вернёт новую таблицу, `df` не изменится
- C) ошибка
- D) отсортирует только столбец

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что стоит слева от строк при выводе?

- A) номера строк файла
- B) индекс
- C) первый столбец
- D) типы

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 `df[["price"]]` — это:

- A) `Series`
- B) `DataFrame`
- C) число
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `Series({"a": 1}) + Series({"b": 2})`:

- A) `a 1, b 2`
- B) оба `NaN`
- C) `3`
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** Метки не совпали. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Тип столбца `[500, None]` из чисел:

- A) `int64`
- B) `float64`
- C) `Int64`
- D) `str`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что верно о `apply(axis=1)`?

- A) векторизован
- B) вызывает функцию Python для каждой строки
- C) изменяет таблицу
- D) работает только с числами

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `col = df["price"]; col.iloc[0] = 1`. Что в `df`?

<details>
<summary>Ответ</summary>


Без изменений: copy-on-write. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Как изменить цену в строках, где `qty > 4`?

<details>
<summary>Ответ</summary>


`df.loc[df["qty"] > 4, "price"] = 0` — одним обращением. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Индекс `[10, 20]`. Что сделает `df["qty"][0]`?

- A) первая строка
- B) `KeyError`
- C) `NaN`
- D) последняя строка

<details>
<summary>Ответ</summary>


**B.** `0` — это метка. → [Экспертная теория](expert.ru.md)


</details>
