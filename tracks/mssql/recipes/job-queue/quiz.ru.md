---
title: "Квиз: очередь заданий"
lang: ru
track: mssql
kind: recipe
doc: quiz
slug: job-queue
part: 2
tags: [mssql,job-queue,readpast,skip-locked,idempotency]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: очередь заданий

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `READPAST`?

<details><summary>Ответ</summary>

Пропускает заблокированные строки. → [Минимальное решение](basics.ru.md)

</details>

## 2. 🟢 Зачем `UPDLOCK`?

<details><summary>Ответ</summary>

Резервирует строку для изменения. → [Минимальное решение](basics.ru.md)

</details>

## 3. 🟢 Что возвращает `OUTPUT inserted.*`?

<details><summary>Ответ</summary>

Новые значения изменённых строк. → [Минимальное решение](basics.ru.md)

</details>

## 4. 🟢 Найдите ошибку: `SELECT` задания, потом отдельный `UPDATE` без блокировок.

<details><summary>Ответ</summary>

Двое могут взять одно задание. → [Минимальное решение](basics.ru.md)

</details>

## 5. 🟡 Что такое аренда?

<details><summary>Ответ</summary>

Владение до `locked_until`. → [Production](advanced.ru.md)

</details>

## 6. 🟡 Гарантия доставки?

<details><summary>Ответ</summary>

Не менее одного раза. → [Production](advanced.ru.md)

</details>

## 7. 🟡 Зачем проверять `attempts` при завершении?

<details><summary>Ответ</summary>

Убедиться, что задание всё ещё наше. → [Production](advanced.ru.md)

</details>

## 8. 🔴 Строго ли FIFO?

<details><summary>Ответ</summary>

Нет. → [Масштаб](expert.ru.md)

</details>

## 9. 🔴 Преимущество таблицы перед брокером?

<details><summary>Ответ</summary>

Атомарность с изменением данных. → [Масштаб](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: очередь растёт быстрее обработки. Что делать?

<details><summary>Ключевые пункты ответа</summary>

Измерить, добавить воркеров, проверить индекс и блокировки, ограничить поток, рассмотреть брокер.

→ [Масштаб](expert.ru.md)

</details>
