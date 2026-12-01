---
title: "Microsoft.Data.SqlClient: basics"
lang: en
track: mssql
kind: library
doc: basics
slug: sqlclient
part: 2
tags: [mssql,ado-net,sqlclient,connection-pool,parameters]
versions: "Microsoft.Data.SqlClient 8.0.0, .NET 11"
status: draft
updated: 2026-12-01
---

# Microsoft.Data.SqlClient: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL Server basics](../../modules/01-mssql-basics/basics.en.md), [async/await](../../../csharp/modules/10-async-await/basics.en.md)

The official ADO.NET driver for SQL Server: `SqlConnection`, `SqlCommand`, `SqlDataReader`. The package is `Microsoft.Data.SqlClient`.

```bash
dotnet add package Microsoft.Data.SqlClient
```

## Connecting and querying

```csharp
var cs = "Server=127.0.0.1,1433;Database=lab;User ID=sa;Password=...;Encrypt=True;TrustServerCertificate=True";
await using var c = new SqlConnection(cs);
await c.OpenAsync();

await using var cmd = new SqlCommand("INSERT items(name,price) OUTPUT inserted.id VALUES(@n,@p)", c);
cmd.Parameters.Add("@n", SqlDbType.NVarChar, 50).Value = "a";
var p = cmd.Parameters.Add("@p", SqlDbType.Decimal);
p.Precision = 10; p.Scale = 2; p.Value = 1.5m;
var id = await cmd.ExecuteScalarAsync();      // 1

await using var select = new SqlCommand("SELECT id,name,price FROM items", c);
await using var r = await select.ExecuteReaderAsync();
while (await r.ReadAsync())
    Console.WriteLine($"{r.GetInt32(0)} {r.GetString(1)} {r.GetDecimal(2)}");
```

> `TrustServerCertificate=True` turns off certificate validation: for a learning test bed only. Take the password from an environment variable or a secret store.

The table: `CREATE TABLE items(id int IDENTITY PRIMARY KEY, name nvarchar(50), price decimal(10,2))`.

| Method | Purpose |
|---|---|
| `ExecuteNonQueryAsync` | changes |
| `ExecuteScalarAsync` | one value |
| `ExecuteReaderAsync` | rows |

If connecting to `localhost` times out although the server is running, try `127.0.0.1`: `localhost` may lead to `::1`, where another process holds the port.

## Sources

- [Connection string](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlconnection.connectionstring)
- [SqlCommand](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlcommand)

## Related materials

- [Dapper](../dapper/overview.en.md)
