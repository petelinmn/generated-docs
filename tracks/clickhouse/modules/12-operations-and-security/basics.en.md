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
updated: 2026-12-08
---

# Operations and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ClickHouse basics](../01-clickhouse-basics/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Authentication and passwords](../../../cryptography/modules/04-password-storage/basics.en.md)

## Sources

- [ClickHouse: Access control and account management](https://clickhouse.com/docs/operations/access-rights)
- [ClickHouse: GRANT](https://clickhouse.com/docs/sql-reference/statements/grant)
- [ClickHouse: Backup and restore](https://clickhouse.com/docs/operations/backup)
