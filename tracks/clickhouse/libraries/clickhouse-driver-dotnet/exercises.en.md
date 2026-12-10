---
title: "Exercises: ClickHouse.Driver"
lang: en
track: clickhouse
kind: library
doc: exercises
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp]
status: draft
updated: 2026-12-10
---

# Exercises: ClickHouse.Driver

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run against the server from the [track overview](../../overview.en.md) with ClickHouse.Driver 1.7 in a .NET console project (`dotnet new console`, `dotnet add package ClickHouse.Driver`). The code is top-level statements in `Program.cs`. Hints and solutions are under spoilers.

Starter code:

```csharp
using System.Globalization;
using ClickHouse.Driver;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

using var admin = new ClickHouseClient("Host=127.0.0.1");
await admin.ExecuteNonQueryAsync("DROP DATABASE IF EXISTS cc_net_ex");
await admin.ExecuteNonQueryAsync("CREATE DATABASE cc_net_ex");
using var client = new ClickHouseClient("Host=127.0.0.1;Database=cc_net_ex");
await client.ExecuteNonQueryAsync(
    "CREATE TABLE orders (ts DateTime, city LowCardinality(String), qty UInt32) ENGINE = MergeTree ORDER BY (city, ts)");
```

## 1. Inserting records

The application hands over orders as an array of tuples. Insert them in one call and print the sum of `qty` per city.

```csharp
var events = new (DateTime Ts, string City, uint Qty)[]
{
    (new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc), "Oslo", 2),
    (new DateTime(2026, 12, 1, 9, 5, 0, DateTimeKind.Utc), "Riga", 1),
    (new DateTime(2026, 12, 1, 9, 9, 0, DateTimeKind.Utc), "Oslo", 5),
};
```

<details><summary>Hint</summary>

`InsertBinaryAsync` expects an `IEnumerable<object[]>` and a list of columns. See [inserting](basics.en.md#inserting).

</details>

<details><summary>Solution</summary>

```csharp
await client.InsertBinaryAsync("orders", ["ts", "city", "qty"],
    events.Select(e => new object[] { e.Ts, e.City, e.Qty }));
using (var r = await client.ExecuteReaderAsync("SELECT city, sum(qty) FROM orders GROUP BY city ORDER BY city"))
    while (r.Read()) Console.WriteLine($"{r.GetString(0)} {r.GetFieldValue<ulong>(1)}");
```

```text
Oslo 7
Riga 1
```

</details>

## 2. A report with parameters

Write `CitiesWithAtLeast(minQty)`: the cities where the total `qty` is at least `minQty`. Pass the value as a server-side parameter.

<details><summary>Hint</summary>

`HAVING sum(qty) >= {minQty:UInt32}` and a `ClickHouseParameterCollection`. See [parameters](basics.en.md#query-parameters).

</details>

<details><summary>Solution</summary>

```csharp
async Task<List<string>> CitiesWithAtLeast(uint minQty)
{
    var ps = new ClickHouseParameterCollection();
    ps.AddParameter("minQty", minQty);
    var cities = new List<string>();
    using var r = await client.ExecuteReaderAsync(
        "SELECT city FROM orders GROUP BY city HAVING sum(qty) >= {minQty:UInt32} ORDER BY city", ps);
    while (r.Read()) cities.Add(r.GetString(0));
    return cities;
}

Console.WriteLine($"{string.Join(",", await CitiesWithAtLeast(1))} | {string.Join(",", await CitiesWithAtLeast(5))}");
```

```text
Oslo,Riga | Oslo
```

</details>

## 3. Loading in batches

Generate 2000 orders and insert them in batches of 500 rows with one call, without a schema probe before each following call. Print the number of rows inserted and the total number of rows in the table.

<details><summary>Hint</summary>

`InsertOptions { BatchSize = 500, UseSchemaCache = true }`. See [`InsertOptions`](advanced.en.md#batch-inserts-insertoptions).

</details>

<details><summary>Solution</summary>

```csharp
var start = new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc);
string[] cityNames = ["Oslo", "Riga", "Bern"];
var generated = Enumerable.Range(0, 2000).Select(i => new object[] { start, cityNames[i % 3], (uint)(i % 7) });

var options = new InsertOptions { BatchSize = 500, UseSchemaCache = true };
long inserted = await client.InsertBinaryAsync("orders", ["ts", "city", "qty"], generated, options);
Console.WriteLine($"{inserted} {await client.ExecuteScalarAsync("SELECT count() FROM orders")}");
```

```text
2000 2003
```

</details>

## 4. Reading into objects

Define a `CityTotal` class and read the sum of `qty` per city into it through `QueryAsync<T>`. Print the cities in descending order of the sum.

<details><summary>Hint</summary>

`RegisterPocoType<CityTotal>()` and `[ClickHouseColumn(Name = "...")]` for lowercase names. See [POCOs](advanced.en.md#pocos-inserting-and-reading-objects).

</details>

<details><summary>Solution</summary>

```csharp
public class CityTotal
{
    [ClickHouseColumn(Name = "city")] public string City { get; set; } = "";
    [ClickHouseColumn(Name = "total")] public ulong Total { get; set; }
}
```

```csharp
client.RegisterPocoType<CityTotal>();
await foreach (var t in client.QueryAsync<CityTotal>(
    "SELECT city, sum(qty) AS total FROM orders GROUP BY city ORDER BY total DESC"))
    Console.WriteLine($"{t.City} {t.Total}");
```

```text
Oslo 2005
Riga 2001
Bern 1997
```

</details>

## 5. Time without surprises

Insert an order at `2026-12-03 08:30` UTC so that the result does not depend on the machine's time zone, and read it back as a `DateTimeOffset`. Make sure the value read equals the value written.

<details><summary>Hint</summary>

A `DateTimeOffset` with a zero offset on insert and `GetDateTimeOffset(i)` on read. See [the `DateTimeKind` pitfall](expert.en.md#1-datetimekind-decides-how-time-is-interpreted).

</details>

<details><summary>Solution</summary>

```csharp
var moment = new DateTimeOffset(2026, 12, 3, 8, 30, 0, TimeSpan.Zero);
await client.InsertBinaryAsync("orders", ["ts", "city", "qty"], new[] { new object[] { moment, "Oslo", 1u } });
using (var r = await client.ExecuteReaderAsync("SELECT max(ts) FROM orders"))
{
    r.Read();
    var read = r.GetDateTimeOffset(0);
    Console.WriteLine($"{read:yyyy-MM-dd HH:mm zzz} {read == moment}");
}
```

```text
2026-12-03 08:30 +00:00 True
```

</details>
