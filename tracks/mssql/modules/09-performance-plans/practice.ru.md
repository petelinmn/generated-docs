---
title: "Практикум: Производительность и планы запросов"
lang: ru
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

# Практикум: Производительность и планы запросов

🌐 **Русский** · [English](practice.en.md)

Процедура то быстрая, то медленная: причина находится в плане и статистике, а виновник — через Query Store.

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

У группы 1 пятьдесят тысяч строк, у остальных по одной.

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

## Часть 1. План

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

**Проверка:** для одной строки выбран поиск по индексу, для пятидесяти тысяч — чтение всей таблицы. Оба решения верны.

## Часть 2. Чужой план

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

**Проверка:** план строится для первого значения и потом используется для всех. Кто пришёл первым, тот и определил скорость остальных.

## Часть 3. Исправление

```bash
q <<< "ALTER PROCEDURE by_grp @g int AS SELECT MAX(pad) AS pad FROM t WHERE grp = @g OPTION (RECOMPILE)"
reads <<< "EXEC by_grp 1; EXEC by_grp 55000;"
```

```text
count 1, logical reads 1629
count 1, logical reads 5
```

**Проверка:** каждому значению свой план. Цена — компиляция при каждом вызове, поэтому приём годится для редких тяжёлых запросов.

## Часть 4. Статистика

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

**Проверка:** до обновления сервер ожидал несколько строк вместо двадцати тысяч, после — угадал.

## Часть 5. Query Store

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

**Проверка:** у одного текста запроса несколько планов: это первый признак описанной проблемы.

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
