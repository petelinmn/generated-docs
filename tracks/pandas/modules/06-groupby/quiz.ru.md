---
title: "Квиз: 06 · Группировки"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 06-groupby
part: 2
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 06 · Группировки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что станет индексом результата `groupby("city").sum()`?

<details>
<summary>Ответ</summary>


Города. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `nunique`?

<details>
<summary>Ответ</summary>


Считает разные значения. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как назвать столбцы отчёта?

<details>
<summary>Ответ</summary>


`agg(name=(column, func))`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что добавляет `margins=True`?

<details>
<summary>Ответ</summary>


Итоговые строку и столбец. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Сколько значений вернёт `transform` для таблицы из 6 строк и 2 групп?

- A) 2
- B) 6
- C) 8
- D) 1

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Строки с пропуском в ключе:

<details>
<summary>Ответ</summary>


По умолчанию отбрасываются. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Аналог `HAVING`:

<details>
<summary>Ответ</summary>


`filter`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Получает ли функция в `apply` столбец ключа в pandas 3?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 `size` и `count` различаются, когда:

<details>
<summary>Ответ</summary>


Есть пропуски. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему `"sum"` лучше `lambda x: x.sum()`?

<details>
<summary>Ответ</summary>


Выполняется быстрым встроенным путём. → [Экспертная теория](expert.ru.md)


</details>
