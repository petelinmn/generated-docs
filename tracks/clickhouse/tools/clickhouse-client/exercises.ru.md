---
title: "Упражнения: clickhouse-client и clickhouse-local"
lang: ru
track: clickhouse
kind: library
doc: exercises
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse-local, clickhouse, cli]
status: draft
updated: 2026-12-10
---

# Упражнения: clickhouse-client и clickhouse-local

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются в оболочке контейнера `clickhouse` из [обзора трека](../../overview.ru.md): `docker exec -it clickhouse bash`. Подсказки и решения — под спойлерами.

Заготовка — журнал запросов к API и пустая таблица:

```bash
cd /tmp
printf 'ts,path,status,ms\n2026-12-01 10:00:00,/orders,200,35\n2026-12-01 10:00:01,/orders,500,410\n2026-12-01 10:00:02,/users,200,12\n2026-12-01 10:00:03,/orders,200,48\n2026-12-01 10:00:04,/users,404,5\n' > access.csv
clickhouse-client -q "DROP DATABASE IF EXISTS ex; CREATE DATABASE ex"
clickhouse-client -d ex -q "CREATE TABLE access (ts DateTime, path LowCardinality(String), status UInt16, ms UInt32) ENGINE = MergeTree ORDER BY (path, ts)"
```

## 1. Загрузка и первый отчёт

Загрузите `access.csv` в таблицу `ex.access` и выведите число запросов и среднее время (с одним знаком после запятой) по каждому пути в формате `PrettyCompactMonoBlock` без номеров строк.

<details><summary>Подсказка</summary>

`INSERT ... FORMAT CSVWithNames` из stdin; формат — `-f`, номера строк отключает настройка `--output_format_pretty_row_numbers=0`. См. [загрузку из stdin](basics.ru.md#загрузка-данных-из-stdin).

</details>

<details><summary>Решение</summary>

```bash
clickhouse-client -d ex -q "INSERT INTO access FORMAT CSVWithNames" < /tmp/access.csv
clickhouse-client -d ex -f PrettyCompactMonoBlock --output_format_pretty_row_numbers=0 \
  -q "SELECT path, count() AS hits, round(avg(ms), 1) AS avg_ms FROM access GROUP BY path ORDER BY path"
```

```text
┌─path────┬─hits─┬─avg_ms─┐
│ /orders │    3 │  164.3 │
│ /users  │    2 │    8.5 │
└─────────┴──────┴────────┘
```

</details>

## 2. Отчёт с параметрами

Напишите команду, которая выводит запросы к заданному пути со статусом не ниже заданного; путь и статус передаются параметрами. Проверьте на `/orders` и 500.

<details><summary>Подсказка</summary>

`{path:String}`, `{min_status:UInt16}` и флаги `--param_...`. См. [параметры запроса](basics.ru.md#параметры-запроса).

</details>

<details><summary>Решение</summary>

```bash
clickhouse-client -d ex --param_path=/orders --param_min_status=500 \
  -q "SELECT ts, status, ms FROM access WHERE path = {path:String} AND status >= {min_status:UInt16}"
```

```text
2026-12-01 10:00:01	500	410
```

</details>

## 3. Анализ файла без сервера

С помощью `clickhouse-local` найдите в `access.csv` долю ошибок (статус ≥ 400) по каждому пути и выведите её в `JSONEachRow`, округлив до двух знаков.

<details><summary>Подсказка</summary>

`countIf(status >= 400) / count()` и `round(..., 2)`. См. [clickhouse-local](advanced.ru.md#clickhouse-local).

</details>

<details><summary>Решение</summary>

```bash
cd /tmp
clickhouse-local -q "SELECT path, round(countIf(status >= 400) / count(), 2) AS error_rate FROM file('access.csv') GROUP BY path ORDER BY path FORMAT JSONEachRow"
```

```text
{"path":"\/orders","error_rate":0.33}
{"path":"\/users","error_rate":0.5}
```

Слеш в JSON экранирован (`\/`) — это допустимо по стандарту JSON; отключает настройка `output_format_json_escape_forward_slashes = 0`.

</details>

## 4. CSV → Parquet → сервер

Сконвертируйте `access.csv` в `access.parquet` с помощью `clickhouse-local`, оставив только успешные запросы (статус 200), и загрузите файл в `ex.access` через `FROM INFILE`. Сколько строк станет в таблице?

<details><summary>Подсказка</summary>

`INTO OUTFILE ... TRUNCATE FORMAT Parquet`, затем `INSERT INTO access FROM INFILE '...' FORMAT Parquet`. См. [конвертацию форматов](advanced.ru.md#конвертация-форматов-и-маски-файлов).

</details>

<details><summary>Решение</summary>

```bash
cd /tmp
clickhouse-local -q "SELECT * FROM file('access.csv') WHERE status = 200 INTO OUTFILE 'access.parquet' TRUNCATE FORMAT Parquet"
clickhouse-client -d ex -q "INSERT INTO access FROM INFILE '/tmp/access.parquet' FORMAT Parquet"
clickhouse-client -d ex -q "SELECT count(), countIf(status = 200) FROM access"
```

```text
8	6
```

Пять строк из упражнения 1 и три успешных из Parquet-файла.

</details>

## 5. Фильтр по локальному списку

Есть файл `/tmp/watch.csv` со списком путей, за которыми нужно следить. Не создавая таблицу на сервере, выведите число запросов к этим путям.

```bash
printf '/users\n/admin\n' > /tmp/watch.csv
```

<details><summary>Подсказка</summary>

Внешняя таблица: `--external --file=... --name=... --structure='path String'`. См. [справочник](expert.ru.md#внешние-таблицы).

</details>

<details><summary>Решение</summary>

```bash
clickhouse-client -d ex --external --file=/tmp/watch.csv --name=watch --structure='path String' --format=CSV \
  -q "SELECT path, count() FROM access WHERE path IN watch GROUP BY path"
```

```text
/users	3
```

Две строки из упражнения 1 и одна из Parquet-файла. Файл уходит на сервер вместе с запросом как временная таблица и исчезает после него.

</details>
