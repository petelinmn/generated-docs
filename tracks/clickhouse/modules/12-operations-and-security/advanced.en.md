---
title: "Operations and security: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Operations and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Row policies

A **row policy** adds a filter to reads for the listed roles or users.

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

admin.command("CREATE ROW POLICY OR REPLACE demo_eu ON default.demo_sales "
              "FOR SELECT USING region = 'eu' TO demo_reader")

attempt(connect("demo_analyst"), "SELECT id, region FROM demo_sales ORDER BY id")
attempt(admin, "SELECT count() FROM demo_sales")
```

```text
[(1, 'eu')]
[(2,)]
```

The analyst sees only Europe, the administrator everything: by default users not covered by any policy of the table read all rows.

## Views instead of table rights

A plain view checks the rights of the reader (`SQL SECURITY INVOKER`). With `SQL SECURITY DEFINER` it reads as its owner: you can hand out an aggregate without opening the table.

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

admin.command("DROP USER IF EXISTS demo_viewer")
admin.command(f"CREATE USER demo_viewer IDENTIFIED BY '{PASSWORD}'")
admin.command("CREATE OR REPLACE VIEW demo_invoker AS SELECT count() AS c FROM demo_sales")
admin.command("CREATE OR REPLACE VIEW demo_definer DEFINER = default SQL SECURITY DEFINER "
              "AS SELECT count() AS c FROM demo_sales")
admin.command("GRANT SELECT ON default.demo_invoker TO demo_viewer")
admin.command("GRANT SELECT ON default.demo_definer TO demo_viewer")

viewer = connect("demo_viewer")
attempt(viewer, "SELECT c FROM demo_invoker")
attempt(viewer, "SELECT c FROM demo_definer")
```

```text
ACCESS_DENIED
[(2,)]
```

## Settings profiles and quotas

A **settings profile** sets values and constraints (`MIN`, `MAX`, `READONLY`) for query settings. A **quota** limits total consumption over an interval: queries, rows read, time.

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

admin.command("DROP QUOTA IF EXISTS demo_quota")
admin.command("CREATE SETTINGS PROFILE OR REPLACE demo_limits "
              "SETTINGS max_execution_time = 30 READONLY TO demo_reader")
admin.command("CREATE QUOTA demo_quota FOR INTERVAL 1 hour MAX queries = 3 TO demo_analyst")

analyst = connect("demo_analyst")
attempt(analyst, "SELECT getSetting('max_execution_time')")
attempt(analyst, "SELECT id FROM demo_sales SETTINGS max_execution_time = 600")
for _ in range(3):
    attempt(analyst, "SELECT count(id) FROM demo_sales")
admin.command("DROP QUOTA demo_quota")
```

```text
[(30.0,)]
SETTING_CONSTRAINT_VIOLATION
[(2,)]
[(2,)]
QUOTA_EXCEEDED
```

A protected setting cannot be changed, and once the quota is used up queries are refused until the interval ends. The exact moment also depends on the service queries a client makes on connecting, so do not size quotas tightly.

## Incremental backups

With the `base_backup` setting only files absent from the base backup are stored. Parts are immutable, so this is efficient. Restoring needs the whole chain.

```python
import uuid

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_log (id UInt32) ENGINE = MergeTree ORDER BY id")
client.command("DROP TABLE IF EXISTS demo_restored")
client.command("INSERT INTO demo_log VALUES (1), (2)")

tag = uuid.uuid4().hex
full, inc = f"File('full_{tag}.zip')", f"File('inc_{tag}.zip')"
client.command(f"BACKUP TABLE default.demo_log TO {full}")
client.command("INSERT INTO demo_log VALUES (3)")
client.command(f"BACKUP TABLE default.demo_log TO {inc} SETTINGS base_backup = {full}")

client.command(f"RESTORE TABLE default.demo_log AS default.demo_restored FROM {inc}")
print(client.command("SELECT count() FROM demo_restored"))
```

```text
3
```

You can back up a `TABLE`, a `DATABASE`, single partitions or `ALL`; run long backups with `ASYNC` and watch `system.backups`.

## Monitoring

| Where | What to watch |
|---|---|
| `system.metrics` | current values: queries, connections, `ReadonlyReplica` |
| `system.events` | counters since start |
| `system.asynchronous_metrics` | `MaxPartCountForPartition`, `ReplicasMaxAbsoluteDelay`, OS memory |
| `system.errors` | error counters by code |
| `system.processes`, `system.merges`, `system.mutations` | what is running now |
| `system.disks` | free space |
| `/ping`, `/replicas_status` | health checks for a load balancer |

The server itself exposes Prometheus metrics if the `prometheus` section is enabled in the configuration:

```xml
<clickhouse>
  <prometheus>
    <endpoint>/metrics</endpoint>
    <port>9363</port>
    <metrics>true</metrics>
    <events>true</events>
    <asynchronous_metrics>true</asynchronous_metrics>
  </prometheus>
</clickhouse>
```

The alerts that pay off first: free space, parts per partition, read-only replicas and lag, stuck mutations, insert errors.

## Upgrading

- `stable` releases come roughly monthly and the three latest are supported; `lts` come twice a year with a year of support.
- Before upgrading read the changelog of every skipped version and test on a copy.
- Upgrade replicas one at a time. Do not keep versions more than a year apart in one cluster.
- Downgrade is not always possible: after new features are used it may not work.
- The `compatibility = '24.8'` setting restores older defaults for the transition.

## Best practices

- Separate users for loading, dashboards, analysts and administration.
- Rights only through roles described as code (migrations).
- Limits for everyone writing queries by hand.
- Backups to other storage and regular restore tests.
- Cap the growth of system logs with a TTL in the configuration.

## Common mistakes

- Treating a row policy as enough while leaving the user other ways to the data.
- Backing up tables but not users, roles and configuration.
- Monitoring only "the server answers".
- Upgrading all replicas at once.

## Comparison with other tracks

| | `BACKUP` | `FREEZE` | Replica | `INSERT SELECT` to another cluster |
|---|---|---|---|---|
| Against a mistaken delete | yes | yes, locally | no | yes |
| Against losing a disk | if shipped away | no | yes | yes |
| Incremental | `base_backup` | no | not needed | by hand |
| Restore | `RESTORE` | manual | not needed | copy back |

## Related materials

- Next: [expert theory](expert.en.md)
- [Observability and SLO](../../../system-design/modules/14-observability-and-slo/overview.en.md)

## Sources

- [ClickHouse: Access control and account management](https://clickhouse.com/docs/operations/access-rights)
- [ClickHouse: CREATE ROW POLICY](https://clickhouse.com/docs/sql-reference/statements/create/row-policy)
- [ClickHouse: Quotas](https://clickhouse.com/docs/operations/quotas)
- [ClickHouse: Constraints on settings](https://clickhouse.com/docs/operations/settings/constraints-on-settings)
- [ClickHouse: Backup and restore](https://clickhouse.com/docs/operations/backup)
- [ClickHouse: Monitoring](https://clickhouse.com/docs/operations/monitoring)
- [ClickHouse: Upgrading](https://clickhouse.com/docs/operations/update)
- [ClickHouse: Which version to use in production](https://clickhouse.com/docs/faq/operations/production)
