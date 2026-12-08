---
title: "Упражнения: загрузка данных"
lang: ru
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

# Упражнения: загрузка данных

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Пакетный загрузчик

**Задача:** Напиши функцию, которая принимает любой поток строк и вставляет его пакетами по 1000. Проверь на 2500 строках: три запроса и все строки на месте.

**Ожидаемый результат:**

```text
requests: 3
rows: 2500
```

<details><summary>Подсказка</summary>

`itertools.batched` режет поток на порции и отдаёт неполный хвост.

</details>

<details><summary>Решение</summary>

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

Генератор не держит весь поток в памяти — только один пакет.

</details>

## 2. 🟡 Безопасный повтор

**Задача:** Сэмулируй потерю ответа: функция `send` вставляет пакет и бросает `TimeoutError` при первом вызове. Повторяй до успеха так, чтобы в таблице остались ровно три строки.

**Ожидаемый результат:**

```text
attempts: 2
rows: 3
```

<details><summary>Подсказка</summary>

Окно дедупликации на таблице и один и тот же токен для всех попыток.

</details>

<details><summary>Решение</summary>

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

Первая попытка записала данные, вторая отброшена как повтор — клиент этого различить не может и не должен.

</details>

## 3. 🔴 Атомарная замена месяца

**Задача:** В таблице `report` с партиционированием по месяцу лежат неверные данные за декабрь. Замени их целиком так, чтобы читатели не увидели ни пустоты, ни смеси.

**Ожидаемый результат:**

```text
┌────────day─┬─total─┐
│ 2026-11-30 │     5 │
│ 2026-12-01 │    10 │
│ 2026-12-02 │    20 │
└────────────┴───────┘
```

<details><summary>Подсказка</summary>

`CREATE TABLE staging AS report`, загрузить в неё, затем `ALTER TABLE report REPLACE PARTITION … FROM staging`.

</details>

<details><summary>Решение</summary>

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

`REPLACE PARTITION` подменяет части одной операцией; ноябрь не затронут.

</details>
