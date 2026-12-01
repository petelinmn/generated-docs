---
title: "Квиз: индексы"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: индексы

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько кластерных индексов на таблице?

<details><summary>Ответ</summary>

Не больше одного: он задаёт порядок самих строк. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как называется таблица без кластерного индекса?

<details><summary>Ответ</summary>

Куча. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что показывает logical reads?

<details><summary>Ответ</summary>

Число прочитанных страниц. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что лучше для большой таблицы и редкого значения?

- A) Seek
- B) Scan

<details><summary>Ответ</summary>

**A.** Scan читает всё. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем `INCLUDE`?

<details><summary>Ответ</summary>

Покрыть запрос и убрать Key Lookup. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Поможет ли индекс `(a, b)` для seek по `b`?

<details><summary>Ответ</summary>

Нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Отметьте условия с Seek по индексу на `code varchar`

- [ ] A) `code = 'C5'`
- [ ] B) `LEFT(code,2) = 'C5'`
- [ ] C) `code LIKE 'C5%'`
- [ ] D) `code LIKE '%5'`

<details><summary>Ответ</summary>

**A, C.** В B функция над столбцом, в D неизвестно начало. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите проблему: параметр `nvarchar`, столбец `varchar`.

<details><summary>Ответ</summary>

Преобразование столбца и scan. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как разрешить много `NULL` при уникальности значений?

<details><summary>Ответ</summary>

Фильтрованный уникальный индекс `WHERE x IS NOT NULL`. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Максимум байт в ключе некластерного индекса?

<details><summary>Ответ</summary>

1700. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что будет, если отключить кластерный индекс?

<details><summary>Ответ</summary>

Таблица станет недоступной. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Открытый вопрос: вставки замедлились после добавления восьми индексов. Как действовать?

<details><summary>Ключевые пункты ответа</summary>

Посмотреть статистику использования, объединить пересекающиеся, удалить лишние, измерить.

→ [Экспертная теория](expert.ru.md)

</details>
