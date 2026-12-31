---
title: "Квиз: 06 · SeaORM"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 06-sea-orm
part: 2
tags: [rust, sea-orm, orm, active-record, postgresql]
versions: "Rust 1.101, SeaORM 2.0, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 06 · SeaORM

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что представляет `ActiveModel`?

- A) таблицу
- B) прочитанную строку
- C) набор изменений
- D) соединение

<details>
<summary>Ответ</summary>


**C.** Таблица — это `Entity`, строка — `Model`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем `..Default::default()` при вставке?

<details>
<summary>Ответ</summary>


Остальные поля получают `NotSet`, `id` назначит база. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какие колонки попадут в `UPDATE`?

<details>
<summary>Ответ</summary>


Только помеченные `Set`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что вернёт `find_by_id(99).one(&db)`, если строки нет?

<details>
<summary>Ответ</summary>


`Ok(None)`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Попадёт ли в базу изменение поля `Model`?

<details>
<summary>Ответ</summary>


Нет, пока вы не выполните `update` через `ActiveModel`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Сколько запросов у `load_many` для 50 товаров?

<details>
<summary>Ответ</summary>


Один, плюс исходный запрос товаров. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Забыто обязательное поле. Когда это обнаружится?

<details>
<summary>Ответ</summary>


При выполнении, ошибкой базы. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что откатывает `transaction`?

<details>
<summary>Ответ</summary>


`Err`, возвращённый замыканием. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему `save` не подходит для UUID, созданного приложением?

<details>
<summary>Ответ</summary>


Ключ задан, и `save` выполнит `UPDATE` вместо `INSERT`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Сработает ли `before_save` при `update_many`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
