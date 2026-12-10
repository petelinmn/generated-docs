---
title: "clickhouse-connect: продвинутый уровень"
lang: ru
track: clickhouse
kind: library
doc: advanced
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python, pandas, arrow, asyncio]
versions: "ClickHouse 26.8; clickhouse-connect 1.14.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# clickhouse-connect: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md); [Python: анализ данных](../../../python/modules/21-data-analysis/overview.ru.md) · **Время:** ~1,5 ч

Все выводы получены на ClickHouse 26.8.54.12, clickhouse-connect 1.14.0, pandas 3.1 и pyarrow 26 на Python 3.14.

```python
import clickhouse_connect, asyncio, threading
from datetime import datetime, timezone

admin = clickhouse_connect.get_client(host="127.0.0.1")
admin.command("DROP DATABASE IF EXISTS cc_adv")
admin.command("CREATE DATABASE cc_adv")
client = clickhouse_connect.get_client(host="127.0.0.1", database="cc_adv")
client.command("CREATE TABLE sales (day Date, city LowCardinality(String), qty UInt32, price Float64) "
               "ENGINE = MergeTree ORDER BY (city, day)")
```

## pandas

`insert_df` вставляет DataFrame (имена колонок берутся из него), `query_df` возвращает результат как DataFrame:

```python
import pandas as pd

df = pd.DataFrame({
    "day": pd.to_datetime(["2026-12-01", "2026-12-01", "2026-12-02", "2026-12-02"]),
    "city": ["Oslo", "Riga", "Oslo", "Oslo"],
    "qty": [2, 1, 10, 1],
    "price": [12.5, 11.0, 1.2, 12.5],
})
print(client.insert_df("sales", df).written_rows)

report = client.query_df("SELECT city, sum(qty) AS items, round(sum(qty * price), 2) AS revenue "
                         "FROM sales GROUP BY city ORDER BY city")
print(report)
print(report["items"].dtype, report["revenue"].dtype)
```

```text
4
   city  items  revenue
0  Oslo     13     49.5
1  Riga      1     11.0
uint64 float64
```

Колонка `UInt64` из `sum()` стала `uint64`, `Float64` — `float64`. Для `Nullable` колонок `query_df(..., use_extended_dtypes=True)` даёт расширенные типы pandas с `pd.NA` вместо `NaN`/`None`.

## Arrow

`query_arrow` возвращает `pyarrow.Table` — без построчного преобразования в объекты Python, поэтому для больших выборок это самый быстрый путь в Polars, DuckDB или Parquet. Обратный путь — `insert_arrow`:

```python
table = client.query_arrow("SELECT city, qty FROM sales ORDER BY city, qty")
print(table.num_rows, table.column_names)
print(table.column("qty").to_pylist())
```

```text
4 ['city', 'qty']
[1, 2, 10, 1]
```

## Потоковое чтение

`query()` держит весь результат в памяти. Для больших выборок есть потоковые методы: они читают ответ блоками по мере поступления. Поток нужно закрыть, поэтому его используют в `with`:

```python
total = 0
with client.query_row_block_stream("SELECT number FROM numbers(1000000)") as stream:
    for block in stream:            # a block is a list of rows
        total += sum(row[0] for row in block)
print(total)

with client.query_rows_stream("SELECT number FROM numbers(3)") as stream:
    print([row for row in stream])
```

```text
499999500000
[(0,), (1,), (2,)]
```

Есть также `query_column_block_stream` (блоки по колонкам), `query_df_stream` (блоки как DataFrame) и `query_arrow_stream`.

## Настройки

Настройки ClickHouse передаются словарём — для всего клиента при создании или для одного запроса:

```python
limited = clickhouse_connect.get_client(host="127.0.0.1", settings={"max_threads": 2})
print(limited.command("SELECT getSetting('max_threads')"))
print(client.command("SELECT getSetting('max_threads')", settings={"max_threads": 1}))
print(client.query("SELECT getSetting('max_execution_time')", settings={"max_execution_time": 5}).first_row)
```

```text
2
1
(5.0,)
```

`max_execution_time` — настройка в секундах с дробной частью, поэтому `getSetting` вернул `float`.

Частые мелкие вставки из многих процессов сервер копит в пакеты сам: в ClickHouse 26.8 асинхронные вставки включены по умолчанию (`async_insert = 1`, `wait_for_async_insert = 1`). Если на сервере их выключили, их можно включить для своих вставок: `client.insert(..., settings={"async_insert": 1, "wait_for_async_insert": 1})` ([05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md)).

## Многократная вставка: контекст

Каждый `insert` сначала узнаёт у сервера типы колонок. Если в одну таблицу вставляют много раз, контекст вставки делает это один раз, а потом меняют только данные. Данные можно передавать и по колонкам (`column_oriented=True`):

```python
client.command("CREATE TABLE kv (id UInt32, name String) ENGINE = MergeTree ORDER BY id")
client.insert("kv", [[1, 2, 3], ["a", "b", "c"]], column_names=["id", "name"], column_oriented=True)

ctx = client.create_insert_context("kv", column_names=["id", "name"])
for batch in ([[4, "d"], [5, "e"]], [[6, "f"]]):
    ctx.data = batch
    client.insert(context=ctx)
print(client.command("SELECT count() FROM kv"))
print(client.query("SELECT id FROM kv ORDER BY id", column_oriented=True).result_columns)
```

```text
6
[[1, 2, 3, 4, 5, 6]]
```

## Сессии, временные таблицы и потоки

По умолчанию клиент создаёт **сессию** ClickHouse (`autogenerate_session_id=True`): временные таблицы и `SET` живут между вызовами этого клиента, но не видны другим.

```python
client.command("CREATE TEMPORARY TABLE picks (id UInt32)")
client.command("INSERT INTO picks VALUES (2), (5)")
print(client.command("SELECT count() FROM kv WHERE id IN picks"))
```

```text
2
```

Сервер не позволяет выполнять два запроса одновременно в одной сессии, поэтому один клиент с сессией нельзя делить между потоками:

```python
errors = []
def work(c):
    try:
        c.query("SELECT sleep(0.3)")
    except Exception as e:
        errors.append(str(e)[:61])

def run_two(c):
    errors.clear()
    threads = [threading.Thread(target=work, args=(c,)) for _ in range(2)]
    for t in threads: t.start()
    for t in threads: t.join()
    return errors

print(run_two(client))
shared = clickhouse_connect.get_client(host="127.0.0.1", autogenerate_session_id=False)
print(run_two(shared))
```

```text
['Attempt to execute concurrent queries within the same session']
[]
```

Правило: клиент на поток, либо общий клиент с `autogenerate_session_id=False` (тогда временных таблиц между вызовами нет).

## Асинхронный клиент

С дополнением `clickhouse-connect[async]` доступен клиент для asyncio. `get_async_client` — корутина; методы те же, но с `await`:

```python
async def main():
    aclient = await clickhouse_connect.get_async_client(host="127.0.0.1", database="cc_adv")
    results = await asyncio.gather(*(
        aclient.query("SELECT sum(qty) FROM sales WHERE city = {c:String}", parameters={"c": city})
        for city in ["Oslo", "Riga"]
    ))
    print([r.first_row[0] for r in results])
    await aclient.close()

asyncio.run(main())
```

```text
[13, 1]
```

## Сырые запросы и форматы

`raw_query` возвращает ответ сервера в любом формате как `bytes`, без разбора, — удобно, чтобы отдать CSV или JSON дальше как есть. `raw_insert` отправляет готовые байты в указанном формате:

```python
print(client.raw_query("SELECT id, name FROM kv ORDER BY id LIMIT 2", fmt="CSV"))
client.raw_insert("kv", ["id", "name"], insert_block=b"7,g\n8,h\n", fmt="CSV")
print(client.command("SELECT max(id) FROM kv"))
```

```text
b'1,"a"\n2,"b"\n'
8
```

## Частые ошибки

- ❌ `query()` на миллионы строк → ✅ потоковые методы или `query_arrow`.
- ❌ Один клиент на все потоки веб-сервера → ✅ клиент на поток или `autogenerate_session_id=False`.
- ❌ Забыть `with` у потокового запроса → ✅ незакрытый поток держит HTTP-соединение.
- ❌ Ставить `pip install clickhouse-connect` и ждать асинхронный клиент → ✅ дополнение `[async]`.
- ❌ Много мелких `insert` из разных процессов → ✅ пакеты на клиенте или `async_insert`.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md); [10 · Производительность запросов](../../modules/10-query-performance/overview.ru.md).
- Другие треки: [Python: анализ данных](../../../python/modules/21-data-analysis/overview.ru.md); [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md).
