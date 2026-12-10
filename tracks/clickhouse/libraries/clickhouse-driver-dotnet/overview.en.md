---
title: "ClickHouse.Driver (.NET)"
lang: en
track: clickhouse
kind: library
doc: overview
slug: clickhouse-driver-dotnet
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse-driver-dotnet, clickhouse, csharp, dotnet, client, ado-net]
versions: "ClickHouse 26.8; ClickHouse.Driver 1.7.0; .NET 11"
status: draft
updated: 2026-12-10
---

# ClickHouse.Driver (.NET)

🌐 [Русский](overview.ru.md) · **English**

## In short

`ClickHouse.Driver` is the official ClickHouse client for .NET (the NuGet package `ClickHouse.Driver`, formerly `ClickHouse.Client`). The main client is the thread-safe `ClickHouseClient`, which works over HTTP (8123/8443) with the binary `RowBinary` formats. There is an ADO.NET provider for Dapper, linq2db and EF Core, reading into POCOs, batch inserts and an experimental TCP client over the native protocol.

## Key ideas

- One `ClickHouseClient` per application: it is thread-safe and holds a connection pool.
- `ExecuteNonQueryAsync`, `ExecuteScalarAsync`, `ExecuteReaderAsync`, `QueryAsync<T>` execute queries; `InsertBinaryAsync` does batch inserts.
- Parameters are server-side `{name:Type}`; the driver rewrites Dapper's `@name` itself.
- Server settings are `set_<name>` in the connection string or `QueryOptions.CustomSettings`.
- Sessions are off by default; with `UseSession=true` you cannot run parallel queries.
- Pass time in UTC (`DateTimeKind.Utc`, `DateTimeOffset`); `Decimal` is read as `ClickHouseDecimal` by default.

## Minimal example

```csharp
using ClickHouse.Driver;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

using var client = new ClickHouseClient("Host=127.0.0.1");
var ps = new ClickHouseParameterCollection();
ps.AddParameter("k", 10);
using var reader = await client.ExecuteReaderAsync("SELECT number, number * {k:UInt8} AS scaled FROM numbers(3)", ps);
while (reader.Read())
    Console.WriteLine($"{reader.GetValue(0)} {reader.GetValue(1)}");
```

```text
0 0
1 10
2 20
```

## When to use it and when not

- ✅ .NET services: event ingestion, reports, analytics APIs.
- ✅ Existing ADO.NET or Dapper code — through `ClickHouseDataSource`.
- ✅ Environments where only HTTP is available (proxies, load balancers, ClickHouse Cloud).
- ❌ Ad-hoc manual queries and file loading — [clickhouse-client](../../tools/clickhouse-client/overview.en.md) is faster.
- ❌ Python and pandas analytics — [clickhouse-connect](../clickhouse-connect/overview.en.md).

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | connecting, three execution methods, inserting, reading and types, parameters, errors |
| [2. Advanced](advanced.en.md) | POCOs, settings, `InsertOptions`, raw formats, sessions, ADO.NET and Dapper, DI |
| [3. Expert](expert.en.md) | reference of settings and methods, HTTP and `RowBinary`, `DateTimeKind`, `ClickHouseDecimal`, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |

## Related materials

- Modules: [01 · ClickHouse basics](../../modules/01-clickhouse-basics/overview.en.md); [05 · Inserting data](../../modules/05-inserting-data/overview.en.md); [13 · Integrations](../../modules/13-integrations/overview.en.md).
- Nearby: [clickhouse-connect](../clickhouse-connect/overview.en.md); [clickhouse-client](../../tools/clickhouse-client/overview.en.md).
- Other tracks: [Dapper](../../../csharp/libraries/dapper/overview.en.md); [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md); [Microsoft.Data.SqlClient](../../../mssql/libraries/sqlclient/overview.en.md) — the SQL Server ADO.NET provider.
