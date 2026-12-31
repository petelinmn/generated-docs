---
title: "Квиз: 04 · Транзакции"
lang: ru
track: go-databases
kind: module
doc: quiz
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Квиз: 04 · Транзакции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Через что идут запросы транзакции?

<details>
<summary>Ответ</summary>


Через `tx`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `BeginFunc`, если функция вернула ошибку?

- A) `Commit`
- B) `Rollback`
- C) повтор
- D) панику

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Виден ли незафиксированный `INSERT` другому соединению?

<details>
<summary>Ответ</summary>


Нет. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что после ошибки запроса внутри транзакции?

<details>
<summary>Ответ</summary>


Все команды отклоняются до отката. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `read committed`, два чтения-записи в программе:

<details>
<summary>Ответ</summary>


Возможно потерянное обновление. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Какие коды повторяют?

<details>
<summary>Ответ</summary>


40001 и 40P01. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что делает `FOR UPDATE`?

<details>
<summary>Ответ</summary>


Блокирует выбранные строки. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `Begin` внутри транзакции pgx:

<details>
<summary>Ответ</summary>


Savepoint. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Связь оборвалась на `Commit`. Применились ли изменения?

<details>
<summary>Ответ</summary>


Неизвестно. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Как уменьшить взаимные блокировки?

<details>
<summary>Ответ</summary>


Один порядок обновления строк. → [Экспертная теория](expert.ru.md)


</details>
