---
title: "ClickHouse.Driver: advanced"
lang: en
track: clickhouse
kind: library
doc: advanced
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp, dotnet, ado-net, dapper]
versions: "ClickHouse 26.8; ClickHouse.Driver 1.7.0; Dapper 2.1; .NET 11"
status: draft
updated: 2026-12-10
---

# ClickHouse.Driver: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md); [C#: DI, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md) · **Time:** ~1.5 h

All output was produced on ClickHouse 26.8.54.12, ClickHouse.Driver 1.7.0 and Dapper 2.1 on .NET 11. The examples are top-level statements of a single `Program.cs`; class declarations go at the end of the file.

```csharp
using System.Globalization;
using ClickHouse.Driver;
using ClickHouse.Driver.ADO;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

using var admin = new ClickHouseClient("Host=127.0.0.1");
await admin.ExecuteNonQueryAsync("DROP DATABASE IF EXISTS cc_net_adv");
await admin.ExecuteNonQueryAsync("CREATE DATABASE cc_net_adv");
using var client = new ClickHouseClient("Host=127.0.0.1;Database=cc_net_adv");
await client.ExecuteNonQueryAsync(
    "CREATE TABLE sales (day Date, city LowCardinality(String), qty UInt32, price Float64) ENGINE = MergeTree ORDER BY (city, day)");
```

## POCOs: inserting and reading objects

Instead of `object[]` you can work with classes. A type is registered once (`RegisterPocoType<T>()`); after that `InsertBinaryAsync<T>` inserts a collection of objects and `QueryAsync<T>` reads the result as an `IAsyncEnumerable<T>`. Column names are matched case-sensitively, so lowercase names need the `[ClickHouseColumn]` attribute:

```csharp
public class Sale
{
    [ClickHouseColumn(Name = "day")] public DateTime Day { get; set; }
    [ClickHouseColumn(Name = "city")] public string City { get; set; } = "";
    [ClickHouseColumn(Name = "qty")] public uint Qty { get; set; }
    [ClickHouseColumn(Name = "price")] public double Price { get; set; }
}

public class CityReport
{
    [ClickHouseColumn(Name = "city")] public string City { get; set; } = "";
    [ClickHouseColumn(Name = "items")] public ulong Items { get; set; }
}
```

```csharp
client.RegisterPocoType<Sale>();
client.RegisterPocoType<CityReport>();
Sale[] sales =
[
    new() { Day = new DateTime(2026, 12, 1), City = "Oslo", Qty = 2, Price = 12.5 },
    new() { Day = new DateTime(2026, 12, 1), City = "Riga", Qty = 1, Price = 11.0 },
    new() { Day = new DateTime(2026, 12, 2), City = "Oslo", Qty = 10, Price = 1.2 },
];
Console.WriteLine(await client.InsertBinaryAsync("sales", sales));

await foreach (var r in client.QueryAsync<CityReport>("SELECT city, sum(qty) AS items FROM sales GROUP BY city ORDER BY city"))
    Console.WriteLine($"{r.City} {r.Items}");
```

```text
3
Oslo 12
Riga 1
```

`QueryAsync<T>` materializes objects without boxing values and reads the response as a stream — it is the preferred way to read large results.

## ClickHouse settings

Server settings are set for the whole client — in the connection string with the `set_` prefix — or for a single query through `QueryOptions`:

```csharp
using var limited = new ClickHouseClient("Host=127.0.0.1;set_max_threads=2");
Console.WriteLine(await limited.ExecuteScalarAsync("SELECT getSetting('max_threads')"));

var opts = new QueryOptions { CustomSettings = new Dictionary<string, object> { ["max_threads"] = 1 } };
Console.WriteLine(await client.ExecuteScalarAsync("SELECT getSetting('max_threads')", null, opts));
Console.WriteLine(await client.ExecuteScalarAsync("SELECT getSetting('max_execution_time')", null,
    new QueryOptions { MaxExecutionTime = TimeSpan.FromSeconds(5) }));
```

```text
2
1
5
```

`QueryOptions` also has `QueryId`, `Database`, `Roles`, `CustomHeaders`, `BearerToken`, `UseSession` and `SessionId` — all of them override the client settings for one query.

## Batch inserts: `InsertOptions`

`InsertOptions` controls inserts:

- `BatchSize` — rows per HTTP request (100,000 by default);
- `MaxDegreeOfParallelism` — how many batches to send in parallel (1 by default);
- `UseSchemaCache` caches the table's column types in the client, and `ColumnTypes` sets them explicitly. Otherwise the driver runs a schema probe query before every insert.

```csharp
var io = new InsertOptions { BatchSize = 2, UseSchemaCache = true };
var bern = Enumerable.Range(0, 5).Select(i => new object[] { new DateTime(2026, 12, 3), "Bern", (uint)i, 1.0 });
Console.WriteLine(await client.InsertBinaryAsync("sales", ["day", "city", "qty", "price"], bern, io));
Console.WriteLine(await client.ExecuteScalarAsync("SELECT count() FROM sales"));
```

```text
5
8
```

Five rows went out as three requests of two rows each, but the total came back. In practice there is no need to lower `BatchSize`: large batches are faster.

## Raw formats

`ExecuteRawResultAsync` returns the server response unparsed — handy for passing CSV, JSON or Parquet along as is:

```csharp
using (var raw = await client.ExecuteRawResultAsync("SELECT city, qty FROM sales WHERE city != 'Bern' ORDER BY city, qty FORMAT CSV"))
    Console.Write(await raw.ReadAsStringAsync());
```

```text
"Oslo",2
"Oslo",10
"Riga",1
```

The reverse direction is `InsertRawStreamAsync(table, stream, format, columns)`: a CSV or Parquet file is streamed to the server. The driver disposes the stream it was given.

## Sessions

Sessions are off by default (`UseSession=false`): every query is independent, so a temporary table does not outlive the query that created it. With `UseSession=true` the client sends a `session_id`, and temporary tables and `SET` survive between calls:

```csharp
using var sess = new ClickHouseClient("Host=127.0.0.1;Database=cc_net_adv;UseSession=true");
await sess.ExecuteNonQueryAsync("CREATE TEMPORARY TABLE picks (city String)");
await sess.ExecuteNonQueryAsync("INSERT INTO picks VALUES ('Riga')");
Console.WriteLine(await sess.ExecuteScalarAsync("SELECT sum(qty) FROM sales WHERE city IN picks"));

try
{
    await Task.WhenAll(sess.ExecuteScalarAsync("SELECT sleep(0.3)"), sess.ExecuteScalarAsync("SELECT sleep(0.3)"));
}
catch (ClickHouseServerException e)
{
    Console.WriteLine($"{e.ErrorCode} {e.Message.Contains("SESSION_IS_LOCKED")}");
}
await Task.WhenAll(client.ExecuteScalarAsync("SELECT sleep(0.3)"), client.ExecuteScalarAsync("SELECT sleep(0.3)"));
Console.WriteLine("without session: ok");
```

```text
1
373 True
without session: ok
```

The server forbids concurrent queries in one session (`SESSION_IS_LOCKED`). A client without a session is a shared singleton for parallel queries; a client with a session is only for sequential work.

## ADO.NET and Dapper

There is a provider for ORMs and libraries built on ADO.NET. The entry point is `ClickHouseDataSource` (a singleton), and connections come from it:

```csharp
using Dapper;

var dataSource = new ClickHouseDataSource("Host=127.0.0.1;Database=cc_net_adv");
using (var conn = dataSource.OpenConnection())
{
    using var cmd = conn.CreateCommand("SELECT count() FROM sales WHERE city = {city:String}");
    cmd.AddParameter("city", "Oslo");
    Console.WriteLine(await cmd.ExecuteScalarAsync());

    var rows = await conn.QueryAsync<(string City, ulong Items)>(
        "SELECT city, sum(qty) FROM sales WHERE qty >= @min GROUP BY city ORDER BY city", new { min = 2 });
    foreach (var (city, items) in rows) Console.WriteLine($"{city} {items}");
}
```

```text
2
Bern 9
Oslo 12
```

Dapper passes parameters as `@min`; the driver rewrites them into server-side `{min:Type}`, inferring the type from the value. More about Dapper is in the [Dapper material](../../../csharp/libraries/dapper/overview.en.md).

Do not create `new ClickHouseConnection(...)` for every request: each such connection has its own HTTP connection pool, and under load you run out of sockets.

## Dependency injection

In ASP.NET Core the client is registered as a singleton, and HTTP connections are handed out by `IHttpClientFactory`:

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddHttpClient("ClickHouse", c => c.Timeout = TimeSpan.FromMinutes(5));
services.AddSingleton(sp => new ClickHouseClient(
    "Host=127.0.0.1;Database=cc_net_adv", sp.GetRequiredService<IHttpClientFactory>(), "ClickHouse"));

using var provider = services.BuildServiceProvider();
var fromDi = provider.GetRequiredService<ClickHouseClient>();
Console.WriteLine(await fromDi.ExecuteScalarAsync("SELECT count() FROM sales"));
```

```text
8
```

## Common mistakes

- ❌ POCO properties `City`, columns `city`, no attribute → ✅ `[ClickHouseColumn(Name = "city")]` or matching names.
- ❌ A client with `UseSession=true` as a shared singleton → ✅ a client without a session; sessions are for sequential work.
- ❌ `new ClickHouseConnection` for every request → ✅ `ClickHouseDataSource` or `ClickHouseClient` as a singleton.
- ❌ `ExecuteReaderAsync` and manual reading of millions of rows into objects → ✅ `QueryAsync<T>` (streamed, no boxing).
- ❌ Many small inserts from different service instances → ✅ batches; on the server, asynchronous inserts back them up (`async_insert = 1`, `wait_for_async_insert = 1` — the default in 26.8).

## Related materials

- Back: [basics](basics.en.md). Next: [expert theory](expert.en.md).
- [05 · Inserting data](../../modules/05-inserting-data/overview.en.md); [10 · Query performance](../../modules/10-query-performance/overview.en.md).
- Other tracks: [Dapper](../../../csharp/libraries/dapper/overview.en.md); [C#: DI, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md); [Microsoft.Data.SqlClient](../../../mssql/libraries/sqlclient/overview.en.md).
