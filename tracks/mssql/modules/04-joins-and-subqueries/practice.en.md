---
title: "Practicum: Joins and subqueries"
lang: en
track: mssql
kind: module
doc: practice
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Practicum: Joins and subqueries

🌐 [Русский](practice.ru.md) · **English**

Customers are joined with orders, and it shows how a wrong condition loses rows or doubles sums.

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
CREATE TABLE customers (id int PRIMARY KEY, name nvarchar(20));
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NULL, total int, status varchar(10));
CREATE TABLE payments (id int PRIMARY KEY, order_id int, sum int);
INSERT customers VALUES (1,N'Ann'),(2,N'Bob'),(3,N'Carl');
INSERT orders VALUES (10,1,50,'paid'),(11,1,70,'new'),(12,2,20,'new'),(13,NULL,5,'new');
INSERT payments VALUES (1,10,25),(2,10,25);
EOT
```

## Part 1. Kinds of joins

```bash
q <<'EOT'
SELECT c.name, o.id FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
SELECT c.name, o.id FROM customers c FULL JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
EOT
```

```text
name id
---- --
Ann 10
Ann 11
Bob 12
name id
---- --
NULL 13
Ann 10
Ann 11
Bob 12
Carl NULL
```

## Part 2. ON or WHERE

```bash
q <<'EOT'
SELECT c.name, o.id FROM customers c LEFT JOIN orders o ON o.customer_id = c.id AND o.status = 'paid' ORDER BY c.id;
SELECT c.name, o.id FROM customers c LEFT JOIN orders o ON o.customer_id = c.id WHERE o.status = 'paid';
EOT
```

```text
name id
---- --
Ann 10
Bob NULL
Carl NULL
name id
---- --
Ann 10
```

**Check:** the condition in `WHERE` removed customers with no paid orders: the outer join became an inner one.

## Part 3. A doubled sum

```bash
q <<'EOT'
SELECT SUM(o.total) AS wrong FROM orders o LEFT JOIN payments p ON p.order_id = o.id WHERE o.customer_id = 1;
SELECT SUM(o.total) AS right_total, SUM(p.paid) AS paid FROM orders o LEFT JOIN (SELECT order_id, SUM(sum) AS paid FROM payments GROUP BY order_id) p ON p.order_id = o.id WHERE o.customer_id = 1;
EOT
```

```text
wrong
-----
170
right_total paid
----------- ----
120 50
```

**Check:** the order with two payments was counted twice. Sum the payments first, then join.

## Part 4. Are there related rows

```bash
q <<'EOT'
SELECT name FROM customers c WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders);
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
EOT
```

```text
name
----
Ann
Bob
name
----
name
----
Carl
```

**Check:** `NOT IN` found nothing because of a `NULL` in orders, `NOT EXISTS` found Carl.

## Part 5. The last order of each

```bash
q <<'EOT'
SELECT c.name, x.id, x.total FROM customers c OUTER APPLY (SELECT TOP (1) id, total FROM orders o WHERE o.customer_id = c.id ORDER BY o.id DESC) x;
EOT
```

```text
name id total
---- -- -----
Ann 11 70
Bob 12 20
Carl NULL NULL
```

## Part 6. A tree

```bash
q <<'EOT'
CREATE TABLE staff (id int PRIMARY KEY, name nvarchar(20), boss int); INSERT staff VALUES (1,N'Eve',NULL),(2,N'Max',1),(3,N'Ida',2),(4,N'Leo',2);
WITH t AS (SELECT id, CAST(name AS nvarchar(200)) AS path, 0 AS lvl FROM staff WHERE boss IS NULL UNION ALL SELECT s.id, CAST(t.path + N' > ' + s.name AS nvarchar(200)), lvl + 1 FROM staff s JOIN t ON s.boss = t.id) SELECT lvl, path FROM t ORDER BY path;
GO
UPDATE staff SET boss = 3 WHERE id = 2;
WITH t AS (SELECT id, 0 AS lvl FROM staff WHERE id = 2 UNION ALL SELECT s.id, lvl + 1 FROM staff s JOIN t ON s.boss = t.id) SELECT MAX(lvl) AS lvl FROM t OPTION (MAXRECURSION 50);
EOT
```

```text
lvl path
--- ----
0 Eve
1 Eve > Max
2 Eve > Max > Ida
2 Eve > Max > Leo
Msg 530, Level 16, State 1, Server mssql-practice, Line 2
The statement terminated. The maximum recursion 50 has been exhausted before statement completion.
```

**Check:** when the data has a loop, the query is stopped at the given depth instead of running forever.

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
