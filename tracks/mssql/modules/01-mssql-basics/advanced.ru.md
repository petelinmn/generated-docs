---
title: "Основы SQL Server: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Основы SQL Server: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Продолжаем в базе `shop`.

## Пакеты и переменные

Переменная живёт до конца пакета:

```sql
DECLARE @x int = 1;
GO
SELECT @x;
```

```text
Msg 137, Level 15, State 2
Must declare the scalar variable "@x".
```

## Скрипты: коды возврата

Без `-b` `sqlcmd` после ошибки завершается с кодом 0:

```bash
S="/opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P Learn_Passw0rd!"
$S -Q "SELECT 1/0"; echo $?       # Msg 8134 ... Divide by zero error encountered.  -> 0
$S -b -Q "SELECT 1/0"; echo $?    # the same message  -> 1
```

Для CI и миграций всегда `-b`.

## Шифрование соединения

`sqlcmd` из `mssql-tools18` шифрует соединение и проверяет сертификат. Без `-C` на стенде с самоподписанным сертификатом будет `certificate verify failed`. В production нужен доверенный сертификат, а не `-C`.

## Регистр и пробелы

Сравнение строк определяется **collation**. У этого сервера по умолчанию `SQL_Latin1_General_CP1_CI_AS`: `CI` — без учёта регистра.

```sql
SELECT 'case' AS v WHERE 'abc' = 'ABC';
SELECT 'trail' AS v WHERE 'a' = 'a   ';
SELECT LEN('ab   ') AS len, DATALENGTH('ab   ') AS bytes, DATALENGTH(N'ab') AS nbytes;
```

```text
v
case

v
trail

len  bytes  nbytes
2    5      4
```

При сравнении `=` завершающие пробелы не различаются, `LEN` их не считает, а `DATALENGTH` показывает байты.

## Автономер и откат

Значение `IDENTITY`, выданное в откатившейся транзакции, не возвращается:

```sql
BEGIN TRAN;
INSERT INTO app.users (name) VALUES (N'ghost');
ROLLBACK;
INSERT INTO app.users (name) VALUES (N'Grace');
SELECT id, name FROM app.users ORDER BY id;
```

```text
id  name
1   Ada
2   Linus
4   Grace
```

Не рассчитывайте на номера без пропусков.

## Что где находится

```sql
SELECT name, compatibility_level, recovery_model_desc FROM sys.databases WHERE name IN ('master', 'model', 'shop') ORDER BY name;
SELECT s.name AS schema_name, t.name AS table_name FROM sys.tables t JOIN sys.schemas s ON s.schema_id = t.schema_id;
```

Каталожные представления `sys.*` — основной способ узнать об объектах; есть и стандартные `INFORMATION_SCHEMA`. Новая база получает свойства от `model`: здесь это уровень совместимости 160 (SQL Server 2022) и модель восстановления `FULL`.

## Лучшие практики

- Всегда имя со схемой.
- Явный список столбцов, а не `SELECT *` в коде приложения.
- `SET NOCOUNT ON` в скриптах и процедурах убирает сообщения о числе строк.

## Частые ошибки

- ❌ Приложение под `sa` → ✅ отдельный логин с минимальными правами.
- ❌ Модель `FULL` без резервных копий журнала → ✅ журнал будет расти.

## Связанные материалы

- [Моделирование и DDL](../03-data-modeling-ddl/overview.ru.md)

## Источники

- [Collation and Unicode support](https://learn.microsoft.com/sql/relational-databases/collations/collation-and-unicode-support?view=sql-server-ver16)
- [model database](https://learn.microsoft.com/sql/relational-databases/databases/model-database?view=sql-server-ver16)
