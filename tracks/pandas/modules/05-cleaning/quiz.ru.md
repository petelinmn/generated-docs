---
title: "Квиз: 05 · Очистка данных"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 05 · Очистка данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему столбец цены прочитан строкой?

<details>
<summary>Ответ</summary>


В нём есть `300 rub`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `errors="coerce"`?

- A) удаляет строку
- B) ставит пропуск
- C) ставит 0
- D) бросает исключение

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как проверить пропуски?

<details>
<summary>Ответ</summary>


`isna()`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как убрать пробелы и регистр?

<details>
<summary>Ответ</summary>


`str.strip().str.lower()`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `sum` столбца `[450, NaN, 900]`:

<details>
<summary>Ответ</summary>


1350. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что такое `Int64`?

<details>
<summary>Ответ</summary>


Целый тип с пропусками. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что задаёт `keep="last"`?

<details>
<summary>Ответ</summary>


Оставить последнюю из повторяющихся строк. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `bool(pd.NA)`:

<details>
<summary>Ответ</summary>


`TypeError`. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Какой тип у строк по умолчанию в pandas 3?

<details>
<summary>Ответ</summary>


`str`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем опасны большие идентификаторы с пропусками?

<details>
<summary>Ответ</summary>


Во `float64` теряют точность. → [Экспертная теория](expert.ru.md)


</details>
