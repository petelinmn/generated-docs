---
title: "Транзакции и блокировки: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Транзакции и блокировки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Уровни изоляции

| Уровень | Грязное чтение | Неповторяющееся | Фантомы | Как |
|---|---|---|---|---|
| `READ UNCOMMITTED` | да | да | да | без общих блокировок |
| `READ COMMITTED` (по умолчанию) | нет | да | да | блокировки или версии |
| `REPEATABLE READ` | нет | нет | да | общие блокировки до конца |
| `SERIALIZABLE` | нет | нет | нет | блокировки диапазонов |
| `SNAPSHOT` | нет | нет | нет | версии строк |

## Версии вместо блокировок

`READ_COMMITTED_SNAPSHOT` (RCSI) меняет поведение `READ COMMITTED`: читатель видит последнюю зафиксированную версию и не ждёт. На обычной установке SQL Server он выключен.

```sql
ALTER DATABASE lab SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;
```

> ⚠ `WITH ROLLBACK IMMEDIATE` обрывает транзакции других сессий. Делайте это осознанно.

Проверено двумя сессиями: писатель изменил 100 на 500 и не зафиксировал.

| Настройка читателя | Результат |
|---|---|
| `READ COMMITTED` на блокировках, `LOCK_TIMEOUT 1000` | ошибка 1222 |
| `READ UNCOMMITTED` | 500 (грязное чтение) |
| `READ COMMITTED` с RCSI | 100 |

`SNAPSHOT` (включается `ALLOW_SNAPSHOT_ISOLATION ON`) даёт снимок на всю транзакцию. Если другой изменил строку после начала снимка, ваше обновление получит ошибку **3960** — повторите транзакцию.

Версии строк хранятся в `tempdb` (или в самой базе при ADR/ускоренном восстановлении с оптимизированной блокировкой) и требуют ресурсов.

## Подсказки блокировок

| Подсказка | Смысл |
|---|---|
| `UPDLOCK` | сразу взять блокировку обновления (U) при чтении |
| `HOLDLOCK` / `SERIALIZABLE` | держать диапазон до конца |
| `ROWLOCK`, `TABLOCK` | желаемая гранулярность |
| `READPAST` | пропускать заблокированные строки |
| `NOLOCK` | то же, что `READ UNCOMMITTED`: риск неверных данных |

«Прочитать и затем изменить» делают с `UPDLOCK`:

```sql
BEGIN TRAN;
SELECT bal FROM acc WITH (UPDLOCK, ROWLOCK) WHERE id = 1;   -- KEY U, PAGE IU, OBJECT IX
UPDATE acc SET bal = bal - 10 WHERE id = 1;
COMMIT;
```

## Взаимная блокировка

Две транзакции ждут друг друга. Сервер обнаруживает это, выбирает жертву и возвращает ей ошибку **1205**. По умолчанию жертва — та, чей откат дешевле; влияет `SET DEADLOCK_PRIORITY` (`LOW`, `NORMAL`, `HIGH` или от -10 до 10).

Как избегать: одинаковый порядок доступа, короткие транзакции, подходящие индексы. Приложение должно **повторять** транзакцию после 1205.

## Лучшие практики

- Рассмотрите RCSI для OLTP-приложений, проверив нагрузку на хранилище версий.
- Задавайте `LOCK_TIMEOUT` или таймаут команды.

## Источники

- [Transaction locking and row versioning guide](https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide?view=sql-server-ver16)
- [Deadlocks guide](https://learn.microsoft.com/sql/relational-databases/sql-server-deadlocks-guide?view=sql-server-ver16)
- [Table hints](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver16)

## Связанные материалы

- [Очередь заданий в таблице](../../recipes/job-queue/overview.ru.md)
