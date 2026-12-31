---
title: "Квиз: 10 · Тестирование"
lang: ru
track: sqlalchemy
kind: module
doc: quiz
slug: 10-testing
part: 2
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Проверяемый код вызывает `commit()`. Почему следующий тест не видит его данных?

- A) `commit` в тестах отключён
- B) он фиксирует savepoint, а внешняя транзакция откатывается
- C) таблицы пересоздаются
- D) база работает в памяти

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Сколько раз за прогон создаются таблицы?

<details>
<summary>Ответ</summary>


Один: приспособление `engine` имеет область `session`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем тест, который пишет `count = -1`?

<details>
<summary>Ответ</summary>


Проверяет ограничение самой базы. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему адрес лежит в `TEST_DATABASE_URL`, а не в `DATABASE_URL`?

<details>
<summary>Ответ</summary>


Чтобы `drop_all` не попал в рабочую базу. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Чем плоха заглушка сессии?

<details>
<summary>Ответ</summary>


Она не проверяет сам запрос. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Как тест узнаёт число запросов?

<details>
<summary>Ответ</summary>


По событию `before_cursor_execute`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Назовите различие SQLite, которое скрывает ошибку.

<details>
<summary>Ответ</summary>


Не проверяет длину строки; `LIKE` без учёта регистра. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Зачем `NullPool` в асинхронных тестах?

<details>
<summary>Ответ</summary>


Соединения не переживают цикл событий своего теста. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему гонку нельзя проверить с откатом внешней транзакции?

<details>
<summary>Ответ</summary>


Все работают в одном соединении и не соперничают. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Тест `assert order.id == 1` прошёл один раз и больше не проходит. Почему?

<details>
<summary>Ответ</summary>


Последовательность не откатывается. → [Экспертная теория](expert.ru.md)


</details>
