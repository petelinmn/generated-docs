---
title: "Dapper: базовая теория"
lang: ru
track: mssql
kind: library
doc: basics
slug: dapper
part: 2
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Dapper: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Microsoft.Data.SqlClient](../sqlclient/basics.ru.md)

Dapper — методы расширения над соединением: вы пишете SQL, он отображает строки в объекты.

```bash
dotnet add package Dapper
```

```csharp
record Item(int Id, string Name, decimal Price);

var one = await c.QuerySingleOrDefaultAsync<Item>(
    "SELECT id,name,price FROM items WHERE id=@id", new { id = 1 });

var changed = await c.ExecuteAsync(
    "INSERT items(name,price) VALUES(@Name,@Price)",
    new[] { new { Name = "m1", Price = 1m }, new { Name = "m2", Price = 2m } });   // 2

var ids = await c.QueryAsync<int>("SELECT id FROM items WHERE id IN @ids", new { ids = new[] { 1, 3, 4 } });
```

| Метод | Строк ожидается |
|---|---|
| `QueryAsync` | любое число |
| `QuerySingleAsync` | ровно одна |
| `QuerySingleOrDefaultAsync` | ноль или одна |
| `QueryFirstAsync` | хотя бы одна, берётся первая |
| `ExecuteAsync` | изменения, возвращает число строк |
| `ExecuteScalarAsync` | одно значение |

Закрытое соединение Dapper открывает сам и затем закрывает.

## Источники

- [Dapper README](https://github.com/DapperLib/Dapper)

## Связанные материалы

- [Dapper в C#-треке](../../../csharp/libraries/dapper/overview.ru.md)
