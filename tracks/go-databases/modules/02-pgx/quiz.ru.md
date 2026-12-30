---
title: "Квиз: 02 · pgx"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 02-pgx
part: 1
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Квиз: 02 · pgx

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `CollectRows`?

- A) только закрывает строки
- B) читает все строки, преобразует и закрывает
- C) открывает транзакцию
- D) создаёт пул

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Срез `[]string` передаётся в столбец:

<details>
<summary>Ответ</summary>


`text[]`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `RowToStructByName` и поле без столбца:

- A) остаётся нулевым
- B) ошибка
- C) паника
- D) игнорируется весь ряд

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 `CollectExactlyOneRow` без строк:

<details>
<summary>Ответ</summary>


`pgx.ErrNoRows`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `@name` в запросе:

<details>
<summary>Ответ</summary>


Именованный аргумент `pgx.NamedArgs`. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Вторая команда batch упала. Первая:

- A) сохранится
- B) отменится
- C) выполнится дважды
- D) неизвестно

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Уведомление `NOTIFY` без слушателей:

<details>
<summary>Ответ</summary>


Теряется. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Режим выполнения по умолчанию:

- A) `SimpleProtocol`
- B) `CacheStatement`
- C) `Exec`
- D) `DescribeExec`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Первый запрос `SELECT *` после `ALTER TABLE ADD COLUMN` на том же соединении:

<details>
<summary>Ответ</summary>


Ошибка «cached plan must not change result type». → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Потокобезопасен ли `*pgx.Conn`?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
