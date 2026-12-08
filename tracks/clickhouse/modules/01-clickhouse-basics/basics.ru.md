---
title: "Основы ClickHouse: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Основы ClickHouse: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** SQL, Docker · **Время:** ~1 ч

## Строки и колонки

Транзакционная база хранит строку целиком: удобно читать и менять одну запись. Колоночная хранит каждую колонку отдельно:

| | Построчное хранение | Колоночное хранение |
|---|---|---|
| Отчёт по 2 колонкам из 100 | читает все 100 | читает 2 |
| Прочитать одну запись целиком | одно обращение | по обращению на колонку |
| Сжатие | умеренное | высокое: рядом однотипные значения |
| Типичная задача | заказы, пользователи | события, логи, метрики |

## Запуск и клиенты

Сервер запускается командой из [обзора трека](../../overview.ru.md). Консольный клиент внутри контейнера:

```bash
docker exec -it clickhouse clickhouse-client
```

Тот же сервер доступен по HTTP — достаточно стандартной библиотеки:

```python
import urllib.request


def query(sql):
    request = urllib.request.Request("http://localhost:8123/", data=sql.encode())
    return urllib.request.urlopen(request).read().decode()


print(query("SELECT 6 * 7 AS answer FORMAT JSONEachRow"), end="")
print(query("SELECT number, number * number FROM numbers(3)"), end="")
```

```text
{"answer":42}
0	0
1	1
2	4
```

По умолчанию HTTP отдаёт `TabSeparated`; формат задаётся словом `FORMAT` в конце запроса. Для приложений есть клиентские библиотеки, например `clickhouse-connect` (`pip install clickhouse-connect`):

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_cities (name String, people UInt32) "
               "ENGINE = MergeTree ORDER BY name")
client.insert("demo_cities", [["Oslo", 709000], ["Riga", 605000], ["Bern", 134000]],
              column_names=["name", "people"])
result = client.query("SELECT name, people FROM demo_cities ORDER BY people DESC")
for row in result.result_rows:
    print(*row)
```

```text
Oslo 709000
Riga 605000
Bern 134000
```

## Таблица и вставка

У каждой таблицы есть **движок**, определяющий хранение. Основной — `MergeTree`. `ORDER BY` задаёт порядок строк на диске и первичный индекс.

```sql
CREATE TABLE visits
(
    day     Date,
    page    String,
    user_id UInt32,
    seconds UInt16
)
ENGINE = MergeTree
ORDER BY (page, day);

INSERT INTO visits VALUES
    ('2026-12-01', '/home',  1, 30),
    ('2026-12-01', '/home',  2, 10),
    ('2026-12-01', '/price', 1, 95),
    ('2026-12-02', '/home',  1, 5),
    ('2026-12-02', '/price', 3, 40);

SELECT * FROM visits ORDER BY day, page, user_id;
```

```text
┌────────day─┬─page───┬─user_id─┬─seconds─┐
│ 2026-12-01 │ /home  │       1 │      30 │
│ 2026-12-01 │ /home  │       2 │      10 │
│ 2026-12-01 │ /price │       1 │      95 │
│ 2026-12-02 │ /home  │       1 │       5 │
│ 2026-12-02 │ /price │       3 │      40 │
└────────────┴────────┴─────────┴─────────┘
```

Порядок строк без `ORDER BY` в `SELECT` не гарантирован: блоки обрабатываются параллельно.

## Первые отчёты

Обычный SQL плюс удобные функции: `count()`, `uniqExact` (число различных значений), условные `countIf` и `sumIf`.

```sql
SELECT page,
       count() AS visits,
       uniqExact(user_id) AS users,
       countIf(seconds >= 30) AS long_visits,
       sum(seconds) AS total_seconds
FROM visits
GROUP BY page
ORDER BY page;
```

```text
┌─page───┬─visits─┬─users─┬─long_visits─┬─total_seconds─┐
│ /home  │      3 │     2 │           1 │            45 │
│ /price │      2 │     2 │           2 │           135 │
└────────┴────────┴───────┴─────────────┴───────────────┘
```

## Ошибки новичка

- Вставлять по одной строке из цикла, не думая о размере пакета.
- Писать `SELECT *` по широкой таблице: читаются все колонки.
- Считать, что `ORDER BY` в определении таблицы сортирует результат запросов.
- Открывать порт сервера без пароля наружу.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Типы данных и схема](../02-data-types-and-schema/overview.ru.md)

## Источники

- [ClickHouse: What is ClickHouse?](https://clickhouse.com/docs/intro)
- [ClickHouse: clickhouse-client](https://clickhouse.com/docs/interfaces/cli)
- [ClickHouse: HTTP interface](https://clickhouse.com/docs/interfaces/http)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
- [ClickHouse: CREATE TABLE](https://clickhouse.com/docs/sql-reference/statements/create/table)
