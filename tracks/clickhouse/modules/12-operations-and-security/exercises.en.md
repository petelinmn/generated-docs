---
title: "Exercises: operations and security"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Exercises: operations and security

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An insert-only user

**Task:** Create a user for a loader: it may insert into one table and nothing else.

**Expected result:**

```text
inserted
ACCESS_DENIED
```

<details><summary>Hint</summary>

`GRANT INSERT ON …`.

</details>

<details><summary>Solution</summary>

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

admin.command("DROP USER IF EXISTS demo_loader")
admin.command(f"CREATE USER demo_loader IDENTIFIED BY '{PASSWORD}'")
admin.command("GRANT INSERT ON default.demo_sales TO demo_loader")

loader = connect("demo_loader")
loader.command("INSERT INTO demo_sales VALUES (3, 'ap', '4333')")
print("inserted")
attempt(loader, "SELECT count() FROM demo_sales")
```

```text
inserted
ACCESS_DENIED
```

Some client libraries need to read the table structure to insert; the `SHOW` right on columns follows from the granted rights.

</details>

## 2. 🟡 Tenants in one table

**Task:** Two customers keep data in a shared table. Make each of them see only their own rows.

**Expected result:**

```text
[(1, 'eu')]
[(2, 'us')]
```

<details><summary>Hint</summary>

Two row policies, one per user.

</details>

<details><summary>Solution</summary>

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

for tenant in ["eu", "us"]:
    user = f"demo_{tenant}"
    admin.command(f"DROP USER IF EXISTS {user}")
    admin.command(f"CREATE USER {user} IDENTIFIED BY '{PASSWORD}'")
    admin.command(f"GRANT SELECT ON default.demo_sales TO {user}")
    admin.command(f"CREATE ROW POLICY OR REPLACE {user}_only ON default.demo_sales "
                  f"FOR SELECT USING region = '{tenant}' TO {user}")

for tenant in ["eu", "us"]:
    attempt(connect(f"demo_{tenant}"), "SELECT id, region FROM demo_sales")
```

```text
[(1, 'eu')]
[(2, 'us')]
```

Remove the policies together with the users: `DROP ROW POLICY … ON …`.

</details>

## 3. 🔴 A backup of one partition

**Task:** Back up a single month and restore it into a new table.

**Expected result:**

```text
2
```

<details><summary>Hint</summary>

`BACKUP TABLE … PARTITIONS '202610'`.

</details>

<details><summary>Solution</summary>

```python
import uuid

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_months (d Date) ENGINE = MergeTree "
               "PARTITION BY toYYYYMM(d) ORDER BY d")
client.command("DROP TABLE IF EXISTS demo_october")
client.command("INSERT INTO demo_months VALUES ('2026-10-01'), ('2026-10-02'), ('2026-11-01')")

backup = f"File('month_{uuid.uuid4().hex}.zip')"
client.command(f"BACKUP TABLE default.demo_months PARTITIONS '202610' TO {backup}")
client.command(f"RESTORE TABLE default.demo_months AS default.demo_october FROM {backup}")
print(client.command("SELECT count() FROM demo_october"))
```

```text
2
```

The same technique brings back an accidentally deleted month without touching other data.

</details>
