---
title: "Practicum: clickhouse-client and clickhouse-local"
lang: en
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

# Practicum: clickhouse-client and clickhouse-local

🌐 [Русский](practice.ru.md) · **English**

The console client step by step: an interactive session, running from a script, output formats, parameters, files and exit codes.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The client is already in the server image; the `ch` function runs it inside the container.

```bash
docker run -d --name ch-practice --ulimit nofile=262144:262144 clickhouse/clickhouse-server:26.8 >/dev/null
ch() { docker exec -i ch-practice clickhouse-client "$@"; }
until ch -q "SELECT 1" >/dev/null 2>&1; do sleep 1; done
ch --version
```

```text
ClickHouse client version 26.8.76.5 (official build).
```

## Part 1. An interactive session

```bash
docker exec -it ch-practice clickhouse-client
```

Inside there are plain SQL and short commands: `\l` lists databases, `\d` tables, `\c system` changes the database, the up arrow gives the history, `exit` leaves.

```bash
printf 'CREATE TABLE t (id UInt32, name String) ENGINE = MergeTree ORDER BY id;\nINSERT INTO t VALUES (1, %s), (2, %s);\n' "'mug'" "'pen'" | ch
ch -q "SHOW TABLES"
```

```text
t
```

## Part 2. Output formats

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

**Check:** without a terminal the client prints tab-separated data with no frames, which is easy to pass on.

## Part 3. Query parameters

The value travels apart from the query text, so quotes in it break nothing.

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

## Part 4. Files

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

## Part 5. Scripts and exit codes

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

**Check:** without `--ignore-error` a script stops at the first error and returns a non-zero code.

## Part 6. Time and settings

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

**Check:** any server setting can be passed as a client option: one thread is slower, and a query that ran too long was stopped.

## Cleaning up

```bash
docker rm -f -v ch-practice
```

```text
ch-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
