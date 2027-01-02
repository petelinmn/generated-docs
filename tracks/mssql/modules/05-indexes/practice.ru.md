---
title: "Практикум: Индексы"
lang: ru
track: mssql
kind: module
doc: practice
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Практикум: Индексы

🌐 **Русский** · [English](practice.en.md)

Запросы к двумстам тысячам заказов измеряются в прочитанных страницах до и после каждого индекса.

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
CREATE TABLE orders (id int IDENTITY PRIMARY KEY, customer_id int NOT NULL, day date NOT NULL, status varchar(10) NOT NULL, total int NOT NULL, note char(100) NOT NULL DEFAULT 'x');
INSERT orders (customer_id, day, status, total) SELECT value % 2000, DATEADD(day, value % 365, '2026-01-01'), IIF(value % 100 = 0, 'open', 'done'), value % 500 FROM GENERATE_SERIES(1, 200000);
EOT
```

Функция `plan` выполняет запрос и печатает операции плана и число прочитанных страниц.

```bash
plan() { local sql; sql=$(cat); { echo "SET SHOWPLAN_TEXT ON;"; echo GO; echo "$sql"; echo GO; echo "SET SHOWPLAN_TEXT OFF;"; echo GO; } | q | grep -oE '(Index Seek|Index Scan|Clustered Index Seek|Clustered Index Scan|Sort|Nested Loops)\(.*' | sed -E 's/\[shop\]\.\[dbo\]\.//g' | cut -c1-90; { echo "SET STATISTICS IO ON;"; echo "$sql"; } | q | grep -oE "logical reads [0-9]+" | head -1; }
```

## Часть 1. До и после

```bash
plan <<< "SELECT COUNT(*) FROM orders WHERE customer_id = 7"
q <<< "CREATE INDEX ix_customer ON orders (customer_id)"
plan <<< "SELECT COUNT(*) FROM orders WHERE customer_id = 7"
```

```text
Clustered Index Scan(OBJECT:([orders].[PK__orders__3213E83F3B75FF53]), WHERE:([orders].[cu
logical reads 3292
Index Seek(OBJECT:([orders].[ix_customer]), SEEK:([orders].[customer_id]=CONVERT_IMPLICIT(
logical reads 2
```

**Проверка:** вместо всей таблицы прочитано несколько страниц.

## Часть 2. Недостающие столбцы

```bash
plan <<< "SELECT SUM(total) FROM orders WHERE customer_id = 7"
q <<< "CREATE INDEX ix_customer ON orders (customer_id) INCLUDE (total) WITH (DROP_EXISTING = ON)"
plan <<< "SELECT SUM(total) FROM orders WHERE customer_id = 7"
```

```text
Nested Loops(Inner Join, OUTER REFERENCES:([orders].[id], [Expr1008]) WITH UNORDERED PREFE
Index Seek(OBJECT:([orders].[ix_customer]), SEEK:([orders].[customer_id]=(7)) ORDERED FORW
Clustered Index Seek(OBJECT:([orders].[PK__orders__3213E83F3B75FF53]), SEEK:([orders].[id]
logical reads 317
Index Seek(OBJECT:([orders].[ix_customer]), SEEK:([orders].[customer_id]=CONVERT_IMPLICIT(
logical reads 2
```

**Проверка:** без `total` в индексе каждая из ста строк искалась в таблице отдельно (Key Lookup). Покрывающий индекс убрал эти обращения.

## Часть 3. Порядок столбцов

```bash
q <<< "CREATE INDEX ix_day_status ON orders (day, status); CREATE INDEX ix_status_day ON orders (status, day)"
plan <<< "SELECT COUNT(*) FROM orders WITH (INDEX (ix_day_status)) WHERE status = 'open' AND day >= '2026-03-01'"
plan <<< "SELECT COUNT(*) FROM orders WITH (INDEX (ix_status_day)) WHERE status = 'open' AND day >= '2026-03-01'"
```

```text
Index Seek(OBJECT:([orders].[ix_day_status]), SEEK:(([orders].[day], [orders].[status]) >=
logical reads 449
Index Seek(OBJECT:([orders].[ix_status_day]), SEEK:([orders].[status]='open' AND [orders].
logical reads 8
```

**Проверка:** столбец с равенством ставят первым: прочитано в десятки раз меньше страниц.

## Часть 4. Функция над столбцом

```bash
q <<< "CREATE INDEX ix_day ON orders (day)"
plan <<< "SELECT COUNT(*) FROM orders WHERE DATEADD(day, 1, day) = '2026-03-02'"
plan <<< "SELECT COUNT(*) FROM orders WHERE day = '2026-03-01'"
```

```text
Index Scan(OBJECT:([orders].[ix_day]),  WHERE:(dateadd(day,(1),[orders].[day])='2026-03-02
logical reads 335
Index Seek(OBJECT:([orders].[ix_day]), SEEK:([orders].[day]=CONVERT_IMPLICIT(date,[@1],0))
logical reads 3
```

**Проверка:** с функцией индекс прочитан целиком (Scan), без неё — только нужная часть (Seek).

## Часть 5. Индекс для части строк

```bash
q <<'EOT'
CREATE INDEX ix_open ON orders (customer_id) WHERE status = 'open';
SELECT i.name, SUM(p.used_page_count) * 8 AS kb FROM sys.indexes i JOIN sys.dm_db_partition_stats p ON p.object_id = i.object_id AND p.index_id = i.index_id WHERE i.object_id = OBJECT_ID('orders') GROUP BY i.name ORDER BY kb;
EOT
```

```text
name kb
---- --
ix_open 48
ix_day 2840
ix_customer 3848
ix_status_day 4192
ix_day_status 4432
PK__orders__3213E83F3B75FF53 26336
```

## Часть 6. Ненужные индексы

```bash
q <<'EOT'
SELECT i.name, ISNULL(u.user_seeks, 0) AS seeks, ISNULL(u.user_scans, 0) AS scans, ISNULL(u.user_updates, 0) AS updates FROM sys.indexes i LEFT JOIN sys.dm_db_index_usage_stats u ON u.object_id = i.object_id AND u.index_id = i.index_id AND u.database_id = DB_ID() WHERE i.object_id = OBJECT_ID('orders') ORDER BY i.name;
DROP INDEX ix_day_status ON orders;
EOT
```

```text
name seeks scans updates
---- ----- ----- -------
ix_customer 1 0 0
ix_day 1 1 0
ix_day_status 1 0 0
ix_open 0 0 0
ix_status_day 1 0 0
PK__orders__3213E83F3B75FF53 0 1 1
```

Индекс, который только обновляется и не читается, замедляет запись. Счётчики обнуляются при перезапуске, поэтому смотрят их за длительный срок.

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
