---
title: "Практикум: Эксплуатация и безопасность"
lang: ru
track: clickhouse
kind: module
doc: practice
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Практикум: Эксплуатация и безопасность

🌐 **Русский** · [English](practice.en.md)

Аналитик получает доступ только к своим строкам и столбцам, его тяжёлые запросы ограничиваются. Затем таблица удаляется и возвращается из резервной копии.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Переменная `CLICKHOUSE_DEFAULT_ACCESS_MANAGEMENT` разрешает пользователю `default` создавать других пользователей.

```bash
docker run -d --name ch-practice --ulimit nofile=262144:262144 -e CLICKHOUSE_PASSWORD=Admin-Pass-2026 -e CLICKHOUSE_DEFAULT_ACCESS_MANAGEMENT=1 clickhouse/clickhouse-server:26.8 >/dev/null
q() { docker exec -i ch-practice clickhouse-client --password Admin-Pass-2026 --default_format PrettyCompactMonoBlock "$@"; }
until q -q "SELECT 1" >/dev/null 2>&1; do sleep 1; done
q <<'SQL'
CREATE TABLE sales (id UInt32, region LowCardinality(String), amount UInt32, card String) ENGINE = MergeTree ORDER BY id;
INSERT INTO sales VALUES (1, 'eu', 10, '4111'), (2, 'eu', 20, '4222'), (3, 'us', 30, '4333'), (4, 'asia', 40, '4444');
SQL
docker exec ch-practice clickhouse-client -q "SELECT 1" 2>&1 | grep -o AUTHENTICATION_FAILED
```

**Проверка:** без пароля вход закрыт. Пароли здесь учебные; в рабочей системе их не пишут в командной строке.

## Часть 1. Роль и пользователь

```bash
q <<'SQL'
CREATE ROLE reader;
GRANT SELECT(id, region, amount) ON default.sales TO reader;
CREATE USER eu_analyst IDENTIFIED WITH sha256_password BY 'Learn-Pass-2026';
GRANT reader TO eu_analyst;
SHOW GRANTS FOR reader;
SQL
a() { docker exec -i ch-practice clickhouse-client --user eu_analyst --password Learn-Pass-2026 --default_format PrettyCompactMonoBlock "$@" 2>&1 | sed -nE '/[┌│└]/p; s/.*\(([A-Z_]+)\).*/\1/p'; }
a -q "SELECT id, region, amount FROM sales ORDER BY id"
a -q "SELECT card FROM sales"
a -q "DROP TABLE sales"
```

```text
   ┌─GRANTS FOR reader───────────────────────────────────────────┐
1. │ GRANT SELECT(amount, id, region) ON default.sales TO reader │
   └─────────────────────────────────────────────────────────────┘
   ┌─id─┬─region─┬─amount─┐
1. │  1 │ eu     │     10 │
2. │  2 │ eu     │     20 │
3. │  3 │ us     │     30 │
4. │  4 │ asia   │     40 │
   └────┴────────┴────────┘
ACCESS_DENIED
ACCESS_DENIED
```

**Проверка:** разрешённые столбцы читаются, `card` и удаление — `ACCESS_DENIED`.

## Часть 2. Только свои строки

```bash
q <<'SQL'
CREATE ROW POLICY eu_only ON default.sales FOR SELECT USING region = 'eu' TO eu_analyst;
CREATE ROW POLICY all_rows ON default.sales FOR SELECT USING 1 TO default;
SQL
a -q "SELECT region, sum(amount) AS total FROM sales GROUP BY region"
q -q "SELECT region, sum(amount) AS total FROM sales GROUP BY region ORDER BY region"
```

```text
   ┌─region─┬─total─┐
1. │ eu     │    30 │
   └────────┴───────┘
   ┌─region─┬─total─┐
1. │ asia   │    40 │
2. │ eu     │    30 │
3. │ us     │    30 │
   └────────┴───────┘
```

**Проверка:** один и тот же запрос даёт аналитику один регион, администратору — все.

## Часть 3. Ограничение запросов

```bash
q -q "CREATE SETTINGS PROFILE small SETTINGS max_rows_to_read = 1000 CONST, max_execution_time = 5 CONST TO eu_analyst"
a -q "SELECT count() FROM numbers(1000000) WHERE number % 2"
a -q "SELECT 1 SETTINGS max_rows_to_read = 0"
```

```text
TOO_MANY_ROWS
SETTING_CONSTRAINT_VIOLATION
```

**Проверка:** большой запрос остановлен (`TOO_MANY_ROWS`), а снять ограничение сам пользователь не может.

## Часть 4. Резервная копия

```bash
q -q "BACKUP TABLE default.sales TO File('sales.zip')" | grep -o BACKUP_CREATED
q -q "DROP TABLE sales SYNC"                                 # DANGER: the table is gone
q -q "RESTORE TABLE default.sales FROM File('sales.zip')" | grep -o RESTORED
q -q "SELECT count() AS rows, sum(amount) AS total FROM sales"
docker exec ch-practice sh -c 'ls /var/lib/clickhouse/backups/ | head'
```

```text
BACKUP_CREATED
RESTORED
   ┌─rows─┬─total─┐
1. │    4 │   100 │
   └──────┴───────┘
sales.zip
```

Копия лежит на том же диске, что и данные. В рабочей системе её пишут во внешнее хранилище, например `S3(...)`.

## Часть 5. Остановка запроса

```bash
q -q "SELECT sleepEachRow(1) FROM numbers(100) SETTINGS max_block_size = 1, function_sleep_max_microseconds_per_block = 0 FORMAT Null" --query_id slow-one >/dev/null 2>&1 &
sleep 3
q -q "SELECT query_id, elapsed > 1 AS running, user FROM system.processes WHERE query_id = 'slow-one'"
q -q "KILL QUERY WHERE query_id = 'slow-one' SYNC" | grep -o finished
wait; q -q "SELECT count() AS still_running FROM system.processes WHERE query_id = 'slow-one'"
```

```text
   ┌─query_id─┬─running─┬─user────┐
1. │ slow-one │       1 │ default │
   └──────────┴─────────┴─────────┘
finished
   ┌─still_running─┐
1. │             0 │
   └───────────────┘
```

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
