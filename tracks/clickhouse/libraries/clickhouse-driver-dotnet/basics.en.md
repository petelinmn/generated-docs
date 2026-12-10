---
title: "ClickHouse.Driver: basics"
lang: en
track: clickhouse
kind: library
doc: basics
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp, dotnet, client]
versions: "ClickHouse 26.8; ClickHouse.Driver 1.7.0; .NET 11"
status: draft
updated: 2026-12-10
---

# ClickHouse.Driver: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · ClickHouse basics](../../modules/01-clickhouse-basics/overview.en.md); [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md) · **Time:** ~45 min

All output was produced on ClickHouse 26.8.54.12 (the `clickhouse` container from the [track overview](../../overview.en.md)) and ClickHouse.Driver 1.7.0 on .NET 11. The examples are top-level statements of a single `Program.cs` and run in order.

## Why it matters

`ClickHouse.Driver` is the official ClickHouse client for .NET (the package used to be called `ClickHouse.Client`). The package contains two clients:

- The **HTTP client** `ClickHouseClient` and an ADO.NET provider are stable and fit most applications. Data travels over HTTP (8123, or 8443 with TLS) in the binary `RowBinary` format.
- The **TCP client** `ClickHouseTcpClient` is experimental and uses the native protocol (9000); its API may change.

This material covers the HTTP client.

## Installation and connection

```sh
dotnet add package ClickHouse.Driver
```

```csharp
using System.Globalization;
using ClickHouse.Driver;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;   // stable number formatting in the output

using var admin = new ClickHouseClient("Host=127.0.0.1;Port=8123;Username=default;Password=");
Console.WriteLine(await admin.ExecuteScalarAsync("SELECT version()"));
await admin.ExecuteNonQueryAsync("DROP DATABASE IF EXISTS cc_net");
await admin.ExecuteNonQueryAsync("CREATE DATABASE cc_net");

using var client = new ClickHouseClient("Host=127.0.0.1;Database=cc_net");
```

```text
26.8.54.12
```

The connection string is `key=value` pairs separated by `;`: `Host`, `Port`, `Username`, `Password`, `Database`, `Protocol` (`http`/`https`). Instead of a string you can pass a `ClickHouseClientSettings` object.

`ClickHouseClient` is thread-safe and holds an HTTP connection pool: create **one instance per application**, not one per request.

## Three execution methods

- `ExecuteNonQueryAsync(sql)` — DDL and commands without a result.
- `ExecuteScalarAsync(sql)` — the first value of the first row (`object`).
- `ExecuteReaderAsync(sql)` — row-by-row reading through a `ClickHouseDataReader`.

```csharp
await client.ExecuteNonQueryAsync("""
    CREATE TABLE events (
        ts     DateTime,
        user   UInt32,
        kind   LowCardinality(String),
        amount Decimal(10, 2),
        tags   Array(String),
        promo  Nullable(String)
    ) ENGINE = MergeTree ORDER BY (kind, ts)
    """);
var count = await client.ExecuteScalarAsync("SELECT count() FROM events");
Console.WriteLine($"{count} {count!.GetType().Name}");
```

```text
0 UInt64
```

`count()` in ClickHouse returns `UInt64`, so .NET received a `ulong`.

## Inserting

`InsertBinaryAsync(table, columns, rows)` takes rows as `object[]` and sends them in one request in the `RowBinary` format, in batches of 100,000 rows. It returns the number of rows inserted:

```csharp
var rows = new List<object[]>
{
    new object[] { new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc), 1u, "view", 0m, new[] { "home" }, null! },
    new object[] { new DateTime(2026, 12, 1, 10, 5, 0, DateTimeKind.Utc), 1u, "buy", 19.99m, Array.Empty<string>(), "WINTER" },
    new object[] { new DateTime(2026, 12, 1, 11, 0, 0, DateTimeKind.Utc), 2u, "view", 0m, new[] { "home", "sale" }, null! },
};
long written = await client.InsertBinaryAsync("events", ["ts", "user", "kind", "amount", "tags", "promo"], rows);
Console.WriteLine(written);
```

```text
3
```

Insert in batches of thousands of rows at a time: each insert creates a new data part on the server ([05 · Inserting data](../../modules/05-inserting-data/overview.en.md)). The time is passed with `DateTimeKind.Utc`; why that matters is covered in the [expert theory](expert.en.md#1-datetimekind-decides-how-time-is-interpreted).

## Reading

```csharp
using (var reader = await client.ExecuteReaderAsync("SELECT ts, user, kind, amount, tags, promo FROM events ORDER BY ts"))
{
    while (reader.Read())
    {
        var tags = (string[])reader.GetValue(4);
        var promo = reader.IsDBNull(5) ? "NULL" : reader.GetString(5);
        Console.WriteLine($"{reader.GetDateTime(0):yyyy-MM-dd HH:mm} {reader.GetFieldValue<uint>(1)} " +
                          $"{reader.GetString(2)} {reader.GetDecimal(3)} [{string.Join(",", tags)}] {promo}");
    }
}
```

```text
2026-12-01 10:00 1 view 0.00 [home] NULL
2026-12-01 10:05 1 buy 19.99 [] WINTER
2026-12-01 11:00 2 view 0.00 [home,sale] NULL
```

Always dispose the reader (`using`): an undisposed reader holds a connection and buffers.

| ClickHouse type | .NET type |
|---|---|
| `UInt8`…`UInt64`, `Int8`…`Int64` | `byte`…`ulong`, `sbyte`…`long` |
| `Int128`, `UInt128`, `Int256`, `UInt256` | `BigInteger` |
| `Float32`, `Float64` | `float`, `double` |
| `Decimal(P, S)` | `ClickHouseDecimal` (by default) or `decimal` |
| `String`, `LowCardinality(String)` | `string` |
| `Date`, `Date32`, `DateTime`, `DateTime64` | `DateTime` |
| `Array(T)` | `T[]` |
| `Nullable(T)` | `T?`; `NULL` is `DBNull` in `GetValue` |
| `Map(K, V)`, `Tuple(...)` | `Dictionary<K, V>`, `Tuple<...>` |
| `UUID`, `IPv4`/`IPv6` | `Guid`, `IPAddress` |
| `Enum8`, `Enum16` | `string` (the label) |

## Query parameters

Values are passed as parameters rather than pasted into the text. The syntax is ClickHouse server-side parameters `{name:Type}`; the values go into a `ClickHouseParameterCollection`:

```csharp
var ps = new ClickHouseParameterCollection();
ps.AddParameter("user", 1u);
ps.AddParameter("skip", "x'; DROP TABLE events; --");
using (var r = await client.ExecuteReaderAsync(
    "SELECT kind, count() AS n FROM events WHERE user = {user:UInt32} AND kind != {skip:String} GROUP BY kind ORDER BY kind", ps))
{
    while (r.Read()) Console.WriteLine($"{r.GetString(0)} {r.GetFieldValue<ulong>(1)}");
}
```

```text
buy 1
view 1
```

The string with a quote and an injection attempt stayed just a string: the server substituted it as a value of type `String`.

## Errors

A server error becomes a `ClickHouseServerException` (derived from `DbException`) with the ClickHouse code in `ErrorCode`:

```csharp
try
{
    await client.ExecuteScalarAsync("SELECT * FROM no_such_table");
}
catch (ClickHouseServerException e)
{
    Console.WriteLine($"{e.ErrorCode} {e.Message.Contains("UNKNOWN_TABLE")}");
}
```

```text
60 True
```

## Common beginner mistakes

- ❌ `new ClickHouseClient(...)` for every request → ✅ one instance per application (a singleton).
- ❌ Building SQL with string interpolation → ✅ `{name:Type}` and `AddParameter`.
- ❌ `INSERT ... VALUES` one row at a time in a loop → ✅ `InsertBinaryAsync` with thousands of rows.
- ❌ Leaving the reader undisposed → ✅ `using`.
- ❌ Passing a `DateTime` without a `Kind` → ✅ `DateTimeKind.Utc` or `DateTimeOffset`.

## Related materials

- Next: [advanced theory](advanced.en.md) — POCOs, settings, batch inserts, sessions, ADO.NET and Dapper.
- [04 · Queries and aggregations](../../modules/04-queries-and-aggregations/overview.en.md); [05 · Inserting data](../../modules/05-inserting-data/overview.en.md).
- Python client: [clickhouse-connect](../clickhouse-connect/overview.en.md); command-line client: [clickhouse-client](../../tools/clickhouse-client/overview.en.md).
