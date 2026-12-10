---
title: "ClickHouse.Driver (.NET)"
lang: ru
track: clickhouse
kind: library
doc: overview
slug: clickhouse-driver-dotnet
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse-driver-dotnet, clickhouse, csharp, dotnet, client, ado-net]
versions: "ClickHouse 26.8; ClickHouse.Driver 1.7.0; .NET 11"
status: draft
updated: 2026-12-10
---

# ClickHouse.Driver (.NET)

🌐 **Русский** · [English](overview.en.md)

## Коротко

`ClickHouse.Driver` — официальный клиент ClickHouse для .NET (NuGet-пакет `ClickHouse.Driver`, прежнее имя — `ClickHouse.Client`). Основной клиент — потокобезопасный `ClickHouseClient`, работающий по HTTP (8123/8443) с двоичными форматами `RowBinary`. Есть провайдер ADO.NET для Dapper, linq2db и EF Core, чтение в POCO, пакетная вставка и экспериментальный TCP-клиент по родному протоколу.

## Ключевые идеи

- Один `ClickHouseClient` на приложение: он потокобезопасен и держит пул соединений.
- `ExecuteNonQueryAsync`, `ExecuteScalarAsync`, `ExecuteReaderAsync`, `QueryAsync<T>` — выполнение; `InsertBinaryAsync` — пакетная вставка.
- Параметры — серверные `{имя:Тип}`; `@имя` из Dapper драйвер переписывает сам.
- Настройки сервера — `set_<имя>` в строке подключения или `QueryOptions.CustomSettings`.
- Сессии выключены по умолчанию; с `UseSession=true` нельзя делать параллельные запросы.
- Время передавайте в UTC (`DateTimeKind.Utc`, `DateTimeOffset`); `Decimal` по умолчанию читается как `ClickHouseDecimal`.

## Минимальный пример

```csharp
using ClickHouse.Driver;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

using var client = new ClickHouseClient("Host=127.0.0.1");
var ps = new ClickHouseParameterCollection();
ps.AddParameter("k", 10);
using var reader = await client.ExecuteReaderAsync("SELECT number, number * {k:UInt8} AS scaled FROM numbers(3)", ps);
while (reader.Read())
    Console.WriteLine($"{reader.GetValue(0)} {reader.GetValue(1)}");
```

```text
0 0
1 10
2 20
```

## Когда применять, а когда нет

- ✅ Сервисы на .NET: запись событий, отчёты, аналитические API.
- ✅ Существующий код на ADO.NET или Dapper — через `ClickHouseDataSource`.
- ✅ Среды, где доступен только HTTP (прокси, балансировщики, ClickHouse Cloud).
- ❌ Разовые запросы руками и загрузка файлов — быстрее [clickhouse-client](../../tools/clickhouse-client/overview.ru.md).
- ❌ Python и аналитика в pandas — [clickhouse-connect](../clickhouse-connect/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | подключение, три метода выполнения, вставка, чтение и типы, параметры, ошибки |
| [2. Продвинутая](advanced.ru.md) | POCO, настройки, `InsertOptions`, сырые форматы, сессии, ADO.NET и Dapper, DI |
| [3. Экспертная](expert.ru.md) | справочник настроек и методов, HTTP и `RowBinary`, `DateTimeKind`, `ClickHouseDecimal`, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |

## Связанные материалы

- Модули: [01 · Основы ClickHouse](../../modules/01-clickhouse-basics/overview.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md); [13 · Интеграции](../../modules/13-integrations/overview.ru.md).
- Рядом: [clickhouse-connect](../clickhouse-connect/overview.ru.md); [clickhouse-client](../../tools/clickhouse-client/overview.ru.md).
- Другие треки: [Dapper](../../../csharp/libraries/dapper/overview.ru.md); [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md); [Microsoft.Data.SqlClient](../../../mssql/libraries/sqlclient/overview.ru.md) — ADO.NET-провайдер SQL Server.
