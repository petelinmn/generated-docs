---
title: "Практикум: Запросы T-SQL"
lang: ru
track: mssql
kind: module
doc: practice
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Практикум: Запросы T-SQL

🌐 **Русский** · [English](practice.en.md)

Отчёты по заказам пишутся от простого фильтра до оконных функций, с остановками на `NULL`.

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
CREATE TABLE orders (id int PRIMARY KEY, customer nvarchar(20), city nvarchar(20), day date, total decimal(10,2));
INSERT orders VALUES (1,N'Ann',N'Riga','2026-01-05',50),(2,N'Bob',N'Oslo','2026-01-20',20),(3,N'Ann',N'Riga','2026-02-03',200),(4,N'Carl',NULL,'2026-02-10',20),(5,N'Bob',N'Oslo','2026-03-01',90);
EOT
```

## Часть 1. Порядок и страницы

```bash
q <<'EOT'
SELECT TOP (2) WITH TIES id, total FROM orders ORDER BY total;
SELECT id, total FROM orders ORDER BY total DESC, id OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
EOT
```

```text
id total
-- -----
2 20.00
4 20.00
id total
-- -----
1 50.00
2 20.00
```

## Часть 2. NULL

```bash
q <<'EOT'
SELECT COUNT(*) AS not_riga FROM orders WHERE city <> N'Riga';
SELECT COUNT(*) AS not_riga FROM orders WHERE city IS DISTINCT FROM N'Riga';
SELECT COUNT(*) AS rows_all, COUNT(city) AS with_city FROM orders;
SELECT COUNT(*) AS not_in FROM orders WHERE city NOT IN (SELECT city FROM orders WHERE id IN (1, 4));
EOT
```

```text
not_riga
--------
2
not_riga
--------
3
rows_all with_city
-------- ---------
5 4
not_in
------
0
```

**Проверка:** условие `<>` потеряло строку без города. `NOT IN` со списком, где есть `NULL`, не вернул ничего.

## Часть 3. Группировка

```bash
q <<'EOT'
SELECT ISNULL(city, N'(none)') AS city, COUNT(*) AS n, SUM(total) AS total FROM orders GROUP BY city HAVING SUM(total) > 20 ORDER BY total DESC;
SELECT DATETRUNC(month, day) AS month, SUM(total) AS total FROM orders GROUP BY DATETRUNC(month, day) ORDER BY month;
SELECT CASE WHEN GROUPING(city) = 1 THEN N'ALL' ELSE ISNULL(city, N'(none)') END AS city, SUM(total) AS total FROM orders GROUP BY ROLLUP (city);
EOT
```

```text
city n total
---- - -----
Riga 2 250.00
Oslo 2 110.00
month total
----- -----
2026-01-01 70.00
2026-02-01 220.00
2026-03-01 90.00
city total
---- -----
(none) 20.00
Oslo 110.00
Riga 250.00
ALL 380.00
```

## Часть 4. Оконные функции

```bash
q <<'EOT'
SELECT id, customer, total, SUM(total) OVER (ORDER BY day, id) AS running, LAG(total) OVER (PARTITION BY customer ORDER BY day) AS previous FROM orders ORDER BY id;
WITH r AS (SELECT *, ROW_NUMBER() OVER (PARTITION BY customer ORDER BY day DESC) AS n FROM orders) SELECT customer, day, total FROM r WHERE n = 1;
EOT
```

```text
id customer total running previous
-- -------- ----- ------- --------
1 Ann 50.00 50.00 NULL
2 Bob 20.00 70.00 NULL
3 Ann 200.00 270.00 50.00
4 Carl 20.00 290.00 NULL
5 Bob 90.00 380.00 20.00
customer day total
-------- --- -----
Ann 2026-02-03 200.00
Bob 2026-03-01 90.00
Carl 2026-02-10 20.00
```

**Проверка:** второй запрос вернул последний заказ каждого покупателя.

## Часть 5. ROWS и RANGE

```bash
q <<'EOT'
SELECT id, total, SUM(total) OVER (ORDER BY total) AS default_range, SUM(total) OVER (ORDER BY total ROWS UNBOUNDED PRECEDING) AS by_rows FROM orders WHERE total <= 50;
EOT
```

```text
id total default_range by_rows
-- ----- ------------- -------
2 20.00 40.00 20.00
4 20.00 40.00 40.00
1 50.00 90.00 90.00
```

**Проверка:** по умолчанию одинаковые суммы складываются вместе: у обеих строк с 20 сразу 40.

## Часть 6. Строки и множества

```bash
q <<'EOT'
SELECT city, STRING_AGG(customer, N', ') WITHIN GROUP (ORDER BY id) AS who FROM orders WHERE city IS NOT NULL GROUP BY city;
SELECT customer FROM orders WHERE city = N'Riga' EXCEPT SELECT customer FROM orders WHERE total < 30;
SELECT value FROM STRING_SPLIT('a,b,c', ',', 1) WHERE ordinal = 2;
EOT
```

```text
city who
---- ---
Oslo Bob, Bob
Riga Ann, Ann
customer
--------
Ann
value
-----
b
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
