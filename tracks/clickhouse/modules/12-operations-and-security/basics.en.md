---
title: "Operations and security: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-24
---

# Operations and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ClickHouse basics](../01-clickhouse-basics/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 11](../11-replication-and-sharding/basics.en.md) the server became a cluster and the question arose of who may do what with it. By the end of the module the reader can:

- create users and roles and grant privileges down to columns;
- limit visible rows with policies and the load with settings profiles;
- make and check backups with `BACKUP` and `RESTORE`.

## The model: privileges on the role, limits on the profile

A **user** logs in to the server with a password; a **role** is a named set of privileges; a user is given roles and not privileges one by one. The analogy is a pass and a job title: privileges go to the title and an employee is moved onto it. Besides privileges there are three kinds of limits. A **row policy** adds a condition to the user's queries. A **settings profile** sets query limits (for example `max_rows_to_read`) and may forbid changing them (`CONST`). A **backup** is a snapshot of tables put in storage that is separate from the server.

```mermaid
flowchart LR
  U["user eu_analyst"] --> R["role reader: SELECT(id, region, amount)"]
  U --> P["row policy: region = 'eu'"]
  U --> S["settings profile: max_rows_to_read = 10"]
  R --> T["table sales"]
  P --> T
```

## Preparation

A ClickHouse 26.8 server with SQL-driven access management enabled (it is for `default` in the official Docker image) and `clickhouse-client` are needed. The password in the examples is for learning; on a working server it is not published.

## Users, roles and grants

Access is managed with SQL if the administrator has `access_management` enabled (it is for `default` in the official Docker image). The pattern: a role gets rights, a user gets the role.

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
attempt(analyst, "SELECT id, region FROM demo_sales ORDER BY id")
attempt(analyst, "SELECT * FROM demo_sales")
attempt(analyst, "DROP TABLE demo_sales")
```

```text
[(1, 'eu'), (2, 'us')]
ACCESS_DENIED
ACCESS_DENIED
```

The analyst reads two columns; `SELECT *` and `DROP` are refused. Rights are granted on a database, a table or single columns.

## Where passwords live

Passwords are stored as hashes (`sha256_password`, `bcrypt_password`) or checked by an external system (LDAP, Kerberos, certificates). A `default` user without a password reachable over the network is an open door: set a password or forbid network access. Note that ports 8123 and 9000 carry data unencrypted; from outside use 8443 and 9440 with TLS.

## A first backup

`BACKUP` and `RESTORE` are built-in commands. The simplest destination is a file in the server backup directory; the name of an existing backup cannot be reused, so it is unique here.

```python
import uuid

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_notes (id UInt32) ENGINE = MergeTree ORDER BY id")
client.command("INSERT INTO demo_notes VALUES (1), (2), (3)")

backup = f"File('notes_{uuid.uuid4().hex}.zip')"
client.command(f"BACKUP TABLE default.demo_notes TO {backup}")

client.command("DROP TABLE demo_notes SYNC")
client.command(f"RESTORE TABLE default.demo_notes FROM {backup}")
print(client.command("SELECT count() FROM demo_notes"))
```

```text
3
```

A backup on the same disks protects only against human mistakes. A real backup goes to other storage, for example `TO S3(…)`.

## Beginner mistakes

- Giving an application `GRANT ALL ON *.*`.
- Leaving `default` without a password on a network interface.
- Keeping backups on the same server.
- Never testing a restore.

## A scenario: an analyst who sees only their own region

The table `sales` holds sales by region and card numbers. The administrator (`admin>`) creates the role `reader` with the right to read only three columns, the user `eu_analyst`, a row policy letting through the region `eu` and a settings profile with a read limit. Then the user tries queries and the administrator makes a backup and restores the table. The password is replaced by `<password>` in the output.

```text
admin> CREATE TABLE sales (id UInt32, region LowCardinality(String), amount UInt32, card String) ENGINE = MergeTree ORDER BY id;

admin> INSERT INTO sales VALUES (1, 'eu', 10, '4111'), (2, 'eu', 20, '4222'), (3, 'us', 30, '4333'), (4, 'asia', 40, '4444');

admin> CREATE ROLE reader;

admin> GRANT SELECT(id, region, amount) ON learn12.sales TO reader;

admin> CREATE USER eu_analyst IDENTIFIED WITH sha256_password BY 'Learn-Pass-2026!';

admin> GRANT reader TO eu_analyst;

admin> CREATE ROW POLICY eu_only ON learn12.sales FOR SELECT USING region = 'eu' TO eu_analyst;

admin> CREATE SETTINGS PROFILE p_small SETTINGS max_rows_to_read = 10 CONST TO eu_analyst;

admin> SHOW GRANTS FOR eu_analyst;
   ┌─GRANTS FOR eu_analyst──────┐
1. │ GRANT reader TO eu_analyst │
   └────────────────────────────┘

eu_analyst> SELECT region, sum(amount) AS total FROM sales GROUP BY region;
   ┌─region─┬─total─┐
1. │ eu     │    30 │
   └────────┴───────┘

eu_analyst> SELECT card FROM sales;
Code: 497. DB::Exception: eu_analyst: Not enough privileges. To execute this query, it's necessary to have the grant SELECT ON learn12.sales. (ACCESS_DENIED)

eu_analyst> DROP TABLE sales;
Code: 497. DB::Exception: eu_analyst: Not enough privileges. To execute this query, it's necessary to have the grant DROP TABLE ON learn12.sales. (ACCESS_DENIED)

eu_analyst> SELECT count() FROM numbers(1000000);
Code: 158. DB::Exception: Limit for rows (controlled by 'max_rows_to_read' setting) exceeded, max rows: 10.00, current rows: 1.00 million. (TOO_MANY_ROWS)

admin> BACKUP TABLE learn12.sales TO File('sales_demo.zip');
   ┌─id───────────────────────────────────┬─status─────────┐
1. │ 00000000-0000-0000-0000-000000000000 │ BACKUP_CREATED │
   └──────────────────────────────────────┴────────────────┘

admin> DROP TABLE sales SYNC;

admin> RESTORE TABLE learn12.sales FROM File('sales_demo.zip');
   ┌─id───────────────────────────────────┬─status───┐
1. │ 00000000-0000-0000-0000-000000000000 │ RESTORED │
   └──────────────────────────────────────┴──────────┘

admin> SELECT count() AS rows FROM sales;
   ┌─rows─┐
1. │    4 │
   └──────┘
```

### Walkthrough

- The privileges are given to the role and not to the user: the user's `SHOW GRANTS` shows one line `GRANT reader TO eu_analyst`. A change of the role privileges applies at once to all its users.
- The analyst's first query returned only the region `eu` with the total 30 (10 + 20): the row policy `eu_only` added a condition to each of their queries and the rows `us` and `asia` do not exist for them.
- `SELECT card FROM sales` is refused (`ACCESS_DENIED`): the role allows only `id`, `region`, `amount`. `DROP TABLE` is refused the same way.
- `SELECT count() FROM numbers(1000000)` was stopped by the profile (`TOO_MANY_ROWS`): the query tried to read a million rows against a limit of 10. The `CONST` constraint forbids the user to change it themselves.
- The backup `BACKUP … TO File(…)` was created (`BACKUP_CREATED`), after `DROP TABLE` the `RESTORE` command brought the table back (`RESTORED`) and it has 4 rows again. A copy on the same disks protects only from human mistakes.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an analyst reads some columns | a role with column privileges | `GRANT ALL` |
| an employee sees only their region | a row policy | separate tables per region |
| protecting the server from a heavy query | a profile with limits (`CONST`) | manual control |
| protection from an accidental `DROP` | `BACKUP` to external storage | a copy on the same server |
| an application needs to write | a separate user with `INSERT` | the `default` user without a password |

Comparison with analogues: The model of roles and column privileges is similar to [PostgreSQL](../../../postgresql/overview.en.md) (roles and `GRANT`) and the row policy to Row Level Security (RLS). ClickHouse profiles and query limits are built into access control while in PostgreSQL limits are set with role parameters and server resources. Passwords are stored as hashes; the principles of password storage are covered in the [password storage module](../../../cryptography/modules/04-password-storage/basics.en.md).

> ⚠️ Verify: quotas (`CREATE QUOTA`) were not verified in this module: a trial run did not show a refusal by the query limit.

## Try it yourself

1. What will `eu_analyst` see in `SELECT region, sum(amount) … GROUP BY region` if the table has the regions `eu`, `us`, `asia`?
2. Why does a setting in the profile have `CONST`?
3. Does a backup on the same disk protect from losing the disk?

<details>
<summary>Answers</summary>

1. Only `eu`: the row policy adds a condition to the query (scenario).
2. The user cannot change the limit with `SET` in their session (scenario).
3. No: only a copy in separate storage protects from losing a disk (section “A first backup”).

</details>

## Summary

- Privileges are given to roles and roles to users.
- Privileges can be limited to single columns; a row policy hides other rows.
- A settings profile sets query limits and `CONST` protects them from being changed.
- Passwords are stored as hashes; a `default` user without a password on a network is unacceptable.
- `BACKUP` and `RESTORE` are built in; a working copy is kept outside the server and checked by restoring.

**Next:** how to connect ClickHouse with the rest of the system (Kafka, object storage, external databases) is in [module 13](../13-integrations/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Authentication and passwords](../../../cryptography/modules/04-password-storage/basics.en.md)

## Sources

- [ClickHouse: Access control and account management](https://clickhouse.com/docs/operations/access-rights)
- [ClickHouse: GRANT](https://clickhouse.com/docs/sql-reference/statements/grant)
- [ClickHouse: Backup and restore](https://clickhouse.com/docs/operations/backup)
