---
title: "Квиз: 07 · Репозитории и слои"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 07-repositories
part: 2
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · Репозитории и слои

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где вызывают `commit`?

- A) в каждой функции запроса
- B) в сценарии
- C) в обработчике ошибок
- D) в `Drop`

<details>
<summary>Ответ</summary>


**B.** Сценарий знает, что должно случиться вместе. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что принимает функция запроса?

<details>
<summary>Ответ</summary>


`&mut PgConnection`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему в опыте с откатом остаток стал 100?

<details>
<summary>Ответ</summary>


Запрос выполнен через пул, на другом соединении, вне транзакции. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что случится с транзакцией при `return` без `commit`?

<details>
<summary>Ответ</summary>


Откатится. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Нужен ли трейт ради возможной смены базы?

<details>
<summary>Ответ</summary>


Нет: лишний код сейчас, а SQL всё равно придётся переписывать. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Зачем одни проверки для базы и подделки?

<details>
<summary>Ответ</summary>


Чтобы подделка не разошлась с настоящим поведением. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему наружу отдают `Duplicate`, а не код `23505`?

<details>
<summary>Ответ</summary>


Правила не должны знать о кодах базы. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как сохранить два объекта атомарно через трейты?

<details>
<summary>Ответ</summary>


Одним методом на всю операцию либо общей транзакцией. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему `impl PgExecutor` не подходит функции с двумя запросами?

<details>
<summary>Ответ</summary>


Первый запрос его поглощает. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что проверяет `UPDATE … AND status = 'active' RETURNING`?

<details>
<summary>Ответ</summary>


Что переход сделает только один из одновременных вызовов. → [Экспертная теория](expert.ru.md)


</details>
