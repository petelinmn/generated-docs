---
title: "Квиз: 07 · Соединения и форма таблиц"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · Соединения и форма таблиц

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужно добавить цену ко всем заказам, даже если цены нет. Что выбрать?

- A) `merge(how="inner")`
- B) `merge(how="left")`
- C) `concat(axis=1)`
- D) `merge(how="cross")`

<details>
<summary>Ответ</summary>


**B.** A потеряет заказы без цены. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Было 4 заказа, после соединения стало 6 строк. Причина?

<details>
<summary>Ответ</summary>


Ключ в прайсе повторяется. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что даёт `indicator=True`?

<details>
<summary>Ответ</summary>


Столбец `_merge`: пара, только слева или только справа. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как превратить столбцы-месяцы в строки?

<details>
<summary>Ответ</summary>


`melt`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 `pivot` сообщает о повторяющихся записях. Что сделать?

<details>
<summary>Ответ</summary>


`pivot_table` с подходящим `aggfunc`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Цена меняется раз в месяц. Как найти действовавшую на дату заказа?

<details>
<summary>Ответ</summary>


`merge_asof` по отсортированным датам. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 В ячейке список чаёв. Как получить строку на каждый?

<details>
<summary>Ответ</summary>


`explode`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что делает `stack("month")`?

<details>
<summary>Ответ</summary>


Переносит уровень столбцов `month` в строки. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 В обеих таблицах есть пустые ключи. Что случится?

<details>
<summary>Ответ</summary>


Они совпадут каждый с каждым и дадут ложные строки. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Какую функцию применяет `pivot_table` без `aggfunc`?

<details>
<summary>Ответ</summary>


Среднее. → [Экспертная теория](expert.ru.md)


</details>
