---
title: "Dapper: advanced"
lang: en
track: csharp
kind: library
doc: advanced
slug: dapper
part: 2
tags: [dapper, multi-mapping, transactions, type-mapping, query-multiple]
versions: ".NET 11, C# 15; Dapper 2.1.100, Dapper.AOT 1.1.0, Microsoft.Data.Sqlite 11.0.0, Npgsql 11.0.0"
status: verified
updated: 2026-12-22
---

# Dapper: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md). **Time:** ~45 min.

## Name mapping

Dapper maps columns to properties by name. A column `created_at` will not land in the property `CreatedAt`. Verified: without setup `CreatedAt = null`. Turn on underscore-aware matching:

```csharp
DefaultTypeMap.MatchNamesWithUnderscores = true;
```

> **A gotcha:** the setting applies to types Dapper has **not** mapped yet. Verified: for the already used type `UserCreated` it is still `null` after enabling, while for the new type `UserCreated2` it is `2026-01-01`. Enable the setting once at startup, before the first query.

Alternatives: aliases in SQL (`created_at AS CreatedAt`) or your own `SqlMapper.SetTypeMap`.

## A list in an `IN` condition

```csharp
cn.Query<User>("SELECT Id, Name FROM Users WHERE Id IN @ids", new { ids = new[] { 1, 3 } });
```

Verified: `Ann,Cid` came back. Dapper expands the collection into a list of parameters.

## Related tables (multi-mapping)

```csharp
var joined = cn.Query<Order, User, Order>(
    "SELECT o.Id, o.Total, u.Id, u.Name FROM Orders o JOIN Users u ON u.Id = o.UserId",
    (o, u) => { o.User = u; return o; },
    splitOn: "Id");
```

Verified: `1:Ann,2:Ann,3:Bob`. `splitOn` names the column where the second object starts (`Id` by default). For a one-to-many relationship the result must be grouped by hand (`GroupBy`), otherwise the parent is duplicated.

## Several results in one query

```csharp
using var multi = cn.QueryMultiple("SELECT COUNT(*) FROM Users; SELECT Name FROM Users ORDER BY Id");
var c = multi.ReadSingle<long>(); var names = multi.Read<string>().ToList();
```

Verified: `3 / Ann,Bob,Cid`. This saves round trips to the DB.

## Transactions

```csharp
using var tx = cn.BeginTransaction();
cn.Execute("INSERT INTO Users(Name) VALUES ('Tmp')", transaction: tx);
tx.Rollback();
```

Verified: after `Rollback` the row count stayed 3. The transaction must be passed to every call (`transaction: tx`) — Dapper does not pick it up by itself. Whether a command without `transaction:` fails depends on the provider: Microsoft.Data.Sqlite and Npgsql run it in the active transaction anyway (verified: a row inserted without `transaction:` was rolled back together with the transaction), while SqlClient requires the transaction to be set on the command.

## Stored procedures and dynamic parameters

`cn.Query<T>("sp_name", new { … }, commandType: CommandType.StoredProcedure)`; for output parameters — `DynamicParameters`.

SQLite has no procedures, so this was verified on PostgreSQL 17 (Npgsql 11.0.0):

```csharp
// PostgreSQL: CREATE PROCEDURE add_user(p_name text, INOUT p_id int DEFAULT NULL) ...
var p = new DynamicParameters();
p.Add("p_name", "Cid");
p.Add("p_id", dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
cn.Execute("add_user", p, commandType: CommandType.StoredProcedure);
var id = p.Get<int>("p_id");   // 3
```

Verified: the `INOUT` parameter returned the new id `3`. With `CommandType.StoredProcedure` Npgsql issues `CALL`, so a **function** cannot be called this way: `42809: user_count() is not a procedure`; a function is called with `SELECT user_count()` (verified: `3`).

## Asynchrony

Every method has an `…Async` variant: `QueryAsync<T>`, `ExecuteAsync`, `QueryFirstOrDefaultAsync<T>`. Pass a `CommandDefinition` with a `CancellationToken`.

```csharp
var cts = new CancellationTokenSource(); cts.Cancel();
await cn.QueryAsync<User>(new CommandDefinition("SELECT * FROM Users", cancellationToken: cts.Token));   // OperationCanceledException

await foreach (var u in cn.QueryUnbufferedAsync<User>("SELECT * FROM Users ORDER BY Id"))   // streaming, row by row
    Console.Write($"{u.Name} ");
```

Verified: with an already cancelled token `QueryAsync` threw `OperationCanceledException`; `new CommandDefinition(sql, new { id = 2 }, cancellationToken: …)` returned `Bob`; `QueryUnbufferedAsync` gave `Ann Bob Cid` as an `IAsyncEnumerable<T>`.

## Best practices

| Rule | Why |
|---|---|
| Only parameterized queries | security |
| A connection through `using`, short-lived | the connection pool |
| Mapping settings at startup | the type cache |
| An explicit column list instead of `SELECT *` | stability and speed |
| Pass the transaction explicitly | otherwise outside the transaction |
| Async methods in web applications | do not block threads |

## Related materials

- Back: [basics](basics.en.md). Next: [expert](expert.en.md).
- [15 · EF Core](../../modules/15-ef-core/overview.en.md) — comparison with a full ORM.
- [Testcontainers](../testcontainers/overview.en.md) — tests on a real DB.
- [19 · Performance](../../modules/19-performance/overview.en.md) — measuring.

## Sources

- [Dapper README](https://github.com/DapperLib/Dapper#readme)
- [Dapper: multi-mapping](https://github.com/DapperLib/Dapper#multi-mapping)
