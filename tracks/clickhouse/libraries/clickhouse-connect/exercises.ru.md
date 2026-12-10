---
title: "Упражнения: clickhouse-connect"
lang: ru
track: clickhouse
kind: library
doc: exercises
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python]
status: draft
updated: 2026-12-10
---

# Упражнения: clickhouse-connect

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на сервере из [обзора трека](../../overview.ru.md) с clickhouse-connect 1.14. Подсказки и решения — под спойлерами.

Заготовка:

```python
import clickhouse_connect
from datetime import datetime, timezone

admin = clickhouse_connect.get_client(host="127.0.0.1")
admin.command("DROP DATABASE IF EXISTS cc_ex")
admin.command("CREATE DATABASE cc_ex")
client = clickhouse_connect.get_client(host="127.0.0.1", database="cc_ex")
client.command("CREATE TABLE orders (ts DateTime, city LowCardinality(String), qty UInt32) "
               "ENGINE = MergeTree ORDER BY (city, ts)")
```

## 1. Вставка словарей

Приложение отдаёт заказы списком словарей. Вставьте их одним вызовом и выведите сумму `qty` по городам.

```python
events = [
    {"ts": datetime(2026, 12, 1, 9, 0, tzinfo=timezone.utc), "city": "Oslo", "qty": 2},
    {"ts": datetime(2026, 12, 1, 9, 5, tzinfo=timezone.utc), "city": "Riga", "qty": 1},
    {"ts": datetime(2026, 12, 1, 9, 9, tzinfo=timezone.utc), "city": "Oslo", "qty": 5},
]
```

<details><summary>Подсказка</summary>

`insert` ждёт строки-списки и `column_names`. См. [вставку](basics.ru.md#вставка).

</details>

<details><summary>Решение</summary>

```python
cols = ["ts", "city", "qty"]
client.insert("orders", [[e[c] for c in cols] for e in events], column_names=cols)
print(client.query("SELECT city, sum(qty) FROM orders GROUP BY city ORDER BY city").result_rows)
```

```text
[('Oslo', 7), ('Riga', 1)]
```

</details>

## 2. Отчёт с параметрами

Напишите `cities_with_at_least(min_qty)`: города, где суммарное `qty` не меньше `min_qty`. Значение передайте серверным параметром.

<details><summary>Подсказка</summary>

`HAVING sum(qty) >= {min_qty:UInt32}` и `parameters=`. См. [параметры](basics.ru.md#параметры-запроса).

</details>

<details><summary>Решение</summary>

```python
def cities_with_at_least(min_qty):
    result = client.query(
        "SELECT city FROM orders GROUP BY city HAVING sum(qty) >= {min_qty:UInt32} ORDER BY city",
        parameters={"min_qty": min_qty},
    )
    return [row[0] for row in result.result_rows]

print(cities_with_at_least(1), cities_with_at_least(5))
```

```text
['Oslo', 'Riga'] ['Oslo']
```

</details>

## 3. Загрузка пакетами

Сгенерируйте 2000 заказов и вставьте их пакетами по 500 строк, используя контекст вставки. Посчитайте сумму `written_rows` по всем пакетам.

<details><summary>Подсказка</summary>

`client.create_insert_context("orders", column_names=[...])`, затем `ctx.data = batch` и `client.insert(context=ctx)`. См. [контекст вставки](advanced.ru.md#многократная-вставка-контекст).

</details>

<details><summary>Решение</summary>

```python
start = datetime(2026, 12, 2, tzinfo=timezone.utc)
rows = [[start, ["Oslo", "Riga", "Bern"][i % 3], i % 7] for i in range(2000)]

ctx = client.create_insert_context("orders", column_names=["ts", "city", "qty"])
written = 0
for i in range(0, len(rows), 500):
    ctx.data = rows[i:i + 500]
    written += client.insert(context=ctx).written_rows
print(written, client.command("SELECT count() FROM orders"))
```

```text
2000 2003
```

</details>

## 4. Потоковая агрегация

Не загружая все строки в память, посчитайте на клиенте сумму `qty` по всем заказам потоковым методом и сравните с `sum()` на сервере.

<details><summary>Подсказка</summary>

`with client.query_row_block_stream(...) as stream:` и цикл по блокам. См. [потоковое чтение](advanced.ru.md#потоковое-чтение).

</details>

<details><summary>Решение</summary>

```python
total = 0
with client.query_row_block_stream("SELECT qty FROM orders") as stream:
    for block in stream:
        total += sum(row[0] for row in block)
print(total, client.command("SELECT sum(qty) FROM orders"))
```

```text
6003 6003
```

</details>

## 5. Время без сюрпризов

Вставьте заказ с временем `2026-12-03 08:30` UTC так, чтобы результат не зависел от часового пояса машины, и прочитайте его как `datetime` с поясом. Убедитесь, что прочитанное значение равно записанному.

<details><summary>Подсказка</summary>

`tzinfo=timezone.utc` при вставке и `tz_mode="aware"` при чтении. См. [подвох с часовыми поясами](expert.ru.md#1-наивный-datetime-при-вставке--это-местное-время).

</details>

<details><summary>Решение</summary>

```python
moment = datetime(2026, 12, 3, 8, 30, tzinfo=timezone.utc)
client.insert("orders", [[moment, "Oslo", 1]], column_names=["ts", "city", "qty"])
read = client.query("SELECT max(ts) FROM orders", tz_mode="aware").first_row[0]
print(read, read == moment)
```

```text
2026-12-03 08:30:00+00:00 True
```

</details>
