---
title: "Квиз: основы SQL Server"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Квиз: основы SQL Server

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое `GO`?

- A) Оператор T-SQL
- B) Разделитель пакетов клиента
- C) Начало транзакции
- D) Комментарий

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Схема по умолчанию для `sa` в своей базе?

- A) `public`
- B) `dbo`
- C) `sys`
- D) `app`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем `N'...'`?

<details><summary>Ответ</summary>

Unicode-литерал; без него возможны `?`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что напечатает `SELECT @x` после `GO`, если `@x` объявлена раньше?

<details><summary>Ответ</summary>

Ошибку `Must declare the scalar variable "@x"`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Скрипт упал с ошибкой, `sqlcmd` без `-b`. Код возврата?

- A) 0
- B) 1
- C) 2
- D) 8134

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `'abc' = 'ABC'` при collation `CI`

- A) Истина
- B) Ложь
- C) Ошибка
- D) `NULL`

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Транзакция с вставкой откатилась. Следующий `IDENTITY`

- A) Тот же номер
- B) Следующий: номер пропадает
- C) Ноль
- D) Случайный

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Почему падает создание фильтрованного индекса в `sqlcmd`?

<details><summary>Ответ</summary>

`QUOTED_IDENTIFIER` выключен; нужен `-I` или `SET QUOTED_IDENTIFIER ON`. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как получить значения вставленных строк?

- A) `@@ROWCOUNT`
- B) `OUTPUT inserted.*`
- C) `PRINT`
- D) `SELECT TOP 1`

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: чем рискуете, работая приложением под `sa`?

<details><summary>Ключевые пункты ответа</summary>

- Любая инъекция даёт полный контроль над сервером.
- Нельзя ограничить и проследить действия.
- Нужны отдельный логин и минимальные права.

→ [Продвинутая теория](advanced.ru.md)

</details>
