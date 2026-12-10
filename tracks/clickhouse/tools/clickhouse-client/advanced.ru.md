---
title: "clickhouse-client и clickhouse-local: продвинутый уровень"
lang: ru
track: clickhouse
kind: library
doc: advanced
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse-local, clickhouse, cli, parquet]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# clickhouse-client и clickhouse-local: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md) · **Время:** ~1,5 ч

Все выводы получены на ClickHouse 26.8.54.12 в оболочке контейнера `clickhouse`.

## Данные для примеров

```bash
cd /tmp
printf 'ts,level,service,ms\n2026-12-01 10:00:01,INFO,api,12\n2026-12-01 10:00:02,ERROR,api,340\n2026-12-01 10:00:03,INFO,auth,8\n2026-12-01 10:00:04,WARN,api,95\n' > app.csv
rm -f out.csv app.parquet
clickhouse-client -q "DROP DATABASE IF EXISTS cli; CREATE DATABASE cli"
clickhouse-client -d cli -q "CREATE TABLE logs (ts DateTime, level LowCardinality(String), service LowCardinality(String), ms UInt32) ENGINE = MergeTree ORDER BY (service, ts)"
clickhouse-client -d cli -q "INSERT INTO logs FORMAT CSVWithNames" < app.csv
```

## Файлы на клиенте: `FROM INFILE` и `INTO OUTFILE`

Две конструкции SQL работают с файлами **на машине клиента**: `INSERT ... FROM INFILE` читает файл, `SELECT ... INTO OUTFILE` пишет результат. Сжатие определяется по расширению или задаётся явно словом `COMPRESSION`:

```bash
cd /tmp
gzip -kf app.csv
clickhouse-client -d cli -q "INSERT INTO logs FROM INFILE '/tmp/app.csv.gz' COMPRESSION 'gzip' FORMAT CSVWithNames"
clickhouse-client -d cli -q "SELECT count() FROM logs"
clickhouse-client -d cli -q "SELECT * FROM logs WHERE level = 'ERROR' INTO OUTFILE '/tmp/out.csv' FORMAT CSV"
cat /tmp/out.csv
```

```text
8
"2026-12-01 10:00:02","ERROR","api",340
"2026-12-01 10:00:02","ERROR","api",340
```

Существующий файл клиент не перезаписывает:

```bash
clickhouse-client -q "SELECT 1 INTO OUTFILE '/tmp/out.csv' FORMAT CSV"
clickhouse-client -q "SELECT 1 INTO OUTFILE '/tmp/out.csv' TRUNCATE FORMAT CSV"
cat /tmp/out.csv
```

```text
Error on processing query: Code: 504. DB::Exception: File /tmp/out.csv exists, consider using APPEND or TRUNCATE. (FILE_ALREADY_EXISTS) (version 26.8.54.12 (official build))
(query: SELECT 1 INTO OUTFILE '/tmp/out.csv' FORMAT CSV)
1
```

`TRUNCATE` перезаписывает файл, `APPEND` дописывает в конец.

## Файлы на сервере: функция `file()`

Табличная функция `file()` в `clickhouse-client` выполняется **на сервере** и видит только каталог `user_files` сервера, а не файлы рядом с клиентом:

```bash
clickhouse-client -q "SELECT count() FROM file('/tmp/app.csv')"
clickhouse-client -q "SELECT getServerSetting('user_files_path')"
```

```text
Received exception from server (version 26.8.54):
Code: 291. DB::Exception: Received from localhost:9000. DB::Exception: File `/tmp/app.csv` is not inside `/var/lib/clickhouse/user_files`. (DATABASE_ACCESS_DENIED)
(query: SELECT count() FROM file('/tmp/app.csv'))
/var/lib/clickhouse/user_files/
```

Правило: файл на своей машине — `FROM INFILE`, `INTO OUTFILE` или stdin; файл на сервере — `file()`; файл без сервера вообще — `clickhouse-local`.

## Настройки

Любую настройку сессии можно задать флагом `--<имя>=<значение>`, а для одного запроса — словом `SETTINGS`:

```bash
clickhouse-client --max_threads=1 -q "SELECT getSetting('max_threads')"
clickhouse-client -q "SELECT getSetting('max_threads') SETTINGS max_threads = 2"
```

```text
1
2
```

Например, `--output_format_pretty_row_numbers=0` убирает нумерацию строк в форматах `Pretty*`, а `--max_execution_time=30` ограничивает время запроса.

## Скрипты из файла

`--queries-file` выполняет запросы из файла; `--echo` печатает каждый запрос перед результатом. По умолчанию пакет останавливается на первой ошибке; `--ignore-error` продолжает:

```bash
cd /tmp
printf 'SELECT 1;\nSELECT * FROM nope;\nSELECT 3;\n' > q.sql
clickhouse-client --queries-file q.sql 2>/dev/null; echo "rc=$?"
clickhouse-client --ignore-error --queries-file q.sql 2>/dev/null; echo "rc=$?"
```

```text
1
rc=60
1
3
rc=0
```

С `--ignore-error` ошибка не влияет на код возврата — проверяйте результат иначе.

Внутри одного `-q` после `INSERT ... FORMAT` с данными следующий запрос отделяется **пустой строкой**: иначе клиент примет его за продолжение данных.

```bash
clickhouse-client -d cli -q "CREATE OR REPLACE TABLE kv (k String, v UInt8) ENGINE = Memory"
clickhouse-client -d cli -q "INSERT INTO kv FORMAT CSV
a,1
b,2

SELECT count() FROM kv"
```

```text
2
```

## Время, память и вертикальный вывод

`-t` (`--time`) печатает время выполнения в stderr — удобно для замеров; `--memory-usage` — память. `-E` (`--vertical`) печатает каждую строку столбиком, как `\G` в интерактивном режиме (в `-q` суффикс `\G` не работает):

```bash
clickhouse-client -E -q "SELECT 1 AS a, 'x' AS b"
```

```text
Row 1:
──────
a: 1
b: x
```

## clickhouse-local

### Вывод схемы

`clickhouse-local` определяет формат по расширению и типы — по первым строкам файла. `DESCRIBE` показывает результат; по умолчанию колонки получаются `Nullable`:

```bash
cd /tmp
clickhouse-local -q "DESCRIBE file('app.csv')" | cut -f1,2
clickhouse-local -q "DESCRIBE file('app.csv') SETTINGS schema_inference_make_columns_nullable = 0" | cut -f1,2
```

```text
ts	Nullable(DateTime)
level	Nullable(String)
service	Nullable(String)
ms	Nullable(Int64)
ts	DateTime
level	String
service	String
ms	Int64
```

Структуру можно задать и явно: `file('app.csv', 'CSVWithNames', 'ts DateTime, level String, service String, ms UInt32')`.

### Данные из stdin

Данные со стандартного ввода доступны как таблица `table`. Формат задаёт `--input-format`, а если в данных нет заголовка — структура `--structure`:

```bash
cd /tmp
cat app.csv | clickhouse-local --input-format CSVWithNames -q "SELECT level, count() FROM table GROUP BY level ORDER BY level"
printf '1\tOslo\n2\tRiga\n' | clickhouse-local --structure "id UInt32, city String" --input-format TSV -q "SELECT city FROM table WHERE id = 2"
```

```text
ERROR	1
INFO	2
WARN	1
Riga
```

### Конвертация форматов и маски файлов

`INTO OUTFILE` превращает `clickhouse-local` в конвертер форматов, а маска в `file()` читает много файлов сразу; виртуальная колонка `_file` говорит, из какого файла строка:

```bash
cd /tmp
clickhouse-local -q "SELECT * FROM file('app.csv') INTO OUTFILE 'app.parquet' FORMAT Parquet"
clickhouse-local -q "SELECT count(), sum(ms) FROM file('app.parquet')"
mkdir -p logs && cp app.csv logs/a.csv && cp app.csv logs/b.csv
clickhouse-local -q "SELECT _file, count() FROM file('logs/*.csv') GROUP BY _file ORDER BY _file"
```

```text
4	455
a.csv	4
b.csv	4
```

### Связка с сервером

`clickhouse-local` готовит данные, `clickhouse-client` загружает их — в формате `Native`, без повторного разбора текста:

```bash
cd /tmp
clickhouse-local -q "SELECT * FROM file('app.csv') FORMAT Native" | clickhouse-client -d cli -q "INSERT INTO logs FORMAT Native"
clickhouse-client -d cli -q "SELECT count() FROM logs"
```

```text
12
```

Без `--path` все таблицы `clickhouse-local` живут в памяти и пропадают при выходе. С `--path <каталог>` он хранит базы на диске, как маленький сервер.

## Частые ошибки

- ❌ `SELECT ... FROM file('/home/me/data.csv')` в `clickhouse-client` → ✅ `file()` выполняется на сервере; для своего файла — `FROM INFILE` или stdin.
- ❌ Повторный запуск с `INTO OUTFILE` в тот же файл → ✅ `TRUNCATE` или `APPEND`.
- ❌ Следующий запрос сразу после данных `INSERT ... FORMAT` в одном `-q` → ✅ пустая строка между ними.
- ❌ Доверять `Nullable(Int64)` из вывода схемы при создании таблицы → ✅ проверьте типы и уберите лишний `Nullable`.
- ❌ Полагаться на код возврата с `--ignore-error` → ✅ он 0 даже при ошибках.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md); [13 · Интеграции](../../modules/13-integrations/overview.ru.md) — табличные функции `s3()`, `url()`, `postgresql()`.
- Рецепт: [аналитика логов](../../recipes/log-analytics/overview.ru.md).
