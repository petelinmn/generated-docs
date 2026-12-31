---
title: "Квиз: 07 · Миграции"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 07-migrations
part: 2
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · Миграции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В применённой вчера миграции нашли опечатку в имени столбца. Что делать?

- A) исправить файл
- B) исправить файл и таблицу руками
- C) написать новую миграцию
- D) удалить строку из таблицы версий

<details>
<summary>Ответ</summary>


**C.** Остальное разведёт базы. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Откуда мигратор знает, что уже выполнено?

<details>
<summary>Ответ</summary>


Из таблицы версий в самой базе. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем `go:embed`?

<details>
<summary>Ответ</summary>


Файлы внутри программы: код и схема одной версии. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Три копии сервиса стартуют вместе. Что спасает от тройного выполнения?

<details>
<summary>Ответ</summary>


Замок в базе: `WithSessionLocker`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему `down` опасен в рабочей базе?

<details>
<summary>Ответ</summary>


Может удалить данные вместе со столбцом. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Миграция на миллисекунду остановила сайт. Почему?

<details>
<summary>Ответ</summary>


Ждала замок за долгой транзакцией, за ней встали остальные; нужен `lock_timeout`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему `CREATE INDEX CONCURRENTLY` требует `NO TRANSACTION`?

<details>
<summary>Ответ</summary>


В транзакции эта команда запрещена. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что даёт `NOT VALID`?

<details>
<summary>Ответ</summary>


Правило действует для новых строк сразу, старые проверяют позже под слабым замком. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Программу откатили на прошлую версию. Что со схемой?

<details>
<summary>Ответ</summary>


Осталась новой, поэтому должна подходить и старой версии. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему в миграции на Go не стоит использовать модели программы?

<details>
<summary>Ответ</summary>


Они изменятся, и старая миграция сломается на новой базе. → [Экспертная теория](expert.ru.md)


</details>
