---
title: "Квиз: 10 · Производительность и память"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 10-performance-and-memory
part: 3
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · Производительность и память

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что быстрее всего посчитает `packs * price` для миллиона строк?

- A) `iterrows`
- B) `apply(axis=1)`
- C) `sales["packs"] * sales["price"]`
- D) `itertuples`

<details>
<summary>Ответ</summary>


**C.** Остальные — циклы Python. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Столбец города: миллион строк, три значения. Какой тип?

<details>
<summary>Ответ</summary>


`category`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему два столбца из Parquet читаются быстрее, чем из CSV?

<details>
<summary>Ответ</summary>


Parquet лежит по столбцам; CSV приходится разбирать целиком. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем `deep=True`?

<details>
<summary>Ответ</summary>


Учесть сам текст, а не только ссылки на него. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Годится ли `float32` для денег?

<details>
<summary>Ответ</summary>


Нет: около семи значащих цифр. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Как собрать таблицу из тысячи записей API?

<details>
<summary>Ответ</summary>


Список словарей, затем один `DataFrame`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Среднее по порциям посчитали как среднее средних. Что не так?

<details>
<summary>Ответ</summary>


Порции могут быть разного размера; нужны сумма и количество. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем заменить `apply` с тремя ветками `if`?

<details>
<summary>Ответ</summary>


`pd.cut`, `np.select` или `case_when`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Сумма двух столбцов `int8` дала отрицательные числа. Почему?

<details>
<summary>Ответ</summary>


Переполнение: наибольшее значение 127. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 После фильтра `value_counts` показывает город с нулём. Почему?

<details>
<summary>Ответ</summary>


Категории остались от полной таблицы; `remove_unused_categories`. → [Экспертная теория](expert.ru.md)


</details>
