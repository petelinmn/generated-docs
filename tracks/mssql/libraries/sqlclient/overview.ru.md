---
title: "Microsoft.Data.SqlClient"
lang: ru
track: mssql
kind: library
doc: overview
slug: sqlclient
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,ado-net,sqlclient,connection-pool,parameters]
versions: "Microsoft.Data.SqlClient 8.0.0, .NET 11"
status: draft
updated: 2026-12-01
---

# Microsoft.Data.SqlClient

🌐 **Русский** · [English](overview.en.md)

## Коротко

ADO.NET-драйвер SQL Server — основа доступа к данным в .NET.

## Ключевые идеи

- Открывать поздно, закрывать рано.
- Параметры с типом.
- Пул соединений.

## Минимальный пример

```csharp
await using var c = new SqlConnection(connectionString);
await c.OpenAsync();
```

## Когда применять, а когда нет

- ✅ Контроль и производительность.
- ❌ Много однотипного маппинга — возьмите Dapper или EF Core.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | подключение и запросы |
| [2. Продвинутая теория](advanced.ru.md) | пул, транзакции, bulk |
| [3. Экспертная теория](expert.ru.md) | повторы, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql sqlclient level 6` |

## Связанные материалы

- Рядом: [Dapper](../dapper/overview.ru.md), [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- Пререквизиты: [транзакции](../../modules/06-transactions/overview.ru.md)
- [ClickHouse.Driver — клиент ClickHouse для .NET](../../../clickhouse/libraries/clickhouse-driver-dotnet/overview.ru.md)
