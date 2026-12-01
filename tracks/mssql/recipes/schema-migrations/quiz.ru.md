---
title: "Квиз: миграции"
lang: ru
track: mssql
kind: recipe
doc: quiz
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: миграции

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что хранит таблица версий?

<details><summary>Ответ</summary>

Применённые миграции. → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Зачем `sp_getapplock`?

<details><summary>Ответ</summary>

Один мигрирующий за раз. → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟢 Что напечатает повторный запуск?

<details><summary>Ответ</summary>

`skipped 1`. → [Минимальное решение](basics.ru.md)

</details>

## 4. 🟡 Порядок безопасного переименования столбца?

<details><summary>Ответ</summary>

Добавить новый, писать в оба, перенести, переключить чтение, удалить старый. → [Production](advanced.ru.md)

</details>

## 5. 🟡 Найдите ошибку: `ADD col` и `UPDATE` по `col` в одном пакете.

<details><summary>Ответ</summary>

`Invalid column name`; нужен `GO`. → [Production](advanced.ru.md)

</details>

## 6. 🟡 Почему не удаляется столбец с default?

<details><summary>Ответ</summary>

От него зависит ограничение. → [Production](advanced.ru.md)

</details>

## 7. 🟡 Как заполнить 100 млн строк?

<details><summary>Ответ</summary>

Порциями. → [Production](advanced.ru.md)

</details>

## 8. 🔴 Что такое `Sch-M`?

<details><summary>Ответ</summary>

Блокировка изменения схемы. → [Масштаб](expert.ru.md)

</details>

## 9. 🔴 Что такое подход «желаемое состояние»?

<details><summary>Ответ</summary>

Инструмент сам строит изменения до описанной схемы. → [Масштаб](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: сделать столбец `NOT NULL` на большой нагруженной таблице.

<details><summary>Ключевые пункты ответа</summary>

Сначала писать значения всегда, заполнить порциями, проверить, затем изменить с учётом блокировок и таймаутов; копия.

→ [Масштаб](expert.ru.md)

</details>
