---
title: "Quiz: clickhouse-connect"
lang: en
track: clickhouse
kind: library
doc: quiz
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python]
status: draft
updated: 2026-12-10
---

# Quiz: clickhouse-connect

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. Label: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which interface does clickhouse-connect use?

- A) The native TCP protocol, port 9000
- B) HTTP, port 8123 (8443 with TLS)
- C) The MySQL protocol
- D) gRPC

<details><summary>Answer</summary>

**B.** The client uses the HTTP interface with the `Native` format inside it.
→ [Basics](basics.en.md#why-it-matters)

</details>

## 2. 🟢 Which method fits `CREATE TABLE`?

- A) `client.query`
- B) `client.command`
- C) `client.insert`
- D) `client.query_df`

<details><summary>Answer</summary>

**B.** `command` is for DDL and short answers; `query` returns result rows.
→ [Basics](basics.en.md#command-and-query)

</details>

## 3. 🟢 What is the right way to pass a user value into a query?

- A) `client.query(f"SELECT ... WHERE user = {user}")`
- B) `client.query("SELECT ... WHERE user = {user:UInt32}", parameters={"user": user})`
- C) `client.query("SELECT ... WHERE user = " + str(user))`
- D) `client.query("SELECT ... WHERE user = ?", user)`

<details><summary>Answer</summary>

**B.** A server-side parameter with an explicit type: the value is sent separately from the SQL. An f-string and concatenation open the door to injection, and `?` is not supported here.
→ [Basics](basics.en.md#query-parameters)

</details>

## 4. 🟢 Which Python type comes back for a `Decimal(10, 2)` column?

- A) `float`
- B) `decimal.Decimal`
- C) `str`
- D) `int`

<details><summary>Answer</summary>

**B.** For example, `Decimal('19.99')`. Such values are also best passed as `Decimal`, not `float`.
→ [Basics](basics.en.md#query-result)

</details>

## 5. 🟢 You need to load 100,000 rows. What is best?

- A) 100,000 `insert` calls with one row each
- B) A few `insert` calls in batches of tens of thousands of rows
- C) `command("INSERT ... VALUES ...")` for every row
- D) Write a file and ask an administrator

<details><summary>Answer</summary>

**B.** Each insert creates a data part on the server; batches reduce the number of parts and HTTP requests.
→ [Basics](basics.en.md#inserting)

</details>

## 6. 🟡 A web application uses one client in all threads and sometimes gets `Attempt to execute concurrent queries within the same session`. How do you fix it? (several correct)

- A) Create a client per thread
- B) Create the client with `autogenerate_session_id=False`
- C) Increase `max_threads`
- D) Set `compress=False`

<details><summary>Answer</summary>

**A and B.** The server forbids concurrent queries in one session; without a session, or with separate clients, there is no error.
→ [Advanced](advanced.en.md#sessions-temporary-tables-and-threads)

</details>

## 7. 🟡 How do you read 50 million rows without holding them all in memory?

- A) `query()` and `result_rows`
- B) `query_row_block_stream` inside `with`
- C) `command()`
- D) `query_df()`

<details><summary>Answer</summary>

**B.** Streaming methods process the response in blocks; `query` and `query_df` collect the whole result.
→ [Advanced](advanced.en.md#streaming-reads)

</details>

## 8. 🟡 What does `await clickhouse_connect.get_async_client(...)` need?

- A) Nothing, everything is in the base package
- B) Installing the `clickhouse-connect[async]` extra (aiohttp)
- C) Starting the server with an `--async` flag
- D) Using port 9000

<details><summary>Answer</summary>

**B.** Without aiohttp the call fails with an `ImportError` that hints at `[async]`.
→ [Advanced](advanced.en.md#async-client)

</details>

## 9. 🟡 What is `create_insert_context` useful for?

<details><summary>Answer</summary>

Before sending, `insert` asks the server for the column types. The context does this once; for the following batches only `ctx.data` changes.
→ [Advanced](advanced.en.md#repeated-inserts-the-context)

</details>

## 10. 🟡 A temporary table created by one client is not visible to another. Why?

- A) Temporary tables are dropped after every query
- B) Temporary tables live in a session, and each client has its own
- C) A `COMMIT` is needed
- D) Temporary tables are not supported over HTTP

<details><summary>Answer</summary>

**B.** By default the client creates its own session (`session_id`).
→ [Advanced](advanced.en.md#sessions-temporary-tables-and-threads)

</details>

## 11. 🔴 On a machine at UTC+4 you inserted `datetime(2026, 12, 1, 10, 0)` without a time zone into a `DateTime` column (server in UTC). What does `query` return?

- A) `datetime(2026, 12, 1, 10, 0)`
- B) `datetime(2026, 12, 1, 6, 0)`
- C) `datetime(2026, 12, 1, 14, 0)`
- D) An error

<details><summary>Answer</summary>

**B.** On insert, naive time is treated as local (10:00 UTC+4 = 06:00 UTC), and on read it comes back as naive UTC.
→ [Expert](expert.en.md#1-a-naive-datetime-on-insert-is-local-time)

</details>

## 12. 🔴 What happens when `insert` gets the string `"abc"` for a `UInt32` column?

- A) The server returns a `DatabaseError`
- B) The client raises a `ValueError` during serialization, before sending
- C) The value becomes 0
- D) The row is skipped

<details><summary>Answer</summary>

**B.** The client encodes data into `Native` using the types from `DESCRIBE` and cannot turn `"abc"` into a number.
→ [Expert](expert.en.md#why-insert-asks-the-server-first)

</details>
