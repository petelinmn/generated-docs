---
title: "Квиз: 03 · Транзакции"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 03-transactions
part: 1
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 03 · Транзакции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что будет при выходе из функции через `?` до `commit`?

- A) изменения сохранятся
- B) откат
- C) паника
- D) транзакция останется открытой навсегда

<details>
<summary>Ответ</summary>


**B.** `tx` уничтожается. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как выполнить запрос внутри транзакции?

<details>
<summary>Ответ</summary>


Передать `&mut *tx`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Видит ли запрос через `&pool` незафиксированную вставку?

<details>
<summary>Ответ</summary>


Нет. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем условие `stock >= $2` в `UPDATE`?

<details>
<summary>Ответ</summary>


Проверить и списать одним действием. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Сообщит ли sqlx о забытом `commit`?

<details>
<summary>Ответ</summary>


Нет, изменения просто пропадут. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Чем закончится «прочитать и записать» двумя покупателями при `READ COMMITTED`?

<details>
<summary>Ответ</summary>


Потерянным обновлением. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что делает `NOWAIT`?

<details>
<summary>Ответ</summary>


Возвращает ошибку вместо ожидания блокировки. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 С какого места повторяют транзакцию?

<details>
<summary>Ответ</summary>


С начала, включая чтение. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Что создаёт `begin` на транзакции?

<details>
<summary>Ответ</summary>


Точку сохранения. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Откатываются ли значения `bigserial`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
