---
title: "Упражнения: SqlClient"
lang: ru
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

# Упражнения: SqlClient

🌐 **Русский** · [English](exercises.en.md)

> Таблица `items` из [базовой теории](basics.ru.md), открытое соединение `c`.

## 1. 🟢 Количество строк

<details><summary>Подсказка</summary>

`ExecuteScalarAsync`.

</details>

<details><summary>Решение</summary>

```csharp
await using var count = new SqlCommand("SELECT COUNT(*) FROM items", c);
Console.WriteLine((int)(await count.ExecuteScalarAsync())!);
```

</details>

## 2. 🟡 Поиск по имени

<details><summary>Подсказка</summary>

Параметр `nvarchar(50)`.

</details>

<details><summary>Решение</summary>

```csharp
await using var find = new SqlCommand("SELECT id FROM items WHERE name = @n", c);
find.Parameters.Add("@n", SqlDbType.NVarChar, 50).Value = "a";
await using var reader = await find.ExecuteReaderAsync();
while (await reader.ReadAsync()) Console.WriteLine(reader.GetInt32(0));
```

</details>

## 3. 🟡 Две вставки атомарно

<details><summary>Подсказка</summary>

Одна транзакция на обе команды.

</details>

<details><summary>Решение</summary>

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
