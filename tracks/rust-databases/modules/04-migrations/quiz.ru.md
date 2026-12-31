---
title: "Квиз: 04 · Миграции"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 04-migrations
part: 1
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 04 · Миграции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что сделает второй вызов `migrate!().run(&pool)`?

- A) выполнит всё заново
- B) вернёт ошибку
- C) ничего не изменит
- D) удалит таблицы

<details>
<summary>Ответ</summary>


**C.** Версии уже в журнале. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Нужно ли копировать папку `migrations` на сервер при `migrate!()`?

<details>
<summary>Ответ</summary>


Нет, SQL встроен в программу. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 В применённой миграции опечатка. Что делать?

<details>
<summary>Ответ</summary>


Добавить новую миграцию с исправлением. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем `DEFAULT` при добавлении колонки `NOT NULL`?

<details>
<summary>Ответ</summary>


Для уже существующих строк. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 В каком порядке выполняются файлы?

<details>
<summary>Ответ</summary>


По возрастанию версии. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что останется от миграции, упавшей на втором операторе?

<details>
<summary>Ответ</summary>


В PostgreSQL ничего. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что означает `undo(&pool, 1)`?

<details>
<summary>Ответ</summary>


Откатить всё новее версии 1. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему нельзя просто переименовать колонку?

<details>
<summary>Ответ</summary>


Старый код ещё работает и обращается к прежнему имени. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Что даёт `lock_timeout`?

<details>
<summary>Ответ</summary>


Миграция падает, а не останавливает все запросы к таблице. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Зачем строка `-- no-transaction`?

<details>
<summary>Ответ</summary>


Для операторов, запрещённых в транзакции, например `CREATE INDEX CONCURRENTLY`. → [Экспертная теория](expert.ru.md)


</details>
