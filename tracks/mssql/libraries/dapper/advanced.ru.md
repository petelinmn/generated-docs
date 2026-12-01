---
title: "Dapper: продвинутая теория"
lang: ru
track: mssql
kind: library
doc: advanced
slug: dapper
part: 2
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Dapper: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Несколько наборов результатов

```csharp
await using var multi = await c.QueryMultipleAsync(
    "SELECT COUNT(*) FROM items; SELECT TOP 2 name FROM items ORDER BY id");
var count = await multi.ReadSingleAsync<int>();
var names = await multi.ReadAsync<string>();
```

## Несколько объектов из строки

```csharp
record Book(int Id, string Title);
record Author(int Id, string Name);

var rows = await c.QueryAsync<Book, Author, string>(
    "SELECT b.Id, b.Title, a.Id, a.Name FROM b JOIN a ON a.Id=b.AId ORDER BY b.Id",
    (b, a) => $"{a.Name}:{b.Title}",
    splitOn: "Id");
```

`splitOn` называет столбец, с которого начинается следующий объект; по умолчанию ожидается `Id`.

## Выходные параметры

```csharp
var p = new DynamicParameters();
p.Add("out", dbType: DbType.Int32, direction: ParameterDirection.Output);
await c.ExecuteAsync("SET @out = 5", p);
var value = p.Get<int>("out");   // 5
```

## Буферизация

`QueryAsync` по умолчанию читает всё в память. Для потоковой обработки:

```csharp
await foreach (var id in c.QueryUnbufferedAsync<int>("SELECT Id FROM b ORDER BY Id"))
    Console.Write(id + " ");
```

Соединение занято, пока перечисление не закончено; в этом примере оно открыто заранее.

## Источники

- [Dapper README](https://github.com/DapperLib/Dapper)

## Связанные материалы

- [Транзакции](../../modules/06-transactions/overview.ru.md)
