---
title: "Exercises: loading data"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Exercises: loading data

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A batching loader

**Task:** Write a function that takes any stream of rows and inserts it in batches of 1000. Check it with 2500 rows: three requests and all rows present.

**Expected result:**

```text
requests: 3
rows: 2500
```

<details><summary>Hint</summary>

`itertools.batched` splits a stream into chunks and yields the incomplete tail.

</details>

<details><summary>Solution</summary>

```python
from itertools import batched

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_loader (id UInt32) "
               "ENGINE = MergeTree ORDER BY tuple()")


def load(rows, size=1000):
    requests = 0
    for chunk in batched(rows, size):
        client.insert("demo_loader", list(chunk), column_names=["id"])
        requests += 1
    return requests


print("requests:", load([i] for i in range(2500)))
print("rows:", client.query("SELECT count() FROM demo_loader").result_rows[0][0])
```

```text
requests: 3
rows: 2500
```

The generator keeps only one batch in memory, not the whole stream.

</details>

## 2. 🟡 A safe retry

**Task:** Simulate a lost response: the `send` function inserts a batch and raises `TimeoutError` on the first call. Retry until success so that exactly three rows remain.

**Expected result:**

```text
attempts: 2
rows: 3
```

<details><summary>Hint</summary>

A deduplication window on the table and the same token for all attempts.

</details>

<details><summary>Solution</summary>

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_retry (id UInt32) "
               "ENGINE = MergeTree ORDER BY tuple() SETTINGS non_replicated_deduplication_window = 100")

attempts = 0


def send(batch, token):
    global attempts
    attempts += 1
    client.insert("demo_retry", batch, column_names=["id"],
                  settings={"insert_deduplication_token": token})
    if attempts == 1:
        raise TimeoutError("response lost")


while True:
    try:
        send([[1], [2], [3]], token="batch-1")
        break
    except TimeoutError:
        pass

print("attempts:", attempts)
print("rows:", client.query("SELECT count() FROM demo_retry").result_rows[0][0])
```

```text
attempts: 2
rows: 3
```

The first attempt wrote the data and the second was dropped as a repeat: the client cannot tell them apart and need not.

</details>

## 3. 🔴 Atomic replacement of a month

**Task:** A `report` table partitioned by month holds wrong December data. Replace it as a whole so that readers see neither a gap nor a mixture.

**Expected result:**

```text
┌────────day─┬─total─┐
│ 2026-11-30 │     5 │
│ 2026-12-01 │    10 │
│ 2026-12-02 │    20 │
└────────────┴───────┘
```

<details><summary>Hint</summary>

`CREATE TABLE staging AS report`, load into it, then `ALTER TABLE report REPLACE PARTITION … FROM staging`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE report (day Date, total UInt32)
ENGINE = MergeTree PARTITION BY toYYYYMM(day) ORDER BY day;
INSERT INTO report VALUES ('2026-11-30', 5), ('2026-12-01', 999), ('2026-12-02', 999);

CREATE TABLE staging AS report;
INSERT INTO staging VALUES ('2026-12-01', 10), ('2026-12-02', 20);

ALTER TABLE report REPLACE PARTITION 202612 FROM staging;
DROP TABLE staging;

SELECT * FROM report ORDER BY day;
```

```text
┌────────day─┬─total─┐
│ 2026-11-30 │     5 │
│ 2026-12-01 │    10 │
│ 2026-12-02 │    20 │
└────────────┴───────┘
```

`REPLACE PARTITION` swaps the parts in one operation; November is untouched.

</details>
