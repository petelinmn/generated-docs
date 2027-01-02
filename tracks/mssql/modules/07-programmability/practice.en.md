---
title: "Practicum: Procedures, functions and triggers"
lang: en
track: mssql
kind: module
doc: practice
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Practicum: Procedures, functions and triggers

🌐 [Русский](practice.ru.md) · **English**

Creating an order becomes a procedure with error checks, a list of products is passed as a table, and a trigger keeps a log.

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

```bash
q <<'EOT'
CREATE TABLE stock (sku varchar(20) PRIMARY KEY, qty int NOT NULL CHECK (qty >= 0)); INSERT stock VALUES ('mug', 5), ('pen', 100);
CREATE TABLE orders (id int IDENTITY PRIMARY KEY, created datetime2 NOT NULL DEFAULT SYSUTCDATETIME());
CREATE TABLE lines (order_id int REFERENCES orders (id), sku varchar(20), qty int);
CREATE TYPE line_list AS TABLE (sku varchar(20) PRIMARY KEY, qty int NOT NULL);
EOT
```

## Part 1. A procedure

```bash
q <<'EOT'
CREATE PROCEDURE create_order @lines line_list READONLY, @id int OUTPUT AS
BEGIN
  SET NOCOUNT, XACT_ABORT ON;
  BEGIN TRY
    BEGIN TRAN;
    INSERT orders DEFAULT VALUES; SET @id = SCOPE_IDENTITY();
    INSERT lines SELECT @id, sku, qty FROM @lines;
    UPDATE s SET qty = s.qty - l.qty FROM stock s JOIN @lines l ON l.sku = s.sku;
    IF @@ROWCOUNT <> (SELECT COUNT(*) FROM @lines) THROW 50001, 'unknown product', 1;
    COMMIT;
  END TRY
  BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
  END CATCH
END
GO
DECLARE @l line_list, @id int; INSERT @l VALUES ('mug', 2), ('pen', 10);
EXEC create_order @l, @id OUTPUT; SELECT @id AS order_id;
SELECT * FROM stock;
EOT
```

```text
order_id
--------
1
sku qty
--- ---
mug 3
pen 90
```

## Part 2. Errors inside

```bash
q <<'EOT'
DECLARE @l line_list, @id int; INSERT @l VALUES ('mug', 50);
EXEC create_order @l, @id OUTPUT;
GO
DECLARE @l line_list, @id int; INSERT @l VALUES ('desk', 1);
EXEC create_order @l, @id OUTPUT;
GO
SELECT (SELECT COUNT(*) FROM orders) AS orders, (SELECT qty FROM stock WHERE sku = 'mug') AS mugs;
EOT
```

```text
Msg 547, Level 16, State 1, Server mssql-practice, Procedure create_order, Line 8
The UPDATE statement conflicted with the CHECK constraint "CK__stock__qty__37A5467C". The conflict occurred in database "shop", table "dbo.stock", column 'qty'.
Msg 50001, Level 16, State 1, Server mssql-practice, Procedure create_order, Line 9
unknown product
orders mugs
------ ----
1 3
```

**Check:** both errors reached the caller, while the orders and the stock did not change.

## Part 3. A function

```bash
q <<'EOT'
CREATE FUNCTION order_lines (@id int) RETURNS TABLE AS RETURN SELECT sku, qty FROM lines WHERE order_id = @id;
GO
SELECT o.id, l.sku, l.qty FROM orders o CROSS APPLY order_lines(o.id) l;
EOT
```

```text
id sku qty
-- --- ---
1 mug 2
1 pen 10
```

## Part 4. A trigger

```bash
q <<'EOT'
CREATE TABLE stock_log (sku varchar(20), old_qty int, new_qty int);
GO
CREATE TRIGGER tr_stock ON stock AFTER UPDATE AS
BEGIN SET NOCOUNT ON; INSERT stock_log SELECT d.sku, d.qty, i.qty FROM deleted d JOIN inserted i ON i.sku = d.sku; END
GO
UPDATE stock SET qty = qty + 1;
SELECT * FROM stock_log;
EOT
```

```text
sku old_qty new_qty
--- ------- -------
pen 90 91
mug 3 4
```

**Check:** one command changed two rows, and the trigger fired once for both. That is why `inserted` is read as a table.

## Part 5. Dangerous dynamic SQL

```bash
q <<'EOT'
DECLARE @input nvarchar(100) = N'x'' OR 1=1 --', @sql nvarchar(400);
SET @sql = N'SELECT COUNT(*) AS leaked FROM stock WHERE sku = ''' + @input + N'''';
EXEC (@sql);
EXEC sp_executesql N'SELECT COUNT(*) AS safe FROM stock WHERE sku = @s', N'@s nvarchar(100)', @s = @input;
SELECT QUOTENAME(N'orders]; DROP TABLE lines --') AS quoted_name;
EOT
```

```text
leaked
------
2
safe
----
0
quoted_name
-----------
[orders]]; DROP TABLE lines --]
```

**Check:** the glued string returned all products, the parameter none. Table names cannot be passed as parameters; use `QUOTENAME` for them.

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
