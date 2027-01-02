---
title: "Practicum: Performance and query plans"
lang: en
track: mssql
kind: module
doc: practice
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Practicum: Performance and query plans

🌐 [Русский](practice.ru.md) · **English**

A procedure is fast at times and slow at others: the cause is found in the plan and the statistics, and the culprit through Query Store.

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

Group 1 has fifty thousand rows, the others have one each.

```bash
q <<'EOT'
ALTER DATABASE SCOPED CONFIGURATION SET PARAMETER_SENSITIVE_PLAN_OPTIMIZATION = OFF;
CREATE TABLE t (id int IDENTITY PRIMARY KEY, grp int NOT NULL, pad char(200) NOT NULL DEFAULT 'x');
INSERT t (grp) SELECT IIF(value <= 50000, 1, value) FROM GENERATE_SERIES(1, 60000);
CREATE INDEX ix_grp ON t (grp);
GO
CREATE PROCEDURE by_grp @g int AS SELECT MAX(pad) AS pad FROM t WHERE grp = @g;
EOT
reads() { { echo "SET STATISTICS IO ON;"; cat; } | q | grep -oE "count [0-9]+, logical reads [0-9]+"; }
```

## Part 1. The plan

```bash
q <<'EOT' | grep -oE '(Index|Clustered)[A-Za-z ]*(Seek|Scan)|Nested Loops'
SET SHOWPLAN_TEXT ON;
GO
SELECT MAX(pad) FROM t WHERE grp = 55000;
GO
SELECT MAX(pad) FROM t WHERE grp = 1;
EOT
```

```text
Nested Loops
Index Seek
Clustered Index Seek
Clustered Index Scan
```

**Check:** an index seek is chosen for one row and reading the whole table for fifty thousand. Both decisions are right.

## Part 2. Somebody else's plan

```bash
reads <<< "EXEC by_grp 55000; EXEC by_grp 1;"
q <<< "EXEC sp_recompile 'by_grp'"
reads <<< "EXEC by_grp 1; EXEC by_grp 55000;"
```

```text
count 1, logical reads 5
count 1, logical reads 150090
Object 'by_grp' was successfully marked for recompilation.
count 1, logical reads 1629
count 1, logical reads 1629
```

**Check:** the plan is built for the first value and then used for all. Whoever came first decided the speed of the rest.

## Part 3. The fix

```bash
q <<< "ALTER PROCEDURE by_grp @g int AS SELECT MAX(pad) AS pad FROM t WHERE grp = @g OPTION (RECOMPILE)"
reads <<< "EXEC by_grp 1; EXEC by_grp 55000;"
```

```text
count 1, logical reads 1629
count 1, logical reads 5
```

**Check:** every value has its own plan. The price is a compilation on every call, so this suits rare heavy queries.

## Part 4. Statistics

```bash
q <<'EOT'
ALTER DATABASE shop SET AUTO_UPDATE_STATISTICS OFF;
INSERT t (grp) SELECT 70000 FROM GENERATE_SERIES(1, 20000);
SELECT s.name, p.rows, p.modification_counter FROM sys.stats s CROSS APPLY sys.dm_db_stats_properties(s.object_id, s.stats_id) p WHERE s.name = 'ix_grp';
EOT
guess() { printf 'SET SHOWPLAN_ALL ON;\nGO\nSELECT COUNT(*) FROM t WHERE grp = 70000 OPTION (RECOMPILE);' | q | sed -nE 's/.*Index Seek .*FORWARD NULL ([0-9]+).*/expected rows: \1/p'; }
q <<< "SELECT COUNT(*) AS actual_rows FROM t WHERE grp = 70000"
guess
q <<< "UPDATE STATISTICS t ix_grp WITH FULLSCAN; ALTER DATABASE shop SET AUTO_UPDATE_STATISTICS ON"
guess
```

```text
name rows modification_counter
---- ---- --------------------
ix_grp 60000 20000
actual_rows
-----------
20000
expected rows: 5
expected rows: 20000
```

**Check:** before the update the server expected a few rows instead of twenty thousand, afterwards it was right.

## Part 5. Query Store

```bash
q <<'EOT'
EXEC sp_query_store_flush_db;
SELECT TOP (3) LEFT(t.query_sql_text, 60) AS query, COUNT(DISTINCT p.plan_id) AS plans, SUM(r.count_executions) AS runs, MAX(CAST(r.max_logical_io_reads AS int)) AS max_reads
FROM sys.query_store_query_text t JOIN sys.query_store_query q ON q.query_text_id = t.query_text_id JOIN sys.query_store_plan p ON p.query_id = q.query_id JOIN sys.query_store_runtime_stats r ON r.plan_id = p.plan_id
WHERE t.query_sql_text LIKE '%@g%' AND t.query_sql_text NOT LIKE '%query_store%' GROUP BY t.query_sql_text ORDER BY max_reads DESC;
EOT
```

```text
query plans runs max_reads
----- ----- ---- ---------
(@g int)SELECT MAX(pad) AS pad FROM t WHERE grp = @g 2 4 150090
(@g int)SELECT MAX(pad) AS pad FROM t WHERE grp = @g OPTION  2 2 1629
```

**Check:** one query text has several plans: the first sign of the problem described.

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
