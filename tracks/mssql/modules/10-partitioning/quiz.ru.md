---
title: "Квиз: секционирование"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: секционирование

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что задаёт функция секционирования?

<details><summary>Ответ</summary>

Границы диапазонов. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Секций при трёх границах?

<details><summary>Ответ</summary>

Четыре. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Куда попадёт граничная дата при `RANGE RIGHT`?

<details><summary>Ответ</summary>

В секцию справа. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Значение по умолчанию: `LEFT` или `RIGHT`?

<details><summary>Ответ</summary>

`LEFT`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что переносит `SWITCH`?

<details><summary>Ответ</summary>

Секцию целиком, меняя метаданные. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему `SPLIT` непустой секции опасен?

<details><summary>Ответ</summary>

Двигает данные. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найдите ошибку: `PRIMARY KEY (id)` на секционированной по дате таблице.

<details><summary>Ответ</summary>

Ключ должен включать дату. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что ломает невыровненный индекс?

<details><summary>Ответ</summary>

`SWITCH`. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Когда отбрасываются лишние секции?

<details><summary>Ответ</summary>

Когда есть условие по ключу секционирования. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: хранить 24 месяца логов и удалять старые без блокировок на часы. Как?

<details><summary>Ключевые пункты ответа</summary>

Помесячное секционирование, пустые секции по краям, скользящее окно `SWITCH`/`MERGE`.

→ [Экспертная теория](expert.ru.md)

</details>
