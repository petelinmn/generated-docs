---
title: "clickhouse-connect: экспертный уровень"
lang: ru
track: clickhouse
kind: library
doc: expert
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python, http-interface, time-zones]
versions: "ClickHouse 26.8; clickhouse-connect 1.14.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# clickhouse-connect: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория; [02 · Типы данных и схема](../../modules/02-data-types-and-schema/overview.ru.md) · **Время:** ~2 ч

Все выводы получены на ClickHouse 26.8.54.12 и clickhouse-connect 1.14.0 на Python 3.14; часовой пояс сервера — UTC.

```python
import clickhouse_connect
from clickhouse_connect import common
from datetime import datetime, timezone

admin = clickhouse_connect.get_client(host="127.0.0.1")
admin.command("DROP DATABASE IF EXISTS cc_exp")
admin.command("CREATE DATABASE cc_exp")
client = clickhouse_connect.get_client(host="127.0.0.1", database="cc_exp")
```

## Справочник

### Параметры `get_client`

| Параметр | По умолчанию | Назначение |
|---|---|---|
| `host`, `port` | `localhost`, `8123` (`8443` при `secure=True`) | адрес HTTP-интерфейса |
| `username`, `password`, `access_token` | `default`, `""`, — | учётные данные; токен — для ClickHouse Cloud и JWT |
| `database` | база пользователя | база по умолчанию |
| `secure`, `verify`, `ca_cert`, `client_cert` | `False`, `True`, — | TLS и проверка сертификата |
| `dsn` | — | строка подключения `clickhouse://user:pass@host:port/db` |
| `settings` | — | настройки ClickHouse для всех запросов клиента |
| `compress` | `True` | сжатие тел запросов и ответов |
| `connect_timeout`, `send_receive_timeout` | `10`, `300` | тайм-ауты, с |
| `query_retries` | `2` | повторы запроса при сбое соединения |
| `query_limit` | `0` | автоматический `LIMIT` для запросов (0 — нет) |
| `session_id`, `autogenerate_session_id` | —, `True` | сессия ClickHouse для временных таблиц и `SET` |
| `tz_mode` | `naive_utc` | как возвращать `DateTime` (`naive_utc`, `aware`, `schema`) |
| `client_name` | — | добавляется в `User-Agent` и видно в `system.query_log` |
| `dedicated_pool` | `False` | свой пул HTTP-соединений вместо общего |

### Методы клиента

| Метод | Возвращает | Когда |
|---|---|---|
| `command` | `int`/`str`/список/сводка | DDL, короткие ответы |
| `query` | `QueryResult` (`result_rows`, `result_columns`, `named_results()`, `first_row`, `summary`) | обычные `SELECT` |
| `query_df`, `query_np`, `query_arrow` | DataFrame, `ndarray`, `pyarrow.Table` | аналитика, передача дальше |
| `query_rows_stream`, `query_row_block_stream`, `query_column_block_stream`, `query_df_stream`, `query_arrow_stream` | поток (контекстный менеджер) | большие результаты |
| `insert`, `insert_df`, `insert_arrow` | `QuerySummary` (`written_rows`) | вставка |
| `raw_query`, `raw_insert` | `bytes` / сводка | готовые форматы (CSV, JSON, Parquet) без разбора |
| `create_query_context`, `create_insert_context` | контекст | повторяющиеся запросы и вставки |
| `ping`, `close` | `bool` / — | проверка и закрытие |

### Глобальные настройки модуля

`clickhouse_connect.common.set_setting(имя, значение)` меняет поведение всего процесса:

| Настройка | По умолчанию | Что делает |
|---|---|---|
| `autogenerate_session_id` | `True` | создавать сессию для каждого клиента |
| `naive_datetime_insert` | `local` | как трактовать `datetime` без пояса при вставке: `local` или `server` |
| `invalid_setting_action` | `error` | что делать с неизвестной настройкой: `send`, `drop`, `error` |
| `max_connection_age` | `600` | сколько секунд переиспользовать HTTP-соединение |
| `dict_parameter_format` | `json` | как передавать `dict` в параметрах: `json` или `map` |

### Типы

| ClickHouse | Python |
|---|---|
| `UUID` | `uuid.UUID` |
| `IPv4`, `IPv6` | `ipaddress.IPv4Address`, `IPv6Address` |
| `Map(K, V)`, `Tuple(...)` | `dict`, `tuple` |
| `DateTime('Europe/Oslo')` | `datetime` с этим поясом |
| `Nullable(UInt8)` в `query_df` | `UInt8` pandas с `<NA>` |
| `Nullable(Float64)` в `query_df` | `float64` с `NaN` |

```python
row = client.query("SELECT [1, NULL] AS a, map('k', 1) AS m, (1, 'x') AS t, "
                   "toUUID('00000000-0000-0000-0000-000000000001') AS u, toIPv4('10.0.0.1') AS ip").first_row
print(row)
```

```text
([1, None], {'k': 1}, (1, 'x'), UUID('00000000-0000-0000-0000-000000000001'), IPv4Address('10.0.0.1'))
```

## Внутреннее устройство

### HTTP и формат Native

Каждый вызов — HTTP-запрос к порту 8123. SQL идёт в теле или параметре `query`, настройки и серверные параметры — параметрами URL (`max_threads=2`, `param_user=1`), сессия — параметром `session_id`. Результат клиент запрашивает в формате `Native` — колоночные блоки, — и разбирает их сразу в колонки Python, NumPy или Arrow; для вставки собирает такие же блоки. Тела запросов сжимаются (по умолчанию zstd, если сервер поддерживает), а соединения берутся из общего пула `urllib3`, поэтому клиенты в одном процессе переиспользуют TCP-соединения.

### Почему `insert` сначала спрашивает сервер

Чтобы закодировать `Native`, клиенту нужны точные типы колонок. Поэтому `insert` выполняет `DESCRIBE` таблицы, а затем сериализует данные по полученным типам. Контекст вставки (`create_insert_context`) сохраняет результат — отсюда выигрыш при многократных вставках. По той же причине несовпадение данных и типа (`"abc"` в `UInt32`) обнаруживается на клиенте, до отправки.

### Сессии

`session_id` связывает запросы в один контекст сервера: временные таблицы, `SET`, `USE`. Сервер блокирует сессию на время запроса — отсюда ошибка при одновременных запросах в одной сессии ([продвинутая теория](advanced.ru.md#сессии-временные-таблицы-и-потоки)).

## Подвохи

### 1. Наивный `datetime` при вставке — это местное время

```python
client.command("CREATE TABLE t (ts DateTime) ENGINE = Memory")
written = datetime(2026, 12, 1, 10, 0)            # no tzinfo
client.insert("t", [[written]], column_names=["ts"])
read = client.query("SELECT ts FROM t").first_row[0]
offset = written.astimezone().utcoffset()         # the local UTC offset of this machine
print(read == written - offset)
```

```text
True
```

**Почему:** при вставке `datetime` без пояса трактуется как **местное время машины клиента** (`naive_datetime_insert = "local"`), а при чтении возвращается наивное время **в UTC** (`tz_mode = "naive_utc"`). На машине в UTC+4 вставленные 10:00 вернутся как 06:00. Решения: передавать время с поясом, читать с `tz_mode="aware"` или переключить вставку на пояс сервера:

```python
client.command("TRUNCATE TABLE t")
client.insert("t", [[datetime(2026, 12, 1, 10, 0, tzinfo=timezone.utc)]], column_names=["ts"])
print(client.query("SELECT ts FROM t").first_row[0])
print(client.query("SELECT ts FROM t", tz_mode="aware").first_row[0])

common.set_setting("naive_datetime_insert", "server")
client.command("TRUNCATE TABLE t")
client.insert("t", [[written]], column_names=["ts"])
print(client.query("SELECT toString(ts) FROM t").first_row[0])
common.set_setting("naive_datetime_insert", "local")
```

```text
2026-12-01 10:00:00
2026-12-01 10:00:00+00:00
2026-12-01 10:00:00
```

### 2. Неизвестная настройка — ошибка

```python
from clickhouse_connect.driver.exceptions import DatabaseError
try:
    client.query("SELECT 1", settings={"max_thread": 2})   # typo
except DatabaseError as e:
    print("code: 115" in str(e))
```

```text
True
```

**Почему:** настройки уходят на сервер, и он отклоняет неизвестные (`UNKNOWN_SETTING`). Это защищает от опечаток; поведение меняет `invalid_setting_action`.

### 3. Клиентские параметры — это подстановка текста

Стиль `%(name)s` экранирует значение и вставляет его в SQL на клиенте; тип определяется по типу Python, а не по колонке. `datetime` превращается в строку `'2026-12-01 10:00:00'`, и сравнение выполняет сервер с неявным приведением. Серверные параметры `{name:Type}` типизированы явно и не меняют текст запроса — предпочитайте их.

```python
print(client.query("SELECT %(d)s AS v", parameters={"d": datetime(2026, 12, 1, 10, 0)}).first_row)
print(client.query("SELECT {d:DateTime} AS v", parameters={"d": datetime(2026, 12, 1, 10, 0)}).first_row)
```

```text
('2026-12-01 10:00:00',)
(datetime.datetime(2026, 12, 1, 10, 0),)
```

### 4. `query()` по большой таблице съедает память

`query()` разбирает весь ответ в списки Python, и каждая ячейка становится отдельным объектом. Миллион строк по десять колонок — десять миллионов объектов. Для больших результатов используйте потоковые методы, `query_arrow` или агрегируйте на сервере.

### 5. `float` в `Decimal`

`Decimal(10, 2)` из `float` 0.1 + 0.2 запишется как 0.30, но промежуточные вычисления в `float` до вставки уже неточны. Для денег передавайте `decimal.Decimal`.

## Компромиссы и альтернативы

| Клиент | Протокол | Когда |
|---|---|---|
| `clickhouse-connect` | HTTP + Native | официальный; pandas/Arrow; работает через прокси и балансировщики HTTP |
| `clickhouse-driver` | родной TCP (9000) | сторонний; родной протокол, прогресс; без асинхронности из коробки |
| `chdb` | встроенный движок | ClickHouse внутри процесса Python, как `clickhouse-local` |
| SQLAlchemy (`clickhouse-connect` dialect) | HTTP | ORM и инструменты на SQLAlchemy |
| [ClickHouse.Driver](../clickhouse-driver-dotnet/overview.ru.md) | HTTP | то же для .NET |

## Вопросы с собеседований

<details><summary>1. По какому протоколу работает clickhouse-connect?</summary>

HTTP (8123/8443), данные — в формате `Native` со сжатием. Родной TCP-протокол (9000) он не использует.

</details>

<details><summary>2. Чем `command` отличается от `query`?</summary>

`command` — для DDL и коротких ответов (число, строка, сводка); `query` — для выборок, возвращает `QueryResult` с типизированными строками.

</details>

<details><summary>3. Почему вставлять по одной строке плохо?</summary>

Каждая вставка — HTTP-запрос и новый кусок данных на сервере; тысячи мелких кусков нагружают слияния. Нужны пакеты или `async_insert`.

</details>

<details><summary>4. Чем серверные параметры лучше клиентских?</summary>

`{name:Type}` передаются отдельно от SQL и подставляются сервером с явным типом — инъекция невозможна, тип однозначен. `%(name)s` — экранирование и подстановка текста на клиенте.

</details>

<details><summary>5. Ловушка: вставили 10:00, прочитали 06:00. Что произошло?</summary>

Наивный `datetime` при вставке трактуется как местное время клиента (UTC+4), а читается как наивное UTC. Передавайте время с поясом или включите `naive_datetime_insert = "server"`.

</details>

<details><summary>6. Можно ли использовать один клиент из нескольких потоков?</summary>

С сессией (по умолчанию) — нет: сервер запрещает одновременные запросы в одной сессии. Клиент на поток или `autogenerate_session_id=False`.

</details>

<details><summary>7. Как прочитать 100 млн строк, не исчерпав память?</summary>

Потоковые методы (`query_row_block_stream`, `query_arrow_stream`) с `with`, или `query_arrow` для колоночного представления, или агрегация на сервере.

</details>

<details><summary>8. Зачем `create_insert_context`?</summary>

`insert` узнаёт типы колонок запросом к серверу. Контекст делает это один раз и переиспользуется для следующих пакетов.

</details>

<details><summary>9. Как получить DataFrame без лишних копий для больших данных?</summary>

`query_arrow` и `pyarrow.Table.to_pandas()` (или Polars) — колонки идут без построчного превращения в объекты Python.

</details>

<details><summary>10. Почему временная таблица «пропала» в другом клиенте?</summary>

Временные таблицы живут в сессии; у каждого клиента своя сессия (`session_id`).

</details>

<details><summary>11. Что произойдёт при опечатке в имени настройки?</summary>

Сервер вернёт ошибку 115 `UNKNOWN_SETTING`; это поведение по умолчанию (`invalid_setting_action = "error"`).

</details>

<details><summary>12. Когда выбрать родной протокол вместо clickhouse-connect?</summary>

Когда нужен прогресс выполнения и максимальная близость к `clickhouse-client` — сторонний `clickhouse-driver`. Для pandas/Arrow, работы через HTTP-прокси и официальной поддержки — clickhouse-connect.

</details>

## Шпаргалка

```text
connect   c = clickhouse_connect.get_client(host=, port=8123, username=, password=, database=)
read      c.query(sql, parameters={...}).result_rows | named_results() | first_row
          c.query_df / query_arrow / query_row_block_stream (with ...)
write     c.insert(table, rows, column_names=[...]) | insert_df | insert_arrow
params    "WHERE id = {id:UInt32}" + parameters={"id": 7}
settings  get_client(settings={...}) | query(..., settings={...})
threads   one client per thread, or autogenerate_session_id=False
time      datetime(..., tzinfo=timezone.utc) ; tz_mode="aware"
async     await clickhouse_connect.get_async_client(...)   (pip install clickhouse-connect[async])
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [02 · Типы данных и схема](../../modules/02-data-types-and-schema/overview.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md); [10 · Производительность запросов](../../modules/10-query-performance/overview.ru.md).

## Источники

- [Python integration with ClickHouse Connect](https://clickhouse.com/docs/integrations/python)
- [clickhouse-connect on GitHub](https://github.com/ClickHouse/clickhouse-connect)
- [HTTP interface](https://clickhouse.com/docs/interfaces/http)
- [Queries with parameters](https://clickhouse.com/docs/interfaces/cli#cli-queries-with-parameters)
