---
title: "Квиз: upsert"
lang: ru
track: mssql
kind: recipe
doc: quiz
slug: upsert
part: 2
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: upsert

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое upsert?

<details><summary>Ответ</summary>

Обновить или вставить. → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Ошибка 2627 — это?

<details><summary>Ответ</summary>

Нарушение уникального ключа. → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟢 Что делает второй вызов при `SERIALIZABLE`?

<details><summary>Ответ</summary>

Ждёт. → [Минимальное решение](basics.ru.md)

</details>

## 4. 🟡 Какая подсказка нужна `MERGE`?

<details><summary>Ответ</summary>

`HOLDLOCK`. → [Production](advanced.ru.md)

</details>

## 5. 🟡 Что в `$action`?

<details><summary>Ответ</summary>

`INSERT`, `UPDATE` или `DELETE`. → [Production](advanced.ru.md)

</details>

## 6. 🟡 Найдите ошибку: источник `MERGE` содержит один ключ дважды.

<details><summary>Ответ</summary>

Нарушение ключа или ошибка слияния; агрегировать. → [Production](advanced.ru.md)

</details>

## 7. 🟡 Что делать после 1205?

<details><summary>Ответ</summary>

Повторить. → [Production](advanced.ru.md)

</details>

## 8. 🔴 Что такое горячая строка?

<details><summary>Ответ</summary>

Ключ с постоянной конкуренцией. → [Масштаб](expert.ru.md)

</details>

## 9. 🔴 Чем опасен `NOT MATCHED BY SOURCE`?

<details><summary>Ответ</summary>

Может изменить всю таблицу. → [Масштаб](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: счётчик просмотров с тысячами обновлений в секунду по одной странице.

<details><summary>Ключевые пункты ответа</summary>

Накапливать и записывать пакетами, шардировать строку, хранить события, допускать приблизительность.

→ [Масштаб](expert.ru.md)

</details>
