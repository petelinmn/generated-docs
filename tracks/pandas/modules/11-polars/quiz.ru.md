---
title: "Квиз: 11 · Polars"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 11-polars
part: 3
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · Polars

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Когда выполняется запрос из `scan_parquet(...).filter(...)`?

- A) сразу при `scan_parquet`
- B) при `filter`
- C) при `collect()`
- D) при печати результата

<details>
<summary>Ответ</summary>


**C.** До этого существует только план. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что такое `pl.col("packs").sum()` само по себе?

<details>
<summary>Ответ</summary>


Выражение — описание, а не число. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как добавить столбец `total`?

<details>
<summary>Ответ</summary>


`with_columns(total=...)`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что означает `SELECTION` внутри чтения Parquet в плане?

<details>
<summary>Ответ</summary>


Фильтр применяется при чтении. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как получить строку по номеру индекса?

<details>
<summary>Ответ</summary>


Индекса нет; фильтруйте по столбцу-ключу. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем заменить `groupby("tea")["packs"].transform("sum")`?

<details>
<summary>Ответ</summary>


`pl.col("packs").sum().over("tea")`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `then("large")` ищет столбец. Почему?

<details>
<summary>Ответ</summary>


Строка означает имя; для значения нужен `pl.lit("large")`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Результат не помещается в память. Как сохранить?

<details>
<summary>Ответ</summary>


`sink_parquet`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 После перехода с pandas среднее стало `nan`. Причина?

<details>
<summary>Ответ</summary>


В данных `NaN`, а Polars пропускает только `null`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему `map_elements` замедляет и соседние шаги?

<details>
<summary>Ответ</summary>


Оптимизатор не видит сквозь функцию Python. → [Экспертная теория](expert.ru.md)


</details>
