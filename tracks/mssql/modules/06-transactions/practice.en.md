---
title: "Practicum: Transactions and locking"
lang: en
track: mssql
kind: module
doc: practice
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Practicum: Transactions and locking

🌐 [Русский](practice.ru.md) · **English**

A transaction breaks halfway, two sessions get in each other's way, and every situation is fixed.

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
CREATE TABLE acc (id int PRIMARY KEY, sum int NOT NULL CHECK (sum >= 0)); INSERT acc VALUES (1, 100), (2, 0);
EOT
```

## Part 1. An error does not undo a transaction

```bash
q <<'EOT'
BEGIN TRAN;
UPDATE acc SET sum = sum + 500 WHERE id = 2;
UPDATE acc SET sum = sum - 500 WHERE id = 1;
COMMIT;
GO
SELECT * FROM acc;
EOT
```

```text
Msg 547, Level 16, State 1, Server mssql-practice, Line 3
The UPDATE statement conflicted with the CHECK constraint "CK__acc__sum__37A5467C". The conflict occurred in database "shop", table "dbo.acc", column 'sum'.
The statement has been terminated.
id sum
-- ---
1 100
2 500
```

**Check:** taking 500 failed while adding succeeded: money appeared out of nowhere.

## Part 2. The right pattern

```bash
q <<'EOT'
UPDATE acc SET sum = 0 WHERE id = 2;
GO
SET XACT_ABORT ON;
BEGIN TRY
  BEGIN TRAN;
  UPDATE acc SET sum = sum + 500 WHERE id = 2;
  UPDATE acc SET sum = sum - 500 WHERE id = 1;
  COMMIT;
END TRY
BEGIN CATCH
  IF XACT_STATE() <> 0 ROLLBACK;
  SELECT ERROR_NUMBER() AS error, @@TRANCOUNT AS open_trans;
END CATCH;
SELECT * FROM acc;
EOT
```

```text
error open_trans
----- ----------
547 0
id sum
-- ---
1 100
2 0
```

## Part 3. A reader waits for a writer

```bash
q <<< "BEGIN TRAN; UPDATE acc SET sum = 77 WHERE id = 1; WAITFOR DELAY '00:00:08'; ROLLBACK" &
sleep 3
q <<'EOT'
SET LOCK_TIMEOUT 1000;
SELECT sum FROM acc WHERE id = 1;
GO
SELECT resource_type, request_mode FROM sys.dm_tran_locks WHERE resource_type = 'KEY';
SELECT sum AS dirty FROM acc WITH (NOLOCK) WHERE id = 1;
EOT
wait
```

```text
Msg 1222, Level 16, State 51, Server mssql-practice, Line 2
Lock request time out period exceeded.
resource_type request_mode
------------- ------------
KEY X
dirty
-----
77
```

**Check:** a normal read did not wait long enough: the row is held by an exclusive `X` lock. `NOLOCK` read 77, a value that never existed once the rollback happened.

## Part 4. Versions instead of waiting

```bash
DB=master q <<< "ALTER DATABASE shop SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE"
q <<< "BEGIN TRAN; UPDATE acc SET sum = 77 WHERE id = 1; WAITFOR DELAY '00:00:05'; ROLLBACK" &
sleep 2
q <<< "SET LOCK_TIMEOUT 1000; SELECT sum FROM acc WHERE id = 1"
wait
```

```text
sum
---
100
```

**Check:** the read did not wait and returned the last committed value.

## Part 5. A lost update

Two sessions read the balance, think for two seconds and write a new one.

```bash
take() { q <<< "BEGIN TRAN; DECLARE @s int = (SELECT sum FROM acc $1 WHERE id = 1); WAITFOR DELAY '00:00:02'; UPDATE acc SET sum = @s - 10 WHERE id = 1; COMMIT"; }
take & take & wait; q <<< "SELECT sum AS lost_update FROM acc WHERE id = 1"
take "WITH (UPDLOCK)" & take "WITH (UPDLOCK)" & wait; q <<< "SELECT sum AS correct FROM acc WHERE id = 1"
```

```text
lost_update
-----------
90
correct
-------
70
```

**Check:** without a lock one withdrawal was lost: 90 instead of 80. With `UPDLOCK` the second session waited, and both were taken.

## Part 6. A deadlock

```bash
pair() { q <<< "BEGIN TRAN; UPDATE acc SET sum += 1 WHERE id = $1; WAITFOR DELAY '00:00:03'; UPDATE acc SET sum += 1 WHERE id = $2; COMMIT"; }
{ pair 1 2 & pair 2 1 & wait; } | grep -oE 'deadlocked on lock resources.*'
{ pair 1 2 & pair 1 2 & wait; } | wc -l
```

```text
deadlocked on lock resources with another process and has been chosen as the deadlock victim. Rerun the transaction.
0
```

**Check:** in the first case the server chose a victim and cancelled its transaction. With the same order of rows there are no errors.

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
