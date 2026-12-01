---
title: "Microsoft.Data.SqlClient: базовая теория"
lang: ru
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

# Microsoft.Data.SqlClient: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы SQL Server](../../modules/01-mssql-basics/basics.ru.md), [async/await](../../../csharp/modules/10-async-await/basics.ru.md)

Официальный ADO.NET-драйвер SQL Server: `SqlConnection`, `SqlCommand`, `SqlDataReader`. Пакет — `Microsoft.Data.SqlClient`.

```bash
dotnet add package Microsoft.Data.SqlClient
```

## Подключение и запросы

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

> `TrustServerCertificate=True` отключает проверку сертификата: только для учебного стенда. Пароль берите из переменной окружения или секретного хранилища.

Таблица: `CREATE TABLE items(id int IDENTITY PRIMARY KEY, name nvarchar(50), price decimal(10,2))`.

| Метод | Для чего |
|---|---|
| `ExecuteNonQueryAsync` | изменения |
| `ExecuteScalarAsync` | одно значение |
| `ExecuteReaderAsync` | строки |

Если подключение по `localhost` завершается таймаутом, а сервер работает, попробуйте `127.0.0.1`: `localhost` может вести на `::1`, где порт занят другим процессом.

## Источники

- [Connection string](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlconnection.connectionstring)
- [SqlCommand](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlcommand)

## Связанные материалы

- [Dapper](../dapper/overview.ru.md)
