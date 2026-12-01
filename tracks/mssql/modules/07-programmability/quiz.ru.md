---
title: "Квиз: процедуры, функции, триггеры"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: процедуры, функции, триггеры

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как вернуть значение из процедуры через параметр?

<details><summary>Ответ</summary>

Объявить параметр `OUTPUT` и указать `OUTPUT` при вызове. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернёт `SCOPE_IDENTITY()`?

<details><summary>Ответ</summary>

Последнее значение identity в текущей области. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какую функцию можно использовать в `FROM`?

<details><summary>Ответ</summary>

Табличную. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой префикс не давать своим процедурам?

<details><summary>Ответ</summary>

`sp_`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Триггер при обновлении двух строк?

<details><summary>Ответ</summary>

Выполнится один раз, в `inserted` две строки. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `THROW` без аргументов в `CATCH`?

<details><summary>Ответ</summary>

Повторно бросает исходную ошибку. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найдите уязвимость: `EXEC('SELECT * FROM p WHERE name=''' + @n + '''')`

<details><summary>Ответ</summary>

SQL-инъекция; нужны параметры `sp_executesql`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Каким должен быть табличный параметр?

- A) `OUTPUT`
- B) `READONLY`

<details><summary>Ответ</summary>

**B.** Изменять его в процедуре нельзя. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что вернёт `COUNT(*)` по табличной переменной после отката точки сохранения?

<details><summary>Ответ</summary>

Все вставленные строки: откат её не затрагивает. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Ошибка 334 — о чём?

<details><summary>Ответ</summary>

`OUTPUT` без `INTO` на таблице с триггером. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: где разместить правило «остаток не отрицателен»?

<details><summary>Ключевые пункты ответа</summary>

Ограничение `CHECK` надёжнее триггера и действует для всех клиентов.

→ [Экспертная теория](expert.ru.md)

</details>
