---
title: "Квиз: производительность"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: производительность

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что показывает план?

<details><summary>Ответ</summary>

Как сервер выполнит или выполнил запрос. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Выполняется ли запрос при `SHOWPLAN_TEXT ON`?

<details><summary>Ответ</summary>

Нет. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Чем измерить чтения?

<details><summary>Ответ</summary>

`SET STATISTICS IO ON`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выгоднее, когда значению соответствует большая часть таблицы?

- A) Seek с lookup
- B) Scan

<details><summary>Ответ</summary>

**B.** Lookup на каждую строку дороже. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что такое parameter sniffing?

<details><summary>Ответ</summary>

План под значения первого вызова. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Цена `OPTION (RECOMPILE)`?

<details><summary>Ответ</summary>

Компиляция при каждом выполнении. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Включён ли Query Store в новых базах 2022?

<details><summary>Ответ</summary>

Да. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что значит большой `modification_counter`?

<details><summary>Ответ</summary>

Много изменений после обновления статистики. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что такое memory grant?

<details><summary>Ответ</summary>

Память под сортировки и хэши. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: процедура вдруг стала медленной без изменений кода. Ваши действия?

<details><summary>Ключевые пункты ответа</summary>

Query Store: сменился ли план; фактический план и оценки; статистика; sniffing; блокировки и ожидания.

→ [Экспертная теория](expert.ru.md)

</details>
