---
title: "ClickHouse.Driver: expert"
lang: en
track: clickhouse
kind: library
doc: expert
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp, dotnet, http-interface, time-zones]
versions: "ClickHouse 26.8; ClickHouse.Driver 1.7.0; .NET 11"
status: draft
updated: 2026-12-10
---

# ClickHouse.Driver: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) and [advanced](advanced.en.md) theory; [02 · Data types and schema](../../modules/02-data-types-and-schema/overview.en.md); [C#: date and time](../../../csharp/modules/09a-date-and-time/overview.en.md) · **Time:** ~2 h

All output was produced on ClickHouse 26.8.54.12 and ClickHouse.Driver 1.7.0 on .NET 11; the server time zone is UTC and the client machine is at UTC+4.

```csharp
using System.Globalization;
using ClickHouse.Driver;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

using var admin = new ClickHouseClient("Host=127.0.0.1");
await admin.ExecuteNonQueryAsync("DROP DATABASE IF EXISTS cc_net_exp");
await admin.ExecuteNonQueryAsync("CREATE DATABASE cc_net_exp");
using var client = new ClickHouseClient("Host=127.0.0.1;Database=cc_net_exp");
```

## Reference

### Connection string and `ClickHouseClientSettings`

| Key / property | Default | Purpose |
|---|---|---|
| `Host`, `Port` | `localhost`, `8123` (`8443` for https) | HTTP interface address |
| `Protocol` | `http` | `http` or `https` |
| `Username`, `Password`, `Database` | `default`, `""`, `""` | credentials and default database |
| `Path` | — | path behind a reverse proxy (`/clickhouse`) |
| `Timeout` | 2 min | request timeout (in seconds in the string) |
| `Compression` (`UseCompression`) | `true` | response compression |
| `UseSession`, `SessionId` | `false`, — | server session; without `SessionId` a GUID is generated |
| `UseCustomDecimals` | `true` | `Decimal` is read as `ClickHouseDecimal` |
| `ReadStringsAsByteArrays` | `false` | `String` as `byte[]` |
| `UseFormDataParameters` | `false` | parameters in the request body instead of the URL |
| `Roles` | — | ClickHouse roles, comma-separated |
| `set_<setting>` | — | any server setting for all queries |

Only in the settings object: `HttpClient`, `HttpClientFactory` and `HttpClientName`, `LoggerFactory`, `SkipServerCertificateValidation` (not for production), `ApplicationInfo` (appended to `User-Agent`).

### `ClickHouseClient` methods

| Method | Returns | When |
|---|---|---|
| `ExecuteNonQueryAsync` | `int` | DDL, commands |
| `ExecuteScalarAsync` | `object` | a single value |
| `ExecuteReaderAsync` | `ClickHouseDataReader` | row-by-row reading |
| `QueryAsync<T>` | `IAsyncEnumerable<T>` | streamed reading into POCOs |
| `InsertBinaryAsync`, `InsertBinaryAsync<T>` | `long` — rows inserted | `RowBinary` batch inserts |
| `ExecuteRawResultAsync` | `ClickHouseRawResult` | a response in any format, unparsed |
| `InsertRawStreamAsync` | `HttpResponseMessage` | inserting a ready CSV/Parquet/JSON stream |
| `PingAsync` | `bool` | availability check |
| `RegisterPocoType<T>`, `RegisterBinaryInsertType<T>` | — | registering POCOs for reading and inserting |
| `CreateConnection` | `ClickHouseConnection` | an ADO.NET connection on top of the client |

### `InsertOptions`

| Property | Default | Purpose |
|---|---|---|
| `BatchSize` | 100,000 | rows per request |
| `MaxDegreeOfParallelism` | 1 | parallel batches |
| `Format` | `RowBinary` | or `RowBinaryWithDefaults` — `DEFAULT` for missing values |
| `Compressor` | zstd, level 3 | body compression; `null` — uncompressed |
| `ColumnTypes` | — | column types set explicitly, no probe query |
| `UseSchemaCache` | `false` | table schema cache in the client |

### Types

```csharp
using (var r = await client.ExecuteReaderAsync(
    "SELECT [1, NULL] AS a, map('k', 1) AS m, (1, 'x') AS t, toUUID('00000000-0000-0000-0000-000000000001') AS u, " +
    "toIPv4('10.0.0.1') AS ip, toInt128(5) AS big, 'a'::Enum8('a' = 1) AS e, CAST(NULL, 'Nullable(String)') AS n"))
{
    r.Read();
    for (int i = 0; i < r.FieldCount; i++)
        Console.WriteLine($"{r.GetName(i)} {r.GetDataTypeName(i)} -> {r.GetValue(i).GetType().Name}");
}
```

```text
a Array(Nullable(UInt8)) -> Nullable`1[]
m Map(String, UInt8) -> Dictionary`2
t Tuple(UInt8,String) -> Tuple`2
u UUID -> Guid
ip IPv4 -> IPAddress
big Int128 -> BigInteger
e Enum8('a' = 1) -> String
n Nullable(String) -> DBNull
```

## Internals

### HTTP and `RowBinary`

Each call is an HTTP request. The SQL goes in the body, settings and parameters in the URL (`max_threads=1`, `param_user=1`), and the session as the `session_id` parameter. The driver requests results in `RowBinaryWithNamesAndTypes` and parses them row by row using the types from the response header. An insert is `INSERT ... FORMAT RowBinary` with a body the driver encodes itself and compresses with zstd. Connections come from the `HttpClient` pool, so a singleton client reuses TCP and TLS connections.

### Schema probe on insert

To encode `RowBinary`, the exact column types are needed. Before an insert the driver runs `SELECT <columns> FROM <table> WHERE 1=0` and takes the types from the response; `UseSchemaCache` or `ColumnTypes` remove this query. That is why a mismatch between a value and its type is caught on the client, before sending, while a typo in a column name is a server error on the probe query.

### Parameters

The server substitutes `{name:Type}` itself; the values go into the URL as `param_name`. Placeholders `@name` (produced by Dapper and ORMs) are rewritten by the driver into `{name:Type}`, inferring the type from the .NET value. The `Identifier` type safely substitutes a table or column name:

```csharp
await client.ExecuteNonQueryAsync("CREATE TABLE t (n UInt8, ts DateTime, oslo DateTime('Europe/Oslo')) ENGINE = Memory");
await client.ExecuteNonQueryAsync("INSERT INTO t (n) VALUES (1), (2), (3)");
var ps = new ClickHouseParameterCollection();
ps.AddParameter("n", 2);
ps.AddParameter("tbl", "t");
Console.WriteLine(await client.ExecuteScalarAsync("SELECT count() FROM {tbl:Identifier} WHERE n >= @n", ps));
await client.ExecuteNonQueryAsync("TRUNCATE TABLE t");
```

```text
2
```

Long lists in parameters bloat the URL; for them, turn on `UseFormDataParameters=true` or pass the values through a temporary table.

## Pitfalls

### 1. `DateTimeKind` decides how time is interpreted

```csharp
var unspecified = new DateTime(2026, 12, 1, 10, 0, 0);
var local = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Local);
var utc = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
await client.InsertBinaryAsync("t", ["n", "ts", "oslo"], new[]
{
    new object[] { (byte)1, unspecified, unspecified },
    new object[] { (byte)2, local, local },
    new object[] { (byte)3, utc, utc },
});
using (var r = await client.ExecuteReaderAsync("SELECT n, toString(ts), toString(oslo), ts FROM t ORDER BY n"))
    while (r.Read())
        Console.WriteLine($"{r.GetValue(0)} {r.GetString(1)} | {r.GetString(2)} | {r.GetDateTime(3).Kind}");
```

```text
1 2026-12-01 10:00:00 | 2026-12-01 10:00:00 | Unspecified
2 2026-12-01 06:00:00 | 2026-12-01 07:00:00 | Unspecified
3 2026-12-01 10:00:00 | 2026-12-01 11:00:00 | Unspecified
```

**Why:** `Utc` and `Local` are points in time, and the driver preserves them: 10:00 local machine time (UTC+4) is 06:00 UTC and 07:00 in Oslo. `Unspecified` is "wall-clock time" in the column's time zone: in the `oslo` column 10:00 became 10:00 Oslo time, which is a different instant than in the `ts` column. On read, a `DateTime` comes back with `Kind = Unspecified` — it is the time in the column's time zone; `GetDateTimeOffset(i)` returns it with an offset. The rule: write `DateTimeKind.Utc` or `DateTimeOffset`, and store in UTC.

### 2. `Decimal` is read as `ClickHouseDecimal`

```csharp
var d = await client.ExecuteScalarAsync("SELECT toDecimal64('19.99', 2)");
Console.WriteLine($"{d!.GetType().Name} {d}");
using var plain = new ClickHouseClient("Host=127.0.0.1;UseCustomDecimals=false");
var p = await plain.ExecuteScalarAsync("SELECT toDecimal64('19.99', 2)");
Console.WriteLine($"{p!.GetType().Name} {p}");
```

```text
ClickHouseDecimal 19.99
Decimal 19.99
```

**Why:** a ClickHouse `Decimal` can have up to 76 digits, while a .NET `decimal` has 28–29. By default the driver returns its own `ClickHouseDecimal`, and `(decimal)reader.GetValue(i)` fails with an `InvalidCastException`. Use `reader.GetDecimal(i)`, or `UseCustomDecimals=false` if the precision fits into `decimal`.

### 3. A value of the wrong type is a client-side error

```csharp
try
{
    await client.InsertBinaryAsync("t", ["n"], new[] { new object[] { (byte)4 }, new object[] { "abc" } });
}
catch (ClickHouse.Driver.Copy.ClickHouseBulkCopySerializationException e)
{
    Console.WriteLine($"row {e.RowIndex}: {e.Message}");
}
```

```text
row 1: Error when serializing data
```

**Why:** the driver encodes `RowBinary` using the types from the probe query and cannot turn `"abc"` into a `UInt8`. The exception points to the row (`RowIndex`) and its values (`Row`); the cause is in `InnerException`.

### 4. Name casing in POCOs

`QueryAsync<T>` and `InsertBinaryAsync<T>` match properties to columns case-sensitively. A `City` property without an attribute turns into a probe query `SELECT City ...` on insert, and the server answers `UNKNOWN_IDENTIFIER` (code 47). The fix is `[ClickHouseColumn(Name = "city")]` ([advanced theory](advanced.en.md#pocos-inserting-and-reading-objects)).

### 5. Sessions and parallelism

A client with `UseSession=true` serializes work on the server: a second concurrent query gets `SESSION_IS_LOCKED` (code 373), and parallel inserts (`MaxDegreeOfParallelism > 1`) are incompatible with a session. A session lives on the server for 60 seconds of inactivity.

## Trade-offs and alternatives

| Client | Protocol | When |
|---|---|---|
| `ClickHouseClient` (HTTP) | HTTP + `RowBinary` | the default: stable, ADO.NET, Dapper, linq2db, EF Core |
| `ClickHouseTcpClient` | native TCP (9000) | experimental; faster (up to ~2× on reads), columnar blocks, execution progress |
| `Octonica.ClickHouseClient` | native TCP | a third-party ADO.NET provider over the native protocol |
| `ClickHouse.Ado` | native TCP | third-party, older |
| [clickhouse-connect](../clickhouse-connect/overview.en.md) | HTTP + `Native` | the same for Python |

## Interview questions

<details><summary>1. Which protocol does ClickHouseClient use?</summary>

HTTP (8123/8443); insert data is `RowBinary`, results are `RowBinaryWithNamesAndTypes`. Native TCP is a separate, experimental `ClickHouseTcpClient`.

</details>

<details><summary>2. Can you create a ClickHouseClient for every request?</summary>

No: each instance has its own HTTP connection pool, which means extra TCP and TLS handshakes and a risk of running out of sockets. The client is thread-safe — you need a singleton.

</details>

<details><summary>3. How do you pass a value into a query safely?</summary>

A server-side parameter `{name:Type}` and `AddParameter`; the value is sent separately from the SQL. The driver rewrites `@name` placeholders into the same kind of parameters.

</details>

<details><summary>4. Trap: you inserted 10:00, and the table has 06:00. Why?</summary>

The `DateTime` had `Kind = Local` on a machine at UTC+4 — the driver preserved the instant, which is 06:00 UTC. Pass `DateTimeKind.Utc` or `DateTimeOffset`.

</details>

<details><summary>5. Why does `(decimal)reader.GetValue(i)` fail?</summary>

By default `Decimal` is read as `ClickHouseDecimal` (`UseCustomDecimals=true`). You need `GetDecimal(i)` or `UseCustomDecimals=false`.

</details>

<details><summary>6. What does the driver do before `InsertBinaryAsync`?</summary>

A probe query `SELECT ... WHERE 1=0` to learn the column types. `UseSchemaCache` or `ColumnTypes` remove it.

</details>

<details><summary>7. How do you speed up a large load?</summary>

Large batches (`BatchSize` is 100,000 by default), `MaxDegreeOfParallelism > 1` without a session, the schema cache, Server GC in console insert services; or `InsertRawStreamAsync` with a ready file.

</details>

<details><summary>8. Why did a temporary table "disappear" right after it was created?</summary>

Sessions are off by default; every query lives on its own. You need a client with `UseSession=true`.

</details>

<details><summary>9. Why is `QueryAsync<T>` better than reading manually through a reader?</summary>

It reads a stream and fills objects without boxing values into `object`, returning an `IAsyncEnumerable<T>`.

</details>

<details><summary>10. How do you plug the driver into Dapper?</summary>

Through ADO.NET: `ClickHouseDataSource` → connection → Dapper methods. The driver rewrites `@name` parameters into `{name:Type}`.

</details>

<details><summary>11. When should you choose the TCP client?</summary>

When read and write speed matters, you need columnar blocks or execution progress, and you can live with an experimental API. For ADO.NET, ORMs, CSV/Parquet formats and Bearer authentication — the HTTP client.

</details>

<details><summary>12. What does `GetValue` return for `NULL`?</summary>

`DBNull.Value`; check `IsDBNull(i)` before the typed methods.

</details>

## Cheat sheet

```text
client    new ClickHouseClient("Host=..;Port=8123;Username=..;Password=..;Database=..")   // singleton
read      ExecuteScalarAsync | ExecuteReaderAsync (using) | QueryAsync<T> after RegisterPocoType<T>()
write     InsertBinaryAsync(table, columns, rows, new InsertOptions { BatchSize, UseSchemaCache })
params    "WHERE id = {id:UInt32}" + ps.AddParameter("id", 7u)
settings  "set_max_threads=2" in the connection string | new QueryOptions { CustomSettings = .. }
session   UseSession=true for temp tables; never share it between parallel calls
time      DateTimeKind.Utc or DateTimeOffset; reads come back as Kind=Unspecified (column time zone)
decimal   reader.GetDecimal(i) or UseCustomDecimals=false
ado.net   ClickHouseDataSource (singleton) -> OpenConnection -> Dapper
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [02 · Data types and schema](../../modules/02-data-types-and-schema/overview.en.md); [05 · Inserting data](../../modules/05-inserting-data/overview.en.md).
- Other tracks: [C#: date and time](../../../csharp/modules/09a-date-and-time/overview.en.md); [Dapper](../../../csharp/libraries/dapper/overview.en.md).

## Sources

- [C# client overview](https://clickhouse.com/docs/integrations/language-clients/csharp/overview)
- [C# HTTP client](https://clickhouse.com/docs/integrations/language-clients/csharp/http)
- [clickhouse-cs on GitHub](https://github.com/ClickHouse/clickhouse-cs)
- [HTTP interface](https://clickhouse.com/docs/interfaces/http)
