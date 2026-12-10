---
title: "Quiz: clickhouse-client and clickhouse-local"
lang: en
track: clickhouse
kind: library
doc: quiz
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse-local, clickhouse, cli]
status: draft
updated: 2026-12-10
---

# Quiz: clickhouse-client and clickhouse-local

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. Label: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 In which format does `clickhouse-client -q "SELECT ..."` print the result without the `-f` flag?

- A) `PrettyCompact`
- B) `TabSeparated`
- C) `CSV`
- D) `JSON`

<details><summary>Answer</summary>

**B.** In batch mode it is `TabSeparated` with no header; `PrettyCompact` borders are for interactive mode.
→ [Basic theory](basics.en.md#batch-mode---query)

</details>

## 2. 🟢 Which port does `clickhouse-client` use by default?

- A) 8123
- B) 9000
- C) 5432
- D) always 9440

<details><summary>Answer</summary>

**B.** The client speaks the native protocol (9000; usually 9440 with TLS). Port 8123 is the HTTP interface.
→ [Basic theory](basics.en.md#connecting)

</details>

## 3. 🟢 How do you safely substitute a service name from the shell variable `$s`?

- A) `-q "SELECT ... WHERE service = '$s'"`
- B) `--param_s="$s" -q "SELECT ... WHERE service = {s:String}"`
- C) `-q "SELECT ... WHERE service = \"$s\""`
- D) `--s="$s"`

<details><summary>Answer</summary>

**B.** The value is passed as a typed parameter rather than glued into the SQL text. Options A and C open the door to SQL injection, D sets a setting named `s`.
→ [Basic theory](basics.en.md#query-parameters)

</details>

## 4. 🟢 How do you load `data.csv` with a header into the table `t`?

- A) `clickhouse-client -q "INSERT INTO t FORMAT CSVWithNames" < data.csv`
- B) `clickhouse-client -q "INSERT INTO t VALUES" < data.csv`
- C) `clickhouse-client -q "LOAD DATA INFILE 'data.csv' INTO t"`
- D) `clickhouse-client --file data.csv t`

<details><summary>Answer</summary>

**A.** `INSERT ... FORMAT` reads data from stdin. `VALUES` expects SQL tuples, `LOAD DATA` is MySQL syntax, `--file` belongs to external tables.
→ [Basic theory](basics.en.md#loading-data-from-stdin)

</details>

## 5. 🟢 What is `clickhouse-local` for?

- A) Starting a local server in the background
- B) Running SQL on files without a server
- C) Making backups
- D) Connecting to a server over HTTP

<details><summary>Answer</summary>

**B.** The ClickHouse engine runs inside the process: `file()`, formats, functions — no server.
→ [Basic theory](basics.en.md#clickhouse-local-sql-on-files)

</details>

## 6. 🟡 `clickhouse-client -q "SELECT count() FROM file('/home/me/a.csv')"` returned `DATABASE_ACCESS_DENIED`. Why?

- A) The user has no `SELECT` privilege
- B) `file()` runs on the server and only sees its `user_files` directory
- C) CSV is not supported
- D) The `--multiquery` flag is needed

<details><summary>Answer</summary>

**B.** For a file on your machine use `INSERT ... FROM INFILE`, stdin or `clickhouse-local`.
→ [Advanced theory](advanced.en.md#files-on-the-server-the-file-function)

</details>

## 7. 🟡 Re-running `SELECT ... INTO OUTFILE 'r.csv' FORMAT CSV` failed. How do you fix it? (several correct)

- A) Add `TRUNCATE` after the file name
- B) Add `APPEND`
- C) Delete the file before running
- D) Add `--force`

<details><summary>Answer</summary>

**A, B and C.** The client does not silently overwrite an existing file (`FILE_ALREADY_EXISTS`). There is no `--force` flag.
→ [Advanced theory](advanced.en.md#files-on-the-client-from-infile-and-into-outfile)

</details>

## 8. 🟡 What does the script print if the second query in `q.sql` is wrong?

```bash
clickhouse-client --ignore-error --queries-file q.sql 2>/dev/null; echo "rc=$?"
```

- A) The results before the error and `rc=60`
- B) The results of all correct queries and `rc=0`
- C) Nothing, `rc=1`
- D) Only `rc=0`

<details><summary>Answer</summary>

**B.** `--ignore-error` keeps going and does not change the exit code — you have to look for the error in stderr.
→ [Advanced theory](advanced.en.md#scripts-from-a-file)

</details>

## 9. 🟡 Which type does `clickhouse-local` infer by default for a CSV column of integers?

- A) `UInt32`
- B) `Int64`
- C) `Nullable(Int64)`
- D) `String`

<details><summary>Answer</summary>

**C.** Schema inference makes columns `Nullable` and picks a wide type. Turn it off with `schema_inference_make_columns_nullable = 0`.
→ [Advanced theory](advanced.en.md#schema-inference)

</details>

## 10. 🟡 Find the bug

```bash
clickhouse-client -q "INSERT INTO kv FORMAT CSV
a,1
SELECT count() FROM kv"
```

<details><summary>Answer</summary>

After `INSERT ... FORMAT` data the next query must be separated by an empty line; otherwise `SELECT count() FROM kv` is parsed as a CSV row.
→ [Advanced theory](advanced.en.md#scripts-from-a-file)

</details>

## 11. 🔴 A script checks `[ $? -eq 516 ]` to catch an authentication error. Why doesn't the check fire?

<details><summary>Answer</summary>

The client returns the error code, but a process exit code is one byte: 516 modulo 256 is 4. Check for a non-zero code and get the cause from the text (`AUTHENTICATION_FAILED`).
→ [Expert theory](expert.en.md#1-the-exit-code-is-the-error-code-modulo-256)

</details>

## 12. 🔴 Where is the CSV parsed for `clickhouse-client -q "INSERT INTO t FORMAT CSV" < f.csv`?

- A) On the server
- B) On the client: the server sends the table structure, the client sends `Native` blocks
- C) In `clickhouse-local`
- D) In Keeper

<details><summary>Answer</summary>

**B.** That is why parse errors arrive without `Received from ...`. `--inline-insert-data` moves parsing to the server.
→ [Expert theory](expert.en.md#how-insert--format-proceeds)

</details>
