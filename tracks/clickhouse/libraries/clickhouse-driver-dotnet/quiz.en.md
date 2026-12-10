---
title: "Quiz: ClickHouse.Driver"
lang: en
track: clickhouse
kind: library
doc: quiz
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp]
status: draft
updated: 2026-12-10
---

# Quiz: ClickHouse.Driver

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. Label: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the right way to use `ClickHouseClient` in a web application?

- A) Create it in each request handler and dispose it afterwards
- B) One instance per application (a singleton)
- C) One instance per thread
- D) One instance per table

<details><summary>Answer</summary>

**B.** The client is thread-safe and holds an HTTP connection pool; a new instance per request means extra connections and a risk of running out of sockets.
→ [Basics](basics.en.md#installation-and-connection)

</details>

## 2. 🟢 What does `ExecuteScalarAsync("SELECT count() FROM events")` return?

- A) `int`
- B) `long`
- C) `ulong` as an `object`
- D) `string`

<details><summary>Answer</summary>

**C.** `count()` in ClickHouse is `UInt64`, which is `ulong` in .NET; the method returns `object`.
→ [Basics](basics.en.md#three-execution-methods)

</details>

## 3. 🟢 How do you pass a value into a query?

- A) `$"... WHERE user = {user}"`
- B) `"... WHERE user = {user:UInt32}"` and `ps.AddParameter("user", user)`
- C) `string.Format("... WHERE user = {0}", user)`
- D) `"... WHERE user = ?"` and a positional parameter

<details><summary>Answer</summary>

**B.** A typed server-side parameter: the value is sent separately from the SQL. Interpolation and `string.Format` open the door to injection, and `?` is not supported.
→ [Basics](basics.en.md#query-parameters)

</details>

## 4. 🟢 You need to load 1 million rows. What is best?

- A) `ExecuteNonQueryAsync("INSERT ... VALUES (...)")` for every row
- B) `InsertBinaryAsync` with the whole collection of rows
- C) One row at a time through `InsertBinaryAsync`
- D) Through `ExecuteScalarAsync`

<details><summary>Answer</summary>

**B.** The driver splits the collection into batches of `BatchSize` (100,000) itself and sends them as `RowBinary`.
→ [Basics](basics.en.md#inserting)

</details>

## 5. 🟢 Why should a reader be wrapped in `using`?

<details><summary>Answer</summary>

An undisposed reader holds an HTTP connection and pooled buffers; under load the connections run out.
→ [Basics](basics.en.md#reading)

</details>

## 6. 🟡 A POCO with a `City` property reads the `city` column, and the insert fails with `UNKNOWN_IDENTIFIER`. How do you fix it?

- A) Rename the table column to `City` or add `[ClickHouseColumn(Name = "city")]`
- B) Turn on `UseSession=true`
- C) Add `ToLower()` in the SQL
- D) Increase `BatchSize`

<details><summary>Answer</summary>

**A.** Name matching is case-sensitive; the attribute sets the column name explicitly.
→ [Advanced](advanced.en.md#pocos-inserting-and-reading-objects)

</details>

## 7. 🟡 How do you set `max_threads=2` for all of a client's queries?

- A) `"Host=...;max_threads=2"`
- B) `"Host=...;set_max_threads=2"`
- C) `client.Settings.MaxThreads = 2`
- D) Only via `SET` in every query

<details><summary>Answer</summary>

**B.** Server settings in the connection string use the `set_` prefix; for a single query use `QueryOptions.CustomSettings`.
→ [Advanced](advanced.en.md#clickhouse-settings)

</details>

## 8. 🟡 A client with `UseSession=true` is used as a singleton in ASP.NET Core. What happens?

- A) Everything gets faster
- B) Parallel queries get `SESSION_IS_LOCKED`
- C) Temporary tables become visible to all clients
- D) Nothing special

<details><summary>Answer</summary>

**B.** The server runs the queries of one session strictly one at a time; a parallel query gets error 373.
→ [Advanced](advanced.en.md#sessions)

</details>

## 9. 🟡 How do you call Dapper on top of ClickHouse, and how does it pass parameters?

<details><summary>Answer</summary>

Through ADO.NET: `ClickHouseDataSource` → `OpenConnection()` → `conn.QueryAsync<T>(sql, new { min = 2 })`. Dapper writes `@min`, and the driver rewrites it into a server-side `{min:Type}`.
→ [Advanced](advanced.en.md#adonet-and-dapper)

</details>

## 10. 🟡 What is `UseSchemaCache = true` in `InsertOptions` good for?

- A) It compresses data more
- B) It removes the schema probe before repeated inserts into the same table
- C) It enables asynchronous inserts on the server
- D) It creates the table if it does not exist

<details><summary>Answer</summary>

**B.** Before an insert the driver learns the column types with `SELECT ... WHERE 1=0`; the cache does this once per table.
→ [Advanced](advanced.en.md#batch-inserts-insertoptions)

</details>

## 11. 🔴 On a machine at UTC+4 you inserted `new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Local)` into a `DateTime` column (server in UTC). What is in the table?

- A) `2026-12-01 10:00:00`
- B) `2026-12-01 06:00:00`
- C) `2026-12-01 14:00:00`
- D) An error

<details><summary>Answer</summary>

**B.** `Local` is a point in time; the driver converts it to UTC: 10:00 UTC+4 = 06:00 UTC. With `Unspecified`, 10:00 in the column's time zone would have been written.
→ [Expert](expert.en.md#1-datetimekind-decides-how-time-is-interpreted)

</details>

## 12. 🔴 What does this code print for a `Decimal(10, 2)` column with the default settings?

```csharp
var v = reader.GetValue(0);
Console.WriteLine(v.GetType().Name);
var d = (decimal)v;
```

- A) `Decimal`, and then everything works
- B) `ClickHouseDecimal`, and then `InvalidCastException`
- C) `Double`
- D) `String`

<details><summary>Answer</summary>

**B.** By default `UseCustomDecimals=true`, and the value is a `ClickHouseDecimal`; an unboxing cast to `decimal` is impossible. You need `reader.GetDecimal(0)` or `UseCustomDecimals=false`.
→ [Expert](expert.en.md#2-decimal-is-read-as-clickhousedecimal)

</details>
