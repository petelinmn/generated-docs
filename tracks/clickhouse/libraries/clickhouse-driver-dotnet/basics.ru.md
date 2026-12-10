---
title: "ClickHouse.Driver: базовый уровень"
lang: ru
track: clickhouse
kind: library
doc: basics
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp, dotnet, client]
versions: "ClickHouse 26.8; ClickHouse.Driver 1.7.0; .NET 11"
status: draft
updated: 2026-12-10
---

# ClickHouse.Driver: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы ClickHouse](../../modules/01-clickhouse-basics/overview.ru.md); [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md) · **Время:** ~45 мин

Все выводы получены на ClickHouse 26.8.54.12 (контейнер `clickhouse` из [обзора трека](../../overview.ru.md)) и ClickHouse.Driver 1.7.0 на .NET 11. Примеры — операторы верхнего уровня одного `Program.cs`, идут подряд.

## Зачем это нужно

`ClickHouse.Driver` — официальный клиент ClickHouse для .NET (раньше пакет назывался `ClickHouse.Client`). В пакете два клиента:

- **HTTP-клиент** `ClickHouseClient` и провайдер ADO.NET — стабильный, подходит для большинства приложений. Данные передаются по HTTP (8123, с TLS — 8443) в двоичном формате `RowBinary`.
- **TCP-клиент** `ClickHouseTcpClient` — экспериментальный, работает по родному протоколу (9000); его API может измениться.

Этот материал — про HTTP-клиент.

## Установка и подключение

```sh
dotnet add package ClickHouse.Driver
```

```csharp
using System.Globalization;
using ClickHouse.Driver;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;   // stable number formatting in the output

using var admin = new ClickHouseClient("Host=127.0.0.1;Port=8123;Username=default;Password=");
Console.WriteLine(await admin.ExecuteScalarAsync("SELECT version()"));
await admin.ExecuteNonQueryAsync("DROP DATABASE IF EXISTS cc_net");
await admin.ExecuteNonQueryAsync("CREATE DATABASE cc_net");

using var client = new ClickHouseClient("Host=127.0.0.1;Database=cc_net");
```

```text
26.8.54.12
```

Строка подключения — пары `ключ=значение` через `;`: `Host`, `Port`, `Username`, `Password`, `Database`, `Protocol` (`http`/`https`). Вместо строки можно передать объект `ClickHouseClientSettings`.

`ClickHouseClient` потокобезопасен и держит пул HTTP-соединений: создавайте **один экземпляр на приложение**, а не на запрос.

## Три метода выполнения

- `ExecuteNonQueryAsync(sql)` — DDL и команды без результата.
- `ExecuteScalarAsync(sql)` — первое значение первой строки (`object`).
- `ExecuteReaderAsync(sql)` — построчное чтение через `ClickHouseDataReader`.

```csharp
await client.ExecuteNonQueryAsync("""
    CREATE TABLE events (
        ts     DateTime,
        user   UInt32,
        kind   LowCardinality(String),
        amount Decimal(10, 2),
        tags   Array(String),
        promo  Nullable(String)
    ) ENGINE = MergeTree ORDER BY (kind, ts)
    """);
var count = await client.ExecuteScalarAsync("SELECT count() FROM events");
Console.WriteLine($"{count} {count!.GetType().Name}");
```

```text
0 UInt64
```

`count()` в ClickHouse возвращает `UInt64`, поэтому в .NET пришёл `ulong`.

## Вставка

`InsertBinaryAsync(table, columns, rows)` принимает строки как `object[]` и отправляет их одним запросом в формате `RowBinary`, пачками по 100 000 строк. Возвращает число вставленных строк:

```csharp
var rows = new List<object[]>
{
    new object[] { new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc), 1u, "view", 0m, new[] { "home" }, null! },
    new object[] { new DateTime(2026, 12, 1, 10, 5, 0, DateTimeKind.Utc), 1u, "buy", 19.99m, Array.Empty<string>(), "WINTER" },
    new object[] { new DateTime(2026, 12, 1, 11, 0, 0, DateTimeKind.Utc), 2u, "view", 0m, new[] { "home", "sale" }, null! },
};
long written = await client.InsertBinaryAsync("events", ["ts", "user", "kind", "amount", "tags", "promo"], rows);
Console.WriteLine(written);
```

```text
3
```

Вставляйте пакетами — тысячи строк за раз: каждая вставка создаёт на сервере новый кусок данных ([05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md)). Время передано с `DateTimeKind.Utc` — почему это важно, разобрано в [экспертной теории](expert.ru.md#1-datetimekind-решает-как-трактуется-время).

## Чтение

```csharp
using (var reader = await client.ExecuteReaderAsync("SELECT ts, user, kind, amount, tags, promo FROM events ORDER BY ts"))
{
    while (reader.Read())
    {
        var tags = (string[])reader.GetValue(4);
        var promo = reader.IsDBNull(5) ? "NULL" : reader.GetString(5);
        Console.WriteLine($"{reader.GetDateTime(0):yyyy-MM-dd HH:mm} {reader.GetFieldValue<uint>(1)} " +
                          $"{reader.GetString(2)} {reader.GetDecimal(3)} [{string.Join(",", tags)}] {promo}");
    }
}
```

```text
2026-12-01 10:00 1 view 0.00 [home] NULL
2026-12-01 10:05 1 buy 19.99 [] WINTER
2026-12-01 11:00 2 view 0.00 [home,sale] NULL
```

Ридер обязательно освобождайте (`using`): незакрытый ридер держит соединение и буферы.

| Тип ClickHouse | Тип .NET |
|---|---|
| `UInt8`…`UInt64`, `Int8`…`Int64` | `byte`…`ulong`, `sbyte`…`long` |
| `Int128`, `UInt128`, `Int256`, `UInt256` | `BigInteger` |
| `Float32`, `Float64` | `float`, `double` |
| `Decimal(P, S)` | `ClickHouseDecimal` (по умолчанию) или `decimal` |
| `String`, `LowCardinality(String)` | `string` |
| `Date`, `Date32`, `DateTime`, `DateTime64` | `DateTime` |
| `Array(T)` | `T[]` |
| `Nullable(T)` | `T?`; `NULL` — `DBNull` в `GetValue` |
| `Map(K, V)`, `Tuple(...)` | `Dictionary<K, V>`, `Tuple<...>` |
| `UUID`, `IPv4`/`IPv6` | `Guid`, `IPAddress` |
| `Enum8`, `Enum16` | `string` (метка) |

## Параметры запроса

Значения передаются параметрами, а не вклеиваются в текст. Синтаксис — серверные параметры ClickHouse `{имя:Тип}`; значения собираются в `ClickHouseParameterCollection`:

```csharp
var ps = new ClickHouseParameterCollection();
ps.AddParameter("user", 1u);
ps.AddParameter("skip", "x'; DROP TABLE events; --");
using (var r = await client.ExecuteReaderAsync(
    "SELECT kind, count() AS n FROM events WHERE user = {user:UInt32} AND kind != {skip:String} GROUP BY kind ORDER BY kind", ps))
{
    while (r.Read()) Console.WriteLine($"{r.GetString(0)} {r.GetFieldValue<ulong>(1)}");
}
```

```text
buy 1
view 1
```

Строка с кавычкой и попыткой инъекции осталась просто строкой: сервер подставил её как значение типа `String`.

## Ошибки

Ошибка сервера превращается в `ClickHouseServerException` (наследник `DbException`) с кодом ClickHouse в `ErrorCode`:

```csharp
try
{
    await client.ExecuteScalarAsync("SELECT * FROM no_such_table");
}
catch (ClickHouseServerException e)
{
    Console.WriteLine($"{e.ErrorCode} {e.Message.Contains("UNKNOWN_TABLE")}");
}
```

```text
60 True
```

## Частые ошибки новичков

- ❌ `new ClickHouseClient(...)` на каждый запрос → ✅ один экземпляр на приложение (синглтон).
- ❌ Склеивать SQL через интерполяцию строк → ✅ `{имя:Тип}` и `AddParameter`.
- ❌ `INSERT ... VALUES` по одной строке в цикле → ✅ `InsertBinaryAsync` с тысячами строк.
- ❌ Оставлять ридер незакрытым → ✅ `using`.
- ❌ Передавать `DateTime` без `Kind` → ✅ `DateTimeKind.Utc` или `DateTimeOffset`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — POCO, настройки, пакетная вставка, сессии, ADO.NET и Dapper.
- [04 · Запросы и агрегации](../../modules/04-queries-and-aggregations/overview.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md).
- Клиент для Python: [clickhouse-connect](../clickhouse-connect/overview.ru.md); консольный клиент: [clickhouse-client](../../tools/clickhouse-client/overview.ru.md).
