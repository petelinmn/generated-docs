---
title: "Practicum: Data modeling and DDL"
lang: en
track: mssql
kind: module
doc: practice
slug: 03-data-modeling-ddl
part: 1
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Practicum: Data modeling and DDL

🌐 [Русский](practice.ru.md) · **English**

Tables get types and constraints, and every constraint is tested with bad data.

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

## Part 1. Constraints

```bash
q <<'EOT'
CREATE TABLE customers (id int IDENTITY PRIMARY KEY, email nvarchar(100) NULL CONSTRAINT uq_email UNIQUE);
CREATE TABLE orders (id int IDENTITY PRIMARY KEY, customer_id int NOT NULL CONSTRAINT fk_customer REFERENCES customers (id),
  total decimal(10,2) NOT NULL CONSTRAINT ck_total CHECK (total >= 0), status varchar(10) NOT NULL CONSTRAINT df_status DEFAULT 'new');
INSERT customers (email) VALUES (N'ann@example.com');
INSERT orders (customer_id, total) VALUES (1, 50);
GO
INSERT orders (customer_id, total) VALUES (99, 1);
GO
INSERT orders (customer_id, total) VALUES (1, -5);
GO
DELETE customers WHERE id = 1;
GO
SELECT id, total, status FROM orders;
EOT
```

```text
Msg 547, Level 16, State 1, Server mssql-practice, Line 1
The INSERT statement conflicted with the FOREIGN KEY constraint "fk_customer". The conflict occurred in database "shop", table "dbo.customers", column 'id'.
The statement has been terminated.
Msg 547, Level 16, State 1, Server mssql-practice, Line 1
The INSERT statement conflicted with the CHECK constraint "ck_total". The conflict occurred in database "shop", table "dbo.orders", column 'total'.
The statement has been terminated.
Msg 547, Level 16, State 1, Server mssql-practice, Line 1
The DELETE statement conflicted with the REFERENCE constraint "fk_customer". The conflict occurred in database "shop", table "dbo.orders", column 'customer_id'.
The statement has been terminated.
id total status
-- ----- ------
1 50.00 new
```

**Check:** every bad row was refused, and the error names the constraint.

## Part 2. Uniqueness and NULL

```bash
q <<'EOT'
INSERT customers (email) VALUES (NULL);
GO
INSERT customers (email) VALUES (NULL);
GO
ALTER TABLE customers DROP CONSTRAINT uq_email;
CREATE UNIQUE INDEX ux_email ON customers (email) WHERE email IS NOT NULL;
INSERT customers (email) VALUES (NULL), (NULL);
SELECT COUNT(*) AS without_email FROM customers WHERE email IS NULL;
EOT
```

```text
Msg 2627, Level 14, State 1, Server mssql-practice, Line 1
Violation of UNIQUE KEY constraint 'uq_email'. Cannot insert duplicate key in object 'dbo.customers'. The duplicate key value is (<NULL>).
The statement has been terminated.
without_email
-------------
3
```

**Check:** `UNIQUE` lets through only one `NULL`. A filtered index lifts this limit.

## Part 3. Precision

```bash
q <<'EOT'
DECLARE @f float = 0; DECLARE @d decimal(10,2) = 0; DECLARE @i int = 0;
WHILE @i < 10 BEGIN SET @f += 0.1; SET @d += 0.1; SET @i += 1; END;
SELECT CASE WHEN @f = 1 THEN 'equal' ELSE 'not equal' END AS float_sum, CASE WHEN @d = 1 THEN 'equal' ELSE 'not equal' END AS decimal_sum;
SELECT 5 / 2 AS int_division, 5 / 2.0 AS decimal_division;
SELECT CAST('2026-01-01 10:00:00.999' AS datetime) AS old_datetime, CAST('2026-01-01 10:00:00.999' AS datetime2(3)) AS datetime2;
EOT
```

```text
float_sum decimal_sum
--------- -----------
not equal equal
int_division decimal_division
------------ ----------------
2 2.500000
old_datetime datetime2
------------ ---------
2026-01-01 10:00:01.000 2026-01-01 10:00:00.999
```

**Check:** `float` does not suit money, integer division drops the fraction, and the old `datetime` rounds milliseconds.

## Part 4. A computed column

```bash
q <<'EOT'
ALTER TABLE orders ADD vat AS CAST(total * 0.21 AS decimal(10,2)) PERSISTED;
GO
SELECT id, total, vat FROM orders;
GO
UPDATE orders SET vat = 1;
EOT
```

```text
id total vat
-- ----- ---
1 50.00 10.50
Msg 271, Level 16, State 1, Server mssql-practice, Line 1
The column "vat" cannot be modified because it is either a computed column or is the result of a UNION operator.
```

## Part 5. A constraint over old data

```bash
q <<'EOT'
CREATE TABLE old (id int, qty int); INSERT old VALUES (1, 5), (2, -1);
GO
ALTER TABLE old ADD CONSTRAINT ck_qty CHECK (qty >= 0);
GO
ALTER TABLE old WITH NOCHECK ADD CONSTRAINT ck_qty CHECK (qty >= 0);
SELECT name, is_not_trusted FROM sys.check_constraints WHERE name = 'ck_qty';
UPDATE old SET qty = 0 WHERE qty < 0;
ALTER TABLE old WITH CHECK CHECK CONSTRAINT ck_qty;
SELECT name, is_not_trusted FROM sys.check_constraints WHERE name = 'ck_qty';
EOT
```

```text
Msg 547, Level 16, State 1, Server mssql-practice, Line 1
The ALTER TABLE statement conflicted with the CHECK constraint "ck_qty". The conflict occurred in database "shop", table "dbo.old", column 'qty'.
name is_not_trusted
---- --------------
ck_qty 1
name is_not_trusted
---- --------------
ck_qty 0
```

**Check:** `WITH NOCHECK` let the bad row through, and the server does not trust such a constraint. After fixing the data the trust is back.

## Part 6. DDL in a transaction

```bash
q <<'EOT'
BEGIN TRAN; ALTER TABLE orders ADD note nvarchar(50); DROP TABLE old; ROLLBACK;
SELECT COL_LENGTH('orders', 'note') AS note_column, OBJECT_ID('old') - OBJECT_ID('old') AS old_exists;
EOT
```

```text
note_column old_exists
----------- ----------
NULL 0
```

**Check:** the rollback undid both the new column and the table removal.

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
