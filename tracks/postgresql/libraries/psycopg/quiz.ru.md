---
title: "Квиз: psycopg"
lang: ru
track: postgresql
kind: library
doc: quiz
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Квиз: psycopg

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Правильный вызов с одним параметром?

- A) `execute("SELECT %s", "x")`
- B) `execute("SELECT %s", ("x",))`
- C) `execute("SELECT '%s'", ("x",))`
- D) `execute(f"SELECT '{x}'")`

<details><summary>Ответ</summary>

**B.** A — строка вместо последовательности, C — кавычки, D — инъекция. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Исключение внутри `with psycopg.connect(...)`

- A) Коммит
- B) Откат и закрытие
- C) Соединение остаётся открытым
- D) Повтор

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Тип `numeric` приходит как

- A) `float`
- B) `Decimal`
- C) `str`
- D) `int`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Литеральный `%` в запросе с параметрами

- A) `%`
- B) `%%`
- C) `\%`
- D) `{%}`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как отфильтровать по списку?

- A) `IN %s` с кортежем
- B) `= ANY(%s)` со списком
- C) `IN (%s)` со строкой через запятую
- D) f-строка

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Вложенный `conn.transaction()` — это

- A) Новая независимая транзакция
- B) Savepoint
- C) Ошибка
- D) Autocommit

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку: поймали `UniqueViolation` и сразу выполнили `SELECT`.

<details><summary>Ответ</summary>

Транзакция прервана: `InFailedSqlTransaction`. Нужен `rollback()` или вложенный блок. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что быстрее для миллиона строк?

- A) `execute` в цикле
- B) `COPY`
- C) Отдельное соединение на строку
- D) `SELECT`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Все соединения пула заняты

- A) Создастся лишнее
- B) Ожидание, затем `PoolTimeout`
- C) Закроется старое
- D) Данные потеряются

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Что нужно для async на Windows?

- A) `SelectorEventLoop`
- B) Только `ProactorEventLoop`
- C) Потоки
- D) Ничего

<details><summary>Ответ</summary>

**A.** → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: в `pg_stat_activity` много `idle in transaction` от сервиса. Причины?

<details><summary>Ключевые пункты ответа</summary>

- Запросы без `commit` при `autocommit=False`.
- Сетевые вызовы внутри транзакции.
- Решения: `with`, короткие блоки, таймаут на роли.

→ [Экспертная теория](expert.ru.md)

</details>
