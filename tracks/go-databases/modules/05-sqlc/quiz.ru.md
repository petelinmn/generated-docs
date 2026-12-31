---
title: "Квиз: 05 · sqlc"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 05-sqlc
part: 2
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 05 · sqlc

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что читает sqlc?

<details>
<summary>Ответ</summary>


Схему и запросы на SQL. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что вернёт метод с `:execrows`?

- A) строку
- B) срез
- C) число изменённых строк
- D) ничего

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Тип обнуляемого `text` с pgx?

<details>
<summary>Ответ</summary>


`pgtype.Text`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Когда обнаружится опечатка в имени столбца?

<details>
<summary>Ответ</summary>


При `sqlc generate`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как вызвать методы в транзакции?

<details>
<summary>Ответ</summary>


`queries.WithTx(tx)`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что делает `sqlc.embed`?

<details>
<summary>Ответ</summary>


Вкладывает структуру таблицы в строку результата. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как проверить в CI, что код не устарел?

<details>
<summary>Ответ</summary>


`sqlc diff`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Что вернёт пустой `:many` по умолчанию?

<details>
<summary>Ответ</summary>


`nil`. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Как передать список идентификаторов?

<details>
<summary>Ответ</summary>


`= ANY($1::bigint[])`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Проверяет ли sqlc запросы на настоящей базе по умолчанию?

<details>
<summary>Ответ</summary>


Нет: по схеме из файлов. → [Экспертная теория](expert.ru.md)


</details>
