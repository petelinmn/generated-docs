---
title: "Практикум: clickhouse-client и clickhouse-local"
lang: ru
track: clickhouse
kind: library
doc: practice
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse-local, clickhouse, cli, native-protocol]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Практикум: clickhouse-client и clickhouse-local

🌐 **Русский** · [English](practice.en.md)

Консольный клиент по шагам: интерактивный сеанс, запуск из скрипта, форматы вывода, параметры, файлы и коды возврата.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Клиент уже есть в образе сервера; функция `ch` запускает его внутри контейнера.

```bash
docker run -d --name ch-practice --ulimit nofile=262144:262144 clickhouse/clickhouse-server:26.8 >/dev/null
ch() { docker exec -i ch-practice clickhouse-client "$@"; }
until ch -q "SELECT 1" >/dev/null 2>&1; do sleep 1; done
ch --version
```

```text
ClickHouse client version 26.8.76.5 (official build).
```

## Часть 1. Интерактивный сеанс

```bash
docker exec -it ch-practice clickhouse-client
```

Внутри работают обычный SQL и короткие команды: `\l` — базы, `\d` — таблицы, `\c system` — сменить базу, стрелка вверх — история, `exit` — выход.

```bash
printf 'CREATE TABLE t (id UInt32, name String) ENGINE = MergeTree ORDER BY id;\nINSERT INTO t VALUES (1, %s), (2, %s);\n' "'mug'" "'pen'" | ch
ch -q "SHOW TABLES"
```

```text
t
```

## Часть 2. Форматы вывода

```bash
ch -q "SELECT * FROM t ORDER BY id"                          # not a terminal: tab-separated
ch --format CSVWithNames -q "SELECT * FROM t ORDER BY id"
ch --format JSONEachRow -q "SELECT * FROM t ORDER BY id"
ch -q "SELECT * FROM t WHERE id = 1 FORMAT Vertical"
```

```text
1	mug
2	pen
"id","name"
1,"mug"
2,"pen"
{"id":1,"name":"mug"}
{"id":2,"name":"pen"}
Row 1:
──────
id:   1
name: mug
```

**Проверка:** без терминала клиент печатает данные через табуляцию, без рамок: такой вывод удобно передавать дальше.

## Часть 3. Параметры запроса

Значение передаётся отдельно от текста запроса, поэтому кавычки в нём ничего не ломают.

```bash
ch --param_name="O'Neil mug" -q "INSERT INTO t SELECT 3, {name:String}"
ch --param_min=2 -q "SELECT * FROM t WHERE id >= {min:UInt32} ORDER BY id"
ch --param_min=abc -q "SELECT {min:UInt32}" 2>&1 | grep -oE 'BAD_QUERY_PARAMETER' | head -1
```

```text
2	pen
3	O\'Neil mug
BAD_QUERY_PARAMETER
```

## Часть 4. Файлы

```bash
seq 4 100003 | sed 's/$/,item/' | ch -q "INSERT INTO t FORMAT CSV"
ch -q "SELECT count(), max(id) FROM t"
ch -q "SELECT * FROM t ORDER BY id FORMAT CSVWithNames" | gzip > /tmp/t.csv.gz
gzip -dc /tmp/t.csv.gz | head -3; rm /tmp/t.csv.gz
```

```text
100003	100003
"id","name"
1,"mug"
2,"pen"
```

## Часть 5. Скрипты и коды возврата

```bash
ch -q "SELECT 1; SELECT no_such_column; SELECT 3" 2>/dev/null; echo "exit=$?"
ch --ignore-error -q "SELECT 1; SELECT no_such_column; SELECT 3" 2>/dev/null; echo "exit=$?"
```

```text
1
exit=47
1
3
exit=0
```

**Проверка:** без `--ignore-error` скрипт останавливается на первой ошибке и возвращает ненулевой код.

## Часть 6. Время и настройки

```bash
ch --time -q "SELECT sum(number) FROM numbers(100000000) FORMAT Null"      # seconds
ch --max_threads=1 --time -q "SELECT sum(number) FROM numbers(100000000) FORMAT Null"
ch --max_execution_time=1 -q "SELECT count() FROM numbers(1000000000000) WHERE sipHash64(number) = 1" 2>&1 | grep -oE 'TIMEOUT_EXCEEDED' | head -1
```

```text
0.039
0.042
TIMEOUT_EXCEEDED
```

**Проверка:** любую настройку сервера можно задать параметром клиента: один поток медленнее, а слишком долгий запрос остановлен.

## Убрать за собой

```bash
docker rm -f -v ch-practice
```

```text
ch-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
