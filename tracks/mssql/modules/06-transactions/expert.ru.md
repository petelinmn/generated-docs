---
title: "Транзакции и блокировки: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Транзакции и блокировки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Блокировки берутся на ресурсы разной гранулярности. Перед блокировкой строки ставятся **намерения** (intent) на страницу и таблицу.

| Режим | Назначение |
|---|---|
| `S` | чтение |
| `U` | чтение с намерением изменить |
| `X` | изменение |
| `IS`, `IX`, `IU` | намерения на верхних уровнях |
| `RangeS-S` и др. | диапазоны ключей при `SERIALIZABLE` |

Увидеть свои блокировки:

```sql
SELECT resource_type, request_mode, request_status
FROM sys.dm_tran_locks
WHERE request_session_id = @@SPID AND resource_type <> 'DATABASE';
-- after UPDATE of one row: KEY X, PAGE IX, OBJECT IX
```

## Эскалация блокировок

Если одна инструкция берёт не меньше 5000 блокировок на одной таблице или индексе без секционирования, сервер пытается заменить их блокировкой таблицы (не страниц). При неудаче повторяет попытку после каждых 1250 новых. Секционированная таблица с `LOCK_ESCALATION = AUTO` может эскалировать до секции. Следствие: большие обновления делают порциями.

## Вложенные транзакции

В SQL Server они мнимые: внутренний `COMMIT` только уменьшает `@@TRANCOUNT`, а `ROLLBACK` без имени откатывает **всё**.

```sql
BEGIN TRAN; BEGIN TRAN;
SELECT @@TRANCOUNT;      -- 2
COMMIT;
SELECT @@TRANCOUNT;      -- 1: nothing is committed yet
ROLLBACK;
SELECT @@TRANCOUNT;      -- 0
```

Частичный откат дают точки сохранения: `SAVE TRAN s1` и `ROLLBACK TRAN s1`.

## Подвохи

- Ошибка ограничения без `XACT_ABORT` оставляет транзакцию открытой.
- `XACT_STATE() = -1` — транзакцию можно только откатить.
- `NOLOCK` может пропускать строки или читать их дважды, а не только видеть незафиксированное.
- Под RCSI «проверил и записал» всё равно требует `UPDLOCK` или ограничения: читатель не блокирует писателя.

## Компромиссы

| Подход | Плюсы | Минусы |
|---|---|---|
| блокировки | не нужны версии | читатели и писатели мешают друг другу |
| RCSI | читатели не ждут | расходы на версии, другая семантика проверок |
| оптимистичный контроль (`rowversion`) | без долгих блокировок | конфликты обрабатывает приложение |

## Вопросы с собеседований

**1. Что такое ACID?**

<details><summary>Ответ</summary>

Атомарность, согласованность, изолированность, долговечность.

</details>

**2. Уровень изоляции по умолчанию?**

<details><summary>Ответ</summary>

`READ COMMITTED`.

</details>

**3. Чем RCSI отличается от `SNAPSHOT`?**

<details><summary>Ответ</summary>

RCSI даёт снимок на инструкцию, `SNAPSHOT` — на транзакцию, с конфликтами обновления.

</details>

**4. Подвох: что делает внутренний `COMMIT`?**

<details><summary>Ответ</summary>

Только уменьшает счётчик.

</details>

**5. Зачем `XACT_ABORT`?**

<details><summary>Ответ</summary>

Чтобы ошибка откатывала транзакцию, а не оставляла частичный результат.

</details>

**6. Что такое эскалация?**

<details><summary>Ответ</summary>

Замена множества блокировок блокировкой таблицы или секции.

</details>

**7. Зачем `U`-блокировка?**

<details><summary>Ответ</summary>

Не даёт двум транзакциям одновременно прочитать с намерением изменить и взаимно заблокироваться.

</details>

**8. Что делать после ошибки 1205?**

<details><summary>Ответ</summary>

Повторить всю транзакцию.

</details>

**9. Чем опасен `NOLOCK`?**

<details><summary>Ответ</summary>

Грязные, пропущенные и дублированные строки.

</details>

**10. Как избежать потерянного обновления?**

<details><summary>Ответ</summary>

Атомарный `UPDATE`, `UPDLOCK` или `rowversion`.

</details>

**11. Какие аномалии допускает `REPEATABLE READ`?**

<details><summary>Ответ</summary>

Фантомы.

</details>

## Шпаргалка

- `SET XACT_ABORT ON` + `TRY/CATCH`.
- Коротко и в одном порядке.
- Повтор после 1205 и 3960.
- Большие изменения — порциями.

## Источники

- [Transaction locking and row versioning guide](https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide?view=sql-server-ver16)
- [SAVE TRANSACTION](https://learn.microsoft.com/sql/t-sql/language-elements/save-transaction-transact-sql?view=sql-server-ver16)
- [XACT_STATE](https://learn.microsoft.com/sql/t-sql/functions/xact-state-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Эксплуатация](../14-operations/overview.ru.md)
