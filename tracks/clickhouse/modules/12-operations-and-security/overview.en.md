---
title: "Operations and security"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 12-operations-and-security
part: 3
levels: [1, 2, 3, 4]
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Operations and security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A working server differs from a learning one in having other people on it, data that must not be lost and upgrades. The module covers **access control** (users, roles, column and row rights), **protection against costly queries** (settings profiles and quotas), **backups** with `BACKUP` and `RESTORE`, monitoring through system tables and the order of version upgrades.

## Key ideas

- Rights are granted to roles, roles to users.
- Rights can be per column, and row policies filter rows.
- A settings profile limits one query, a quota the total over an interval.
- A replica is not a backup.
- A backup never restored from is only a hope.
- LTS versions come out twice a year and are supported for a year.

## Minimal example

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

## When to use and when not

- ✅ Any server someone besides you connects to.
- ✅ Different limits for dashboards, analysts and loaders.
- ❌ Applications running as `default` with full rights.
- ❌ Upgrading production without testing on a copy.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | users, roles and grants, a first backup |
| [2. Advanced](advanced.en.md) | row policies, profiles and quotas, incremental backups, monitoring |
| [3. Expert](expert.en.md) | internals, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 12-operations-and-security level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 12-operations-and-security level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [ClickHouse basics](../01-clickhouse-basics/overview.en.md), [replication](../11-replication-and-sharding/overview.en.md)
- Next: [13 · Integrations](../13-integrations/overview.en.md)
- [PostgreSQL security](../../../postgresql/modules/13-security/overview.en.md)
- [PostgreSQL backups](../../../postgresql/modules/12-backups-and-recovery/overview.en.md)
