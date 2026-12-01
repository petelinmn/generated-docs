---
title: "Квиз: транзакции и блокировки"
lang: ru
track: mssql
kind: module
doc: quiz
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Квиз: транзакции и блокировки

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое атомарность?

<details><summary>Ответ</summary>

Все изменения применяются или ни одного. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Ошибка ограничения без `XACT_ABORT`: транзакция откатится?

<details><summary>Ответ</summary>

Нет, отменяется только инструкция. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает читатель по умолчанию, если строка изменена и не зафиксирована?

<details><summary>Ответ</summary>

Ждёт. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что значит `XACT_STATE() = -1`?

<details><summary>Ответ</summary>

Только `ROLLBACK`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Включён ли RCSI по умолчанию на обычной установке?

<details><summary>Ответ</summary>

Нет. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Отметьте уровни без фантомов

- [ ] A) `REPEATABLE READ`
- [ ] B) `SERIALIZABLE`
- [ ] C) `SNAPSHOT`
- [ ] D) `READ COMMITTED`

<details><summary>Ответ</summary>

**B, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что означает ошибка 3960?

<details><summary>Ответ</summary>

Конфликт обновления при `SNAPSHOT`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Кто станет жертвой deadlock по умолчанию?

<details><summary>Ответ</summary>

Транзакция с самым дешёвым откатом (при равном приоритете). → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Найдите проблему: `SELECT` остатка, затем `UPDATE` в транзакции `READ COMMITTED`.

<details><summary>Ответ</summary>

Остаток может измениться между ними; нужен `UPDLOCK` или атомарный `UPDATE`. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 `@@TRANCOUNT` после `BEGIN TRAN; BEGIN TRAN; ROLLBACK`?

<details><summary>Ответ</summary>

0. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Порог эскалации блокировок?

<details><summary>Ответ</summary>

Около 5000 блокировок одной инструкции на таблице или индексе. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Открытый вопрос: отчёты блокируют оформление заказов. Что делать?

<details><summary>Ключевые пункты ответа</summary>

RCSI или реплика для чтения; индексы, чтобы читать меньше; короткие транзакции; не лечить это `NOLOCK`.

→ [Экспертная теория](expert.ru.md)

</details>
