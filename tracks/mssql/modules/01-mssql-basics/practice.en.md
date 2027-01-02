---
title: "Practicum: SQL Server basics"
lang: en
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

# Practicum: SQL Server basics

🌐 [Русский](practice.ru.md) · **English**

The server starts in a container, a database, a schema and a table are created, and then batches, variables and script errors are examined.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker, a bash terminal (Git Bash on Windows) and about 2 GB of memory are needed. `ACCEPT_EULA=Y` means you accept the Microsoft licence; the Developer edition is for development only. The `q` function runs SQL in the `shop` database through `sqlcmd`.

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

## Part 1. A schema and a table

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

## Part 2. Batches and GO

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

**Check:** a variable lives until `GO`, and `GO 3` repeated the batch three times. `GO` is understood by the client, not by the server.

## Part 3. Numbers after a rollback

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

**Check:** there is no number 3: a rollback does not return the counter. Gaps in `IDENTITY` are normal.

## Part 4. Unicode and letter case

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

**Check:** without `N` the Russian letters became question marks. Letter case and trailing spaces were ignored in the comparison.

## Part 5. A script exit code

```bash
run() { MSYS_NO_PATHCONV=1 docker exec mssql-practice /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$PW" -d shop "$@" >/dev/null; echo "exit code $?"; }
run -Q "SELECT 1/0"
run -b -Q "SELECT 1/0"
```

```text
exit code 0
exit code 1
```

**Check:** without `-b` an SQL error does not change the exit code, and an automated script will not notice it.

## Part 6. A restart

```bash
docker restart mssql-practice >/dev/null
until echo "SELECT COUNT(*) AS orders FROM sales.orders" | q 2>/dev/null | grep -A2 orders; do sleep 2; done
```

```text
orders
------
3
```

## Cleaning up

```bash
docker rm -f -v mssql-practice
```

```text
mssql-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
