---
title: "Практикум: Эксплуатация"
lang: ru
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

# Практикум: Эксплуатация

🌐 **Русский** · [English](practice.en.md)

Обычный день администратора: проверить базу, найти, кто кого ждёт, что загружает сервер и чего не хватает.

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
CREATE TABLE orders (id int IDENTITY PRIMARY KEY, customer_id int NOT NULL, pad char(200) NOT NULL DEFAULT 'x');
INSERT orders (customer_id) SELECT value % 1000 FROM GENERATE_SERIES(1, 50000);
EOT
```

## Часть 1. Проверка базы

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

Молчание `CHECKDB` значит, что ошибок нет.

## Часть 2. Кто кого ждёт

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

**Проверка:** видны и ожидающий запрос, и тот, что держит строку.

## Часть 3. Завершить сеанс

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

> ⚠️ Проверить: `KILL` отменяет транзакцию, и долгая работа может так же долго откатываться.

## Часть 4. Самые тяжёлые запросы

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

**Проверка:** сервер подсказал индекс по `customer_id`. Подсказку проверяют вручную: сервер не учитывает похожие индексы и цену записи.

## Часть 5. tempdb и журнал ошибок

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

## Часть 6. Журнал не растёт бесконечно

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

**Проверка:** в полной модели журнал освобождает только его копия. `log_reuse_wait_desc` называет причину.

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
