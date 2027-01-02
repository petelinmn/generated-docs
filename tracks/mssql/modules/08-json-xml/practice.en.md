---
title: "Practicum: JSON and XML"
lang: en
track: mssql
kind: module
doc: practice
slug: 08-json-xml
part: 2
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Practicum: JSON and XML

🌐 [Русский](practice.ru.md) · **English**

An order in JSON is split into tables and assembled back, and the search inside a document is sped up with an index.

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

## Part 1. Reading

```bash
q <<'EOT'
DECLARE @j nvarchar(max) = N'{"id":7,"customer":{"name":"Ann"},"lines":[{"sku":"mug","qty":2},{"sku":"pen","qty":5}]}';
SELECT JSON_VALUE(@j, '$.customer.name') AS name, JSON_VALUE(@j, '$.lines[1].sku') AS second_sku, JSON_QUERY(@j, '$.lines') AS lines;
SELECT JSON_VALUE(@j, '$.lines') AS as_value, JSON_VALUE(@j, '$.Customer.name') AS wrong_case;
SELECT JSON_VALUE(@j, 'strict $.phone') AS strict_mode;
EOT
```

```text
name second_sku lines
---- ---------- -----
Ann pen [{"sku":"mug","qty":2},{"sku":"pen","qty":5}]
as_value wrong_case
-------- ----------
NULL NULL
Msg 13608, Level 16, State 2, Server mssql-practice, Line 4
Property cannot be found on the specified JSON path.
```

**Check:** for an array `JSON_VALUE` gives `NULL` with no error, and so does a name in another letter case. The `strict` mode turns this silence into an error.

## Part 2. From JSON to a table

```bash
q <<'EOT'
CREATE TABLE inbox (id int IDENTITY PRIMARY KEY, doc nvarchar(max) NOT NULL CHECK (ISJSON(doc) = 1));
INSERT inbox (doc) VALUES (N'{"id":7,"lines":[{"sku":"mug","qty":2},{"sku":"pen","qty":5}]}'), (N'{"id":8,"lines":[]}');
SELECT JSON_VALUE(doc, '$.id') AS order_id, l.sku, l.qty FROM inbox OUTER APPLY OPENJSON(doc, '$.lines') WITH (sku varchar(20), qty int) l;
GO
INSERT inbox (doc) VALUES (N'{broken');
EOT
```

```text
order_id sku qty
-------- --- ---
7 mug 2
7 pen 5
8 NULL NULL
Msg 547, Level 16, State 1, Server mssql-practice, Line 1
The INSERT statement conflicted with the CHECK constraint "CK__inbox__doc__37A5467C". The conflict occurred in database "shop", table "dbo.inbox", column 'doc'.
The statement has been terminated.
```

**Check:** the order lines became table rows, and the broken document was refused.

## Part 3. From a table to JSON

```bash
q <<'EOT'
CREATE TABLE customers (id int, name nvarchar(20), phone varchar(20)); CREATE TABLE orders (id int, customer_id int, total int);
INSERT customers VALUES (1, N'Ann', NULL), (2, N'Bob', '555'); INSERT orders VALUES (10, 1, 50), (11, 1, 70);
SELECT c.name, c.phone, (SELECT o.id, o.total FROM orders o WHERE o.customer_id = c.id FOR JSON PATH) AS orders FROM customers c FOR JSON PATH;
SELECT c.name, c.phone FROM customers c FOR JSON PATH, INCLUDE_NULL_VALUES;
EOT
```

```text
JSON_F52E2B61-18A1-11d1-B105-00805F49916B
-----------------------------------------
[{"name":"Ann","orders":[{"id":10,"total":50},{"id":11,"total":70}]},{"name":"Bob","phone":"555"}]
JSON_F52E2B61-18A1-11d1-B105-00805F49916B
-----------------------------------------
[{"name":"Ann","phone":null},{"name":"Bob","phone":"555"}]
```

**Check:** fields with `NULL` disappear from the result by default.

## Part 4. Changing

```bash
q <<'EOT'
DECLARE @j nvarchar(max) = N'{"status":"new","tags":["a"]}';
SET @j = JSON_MODIFY(@j, '$.status', 'paid'); SET @j = JSON_MODIFY(@j, 'append $.tags', 'b'); SET @j = JSON_MODIFY(@j, '$.old', NULL);
SELECT @j AS doc;
SELECT JSON_MODIFY('{}', '$.lines', '[1,2]') AS as_text, JSON_MODIFY('{}', '$.lines', JSON_QUERY('[1,2]')) AS as_json;
EOT
```

```text
doc
---
{"status":"paid","tags":["a","b"]}
as_text as_json
------- -------
{"lines":"[1,2]"} {"lines":[1,2]}
```

**Check:** a string with an array was inserted as escaped text. `JSON_QUERY` tells the server it is JSON.

## Part 5. An index for searching

```bash
q <<'EOT' | grep -oE 'count [0-9]+, logical reads [0-9]+'
INSERT inbox (doc) SELECT N'{"id":' + CAST(value AS nvarchar(10)) + N',"lines":[]}' FROM GENERATE_SERIES(100, 20000);
SET STATISTICS IO ON;
SELECT COUNT(*) AS found FROM inbox WHERE JSON_VALUE(doc, '$.id') = '777';
EOT
q <<'EOT' | grep -oE 'count [0-9]+, logical reads [0-9]+'
ALTER TABLE inbox ADD order_id AS CAST(JSON_VALUE(doc, '$.id') AS int);
CREATE INDEX ix_order ON inbox (order_id);
GO
SET STATISTICS IO ON;
SELECT COUNT(*) AS found FROM inbox WHERE order_id = 777;
EOT
```

```text
count 1, logical reads 155
count 1, logical reads 2
```

**Check:** two pages were read instead of a hundred and fifty.

## Part 6. XML

```bash
q <<'EOT'
DECLARE @x xml = N'<order id="7"><line sku="mug" qty="2"/><line sku="pen" qty="5"/></order>';
SELECT @x.value('(/order/@id)[1]', 'int') AS id, n.value('@sku', 'varchar(20)') AS sku, n.value('@qty', 'int') AS qty FROM @x.nodes('/order/line') t(n);
SELECT id AS '@id', total FROM orders FOR XML PATH('order'), ROOT('orders');
EOT
```

```text
id sku qty
-- --- ---
7 mug 2
7 pen 5
XML_F52E2B61-18A1-11d1-B105-00805F49916B
----------------------------------------
<orders><order id="10"><total>50</total></order><order id="11"><total>70</total></order></orders>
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
