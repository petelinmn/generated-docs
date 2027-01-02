---
title: "Практикум: Секционирование"
lang: ru
track: mssql
kind: module
doc: practice
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Практикум: Секционирование

🌐 **Русский** · [English](practice.en.md)

События делятся по месяцам, старый месяц убирается мгновенно, новый добавляется заранее.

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

## Часть 1. Секции

```bash
q <<'EOT'
CREATE PARTITION FUNCTION pf_month (date) AS RANGE RIGHT FOR VALUES ('2026-01-01', '2026-02-01', '2026-03-01');
CREATE PARTITION SCHEME ps_month AS PARTITION pf_month ALL TO ([PRIMARY]);
CREATE TABLE events (id int NOT NULL, day date NOT NULL, v int NOT NULL, CONSTRAINT pk_events PRIMARY KEY (day, id)) ON ps_month (day);
INSERT events SELECT value, DATEADD(day, value % 90, '2026-01-01'), value FROM GENERATE_SERIES(1, 90000);
EOT
parts() { q <<< "SELECT p.partition_number AS part, CAST(r.value AS date) AS from_day, p.rows FROM sys.partitions p LEFT JOIN sys.partition_range_values r ON r.boundary_id = p.partition_number - 1 AND r.function_id = (SELECT function_id FROM sys.partition_functions WHERE name = 'pf_month') WHERE p.object_id = OBJECT_ID('events') AND p.index_id = 1 ORDER BY 1"; }
parts
```

```text
Partition scheme 'ps_month' has been created successfully. 'PRIMARY' is marked as the next used filegroup in partition scheme 'ps_month'.
part from_day rows
---- -------- ----
1 NULL 0
2 2026-01-01 31000
3 2026-02-01 28000
4 2026-03-01 31000
```

## Часть 2. Читать нужное

```bash
reads() { { echo "SET STATISTICS IO ON;"; cat; } | q | grep -oE "Scan count [0-9]+, logical reads [0-9]+"; }
reads <<< "SELECT MAX(v) FROM events WHERE day >= '2026-02-01' AND day < '2026-03-01' OPTION (MAXDOP 1)"
reads <<< "SELECT MAX(v) FROM events WHERE v > 0 OPTION (MAXDOP 1)"
```

```text
Scan count 1, logical reads 72
Scan count 4, logical reads 230
```

**Проверка:** с условием по дате прочитана одна секция, без него — все.

## Часть 3. Убрать старый месяц

```bash
q <<'EOT'
CREATE TABLE archive (id int NOT NULL, day date NOT NULL, v int NOT NULL, CONSTRAINT pk_archive PRIMARY KEY (day, id));
ALTER TABLE events SWITCH PARTITION 2 TO archive;
SELECT (SELECT COUNT(*) FROM archive) AS archive, (SELECT COUNT(*) FROM events) AS events;
EOT
```

```text
archive events
------- ------
31000 59000
```

**Проверка:** 31 тысяча строк переехала без копирования: изменились только записи в каталоге.

## Часть 4. Когда SWITCH откажет

```bash
q <<'EOT'
CREATE INDEX ix_v ON events (v) ON [PRIMARY];
GO
CREATE TABLE archive2 (id int NOT NULL, day date NOT NULL, v int NOT NULL, CONSTRAINT pk_archive2 PRIMARY KEY (day, id));
ALTER TABLE events SWITCH PARTITION 3 TO archive2;
GO
CREATE INDEX ix_v ON events (v) WITH (DROP_EXISTING = ON) ON ps_month (day);
CREATE INDEX ix_v ON archive2 (v);
ALTER TABLE events SWITCH PARTITION 3 TO archive2;
SELECT COUNT(*) AS archive2 FROM archive2;
EOT
```

```text
Msg 7733, Level 16, State 4, Server mssql-practice, Line 2
'ALTER TABLE SWITCH' statement failed. The table 'shop.dbo.events' is partitioned while index 'ix_v' is not partitioned.
archive2
--------
28000
```

**Проверка:** индекс вне схемы секций помешал переносу. После выравнивания индекса он прошёл.

## Часть 5. Добавить новый месяц

```bash
q <<'EOT'
ALTER PARTITION SCHEME ps_month NEXT USED [PRIMARY];
ALTER PARTITION FUNCTION pf_month() SPLIT RANGE ('2026-04-01');
ALTER PARTITION FUNCTION pf_month() MERGE RANGE ('2026-01-01');
INSERT events VALUES (1, '2026-04-05', 1);
EOT
parts
```

```text
part from_day rows
---- -------- ----
1 NULL 0
2 2026-02-01 0
3 2026-03-01 31000
4 2026-04-01 1
```

Новую границу добавляют, пока последняя секция пуста: тогда разделение ничего не переносит.

## Часть 6. Очистить секцию

```bash
q <<< "TRUNCATE TABLE events WITH (PARTITIONS (3)); SELECT COUNT(*) AS events FROM events"      # DANGER: removes the whole month
```

```text
events
------
1
```

## Часть 7. Уникальность

```bash
q <<< "CREATE UNIQUE INDEX ux_id ON events (id) ON ps_month (day)"
```

```text
Msg 1908, Level 16, State 1, Server mssql-practice, Line 1
Column 'day' is partitioning column of the index 'ux_id'. Partition columns for a unique index must be a subset of the index key.
```

**Проверка:** уникальный индекс обязан содержать столбец секционирования: в каждой секции проверка своя.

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
