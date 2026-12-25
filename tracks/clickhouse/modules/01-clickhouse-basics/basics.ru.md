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
updated: 2026-12-24
---

# Основы ClickHouse: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** SQL, Docker · **Время:** ~1 ч

## О чём этот модуль

Модуль открывает трек: предметная область сквозного примера — аналитика посещений сайта. К концу модуля читатель умеет:

- объяснить, чем колоночная база отличается от строковой и когда это важно;
- запустить сервер, выполнять запросы из консоли, по HTTP и из Python;
- создать таблицу `MergeTree`, вставить данные и построить первые отчёты.

## Модель: данные хранятся по столбцам

**Аналитическая база** (OLAP, online analytical processing) отвечает на вопросы вроде «сколько посетителей было на каждой странице за месяц»: запрос затрагивает миллионы строк, но несколько столбцов. **Колоночная** база хранит значения каждого столбца вместе, а не строку целиком. Аналогия — картотека, разложенная не по людям, а по признакам: чтобы сложить все возрасты, не нужно доставать анкеты целиком. Значения одного столбца похожи друг на друга, поэтому сжимаются очень сильно, а запрос читает только те столбцы, которые ему нужны. **Движок** (engine) таблицы определяет, как данные лежат на диске; основной — `MergeTree`: данные пишутся неизменяемыми кусками (parts), отсортированными по ключу `ORDER BY`, и сливаются в фоне.

```mermaid
flowchart LR
  Q["report: sum(seconds) by page"] --> R["reads columns page, seconds"]
  R --> D["column files on disk, compressed"]
  Q -.- X["columns note, user_id are not read"]
```

## Подготовка

Нужен работающий сервер ClickHouse 26.8 (команда запуска — в [обзоре трека](../../overview.ru.md)) и консольный клиент `clickhouse-client`. Примеры выполняются в отдельной базе: `CREATE DATABASE learn` и `clickhouse-client --database learn`. Блоки одного документа идут по порядку и используют ранее созданные таблицы.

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

## Сценарий: сколько данных читает отчёт

Таблица `events` с миллионом строк и широким текстовым столбцом `note`. Два запроса читают её по-разному: один считает сумму по одному столбцу, другой хэширует все столбцы. Журнал запросов `system.query_log` показывает, сколько байт прочитал каждый, а `system.columns` — как сжат каждый столбец.

```sql
CREATE TABLE events
(
    day     Date,
    page    String,
    user_id UInt32,
    seconds UInt16,
    note    String
)
ENGINE = MergeTree
ORDER BY (page, day);

INSERT INTO events
SELECT toDate('2026-12-01') + number % 30, concat('/p', toString(number % 20)), number % 5000, number % 300, repeat('x', 100)
FROM numbers(1000000);

SELECT count() AS rows, uniqExact(page) AS pages FROM events;

SELECT sum(seconds) FROM events SETTINGS log_comment = 'one_column';

SELECT sum(cityHash64(*)) > 0 AS read_all FROM events SETTINGS log_comment = 'all_columns';

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn01' AND log_comment IN ('one_column', 'all_columns')
ORDER BY log_comment DESC
LIMIT 1 BY log_comment;

SELECT name, formatReadableSize(data_uncompressed_bytes) AS raw, formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = 'learn01' AND table = 'events'
ORDER BY name;
```

```text
CREATE TABLE events
(
    day     Date,
    page    String,
    user_id UInt32,
    seconds UInt16,
    note    String
)
ENGINE = MergeTree
ORDER BY (page, day);

INSERT INTO events
SELECT toDate('2026-12-01') + number % 30, concat('/p', toString(number % 20)), number % 5000, number % 300, repeat('x', 100)
FROM numbers(1000000);

SELECT count() AS rows, uniqExact(page) AS pages FROM events;
   ┌────rows─┬─pages─┐
1. │ 1000000 │    20 │
   └─────────┴───────┘

SELECT sum(seconds) FROM events SETTINGS log_comment = 'one_column';
   ┌─sum(seconds)─┐
1. │    149490000 │ -- 149.49 million
   └──────────────┘

SELECT sum(cityHash64(*)) > 0 AS read_all FROM events SETTINGS log_comment = 'all_columns';
   ┌─read_all─┐
1. │        1 │
   └──────────┘

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn01' AND log_comment IN ('one_column', 'all_columns')
ORDER BY log_comment DESC
LIMIT 1 BY log_comment;
   ┌─query───────┬─read_rows─┬─read───────┐
1. │ one_column  │   1000000 │ 1.91 MiB   │
2. │ all_columns │   1000000 │ 112.06 MiB │
   └─────────────┴───────────┴────────────┘

SELECT name, formatReadableSize(data_uncompressed_bytes) AS raw, formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = 'learn01' AND table = 'events'
ORDER BY name;
   ┌─name────┬─raw────────┬─compressed─┐
1. │ day     │ 1.91 MiB   │ 9.01 KiB   │
2. │ note    │ 103.00 MiB │ 422.54 KiB │
3. │ page    │ 10.97 MiB  │ 50.71 KiB  │
4. │ seconds │ 1.91 MiB   │ 9.76 KiB   │
5. │ user_id │ 3.81 MiB   │ 96.77 KiB  │
   └─────────┴────────────┴────────────┘
```

### Разбор

- Таблица создаётся с движком `MergeTree` и `ORDER BY (page, day)`; вставка одним оператором `INSERT … SELECT` записала миллион строк, `count()` подтверждает это, а `uniqExact(page)` находит 20 страниц.
- Запрос по одному столбцу прочитал все 1 000 000 строк, но всего 1,91 MiB: только столбец `seconds` (2 байта на значение). Запрос по всем столбцам прочитал те же строки, но 112,06 MiB: основную часть составляет столбец `note`. Это и есть выигрыш колоночного хранения: отчёт платит только за нужные ему столбцы.
- Сжатие: `note` занимает 103 MiB в несжатом виде и 422 KiB на диске, потому что значения одинаковы; у `day` — 1,91 MiB против 9 KiB. Одинаковые соседние значения сжимаются сильнее всего, поэтому столбцы с низким разнообразием дёшевы.
- `SYSTEM FLUSH LOGS` сбрасывает буфер журнала на диск, иначе запросы ещё не видны в `system.query_log`; `LIMIT 1 BY log_comment` оставляет по одной строке на запрос.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| отчёты по миллиардам событий, логов, метрик | ClickHouse | [PostgreSQL](../../../postgresql/overview.ru.md): медленнее на больших сканированиях |
| заказы, пользователи, точечные чтения и изменения | — | PostgreSQL: строки и транзакции |
| поиск по тексту, релевантность | — | [OpenSearch](../../../opensearch/overview.ru.md) |
| кэш и быстрые ключ-значение | — | [Redis](../../../redis/overview.ru.md) |
| данные вставляются пачками и почти не меняются | ClickHouse | — |
| нужна уникальность по ключу и многострочные транзакции | — | PostgreSQL |

Сравнение с аналогами: Строковая база (PostgreSQL) читает запись целиком и хороша для точечных операций; колоночная читает нужные столбцы и хороша для агрегаций. ClickHouse не проверяет уникальность первичного ключа, не оптимизирован под точечные изменения и не заменяет транзакционную базу. Поисковый движок ([OpenSearch](../../../opensearch/overview.ru.md)) тоже умеет агрегации, но строит инвертированный индекс по тексту, а ClickHouse читает столбцы целиком. Облачные хранилища (BigQuery, Snowflake) решают ту же задачу как сервис.

> ⚠️ Проверить: сравнение с BigQuery и Snowflake дано по общим свойствам, в окружении не запускалось.

## Попробуйте сами

1. Что изменится в сценарии, если в запросе указать `SELECT *` вместо одного столбца?
2. Почему столбец `note` из ста одинаковых символов занимает 422 KiB, а не 103 MiB?
3. Меняет ли `ORDER BY` в `CREATE TABLE` порядок строк в результате `SELECT` без `ORDER BY`?

<details>
<summary>Ответы</summary>

1. Запрос прочитает все столбцы, объём чтения вырастет до десятков MiB, как у запроса по всем столбцам в сценарии.
2. Одинаковые значения подряд сжимаются почти полностью; на диске остаётся 422 KiB (сценарий).
3. Нет: `ORDER BY` в таблице задаёт порядок хранения и первичный индекс; порядок результата гарантируется только `ORDER BY` в запросе (раздел «Таблица и вставка»).

</details>

## Итоги

- Колоночная база читает только нужные столбцы и хорошо сжимает похожие значения.
- ClickHouse создан для аналитики по большим данным, а не для заказов и точечных изменений.
- Основной движок — `MergeTree`; `ORDER BY` в таблице задаёт порядок хранения и индекс.
- К серверу подключаются из консоли, по HTTP и клиентской библиотекой.
- Порядок строк результата без `ORDER BY` в запросе не гарантирован.

**Дальше:** остаётся понять, какие типы данных выбрать, чтобы таблица была компактной и быстрой, — это тема [модуля 02](../02-data-types-and-schema/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Типы данных и схема](../02-data-types-and-schema/overview.ru.md)

## Источники

- [ClickHouse: What is ClickHouse?](https://clickhouse.com/docs/intro)
- [ClickHouse: clickhouse-client](https://clickhouse.com/docs/interfaces/cli)
- [ClickHouse: HTTP interface](https://clickhouse.com/docs/interfaces/http)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
- [ClickHouse: CREATE TABLE](https://clickhouse.com/docs/sql-reference/statements/create/table)
