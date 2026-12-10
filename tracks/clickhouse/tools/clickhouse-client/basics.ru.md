---
title: "clickhouse-client и clickhouse-local: базовый уровень"
lang: ru
track: clickhouse
kind: library
doc: basics
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse, cli, sql]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# clickhouse-client и clickhouse-local: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы ClickHouse](../../modules/01-clickhouse-basics/overview.ru.md) · **Время:** ~45 мин

Все выводы получены на ClickHouse 26.8.54.12 в контейнере `clickhouse` из [обзора трека](../../overview.ru.md). Команды в блоках `bash` выполняются в оболочке контейнера: `docker exec -it clickhouse bash`.

## Зачем это нужно

`clickhouse-client` — штатный консольный клиент ClickHouse: интерактивная оболочка для запросов руками и пакетный режим для скриптов. Он говорит с сервером на **родном протоколе** (native protocol, TCP-порт 9000), а не по HTTP. Его сосед `clickhouse-local` выполняет тот же SQL прямо над файлами, без сервера. Оба — один исполняемый файл `clickhouse`, а `clickhouse-client` и `clickhouse-local` — ссылки на него (то же можно запустить как `clickhouse client` и `clickhouse local`).

## Интерактивный режим

Без запроса в аргументах клиент открывает оболочку: подключается, показывает версии, подсвечивает синтаксис и дополняет имена таблиц и функций по Tab. Перед каждым результатом он повторяет запрос и печатает его `Query id`, после — число строк и время:

```text
$ clickhouse-client
ClickHouse client version 26.8.54.12 (official build).
Connecting to localhost:9000 as user default.
Connected to ClickHouse server version 26.8.54.

:) SELECT 1 AS one

SELECT 1 AS one

Query id: 8e43b175-2cf8-4963-9326-a0668974bde3

   ┌─one─┐
1. │   1 │
   └─────┘

1 row in set. Elapsed: 0.001 sec.
```

Запрос заканчивается точкой с запятой или переводом строки; с флагом `-m` (`--multiline`) Enter не отправляет запрос, пока нет `;`. Суффикс `\G` вместо `;` печатает результат вертикально — удобно для широких строк. Выход — `exit`, `quit` или Ctrl-D.

## Пакетный режим: `--query`

Запрос в `-q` (`--query`) выполняется, и клиент завершается. Без указания формата результат печатается в `TabSeparated` — по строке на запись, колонки через табуляцию, без заголовка:

```bash
clickhouse-client -q "SELECT version()"
clickhouse-client -q "SELECT number, number * 2 AS double FROM numbers(3)"
```

```text
26.8.54.12
0	0
1	2
2	4
```

Формат задают флагом `-f` (`--format`) или словом `FORMAT` в конце запроса. В формате `Pretty*` клиент по умолчанию нумерует строки:

```bash
clickhouse-client -f PrettyCompact -q "SELECT number, number * 2 AS double FROM numbers(3)"
clickhouse-client -q "SELECT 1 AS a, 'x' AS b FORMAT JSONEachRow"
```

```text
   ┌─number─┬─double─┐
1. │      0 │      0 │
2. │      1 │      2 │
3. │      2 │      4 │
   └────────┴────────┘
{"a":1,"b":"x"}
```

Несколько запросов разделяют точкой с запятой: `-q "SELECT 1; SELECT 'two'"`. Флаг `-n` (`--multiquery`) устарел и ничего не делает — режим включён всегда.

## Подключение

| Флаг | Что задаёт | По умолчанию |
|---|---|---|
| `-h`, `--host` | сервер | `localhost` |
| `--port` | порт родного протокола | `9000` (`9440` с TLS) |
| `-u`, `--user` | пользователь | `default` |
| `--password`, `--ask-password` | пароль; второй спрашивает его без отображения | — |
| `-d`, `--database` | база по умолчанию | `default` |
| `-s`, `--secure` | TLS | выкл. |

Всё сразу можно передать строкой подключения, а пользователя, пароль и хост — переменными окружения `CLICKHOUSE_USER`, `CLICKHOUSE_PASSWORD`, `CLICKHOUSE_HOST`:

```bash
clickhouse-client "clickhouse://default@localhost:9000/system" -q "SELECT currentDatabase()"
```

```text
system
```

## Таблица для примеров

```bash
cd /tmp
printf 'ts,level,service,ms\n2026-12-01 10:00:01,INFO,api,12\n2026-12-01 10:00:02,ERROR,api,340\n2026-12-01 10:00:03,INFO,auth,8\n2026-12-01 10:00:04,WARN,api,95\n' > app.csv
clickhouse-client -q "DROP DATABASE IF EXISTS cli; CREATE DATABASE cli"
clickhouse-client -d cli -q "CREATE TABLE logs (ts DateTime, level LowCardinality(String), service LowCardinality(String), ms UInt32) ENGINE = MergeTree ORDER BY (service, ts)"
```

## Загрузка данных из stdin

`INSERT ... FORMAT <формат>` без `VALUES` читает данные из стандартного ввода. Клиент сам разбирает CSV, JSON, Parquet и другие форматы и отправляет серверу готовые блоки:

```bash
clickhouse-client -d cli -q "INSERT INTO logs FORMAT CSVWithNames" < /tmp/app.csv
clickhouse-client -d cli -q "SELECT service, count() AS n, max(ms) AS worst FROM logs GROUP BY service ORDER BY service"
```

```text
api	3	340
auth	1	8
```

Так же работает конвейер: `cat dump.jsonl | clickhouse-client -q "INSERT INTO t FORMAT JSONEachRow"`. Форматы — в [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md).

## Параметры запроса

Значения не нужно вклеивать в текст запроса: место параметра обозначают `{имя:Тип}`, а значение передают флагом `--param_<имя>`. Сервер подставляет его как значение указанного типа, а не как кусок SQL — это защищает от SQL-инъекций.

```bash
clickhouse-client -d cli --param_service=api --param_min=50 \
  -q "SELECT ts, ms FROM logs WHERE service = {service:String} AND ms >= {min:UInt32} ORDER BY ts"
```

```text
2026-12-01 10:00:02	340
2026-12-01 10:00:04	95
```

## Ошибки и код возврата

Ошибка печатается в stderr с кодом и именем; клиент завершается с ненулевым кодом возврата:

```bash
clickhouse-client -q "SELECT * FROM no_such_table"; echo "rc=$?"
```

```text
Received exception from server (version 26.8.54):
Code: 60. DB::Exception: Received from localhost:9000. DB::Exception: Unknown table expression identifier 'no_such_table' in scope SELECT * FROM no_such_table. (UNKNOWN_TABLE)
(query: SELECT * FROM no_such_table)
rc=60
```

Имя в скобках (`UNKNOWN_TABLE`) удобнее для поиска, чем номер. Пакет из нескольких запросов останавливается на первой ошибке.

## clickhouse-local: SQL над файлами

`clickhouse-local` запускает движок ClickHouse внутри процесса, без сервера. Табличная функция `file()` читает файл, а формат и типы колонок определяются автоматически:

```bash
cd /tmp
clickhouse-local -q "SELECT service, count() AS n, max(ms) AS worst FROM file('app.csv') GROUP BY service ORDER BY service"
clickhouse-local -q "SELECT * FROM file('app.csv') WHERE level = 'ERROR' FORMAT JSONEachRow"
```

```text
api	3	340
auth	1	8
{"ts":"2026-12-01 10:00:02","level":"ERROR","service":"api","ms":340}
```

Это быстрый способ ответить на вопрос по CSV, логу или Parquet-файлу без загрузки в базу. Подробнее — в [продвинутой теории](advanced.ru.md#clickhouse-local).

## Частые ошибки новичков

- ❌ Ждать заголовков и рамок в выводе скрипта → ✅ без `-f` пакетный режим печатает `TabSeparated`.
- ❌ Склеивать запрос из строк оболочки (`"... WHERE service = '$s'"`) → ✅ `--param_s` и `{s:String}`.
- ❌ Подключаться к порту 8123 → ✅ `clickhouse-client` использует родной протокол, порт 9000; 8123 — HTTP.
- ❌ Писать `-n` по старым инструкциям → ✅ флаг устарел; несколько запросов через `;` работают и так.
- ❌ Загружать данные запросами `INSERT ... VALUES` по одной строке → ✅ один `INSERT ... FORMAT` из файла или stdin.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — выгрузка, настройки, скрипты, clickhouse-local.
- [01 · Основы ClickHouse](../../modules/01-clickhouse-basics/overview.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md).
- Клиент для кода: [clickhouse-connect](../../libraries/clickhouse-connect/overview.ru.md).
