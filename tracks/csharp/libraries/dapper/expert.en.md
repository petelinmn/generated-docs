---
title: "Dapper: expert"
lang: en
track: csharp
kind: library
doc: expert
slug: dapper
part: 2
tags: [dapper, ef-core-comparison, il-emit, caching, interview-questions]
versions: ".NET 11, C# 15; Dapper 2.1.100, Dapper.AOT 1.1.0, Microsoft.Data.Sqlite 11.0.0, Npgsql 11.0.0"
status: verified
updated: 2026-12-22
---

# Dapper: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) and [advanced](advanced.en.md). **Time:** ~30 min.

## Internals

On the first execution of a query Dapper generates, through IL emit (`System.Reflection.Emit`), a method that parses an `IDataReader` into an object and caches it by the query's "identity" (the SQL, the parameter type, the result type, the connection string). Repeated calls with the same SQL use the ready deserializer — so Dapper is close in speed to hand-written code over `DbDataReader`.

A consequence that was verified: name-mapping settings affect only types that are not yet cached ([advanced](advanced.en.md#name-mapping)).

Verified:

- the cache is keyed by the SQL text: 5 different strings `SELECT 0`…`SELECT 4` added 5 entries (`SqlMapper.GetCachedSQLCount()`), and one parameterized `SELECT @i` called 5 times — 1 entry; `SqlMapper.PurgeQueryCache()` emptied it. So building SQL by concatenation not only opens injection, it also grows the cache;
- under Native AOT (publishing in the `mcr.microsoft.com/dotnet/sdk:11.0-aot` image) `Execute` without parameters worked, while `Query<T>` and any call with parameters threw `PlatformNotSupportedException: Dynamic code generation is not supported on this platform.`;
- **Dapper.AOT** (1.1.0) solves this with a source generator and interceptors ([20 · Reflection and source generators](../../modules/20-reflection-and-source-generators/expert.en.md#interceptors)): `[module: DapperAot]` plus `<InterceptorsNamespaces>$(InterceptorsNamespaces);Dapper.AOT</InterceptorsNamespaces>`, and the same `Query<Row>` and `ExecuteScalar` with a parameter returned `Ann` in a native executable. The generator also gives analyzer advice (`DAP027: Use QuerySingle() instead of Query(...).Single()`).

## Dapper or EF Core

| | Dapper | EF Core |
|---|---|---|
| SQL | by hand | generated from LINQ |
| Tracking and `SaveChanges` | no | yes |
| Migrations | no | yes |
| Speed on simple queries | close to ADO.NET | slightly lower, depends on settings |
| Complex reports, specific SQL | convenient | possible through raw SQL |
| Changing the DBMS | rewrite SQL | mostly the provider |

They go well together: writes and the model in EF Core, heavy reports in Dapper on the same connection.

## Reference

| Method | Returns / behavior |
|---|---|
| `Execute` | the number of affected rows; for a collection of parameters — runs per element |
| `ExecuteScalar<T>` | the first column of the first row |
| `Query<T>` (`buffered: false`) | `IEnumerable<T>`: a `List<T>` or a lazy iterator |
| `QueryFirst`/`QueryFirstOrDefault` | the first row; on 0 rows — an exception / `default` |
| `QuerySingle`/`QuerySingleOrDefault` | exactly one row; more than one is an exception in both |
| `QueryMultiple` → `Read<T>`, `ReadSingle<T>` | several result sets in one round trip |
| `Query<T1, T2, TResult>(…, splitOn)` | multi-mapping |
| `…Async`, `QueryUnbufferedAsync` | asynchronous variants, `IAsyncEnumerable<T>` |
| `Query` (without `T`) | `dynamic` rows (`DapperRow`) |

| Feature | Usage |
|---|---|
| `DynamicParameters` | `Add(name, value, dbType, direction)`, `Get<T>(name)` for output parameters |
| `CommandDefinition` | SQL, parameters, transaction, `commandType`, `CancellationToken` in one object |
| `SqlMapper.TypeHandler<T>` + `SqlMapper.AddTypeHandler` | your own type in parameters and results |
| `DbString { IsAnsi, Length }` | `varchar` instead of `nvarchar`, a fixed length |
| `{=name}` | a literal inserted into the SQL instead of a parameter (numbers, enums) |
| `DefaultTypeMap.MatchNamesWithUnderscores`, `SqlMapper.SetTypeMap` | name mapping |
| `SqlMapper.GetCachedSQLCount`, `PurgeQueryCache` | the query cache |

Verified on SQLite: the `QueryFirstOrDefault`/`QuerySingle`/`QuerySingleOrDefault` rules (`Sequence contains more than one element`, `Sequence contains no elements`); `QueryFirst` without `T` returned a `DapperRow` with `.Name = Ann`; `{=id}` with `id = 3` found `Cid`; a `TypeHandler<Email>` read `Email { Value = a@x }` and wrote `c@x`; `DbString { IsAnsi = true, Length = 10 }` worked as a parameter.

## Edges and gotchas

**1. No tracking.** You changed an object — nothing went to the DB until you run `UPDATE` yourself.

**2. The name-mapping cache.** Verified: `MatchNamesWithUnderscores` does not affect a type after its first use.

**3. `QuerySingle` is strict.** Verified: 0 rows or more than one — `InvalidOperationException`; `QueryFirstOrDefault` on 0 rows gives `null`.

**4. SQL concatenation.** Verified: the injection `x' OR '1'='1` returned all rows; a parameter — 0.

**5. Multi-mapping and `splitOn`.** A `splitOn` column that does not exist gives `ArgumentException: Multi-map error: splitOn column 'Missing' was not found`; an existing but wrong column gives no error, the columns are just distributed wrongly (verified: with `splitOn: "Name"` every `User.Id` was `0`).

**6. One-to-many.** Without grouping the parent repeats for each child row.

**7. The transaction is not implicit for Dapper.** It does not attach the transaction itself; what happens without `transaction:` is up to the provider: SQLite and Npgsql run the command in the active transaction (verified on both: the row was rolled back), SqlClient throws. Always pass it explicitly so the code does not depend on the provider.

**8. Buffering.** `Query<T>` buffers the result by default; for big selections — `buffered: false` and stream processing with the connection open.

**9. `NULL` values and value types.** `NULL` into an `int` property (not `int?`) gives **no error** — the property silently stays `0`, and `ExecuteScalar<int>` for `NULL` also returns `0` (verified); declare nullable types where the column allows `NULL`. A value of the wrong type does fail: `'abc'` into an `int` — `DataException: Error parsing column 0 (Age=abc - String)`.

**10. `IN @ids` on PostgreSQL.** Npgsql supports arrays, so Dapper does not expand the list: `WHERE id IN @ids` gave `42601: syntax error at or near "$1"`, while `WHERE id = ANY(@ids)` returned `Ann,Cid` (verified).

**11. `buffered: false` returns a lazy sequence.** `Query<T>` returned a `List<T>`, with `buffered: false` — an iterator (verified): it reads only while the connection is open and only once.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| Dapper | speed, control, simplicity | SQL by hand, no migrations |
| EF Core | productivity, migrations, tracking | the abstraction leaks, overhead |
| Plain ADO.NET | maximum control | a lot of boilerplate |
| RepoDB, linq2db | other micro-ORMs/providers | smaller community |
| Source-generated mapping (Dapper.AOT) | AOT compatibility | separate setup |

## Code review checklist

- Are all values passed as parameters, with no string concatenation or interpolation into SQL (`{=…}` only for trusted literals)?
- Is the connection short-lived (`using`), are async methods used with a `CancellationToken` in web code?
- Is `transaction:` passed to every call inside a transaction?
- Do column types match property types (nullable where the column allows `NULL`), are columns listed explicitly instead of `SELECT *`?
- Is `QuerySingle`/`QueryFirst`/`…OrDefault` chosen by the real expectation for the row count?
- Is the provider's dialect respected (`= ANY(@ids)` on PostgreSQL), is one-to-many grouped?
- Under Native AOT — is Dapper.AOT enabled?

## Interview questions

<details><summary>1. What is Dapper and how does it differ from EF Core?</summary>

A micro-ORM: extension methods over `IDbConnection`, the SQL is written by hand, mapping into objects is automatic; no tracking, migrations or LINQ.

</details>

<details><summary>2. Why is Dapper fast?</summary>

It generates and caches the code that parses an `IDataReader` into an object (IL emit) and adds no tracking layers.

</details>

<details><summary>3. How do you protect against SQL injection in Dapper?</summary>

Parameters (`@name` and an anonymous object). Verified: a parameter — 0 rows, concatenation — all rows.

</details>

<details><summary>4. How do you map `created_at` to the property `CreatedAt`?</summary>

`DefaultTypeMap.MatchNamesWithUnderscores = true` before the type is first used, an alias in SQL, or your own type map.

</details>

<details><summary>5. How do you load related entities?</summary>

Multi-mapping: `Query<A, B, A>(sql, map, splitOn: …)`; for one-to-many — grouping.

</details>

<details><summary>6. What is the difference between `QueryFirst` and `QuerySingle`?</summary>

`First` takes the first row, `Single` requires exactly one (verified: otherwise `InvalidOperationException`).

</details>

<details><summary>7. How do you work with transactions?</summary>

`BeginTransaction()` and passing `transaction:` to every call; `Commit/Rollback` (verified: after `Rollback` the row count did not grow).

</details>

<details><summary>8. How do you pass a list into `IN`?</summary>

A collection parameter: `WHERE Id IN @ids` (verified).

</details>

<details><summary>9. Trick question: you enabled `MatchNamesWithUnderscores` but `CreatedAt` is still `null`. Why?</summary>

The type had already been mapped and cached before the setting was enabled (verified); enable it at application startup.

</details>

<details><summary>10. Trick question: a query returned the parent several times in multi-mapping. Why?</summary>

A one-to-many relationship in a JOIN gives a row per child; you must group by the parent's key.

</details>

<details><summary>11. When do you choose Dapper and when EF Core?</summary>

Dapper — reports, hot paths, complex SQL, an existing DB; EF Core — CRUD over a model, migrations, tracking. Often — together.

</details>

<details><summary>12. Trick question: a column is `NULL`, the property is `int`. What happens?</summary>

Nothing visible: the property stays `0` without an error (verified). That is why nullable types must follow the schema.

</details>

<details><summary>13. Does Dapper work in Native AOT?</summary>

Plain Dapper does not: it generates IL, and `Query<T>` threw `PlatformNotSupportedException` (verified). Dapper.AOT replaces the calls at compile time through interceptors, and the same code worked (verified).

</details>

<details><summary>14. Why does `WHERE id IN @ids` fail on PostgreSQL?</summary>

Npgsql passes an array as one parameter, and Dapper does not expand it; the result is `IN $1`, a syntax error (verified). Use `= ANY(@ids)`.

</details>

## Related materials

- Back: [advanced](advanced.en.md). Check yourself: [quiz](quiz.en.md) and [exercises](exercises.en.md).
- [15 · EF Core](../../modules/15-ef-core/overview.en.md)
- [20 · Reflection and source generators](../../modules/20-reflection-and-source-generators/overview.en.md) — IL emit and generators.
- [BenchmarkDotNet](../benchmarkdotnet/overview.en.md) — how to measure.

## Sources

- [Dapper README](https://github.com/DapperLib/Dapper#readme)
- [Dapper.AOT](https://github.com/DapperLib/DapperAOT)
