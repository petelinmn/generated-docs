---
title: "Practicum: Backups and recovery"
lang: en
track: mssql
kind: module
doc: practice
slug: 12-backups-and-recovery
part: 3
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Practicum: Backups and recovery

🌐 [Русский](practice.ru.md) · **English**

A table is emptied by mistake, and the database goes back to the moment just before it.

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

## Part 1. A full backup

```bash
q <<'EOT'
ALTER DATABASE shop SET RECOVERY FULL;
CREATE TABLE orders (id int PRIMARY KEY, note varchar(30)); INSERT orders VALUES (1, 'before full');
GO
BACKUP DATABASE shop TO DISK = '/var/opt/mssql/data/full.bak' WITH INIT, CHECKSUM, COMPRESSION;
RESTORE VERIFYONLY FROM DISK = '/var/opt/mssql/data/full.bak' WITH CHECKSUM;
EOT
```

```text
BACKUP DATABASE successfully processed 386 pages in 0.956 seconds (3.150 MB/sec).
The backup set on file 1 is valid.
```

## Part 2. A differential backup and the log

```bash
q <<'EOT'
INSERT orders VALUES (2, 'after full');
BACKUP DATABASE shop TO DISK = '/var/opt/mssql/data/diff.bak' WITH DIFFERENTIAL, INIT, CHECKSUM;
INSERT orders VALUES (3, 'after diff');
EOT
sleep 2; WHEN=$(q <<< "SET NOCOUNT ON; SELECT CONVERT(varchar(23), SYSDATETIME(), 126)" | tail -1); sleep 2
q <<< "DELETE FROM orders; SELECT COUNT(*) AS orders FROM orders"      # DANGER: the mistake
q <<< "BACKUP LOG shop TO DISK = '/var/opt/mssql/data/log.trn' WITH INIT, CHECKSUM"
```

```text
BACKUP DATABASE WITH DIFFERENTIAL successfully processed 106 pages in 0.315 seconds (2.616 MB/sec).
orders
------
0
BACKUP LOG successfully processed 11 pages in 0.132 seconds (0.621 MB/sec).
```

The time before the mistake is kept in `WHEN`. In real life it is found in the application logs.

## Part 3. Restoring next to it

```bash
DB=master q <<EOT
RESTORE DATABASE shop_copy FROM DISK = '/var/opt/mssql/data/full.bak' WITH MOVE 'shop' TO '/var/opt/mssql/data/copy.mdf', MOVE 'shop_log' TO '/var/opt/mssql/data/copy.ldf', NORECOVERY;
RESTORE DATABASE shop_copy FROM DISK = '/var/opt/mssql/data/diff.bak' WITH NORECOVERY;
RESTORE LOG shop_copy FROM DISK = '/var/opt/mssql/data/log.trn' WITH STOPAT = '$WHEN', RECOVERY;
EOT
DB=shop_copy q <<< "SELECT * FROM orders"
```

```text
RESTORE DATABASE successfully processed 386 pages in 0.469 seconds (6.421 MB/sec).
RESTORE DATABASE successfully processed 106 pages in 0.339 seconds (2.431 MB/sec).
RESTORE LOG successfully processed 11 pages in 0.445 seconds (0.184 MB/sec).
id note
-- ----
1 before full
2 after full
3 after diff
```

**Check:** all three rows are back, including the one created after the differential backup.

## Part 4. Returning the data

```bash
q <<< "INSERT orders SELECT * FROM shop_copy.dbo.orders; SELECT COUNT(*) AS orders FROM orders"
```

```text
orders
------
3
```

## Part 5. A broken chain

```bash
q <<< "INSERT orders VALUES (4, 'x'); BACKUP LOG shop TO DISK = '/var/opt/mssql/data/log2.trn' WITH INIT; INSERT orders VALUES (5, 'y'); BACKUP LOG shop TO DISK = '/var/opt/mssql/data/log3.trn' WITH INIT" | grep -c processed
DB=master q <<'EOT' | grep -E 'Msg|too recent'
RESTORE DATABASE chain FROM DISK = '/var/opt/mssql/data/full.bak' WITH MOVE 'shop' TO '/var/opt/mssql/data/chain.mdf', MOVE 'shop_log' TO '/var/opt/mssql/data/chain.ldf', NORECOVERY;
RESTORE LOG chain FROM DISK = '/var/opt/mssql/data/log3.trn' WITH RECOVERY;
EOT
```

```text
2
Msg 4305, Level 16, State 1, Server mssql-practice, Line 2
The log in this backup set begins at LSN 42000000064800001, which is too recent to apply to the database. An earlier log backup that includes LSN 42000000042400…
Msg 3013, Level 16, State 1, Server mssql-practice, Line 2
```

**Check:** without the log backup in between the next one is useless: the chain is either unbroken or absent.

## Part 6. The tail of the log

The data file is gone but the log is intact: the latest changes can still be saved.

```bash
q <<< "INSERT orders VALUES (6, 'last minute')"
DB=master q <<< "ALTER DATABASE shop SET OFFLINE WITH ROLLBACK IMMEDIATE"
MSYS_NO_PATHCONV=1 docker exec mssql-practice rm /var/opt/mssql/data/shop.mdf      # DANGER: a simulated disk failure
DB=master q <<'EOT' | grep -vE 'processed|Unable|File activation'
ALTER DATABASE shop SET ONLINE;
GO
BACKUP LOG shop TO DISK = '/var/opt/mssql/data/tail.trn' WITH NO_TRUNCATE, INIT;
RESTORE DATABASE shop FROM DISK = '/var/opt/mssql/data/full.bak' WITH NORECOVERY, REPLACE;
RESTORE LOG shop FROM DISK = '/var/opt/mssql/data/log.trn' WITH NORECOVERY;
RESTORE LOG shop FROM DISK = '/var/opt/mssql/data/log2.trn' WITH NORECOVERY;
RESTORE LOG shop FROM DISK = '/var/opt/mssql/data/log3.trn' WITH NORECOVERY;
RESTORE LOG shop FROM DISK = '/var/opt/mssql/data/tail.trn' WITH RECOVERY;
GO
SELECT id, note FROM shop.dbo.orders WHERE id >= 4;
EOT
```

```text
Msg 5120, Level 16, State 101, Server mssql-practice, Line 1
Msg 5181, Level 16, State 5, Server mssql-practice, Line 1
Could not restart database "shop". Reverting to the previous status.
Msg 5069, Level 16, State 1, Server mssql-practice, Line 1
ALTER DATABASE statement failed.
id note
-- ----
4 x
5 y
6 last minute
```

The first errors are expected: a database with no data file cannot be opened.

**Check:** row 6 was in no regular backup but was saved from the tail of the log.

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
