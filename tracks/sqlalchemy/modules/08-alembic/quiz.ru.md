---
title: "Квиз: 08 · Миграции Alembic"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 08-alembic
part: 2
tags: [sqlalchemy, alembic, migrations, schema-evolution, zero-downtime]
versions: "Alembic 1.20, SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · Миграции Alembic

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как Alembic узнаёт, какие ревизии уже применены?

- A) по датам файлов
- B) по таблице `alembic_version` в базе
- C) по коммитам Git
- D) сравнивает схему с моделями

<details>
<summary>Ответ</summary>


**B.** Сравнение (D) нужно только для черновика. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему добавление `NOT NULL` столбца упало?

<details>
<summary>Ответ</summary>


База не знает, что записать в старые строки. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Черновик неожиданно удаляет таблицу. Частая причина?

<details>
<summary>Ответ</summary>


Модуль с моделью не импортирован в `env.py`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что делать с ошибкой в уже выпущенной ревизии?

<details>
<summary>Ответ</summary>


Написать следующую, а не править старую. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Чем полезен `alembic check` в CI?

<details>
<summary>Ответ</summary>


Он падает, если модель изменили без миграции. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Во что автогенерация превратит переименование столбца?

<details>
<summary>Ответ</summary>


В удаление и добавление: данные пропадут. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем `autocommit_block`?

<details>
<summary>Ответ</summary>


`CREATE INDEX CONCURRENTLY` не работает в транзакции. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему в ревизии таблица описана заново?

<details>
<summary>Ответ</summary>


Модель приложения изменится, а ревизия должна работать всегда. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 После слияния веток `upgrade head` сообщает о нескольких вершинах. Что сделать?

<details>
<summary>Ответ</summary>


`alembic merge heads`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему переименование в одной миграции опасно при обновлении без простоя?

<details>
<summary>Ответ</summary>


Старый код ещё работает и обращается к прежнему имени. → [Экспертная теория](expert.ru.md)


</details>
