---
title: "Упражнения: эксплуатация и безопасность"
lang: ru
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

# Упражнения: эксплуатация и безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Пользователь только на вставку

**Задача:** Создай пользователя для загрузчика: он может вставлять в одну таблицу и больше ничего.

**Ожидаемый результат:**

```text
inserted
ACCESS_DENIED
```

<details><summary>Подсказка</summary>

`GRANT INSERT ON …`.

</details>

<details><summary>Решение</summary>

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

Некоторым клиентским библиотекам для вставки нужно читать структуру таблицы; право `SHOW` на колонки следует из выданных прав.

</details>

## 2. 🟡 Арендаторы в одной таблице

**Задача:** Два клиента хранят данные в общей таблице. Сделай так, чтобы каждый видел только свои строки.

**Ожидаемый результат:**

```text
[(1, 'eu')]
[(2, 'us')]
```

<details><summary>Подсказка</summary>

Две политики строк, по одной на пользователя.

</details>

<details><summary>Решение</summary>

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

Политики удаляют вместе с пользователями: `DROP ROW POLICY … ON …`.

</details>

## 3. 🔴 Копия одной партиции

**Задача:** Сделай копию только одного месяца и восстанови его в новую таблицу.

**Ожидаемый результат:**

```text
2
```

<details><summary>Подсказка</summary>

`BACKUP TABLE … PARTITIONS '202610'`.

</details>

<details><summary>Решение</summary>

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

Тот же приём позволяет вернуть случайно удалённый месяц, не трогая остальные данные.

</details>
