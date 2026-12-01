---
title: "Квиз: запросы T-SQL"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Квиз: запросы T-SQL

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что требуется для `OFFSET ... FETCH`?

- A) `ORDER BY`
- B) `GROUP BY`
- C) Индекс
- D) `TOP`

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где `NULL` при `ORDER BY x`?

- A) Первыми
- B) Последними
- C) Отбрасываются
- D) Случайно

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `COUNT(discount)` считает

- A) Все строки
- B) Строки с не-`NULL`
- C) Уникальные значения
- D) Только нули

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем фильтруют группы?

<details><summary>Ответ</summary>

`HAVING`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что вернёт `NOT IN` по списку с `NULL`?

- A) Все строки
- B) Ничего
- C) Ошибку
- D) Только `NULL`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что отличает оконную функцию от `GROUP BY`?

<details><summary>Ответ</summary>

Строки не сворачиваются. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `UNION ALL` от `UNION`

<details><summary>Ответ</summary>

Сохраняет дубли и не тратит работу на их удаление. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что выведет `ISNULL(CAST(NULL AS varchar(2)), 'long text')`?

- A) `long text`
- B) `lo`
- C) `NULL`
- D) Ошибка

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `5 / 2` в T-SQL

- A) 2.5
- B) 2
- C) 3
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Целочисленное деление. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Найдите ошибку: `SELECT total*2 AS dbl FROM orders WHERE dbl > 50`

<details><summary>Ответ</summary>

Псевдоним недоступен в `WHERE`. Повторить выражение или использовать CTE. → [Экспертная теория](expert.ru.md)

</details>
