---
title: "clickhouse-connect: базовый уровень"
lang: ru
track: clickhouse
kind: library
doc: basics
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python, client]
versions: "ClickHouse 26.8; clickhouse-connect 1.14.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# clickhouse-connect: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы ClickHouse](../../modules/01-clickhouse-basics/overview.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md) · **Время:** ~45 мин

Все выводы получены на ClickHouse 26.8.54.12 (контейнер `clickhouse` из [обзора трека](../../overview.ru.md)) и clickhouse-connect 1.14.0 на Python 3.14.

## Зачем это нужно

`clickhouse-connect` — официальный клиент ClickHouse для Python. Он работает через HTTP-интерфейс (порт 8123, с TLS — 8443), передаёт данные в колоночном формате `Native` со сжатием и превращает результаты в объекты Python, а при желании — в таблицы pandas, массивы NumPy или Arrow. На нём же построены интеграции ClickHouse с Superset и другими инструментами.

## Установка и подключение

```text
pip install clickhouse-connect           # or: uv add clickhouse-connect
pip install "clickhouse-connect[async]"  # with the asyncio client (aiohttp)
```

```python
import clickhouse_connect
from datetime import date, datetime, timezone
from decimal import Decimal

admin = clickhouse_connect.get_client(host="127.0.0.1", port=8123, username="default", password="")
admin.command("DROP DATABASE IF EXISTS cc_docs")
admin.command("CREATE DATABASE cc_docs")

client = clickhouse_connect.get_client(host="127.0.0.1", database="cc_docs")
print(client.ping(), client.server_version)
```

```text
True 26.8.54.12
```

`get_client` сразу проверяет соединение и узнаёт версию и часовой пояс сервера. Строка подключения тоже работает: `get_client(dsn="clickhouse://default:@127.0.0.1:8123/cc_docs")`.

## `command` и `query`

У клиента два основных метода чтения:

- `command(sql)` — для DDL и запросов с коротким ответом. Возвращает число, строку или список строк, а для DDL — сводку выполнения.
- `query(sql)` — для `SELECT`. Возвращает объект `QueryResult` с результатом в типах Python.

```python
client.command("""
    CREATE TABLE events (
        ts     DateTime,
        day    Date,
        user   UInt32,
        kind   LowCardinality(String),
        amount Decimal(10, 2),
        tags   Array(String),
        promo  Nullable(String)
    ) ENGINE = MergeTree ORDER BY (kind, ts)
""")
print(client.command("SELECT count() FROM events"), client.command("SELECT 1, 'two'"))
```

```text
0 ['1', 'two']
```

## Вставка

`insert(table, data, column_names=...)` принимает список строк (каждая — список значений) и отправляет их **одним запросом** в формате `Native`. Возвращается сводка, в которой есть число записанных строк:

```python
utc = timezone.utc
rows = [
    [datetime(2026, 12, 1, 10, 0, tzinfo=utc), date(2026, 12, 1), 1, "view", Decimal("0"), ["home"], None],
    [datetime(2026, 12, 1, 10, 5, tzinfo=utc), date(2026, 12, 1), 1, "buy", Decimal("19.99"), [], "WINTER"],
    [datetime(2026, 12, 1, 11, 0, tzinfo=utc), date(2026, 12, 1), 2, "view", Decimal("0"), ["home", "sale"], None],
]
summary = client.insert("events", rows,
                        column_names=["ts", "day", "user", "kind", "amount", "tags", "promo"])
print(summary.written_rows)
```

```text
3
```

Вставляйте пакетами — тысячи строк за раз: каждая вставка создаёт на сервере новый кусок данных ([05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md)). Время передано с часовым поясом (`tzinfo=utc`) — почему это важно, разобрано в [экспертной теории](expert.ru.md#1-наивный-datetime-при-вставке--это-местное-время).

## Результат запроса

```python
result = client.query("SELECT ts, user, kind, amount, tags, promo FROM events ORDER BY ts")
print(result.column_names)
print(result.row_count)
for row in result.result_rows:
    print(row)
print(result.first_row[2])
print(next(result.named_results()))
```

```text
('ts', 'user', 'kind', 'amount', 'tags', 'promo')
3
(datetime.datetime(2026, 12, 1, 10, 0), 1, 'view', Decimal('0.00'), ['home'], None)
(datetime.datetime(2026, 12, 1, 10, 5), 1, 'buy', Decimal('19.99'), [], 'WINTER')
(datetime.datetime(2026, 12, 1, 11, 0), 2, 'view', Decimal('0.00'), ['home', 'sale'], None)
view
{'ts': datetime.datetime(2026, 12, 1, 10, 0), 'user': 1, 'kind': 'view', 'amount': Decimal('0.00'), 'tags': ['home'], 'promo': None}
```

| Тип ClickHouse | Тип Python |
|---|---|
| `UInt*`, `Int*` | `int` |
| `Float*` | `float` |
| `Decimal(P, S)` | `decimal.Decimal` |
| `String`, `LowCardinality(String)` | `str` |
| `Date`, `Date32` | `datetime.date` |
| `DateTime`, `DateTime64` | `datetime.datetime` (без пояса, в UTC — по умолчанию) |
| `Array(T)` | `list` |
| `Nullable(T)` | значение или `None` |
| `Map(K, V)`, `Tuple(...)` | `dict`, `tuple` |

`result_rows` — список кортежей, `named_results()` — генератор словарей, `first_row` — первая строка, `column_names` и `column_types` — описание колонок.

## Параметры запроса

Значения передаются параметрами, а не вклеиваются в текст. Рекомендуемый способ — **серверные** параметры `{имя:Тип}`: значение уходит отдельно от SQL, и сервер подставляет его с указанным типом.

```python
result = client.query(
    "SELECT kind, count() AS n FROM events WHERE user = {user:UInt32} AND kind != {skip:String} GROUP BY kind ORDER BY kind",
    parameters={"user": 1, "skip": "x'; DROP TABLE events; --"},
)
print(result.result_rows)
```

```text
[('buy', 1), ('view', 1)]
```

Строка с кавычкой и попыткой инъекции осталась просто строкой. Есть и клиентский стиль `%(имя)s`: клиент сам экранирует значение и вставляет его в текст запроса. Он удобен для списков (`IN %(ids)s`), но серверные параметры надёжнее.

## Ошибки

Ошибка сервера превращается в `clickhouse_connect.driver.exceptions.DatabaseError` с кодом и текстом ClickHouse:

```python
from clickhouse_connect.driver.exceptions import DatabaseError

try:
    client.query("SELECT * FROM no_such_table")
except DatabaseError as e:
    print(type(e).__name__, "UNKNOWN_TABLE" in str(e))
    print(str(e).splitlines()[0][:57])
```

```text
DatabaseError True
Received ClickHouse exception, code: 60, server response:
```

## Частые ошибки новичков

- ❌ Вставлять по одной строке в цикле → ✅ один `insert` на тысячи строк.
- ❌ Склеивать SQL через f-строки → ✅ `parameters` и `{имя:Тип}`.
- ❌ `query()` для `CREATE TABLE` → ✅ `command()`; `query()` — для результатов в виде строк.
- ❌ Передавать `float` в колонку `Decimal` и удивляться округлению → ✅ `decimal.Decimal("19.99")`.
- ❌ Передавать «наивный» `datetime` без пояса → ✅ `datetime(..., tzinfo=timezone.utc)`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — pandas и Arrow, потоковое чтение, настройки, сессии, асинхронный клиент.
- [04 · Запросы и агрегации](../../modules/04-queries-and-aggregations/overview.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md).
- Консольный клиент: [clickhouse-client](../../tools/clickhouse-client/overview.ru.md).
