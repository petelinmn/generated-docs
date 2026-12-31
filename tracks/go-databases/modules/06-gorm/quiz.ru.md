---
title: "Квиз: 06 · GORM"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 06-gorm
part: 2
tags: [golang, gorm, orm, hooks, n-plus-one]
versions: "Go 1.27, GORM 1.31, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 06 · GORM

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как называется таблица для типа `Product`?

<details>
<summary>Ответ</summary>


`products`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что вернёт `First`, если строк нет?

<details>
<summary>Ответ</summary>


`ErrRecordNotFound`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `Updates(Product{Stock: 0})`:

- A) запишет 0
- B) пропустит поле
- C) вернёт ошибку
- D) удалит строку

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что делает `DryRun`?

<details>
<summary>Ответ</summary>


Строит SQL, не выполняя. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Сколько запросов делает `Preload` одной связи?

<details>
<summary>Ответ</summary>


Два. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что использовать внутри `db.Transaction`?

<details>
<summary>Ответ</summary>


`tx`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как получить `FOR UPDATE`?

<details>
<summary>Ответ</summary>


`clause.Locking`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Вызовет ли `UpdateColumn` хук `BeforeSave`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Освободится ли уникальное имя после мягкого удаления?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Фильтрует ли `Raw` удалённые строки?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
