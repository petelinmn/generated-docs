---
title: "Квиз: моделирование и DDL"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 03-data-modeling-ddl
part: 1
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Квиз: моделирование и DDL

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Тип для денег?

- A) `float`
- B) `decimal`
- C) `real`
- D) `varchar`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой индекс по умолчанию создаёт `PRIMARY KEY`?

- A) Кластерный
- B) Колоночный
- C) Хэш
- D) Никакого

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Создаёт ли `FOREIGN KEY` индекс?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `DECLARE @v varchar = 'abc'` — что в `@v`?

- A) `abc`
- B) `a`
- C) `NULL`
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Длина по умолчанию при объявлении — 1. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Сколько `NULL` пропустит ограничение `UNIQUE`?

- A) Ни одного
- B) Один
- C) Любое число
- D) Два

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что значит `is_not_trusted = 1`?

<details><summary>Ответ</summary>

Ограничение не проверено для всех строк. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Откатится ли `CREATE TABLE` внутри транзакции?

<details><summary>Ответ</summary>

Да. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 После `ALTER TABLE a ALTER COLUMN price decimal(14,2)` столбец, бывший `NOT NULL`

- A) Остаётся `NOT NULL`
- B) Допускает `NULL`
- C) Удаляется
- D) Ошибка всегда

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что останется в `@t` после `ROLLBACK`?

<details><summary>Ответ</summary>

Вставленные строки: табличная переменная не откатывается. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: GUID или `IDENTITY` для ключа?

<details><summary>Ключевые пункты ответа</summary>

- Где генерируется и нужно ли это.
- Ширина ключа и фрагментация кластерного индекса.
- Предсказуемость во внешних API.

→ [Экспертная теория](expert.ru.md)

</details>
