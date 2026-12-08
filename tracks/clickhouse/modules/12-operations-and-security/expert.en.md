---
title: "Operations and security: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Operations and security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Access objects live in two places: configuration files (`users.xml`, read-only from SQL) and an SQL storage on the server disk or in Keeper. `ON CLUSTER` or Keeper storage is needed for users to be the same on all nodes.

Rights are checked during query analysis; a row policy is added as a filter when the table is read. Queries of users with policies cannot use some optimizations such as an instant `count()`.

`BACKUP` copies immutable parts and metadata without stopping writes: each table is captured as of the start, but it is not a consistent snapshot across several tables.

Passwords in query text are masked in the logs:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP USER IF EXISTS demo_masked")
client.command("CREATE USER demo_masked IDENTIFIED BY 'Learn-Pass-2026!'")
client.command("SYSTEM FLUSH LOGS")
logged = client.command("SELECT query FROM system.query_log "
                        "WHERE query LIKE 'CREATE USER demo_masked%' AND type = 'QueryFinish' "
                        "ORDER BY event_time_microseconds DESC LIMIT 1")
print("Learn-Pass" in logged)
client.command("DROP USER demo_masked")
```

```text
False
```

## Reference

### Access objects

| Object | Commands | Purpose |
|---|---|---|
| User | `CREATE/ALTER/DROP USER` | login, address restrictions (`HOST`), expiry (`VALID UNTIL`) |
| Role | `CREATE ROLE`, `GRANT role TO` | a set of rights |
| Rights | `GRANT`, `REVOKE` | `SELECT`, `INSERT`, `ALTER …`, `CREATE …`, `DROP …`, sources (`S3`, `FILE`, `URL`) |
| Row policy | `CREATE ROW POLICY` | a read filter |
| Settings profile | `CREATE SETTINGS PROFILE` | setting values and constraints |
| Quota | `CREATE QUOTA` | consumption over an interval |

Inspect with `SHOW GRANTS FOR …`, `SHOW CREATE USER …` and the tables `system.users`, `system.roles`, `system.grants`, `system.row_policies`, `system.quotas_usage`.

### Readonly modes

| `readonly` | What is allowed |
|---|---|
| 0 | everything the rights allow |
| 1 | reads only; settings cannot be changed |
| 2 | reads only; settings can be changed (except `readonly` itself) |

### Backups

| Form | Meaning |
|---|---|
| `BACKUP TABLE t TO File('x.zip')` | into the allowed directory (`backups.allowed_path`) |
| `… TO Disk('d', 'path')` | to a disk from `backups.allowed_disk` |
| `… TO S3('url', 'key', 'secret')` | to object storage |
| `BACKUP DATABASE db`, `BACKUP ALL` | a bigger scope |
| `TABLE t PARTITIONS '202610'` | single partitions |
| `SETTINGS base_backup = …` | incremental |
| `ASYNC` | in the background, status in `system.backups` |
| `RESTORE TABLE t AS t2 FROM …` | restore under another name |

By default `RESTORE` refuses to write into a non-empty table:

```python
import re
import uuid

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_keep (id UInt32) ENGINE = MergeTree ORDER BY id")
client.command("INSERT INTO demo_keep VALUES (1)")
backup = f"File('keep_{uuid.uuid4().hex}.zip')"
client.command(f"BACKUP TABLE default.demo_keep TO {backup}")

for query in [f"RESTORE TABLE default.demo_keep FROM {backup}",
              f"BACKUP TABLE default.demo_keep TO {backup}"]:
    try:
        client.command(query)
    except Exception as error:
        print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
CANNOT_RESTORE_TABLE
BACKUP_ALREADY_EXISTS
```

## Gotchas

### readonly = 1 breaks clients that send settings

```python
import re

import clickhouse_connect

admin = clickhouse_connect.get_client(host="localhost", port=8123)
PASSWORD = "Learn-Pass-2026!"  # learning server only


def connect(user):
    return clickhouse_connect.get_client(host="localhost", port=8123,
                                         username=user, password=PASSWORD)


def attempt(client, query):
    try:
        print(client.query(query).result_rows)
    except Exception as error:
        print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))


admin.command("CREATE OR REPLACE TABLE demo_sales (id UInt32, region String, card String) "
              "ENGINE = MergeTree ORDER BY id")
admin.command("INSERT INTO demo_sales VALUES (1, 'eu', '4111'), (2, 'us', '4222')")

admin.command("DROP USER IF EXISTS demo_ro")
admin.command(f"CREATE USER demo_ro IDENTIFIED BY '{PASSWORD}' SETTINGS readonly = 1")
admin.command("GRANT SELECT ON default.demo_sales TO demo_ro")

try:
    connect("demo_ro").query("SELECT count() FROM demo_sales", settings={"max_threads": 1})
except Exception as error:
    print(type(error).__name__ + ":", error)
```

```text
ProgrammingError: Setting max_threads is readonly
```

Drivers and BI tools often set settings on their own. `readonly = 2` suits them.

### Column rights and `count()`

```python
import re

import clickhouse_connect

admin = clickhouse_connect.get_client(host="localhost", port=8123)
PASSWORD = "Learn-Pass-2026!"  # learning server only


def connect(user):
    return clickhouse_connect.get_client(host="localhost", port=8123,
                                         username=user, password=PASSWORD)


def attempt(client, query):
    try:
        print(client.query(query).result_rows)
    except Exception as error:
        print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))


admin.command("CREATE OR REPLACE TABLE demo_sales (id UInt32, region String, card String) "
              "ENGINE = MergeTree ORDER BY id")
admin.command("INSERT INTO demo_sales VALUES (1, 'eu', '4111'), (2, 'us', '4222')")

admin.command("DROP USER IF EXISTS demo_analyst")
admin.command("CREATE ROLE OR REPLACE demo_reader")
admin.command("GRANT SELECT(id, region) ON default.demo_sales TO demo_reader")
admin.command(f"CREATE USER demo_analyst IDENTIFIED WITH sha256_password BY '{PASSWORD}'")
admin.command("GRANT demo_reader TO demo_analyst")

analyst = connect("demo_analyst")
attempt(analyst, "SELECT count() FROM demo_sales")
attempt(analyst, "SELECT count() FROM demo_sales WHERE card LIKE '4%'")
```

```text
[(2,)]
ACCESS_DENIED
```

A plain `count()` is allowed while a filter on a hidden column is not: otherwise its values could be guessed from the counts.

### A weak password is accepted

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP USER IF EXISTS demo_weak")
client.command("CREATE USER demo_weak IDENTIFIED BY 'x'")
print(client.command("SELECT count() FROM system.users WHERE name = 'demo_weak'"))
client.command("DROP USER demo_weak")
```

```text
1
```

No complexity requirements are set by default; configure them on the server (`password_complexity`).

### Rights do not follow a rename

```python
import re

import clickhouse_connect

admin = clickhouse_connect.get_client(host="localhost", port=8123)
PASSWORD = "Learn-Pass-2026!"  # learning server only


def connect(user):
    return clickhouse_connect.get_client(host="localhost", port=8123,
                                         username=user, password=PASSWORD)


def attempt(client, query):
    try:
        print(client.query(query).result_rows)
    except Exception as error:
        print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))


admin.command("CREATE OR REPLACE TABLE demo_sales (id UInt32, region String, card String) "
              "ENGINE = MergeTree ORDER BY id")
admin.command("INSERT INTO demo_sales VALUES (1, 'eu', '4111'), (2, 'us', '4222')")

admin.command("DROP USER IF EXISTS demo_analyst")
admin.command("CREATE ROLE OR REPLACE demo_reader")
admin.command("GRANT SELECT(id, region) ON default.demo_sales TO demo_reader")
admin.command(f"CREATE USER demo_analyst IDENTIFIED WITH sha256_password BY '{PASSWORD}'")
admin.command("GRANT demo_reader TO demo_analyst")

admin.command("DROP TABLE IF EXISTS demo_sales_v2")
admin.command("RENAME TABLE demo_sales TO demo_sales_v2")
attempt(connect("demo_analyst"), "SELECT id FROM demo_sales_v2")
admin.command("RENAME TABLE demo_sales_v2 TO demo_sales")
```

```text
ACCESS_DENIED
```

Rights are granted by object name. When renaming or swapping tables, grant them on the new name.

## Trade-offs and alternatives

- Users in `users.xml` suit configuration automation, SQL objects day-to-day management.
- Strict limits protect the server and sometimes cut off a legitimate query.
- Row policies allow one table for all tenants, but a mistake exposes others data; separate databases isolate more reliably.
- LTS brings calm, `stable` new features and frequent upgrades.

## Interview questions

**1. How do you organize rights for a team?**

<details><summary>Answer</summary>

Roles by function (reading, loading, administration), users get roles; rights are described as code.

</details>

**2. How does a settings profile differ from a quota?**

<details><summary>Answer</summary>

A profile applies to every query, a quota counts total consumption over an interval.

</details>

**3. How do you give access to own rows only?**

<details><summary>Answer</summary>

A row policy for a role or a user.

</details>

**4. How do you expose an aggregate without table access?**

<details><summary>Answer</summary>

A view with `SQL SECURITY DEFINER` and `SELECT` granted on it only.

</details>

**5. Why is replication not a backup?**

<details><summary>Answer</summary>

Deletions and corruption are replicated too.

</details>

**6. What is an incremental backup?**

<details><summary>Answer</summary>

A backup storing only what the base one lacks; restoring needs the chain.

</details>

**7. Which metrics matter most?**

<details><summary>Answer</summary>

Free space, part counts, replica lag and read-only state, memory, query errors and duration, stuck mutations.

</details>

**8. How do you upgrade a cluster without downtime?**

<details><summary>Answer</summary>

One replica at a time, checking replication, after testing on a copy and reading the changelog.

</details>

**9. What does the `compatibility` setting do?**

<details><summary>Answer</summary>

It restores the default setting values of the given version.

</details>

**10. What do you check after a restore?**

<details><summary>Answer</summary>

Row counts and control aggregates, presence of views, dictionaries and grants, the application working.

</details>

## Cheat sheet

| I want | How |
|---|---|
| A read role | `CREATE ROLE r; GRANT SELECT ON db.* TO r` |
| A user rights | `SHOW GRANTS FOR u` |
| Own rows only | `CREATE ROW POLICY … USING … TO r` |
| Per-query limits | `CREATE SETTINGS PROFILE` |
| An hourly limit | `CREATE QUOTA` |
| A backup | `BACKUP DATABASE db TO …` |
| Restore | `RESTORE DATABASE db FROM …` |
| Liveness check | `GET /ping` |

## Related materials

- [The principle of least privilege](../../../system-design/modules/15-security-architecture/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: Access control and account management](https://clickhouse.com/docs/operations/access-rights)
- [ClickHouse: GRANT](https://clickhouse.com/docs/sql-reference/statements/grant)
- [ClickHouse: Backup and restore](https://clickhouse.com/docs/operations/backup)
- [ClickHouse: Constraints on settings](https://clickhouse.com/docs/operations/settings/constraints-on-settings)
- [ClickHouse: Upgrading](https://clickhouse.com/docs/operations/update)
