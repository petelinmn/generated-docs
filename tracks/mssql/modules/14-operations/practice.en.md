---
title: "Practicum: Operations"
lang: en
track: mssql
kind: module
doc: practice
slug: 14-operations
part: 3
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Practicum: Operations

🌐 [Русский](practice.ru.md) · **English**

A usual day of an administrator: check the database, find who waits for whom, what loads the server and what is missing.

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
CREATE TABLE orders (id int IDENTITY PRIMARY KEY, customer_id int NOT NULL, pad char(200) NOT NULL DEFAULT 'x');
INSERT orders (customer_id) SELECT value % 1000 FROM GENERATE_SERIES(1, 50000);
EOT
```

## Part 1. Checking the database

```bash
q <<'EOT'
DBCC CHECKDB ('shop') WITH NO_INFOMSGS;
SELECT 'no errors above' AS checkdb;
SELECT recovery_model_desc AS recovery, page_verify_option_desc AS page_verify, is_auto_shrink_on AS auto_shrink FROM sys.databases WHERE name = 'shop';
SELECT name, size * 8 / 1024 AS mb, growth * 8 / 1024 AS growth_mb FROM sys.database_files;
EOT
```

```text
checkdb
-------
no errors above
recovery page_verify auto_shrink
-------- ----------- -----------
FULL CHECKSUM 0
name mb growth_mb
---- -- ---------
shop 72 64
shop_log 72 64
```

Silence from `CHECKDB` means there are no errors.

## Part 2. Who waits for whom

```bash
q <<< "BEGIN TRAN; UPDATE orders SET pad = 'a' WHERE id = 1; WAITFOR DELAY '00:00:08'; ROLLBACK" &
sleep 2; q <<< "UPDATE orders SET pad = 'b' WHERE id = 1" &
sleep 2
q <<'EOT'
SELECT r.wait_type, r.command, LEFT(w.text, 45) AS waiting, LEFT(b.text, 60) AS blocked_by FROM sys.dm_exec_requests r JOIN sys.dm_exec_requests h ON h.session_id = r.blocking_session_id CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) w CROSS APPLY sys.dm_exec_sql_text(h.sql_handle) b;
EOT
wait
```

```text
wait_type command waiting blocked_by
--------- ------- ------- ----------
LCK_M_X UPDATE (@1 varchar(8000),@2 tinyint)UPDATE [orders]  BEGIN TRAN; UPDATE orders SET pad = 'a' WHERE id = 1; WAITFO
```

**Check:** both the waiting query and the one holding the row are seen.

## Part 3. Ending a session

```bash
q <<< "BEGIN TRAN; UPDATE orders SET pad = 'a' WHERE id = 2; WAITFOR DELAY '00:00:30'" > killed.txt 2>&1 &
sleep 2
q <<'EOT'
DECLARE @id int = (SELECT session_id FROM sys.dm_exec_requests WHERE database_id = DB_ID() AND command = 'WAITFOR'), @sql nvarchar(20);
SET @sql = CONCAT('KILL ', @id); EXEC (@sql);
EOT
wait; grep -oE 'session is in the kill state|has been terminated.*|Communication link failure' killed.txt | head -1
q <<< "SELECT COUNT(*) AS changed FROM orders WHERE pad = 'a'"
```

```text
session is in the kill state
changed
-------
0
```

> ⚠️ Verify: `KILL` cancels the transaction, and long work can take just as long to roll back.

## Part 4. The heaviest queries

```bash
for i in 1 2 3; do q <<< "SELECT pad, COUNT(*) AS n FROM orders WHERE customer_id = 7 GROUP BY pad" >/dev/null; done
q <<'EOT'
SELECT TOP (2) s.execution_count AS runs, s.total_logical_reads AS reads, LEFT(t.text, 70) AS query FROM sys.dm_exec_query_stats s CROSS APPLY sys.dm_exec_sql_text(s.sql_handle) t WHERE t.text LIKE '%orders%' AND t.text NOT LIKE '%dm_exec%' AND t.text NOT LIKE '%GENERATE%' ORDER BY s.total_logical_reads DESC;
SELECT d.equality_columns, s.user_seeks FROM sys.dm_db_missing_index_details d JOIN sys.dm_db_missing_index_groups g ON g.index_handle = d.index_handle JOIN sys.dm_db_missing_index_group_stats s ON s.group_handle = g.index_group_handle WHERE d.database_id = DB_ID();
EOT
```

```text
runs reads query
---- ----- -----
3 4074 SELECT pad, COUNT(*) AS n FROM orders WHERE customer_id = 7 GROUP BY p
1 1358 (@1 varchar(8000))SELECT COUNT(*) [changed] FROM [orders] WHERE [pad]=
equality_columns user_seeks
---------------- ----------
[customer_id] 3
```

**Check:** the server suggested an index on `customer_id`. Check a suggestion by hand: the server ignores similar indexes and the cost of writes.

## Part 5. tempdb and the error log

```bash
q <<'EOT'
SELECT SUM(size) * 8 / 1024 AS tempdb_mb, COUNT(*) AS files FROM tempdb.sys.database_files WHERE type_desc = 'ROWS';
SELECT SUM(user_object_reserved_page_count + internal_object_reserved_page_count) * 8 AS used_kb FROM tempdb.sys.dm_db_file_space_usage;
EOT
docker logs mssql-practice 2>&1 | tr -d '\0\r' | grep -oE 'SQL Server is now ready for client connections' | head -1
```

```text
tempdb_mb files
--------- -----
64 8
used_kb
-------
1536
SQL Server is now ready for client connections
```

## Part 6. The log does not grow forever

```bash
q <<'EOT'
ALTER DATABASE shop SET RECOVERY FULL; BACKUP DATABASE shop TO DISK = '/var/opt/mssql/data/s.bak' WITH INIT;
UPDATE orders SET pad = 'z'; UPDATE orders SET pad = 'y';
GO
CHECKPOINT;
SELECT log_reuse_wait_desc AS log_wait FROM sys.databases WHERE name = 'shop';
SELECT CAST(used_log_space_in_percent AS int) AS used_percent FROM sys.dm_db_log_space_usage;
BACKUP LOG shop TO DISK = '/var/opt/mssql/data/s.trn' WITH INIT;
SELECT CAST(used_log_space_in_percent AS int) AS used_percent FROM sys.dm_db_log_space_usage;
EOT
```

```text
BACKUP DATABASE successfully processed 1834 pages in 0.797 seconds (17.972 MB/sec).
log_wait
--------
LOG_BACKUP
used_percent
------------
27
BACKUP LOG successfully processed 1335 pages in 0.112 seconds (93.087 MB/sec).
used_percent
------------
5
```

**Check:** in the full model only a log backup frees the log. `log_reuse_wait_desc` names the reason.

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
