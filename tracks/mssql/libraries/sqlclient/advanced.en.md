---
title: "Microsoft.Data.SqlClient: advanced"
lang: en
track: mssql
kind: library
doc: advanced
slug: sqlclient
part: 2
tags: [mssql,ado-net,sqlclient,connection-pool,parameters]
versions: "Microsoft.Data.SqlClient 8.0.0, .NET 11"
status: draft
updated: 2026-12-01
---

# Microsoft.Data.SqlClient: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Defaults

| Setting | Default |
|---|---|
| `Encrypt` | `true` (since 4.0) |
| `Connect Timeout` | 15 s |
| `Command Timeout` | 30 s |
| `Pooling` | `true` |
| `Max Pool Size` | 100 |
| `MultipleActiveResultSets` | `false` |

## Connection pool

Connections are reused for an identical connection string. Open late, close early (`await using`); do not keep one shared connection.

## Transactions

```csharp
await using var tx = (SqlTransaction)await c.BeginTransactionAsync();
await using var cmd = new SqlCommand("INSERT items(name,price) VALUES(N'b',2)", c, tx);
await cmd.ExecuteNonQueryAsync();
await tx.RollbackAsync();
```

A command on a connection with an open transaction must be given that transaction, otherwise `InvalidOperationException`.

## Errors and timeouts

`SqlException.Number` is the server error number (544 is an explicit identity insert, 1205 a deadlock). A command timeout gives `Number = -2`; `commandTimeout` is set per command.

## Bulk loading

```csharp
var t = new DataTable();
t.Columns.Add("name", typeof(string));
t.Columns.Add("price", typeof(decimal));
for (var i = 0; i < 1000; i++) t.Rows.Add("bulk" + i, 1m);

using var bulk = new SqlBulkCopy(c) { DestinationTableName = "items" };
bulk.ColumnMappings.Add("name", "name");
bulk.ColumnMappings.Add("price", "price");
await bulk.WriteToServerAsync(t);
```

Set column mappings explicitly.

## Sources

- [Connection pooling](https://learn.microsoft.com/sql/connect/ado-net/sql-server-connection-pooling)
- [SqlBulkCopy](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlbulkcopy)
- [CommandTimeout](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlcommand.commandtimeout)

## Related materials

- [Transactions](../../modules/06-transactions/overview.en.md)
