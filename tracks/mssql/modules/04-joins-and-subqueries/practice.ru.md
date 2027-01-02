---
title: "Практикум: Соединения и подзапросы"
lang: ru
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

# Практикум: Соединения и подзапросы

🌐 **Русский** · [English](practice.en.md)

Покупатели соединяются с заказами, и видно, как неверное условие теряет строки или удваивает суммы.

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

## Часть 1. Виды соединений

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

## Часть 2. ON или WHERE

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

**Проверка:** условие в `WHERE` убрало покупателей без оплаченных заказов: внешнее соединение стало внутренним.

## Часть 3. Удвоенная сумма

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

**Проверка:** заказ с двумя платежами посчитан дважды. Платежи сначала складывают, затем соединяют.

## Часть 4. Есть ли связанные строки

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

**Проверка:** `NOT IN` ничего не нашёл из-за `NULL` в заказах, `NOT EXISTS` нашёл Carl.

## Часть 5. Последний заказ каждого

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

## Часть 6. Дерево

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

**Проверка:** если в данных появился круг, запрос остановлен на заданной глубине, а не выполняется вечно.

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
