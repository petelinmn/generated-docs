---
title: "Exercises: SqlClient"
lang: en
track: mssql
kind: library
doc: exercises
slug: sqlclient
part: 2
tags: [mssql,ado-net,sqlclient,connection-pool,parameters]
versions: "Microsoft.Data.SqlClient 8.0.0, .NET 11"
status: draft
updated: 2026-12-01
---

# Exercises: SqlClient

🌐 [Русский](exercises.ru.md) · **English**

> The `items` table from [basics](basics.en.md), an open connection `c`.

## 1. 🟢 Row count

<details><summary>Hint</summary>

`ExecuteScalarAsync`.

</details>

<details><summary>Solution</summary>

```csharp
await using var count = new SqlCommand("SELECT COUNT(*) FROM items", c);
Console.WriteLine((int)(await count.ExecuteScalarAsync())!);
```

</details>

## 2. 🟡 Find by name

<details><summary>Hint</summary>

An `nvarchar(50)` parameter.

</details>

<details><summary>Solution</summary>

```csharp
await using var find = new SqlCommand("SELECT id FROM items WHERE name = @n", c);
find.Parameters.Add("@n", SqlDbType.NVarChar, 50).Value = "a";
await using var reader = await find.ExecuteReaderAsync();
while (await reader.ReadAsync()) Console.WriteLine(reader.GetInt32(0));
```

</details>

## 3. 🟡 Two inserts atomically

<details><summary>Hint</summary>

One transaction for both commands.

</details>

<details><summary>Solution</summary>

```csharp
await using var tx = (SqlTransaction)await c.BeginTransactionAsync();
foreach (var name in new[] { "x", "y" })
{
    await using var insert = new SqlCommand("INSERT items(name,price) VALUES(@n,1)", c, tx);
    insert.Parameters.Add("@n", SqlDbType.NVarChar, 50).Value = name;
    await insert.ExecuteNonQueryAsync();
}
await tx.CommitAsync();
```

</details>
