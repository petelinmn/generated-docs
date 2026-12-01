---
title: "Microsoft.Data.SqlClient: продвинутая теория"
lang: ru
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

# Microsoft.Data.SqlClient: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Значения по умолчанию

| Параметр | По умолчанию |
|---|---|
| `Encrypt` | `true` (с версии 4.0) |
| `Connect Timeout` | 15 с |
| `Command Timeout` | 30 с |
| `Pooling` | `true` |
| `Max Pool Size` | 100 |
| `MultipleActiveResultSets` | `false` |

## Пул соединений

Соединения переиспользуются для одинаковой строки подключения. Открывайте поздно, закрывайте рано (`await using`); не храните одно общее соединение.

## Транзакции

```csharp
await using var tx = (SqlTransaction)await c.BeginTransactionAsync();
await using var cmd = new SqlCommand("INSERT items(name,price) VALUES(N'b',2)", c, tx);
await cmd.ExecuteNonQueryAsync();
await tx.RollbackAsync();
```

Команда на соединении с открытой транзакцией должна получить эту транзакцию, иначе `InvalidOperationException`.

## Ошибки и таймауты

`SqlException.Number` — номер ошибки сервера (544 — явная вставка в identity, 1205 — взаимная блокировка). Таймаут команды даёт `Number = -2`; `commandTimeout` задаётся на команду.

## Массовая загрузка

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

Задавайте соответствия столбцов явно.

## Источники

- [Connection pooling](https://learn.microsoft.com/sql/connect/ado-net/sql-server-connection-pooling)
- [SqlBulkCopy](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlbulkcopy)
- [CommandTimeout](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlcommand.commandtimeout)

## Связанные материалы

- [Транзакции](../../modules/06-transactions/overview.ru.md)
