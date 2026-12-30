---
title: "Квиз: 01 · database/sql"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 01-database-sql
part: 1
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Квиз: 01 · database/sql

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое `*sql.DB`?

- A) одно соединение
- B) пул соединений
- C) транзакция
- D) драйвер

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `QueryRow` не нашёл строк:

- A) паника
- B) `Scan` вернёт `sql.ErrNoRows`
- C) пустые значения без ошибки
- D) `nil`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `NULL` в `string`:

<details>
<summary>Ответ</summary>


Ошибка `Scan`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что вызвать сразу после успешного `Query`?

<details>
<summary>Ответ</summary>


`defer rows.Close()`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Что безопасно?

- A) `"... WHERE name = '" + s + "'"`
- B) `fmt.Sprintf`
- C) `"... WHERE name = $1", s`
- D) экранирование руками

<details>
<summary>Ответ</summary>


**C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Нарушение уникальности распознают по:

<details>
<summary>Ответ</summary>


SQLSTATE `23505`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Временная таблица видна:

<details>
<summary>Ответ</summary>


Только в том же соединении. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `SetMaxIdleConns` по умолчанию:

- A) 0
- B) 2
- C) 10
- D) без ограничения

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 `db.Exec("BEGIN")`, затем `db.Exec("UPDATE …")`:

<details>
<summary>Ответ</summary>


`UPDATE` может уйти в другое соединение и выполниться вне транзакции. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Как хранить деньги из `numeric`?

<details>
<summary>Ответ</summary>


Строка или десятичный тип, не `float64`. → [Экспертная теория](expert.ru.md)


</details>
