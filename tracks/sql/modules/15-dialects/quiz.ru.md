---
title: "Квиз: диалекты SQL"
lang: ru
track: sql
kind: module
doc: quiz
slug: 15-dialects
part: 3
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
status: draft
updated: 2026-12-15
---

# Квиз: диалекты SQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой синтаксис постраничного вывода работает в SQL Server?

- A) `LIMIT 10`
- B) `TOP 10` или `OFFSET … FETCH`
- C) `ROWNUM <= 10`
- D) `LIMIT … OFFSET`

<details><summary>Ответ</summary>

**B.** `LIMIT` — синтаксическая ошибка.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как склеить строки в SQL Server?

- A) `+` или `CONCAT`
- B) только `||`
- C) только `&`
- D) `MERGE`

<details><summary>Ответ</summary>

**A.** `||` — PostgreSQL и SQLite.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `SELECT 1/0` в SQLite?

- A) ошибку деления
- B) 0
- C) 1
- D) `NULL`

<details><summary>Ответ</summary>

**D.** Проверено.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Где окажется `NULL` при `ORDER BY v` в PostgreSQL?

- A) первым
- B) пропадёт
- C) последним
- D) зависит от типа

<details><summary>Ответ</summary>

**C.** В SQL Server — первым.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Равны ли `'a'` и `'A'` в SQL Server по умолчанию?

- A) нет
- B) да
- C) только в `CASE`
- D) только в SQLite

<details><summary>Ответ</summary>

**B.** Collation по умолчанию без учёта регистра.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Как выразить upsert в SQL Server?

- A) `ON CONFLICT`
- B) `REPLACE`
- C) `MERGE`
- D) `UPSERT`

<details><summary>Ответ</summary>

**C.** PostgreSQL и SQLite — `ON CONFLICT`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что произойдёт при вставке `'abc'` в `INTEGER` в SQLite?

- A) сохранится как текст
- B) ошибка
- C) станет 0
- D) станет `NULL`

<details><summary>Ответ</summary>

**A.** Динамическая типизация.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Допускает ли SQL Server алиас в `GROUP BY`?

- A) да
- B) только в подзапросе
- C) только в SQLite
- D) нет

<details><summary>Ответ</summary>

**D.** Нужно повторить выражение.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Эквивалент `IS DISTINCT FROM` в SQLite?

- A) `<>`
- B) `IS NOT`
- C) `!=`
- D) `LIKE`

<details><summary>Ответ</summary>

**B.** `IS` сравнивает с учётом `NULL`.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Какой из вариантов — стандартная замена `LIMIT`/`TOP`?

- A) `ROWNUM`
- B) `SAMPLE`
- C) `FETCH FIRST n ROWS ONLY`
- D) `HEAD`

<details><summary>Ответ</summary>

**C.** SQL:2008.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что определяет collation?

- A) тип столбца
- B) число строк
- C) план запроса
- D) сравнение и сортировку строк

<details><summary>Ответ</summary>

**D.** Влияет на `=`, `ORDER BY`, `UNIQUE`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что делает режим `STRICT` в SQLite?

- A) включает проверку типов столбцов
- B) включает шифрование
- C) отключает индексы
- D) включает `FULL JOIN`

<details><summary>Ответ</summary>

**A.** С версии 3.37.
→ [Экспертная](expert.ru.md)

</details>
