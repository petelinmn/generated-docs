---
title: "Квиз: миграции"
lang: ru
track: postgresql
kind: recipe
doc: quiz
slug: schema-migrations
part: 2
tags: [schema-migrations,ddl,locks,zero-downtime]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: миграции

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [production](advanced.ru.md) · 🔴 [масштаб](expert.ru.md).

## 1. 🟢 Зачем таблица версий?

- A) Чтобы миграция применялась один раз
- B) Для скорости запросов
- C) Для бэкапа
- D) Не нужна

<details><summary>Ответ</summary>

**A.** → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Транзакционен ли `ALTER TABLE ADD COLUMN`?

- A) Да
- B) Нет
- C) Только на реплике
- D) Только без индексов

<details><summary>Ответ</summary>

**A.** → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟡 Что не выполнить внутри транзакции?

- A) `CREATE INDEX CONCURRENTLY`
- B) `ADD COLUMN`
- C) `INSERT`
- D) `ADD CONSTRAINT ... NOT VALID`

<details><summary>Ответ</summary>

**A.** → [Production](advanced.ru.md)

</details>

## 4. 🟡 Зачем порции при заполнении?

- A) Меньше блокировки и транзакции
- B) Меньше диск индексов
- C) Требование SQL
- D) Чтобы отключить WAL

<details><summary>Ответ</summary>

**A.** → [Production](advanced.ru.md)

</details>

## 5. 🟡 Что делает `NOT VALID`?

- A) Отключает ограничение
- B) Не проверяет старые строки, но проверяет новые
- C) Удаляет плохие строки
- D) Ничего

<details><summary>Ответ</summary>

**B.** → [Production](advanced.ru.md)

</details>

## 6. 🔴 После неудачного `CREATE UNIQUE INDEX CONCURRENTLY`

- A) Ничего не остаётся
- B) Остаётся недействительный индекс
- C) Таблица удаляется
- D) Дубликаты удаляются

<details><summary>Ответ</summary>

**B.** → [Масштаб](expert.ru.md)

</details>

## 7. 🔴 Открытый вопрос: «мгновенный» `ALTER TABLE` остановил сайт на минуту. Почему?

<details><summary>Ключевые пункты ответа</summary>

- Ждал `ACCESS EXCLUSIVE` за долгим запросом.
- Новые запросы встали в очередь за ним.
- `lock_timeout`, повтор, устранить долгие транзакции.

→ [Масштаб](expert.ru.md)

</details>
