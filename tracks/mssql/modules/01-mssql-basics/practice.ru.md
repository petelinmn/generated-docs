---
title: "Практикум: Основы SQL Server"
lang: ru
track: mssql
kind: module
doc: practice
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Практикум: Основы SQL Server

🌐 **Русский** · [English](practice.en.md)

Сервер запускается в контейнере, создаются база, схема и таблица, а затем разбираются пакеты, переменные и ошибки скриптов.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, терминал bash (в Windows — Git Bash) и около 2 ГБ памяти. `ACCEPT_EULA=Y` означает согласие с лицензией Microsoft; редакция Developer — только для разработки. Функция `q` выполняет SQL в базе `shop` через `sqlcmd`.

```bash
PW='Learn_Passw0rd!'
docker run -d --name mssql-practice -e ACCEPT_EULA=Y -e MSSQL_PID=Developer -e MSSQL_MEMORY_LIMIT_MB=2048 -e "MSSQL_SA_PASSWORD=$PW" mcr.microsoft.com/mssql/server:2022-latest >/dev/null
q() { { cat; printf '\nGO\n'; } | MSYS_NO_PATHCONV=1 docker exec -i mssql-practice /opt/mssql-tools18/bin/sqlcmd -C -I -W -S localhost -U sa -P "$PW" -d "${DB:-shop}" | tr -d '\r' | sed '/^$/d; /^Processed /d; /^(.* rows* affected)$/d'; }
until echo "SELECT 1" | DB=master q 2>/dev/null | grep -q 1; do sleep 2; done
echo "CREATE DATABASE shop" | DB=master q
echo "SELECT SERVERPROPERTY('ProductMajorVersion') AS version, DB_NAME() AS db" | q
```

```text
version db
------- --
16 shop
```

## Часть 1. Схема и таблица

```bash
q <<'EOT'
CREATE SCHEMA sales;
GO
CREATE TABLE sales.orders (id int IDENTITY(1,1) PRIMARY KEY, customer nvarchar(50) NOT NULL, total decimal(10,2) NOT NULL);
INSERT sales.orders (customer, total) VALUES (N'Анна', 50), (N'Bob', 20.5);
SELECT id, customer, total FROM sales.orders;
SELECT s.name + '.' + t.name AS table_name FROM sys.tables t JOIN sys.schemas s ON s.schema_id = t.schema_id;
EOT
```

```text
id customer total
-- -------- -----
1 Анна 50.00
2 Bob 20.50
table_name
----------
sales.orders
```

## Часть 2. Пакеты и GO

```bash
q <<'EOT'
DECLARE @n int = 1; SELECT @n AS in_batch;
GO
SELECT @n AS next_batch;
GO
PRINT 'hello';
GO 3
EOT
```

```text
in_batch
--------
1
Msg 137, Level 15, State 2, Server mssql-practice, Line 1
Must declare the scalar variable "@n".
hello
hello
hello
```

**Проверка:** переменная живёт до `GO`, а `GO 3` повторил пакет трижды. `GO` понимает клиент, а не сервер.

## Часть 3. Номера после отката

```bash
q <<'EOT'
BEGIN TRAN; INSERT sales.orders (customer, total) VALUES (N'Lost', 1); ROLLBACK;
INSERT sales.orders (customer, total) VALUES (N'Carl', 30);
SELECT id, customer FROM sales.orders;
SELECT SCOPE_IDENTITY() AS last_id;
EOT
```

```text
id customer
-- --------
1 Анна
2 Bob
4 Carl
last_id
-------
4
```

**Проверка:** номера 3 нет: откат не возвращает счётчик. Пропуски в `IDENTITY` нормальны.

## Часть 4. Юникод и регистр

```bash
q <<'EOT'
SELECT 'Анна' AS without_n, N'Анна' AS with_n;
SELECT COUNT(*) AS found FROM sales.orders WHERE customer = N'BOB  ';
SELECT LEN(N'ab  ') AS len, DATALENGTH(N'ab  ') AS bytes;
EOT
```

```text
without_n with_n
--------- ------
???? Анна
found
-----
1
len bytes
--- -----
2 8
```

**Проверка:** без `N` русские буквы превратились в знаки вопроса. Регистр и пробелы в конце при сравнении не учтены.

## Часть 5. Код возврата скрипта

```bash
run() { MSYS_NO_PATHCONV=1 docker exec mssql-practice /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$PW" -d shop "$@" >/dev/null; echo "exit code $?"; }
run -Q "SELECT 1/0"
run -b -Q "SELECT 1/0"
```

```text
exit code 0
exit code 1
```

**Проверка:** без `-b` ошибка SQL не меняет код возврата, и автоматический скрипт её не заметит.

## Часть 6. Перезапуск

```bash
docker restart mssql-practice >/dev/null
until echo "SELECT COUNT(*) AS orders FROM sales.orders" | q 2>/dev/null | grep -A2 orders; do sleep 2; done
```

```text
orders
------
3
```

## Убрать за собой

```bash
docker rm -f -v mssql-practice
```

```text
mssql-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
