---
title: "Data Guard: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Data Guard: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What is prepared on the primary

```sql
SELECT log_mode, force_logging FROM v$database;
SELECT name, value FROM v$parameter
WHERE name IN ('db_unique_name', 'log_archive_config', 'log_archive_dest_2', 'standby_file_management')
ORDER BY name;
```

```text
LOG_MODE     FORCE_LOGGING
------------ ---------------------------------------
ARCHIVELOG   YES

NAME                                          VALUE
--------------------------------------------- --------------------
db_unique_name                                FREE
log_archive_config
log_archive_dest_2
standby_file_management                       MANUAL
```

`ARCHIVELOG` and `FORCE LOGGING`, unique `db_unique_name`, a redo destination (`log_archive_dest_2`), standby redo logs and a password file are needed.

```sql
SELECT dest_name, status, target FROM v$archive_dest WHERE dest_id <= 2;
```

```text
DEST_NAME
---------------------------------------------------------------------------------------------------------------------------------------
STATUS     TARGET
---------- ----------------
LOG_ARCHIVE_DEST_1
VALID      PRIMARY

LOG_ARCHIVE_DEST_2
INACTIVE   PRIMARY
```

## Protection modes

| Mode | Commit waits for standby | Loss on failure | If the standby is unavailable |
|---|---|---|---|
| Maximum Performance | no | the last transactions may be lost | work goes on |
| Maximum Availability | yes, synchronously | usually none | temporarily asynchronous |
| Maximum Protection | yes | none | the primary stops |

## Switching with the broker

```text
dgmgrl sys@primary
DGMGRL> SHOW CONFIGURATION;
DGMGRL> VALIDATE DATABASE standby_db;
DGMGRL> SWITCHOVER TO standby_db;
DGMGRL> FAILOVER TO standby_db;
```

## Common mistakes

- The switch was never rehearsed.
- The application connects by host name, not by a role service.
- Apply lag is not watched.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Data Guard Concepts and Administration](https://docs.oracle.com/en/database/oracle/oracle-database/26/sbydb/index.html)
- [Data Guard Broker](https://docs.oracle.com/en/database/oracle/oracle-database/26/dgbkr/index.html)
