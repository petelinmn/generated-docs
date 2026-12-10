---
title: "ClickHouse.Driver: продвинутый уровень"
lang: ru
track: clickhouse
kind: library
doc: advanced
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp, dotnet, ado-net, dapper]
versions: "ClickHouse 26.8; ClickHouse.Driver 1.7.0; Dapper 2.1; .NET 11"
status: draft
updated: 2026-12-10
---

# ClickHouse.Driver: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md); [C#: DI, конфигурация, логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md) · **Время:** ~1,5 ч

Все выводы получены на ClickHouse 26.8.54.12, ClickHouse.Driver 1.7.0 и Dapper 2.1 на .NET 11. Примеры — операторы верхнего уровня одного `Program.cs`, объявления классов — в конце файла.

```csharp
using System.Globalization;
using ClickHouse.Driver;
using ClickHouse.Driver.ADO;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

using var admin = new ClickHouseClient("Host=127.0.0.1");
await admin.ExecuteNonQueryAsync("DROP DATABASE IF EXISTS cc_net_adv");
await admin.ExecuteNonQueryAsync("CREATE DATABASE cc_net_adv");
using var client = new ClickHouseClient("Host=127.0.0.1;Database=cc_net_adv");
await client.ExecuteNonQueryAsync(
    "CREATE TABLE sales (day Date, city LowCardinality(String), qty UInt32, price Float64) ENGINE = MergeTree ORDER BY (city, day)");
```

## POCO: вставка и чтение объектов

Вместо `object[]` можно работать с классами. Тип регистрируют один раз (`RegisterPocoType<T>()`), после чего `InsertBinaryAsync<T>` вставляет коллекцию объектов, а `QueryAsync<T>` читает результат как `IAsyncEnumerable<T>`. Имена колонок сопоставляются с учётом регистра, поэтому для имён в нижнем регистре нужен атрибут `[ClickHouseColumn]`:

```csharp
public class Sale
{
    [ClickHouseColumn(Name = "day")] public DateTime Day { get; set; }
    [ClickHouseColumn(Name = "city")] public string City { get; set; } = "";
    [ClickHouseColumn(Name = "qty")] public uint Qty { get; set; }
    [ClickHouseColumn(Name = "price")] public double Price { get; set; }
}

public class CityReport
{
    [ClickHouseColumn(Name = "city")] public string City { get; set; } = "";
    [ClickHouseColumn(Name = "items")] public ulong Items { get; set; }
}
```

```csharp
client.RegisterPocoType<Sale>();
client.RegisterPocoType<CityReport>();
Sale[] sales =
[
    new() { Day = new DateTime(2026, 12, 1), City = "Oslo", Qty = 2, Price = 12.5 },
    new() { Day = new DateTime(2026, 12, 1), City = "Riga", Qty = 1, Price = 11.0 },
    new() { Day = new DateTime(2026, 12, 2), City = "Oslo", Qty = 10, Price = 1.2 },
];
Console.WriteLine(await client.InsertBinaryAsync("sales", sales));

await foreach (var r in client.QueryAsync<CityReport>("SELECT city, sum(qty) AS items FROM sales GROUP BY city ORDER BY city"))
    Console.WriteLine($"{r.City} {r.Items}");
```

```text
3
Oslo 12
Riga 1
```

`QueryAsync<T>` материализует объекты без упаковки значений и читает ответ потоком — это предпочтительный способ чтения больших результатов.

## Настройки ClickHouse

Настройки сервера задаются для всего клиента — в строке подключения с префиксом `set_` — или для одного запроса через `QueryOptions`:

```csharp
using var limited = new ClickHouseClient("Host=127.0.0.1;set_max_threads=2");
Console.WriteLine(await limited.ExecuteScalarAsync("SELECT getSetting('max_threads')"));

var opts = new QueryOptions { CustomSettings = new Dictionary<string, object> { ["max_threads"] = 1 } };
Console.WriteLine(await client.ExecuteScalarAsync("SELECT getSetting('max_threads')", null, opts));
Console.WriteLine(await client.ExecuteScalarAsync("SELECT getSetting('max_execution_time')", null,
    new QueryOptions { MaxExecutionTime = TimeSpan.FromSeconds(5) }));
```

```text
2
1
5
```

В `QueryOptions` есть также `QueryId`, `Database`, `Roles`, `CustomHeaders`, `BearerToken`, `UseSession` и `SessionId` — всё это переопределяет настройки клиента для одного запроса.

## Пакетная вставка: `InsertOptions`

`InsertOptions` управляет вставкой:

- `BatchSize` — строк в одном HTTP-запросе (по умолчанию 100 000);
- `MaxDegreeOfParallelism` — сколько пакетов отправлять параллельно (по умолчанию 1);
- `UseSchemaCache` — кешировать типы колонок таблицы в клиенте, а `ColumnTypes` — задать их явно. Иначе перед каждой вставкой драйвер выполняет пробный запрос схемы.

```csharp
var io = new InsertOptions { BatchSize = 2, UseSchemaCache = true };
var bern = Enumerable.Range(0, 5).Select(i => new object[] { new DateTime(2026, 12, 3), "Bern", (uint)i, 1.0 });
Console.WriteLine(await client.InsertBinaryAsync("sales", ["day", "city", "qty", "price"], bern, io));
Console.WriteLine(await client.ExecuteScalarAsync("SELECT count() FROM sales"));
```

```text
5
8
```

Пять строк ушли тремя запросами по две строки, но вернулось общее число. На практике `BatchSize` уменьшать не нужно: крупные пакеты быстрее.

## Сырые форматы

`ExecuteRawResultAsync` возвращает ответ сервера без разбора — удобно, чтобы отдать CSV, JSON или Parquet дальше как есть:

```csharp
using (var raw = await client.ExecuteRawResultAsync("SELECT city, qty FROM sales WHERE city != 'Bern' ORDER BY city, qty FORMAT CSV"))
    Console.Write(await raw.ReadAsStringAsync());
```

```text
"Oslo",2
"Oslo",10
"Riga",1
```

Обратный путь — `InsertRawStreamAsync(table, stream, format, columns)`: файл в CSV или Parquet уходит на сервер потоком. Драйвер сам освобождает переданный поток.

## Сессии

По умолчанию сессии выключены (`UseSession=false`): каждый запрос независим, поэтому временная таблица не переживает запрос, в котором создана. С `UseSession=true` клиент передаёт `session_id`, и временные таблицы и `SET` живут между вызовами:

```csharp
using var sess = new ClickHouseClient("Host=127.0.0.1;Database=cc_net_adv;UseSession=true");
await sess.ExecuteNonQueryAsync("CREATE TEMPORARY TABLE picks (city String)");
await sess.ExecuteNonQueryAsync("INSERT INTO picks VALUES ('Riga')");
Console.WriteLine(await sess.ExecuteScalarAsync("SELECT sum(qty) FROM sales WHERE city IN picks"));

try
{
    await Task.WhenAll(sess.ExecuteScalarAsync("SELECT sleep(0.3)"), sess.ExecuteScalarAsync("SELECT sleep(0.3)"));
}
catch (ClickHouseServerException e)
{
    Console.WriteLine($"{e.ErrorCode} {e.Message.Contains("SESSION_IS_LOCKED")}");
}
await Task.WhenAll(client.ExecuteScalarAsync("SELECT sleep(0.3)"), client.ExecuteScalarAsync("SELECT sleep(0.3)"));
Console.WriteLine("without session: ok");
```

```text
1
373 True
without session: ok
```

Сервер запрещает одновременные запросы в одной сессии (`SESSION_IS_LOCKED`). Клиент без сессии — общий синглтон для параллельных запросов; клиент с сессией — только для последовательной работы.

## ADO.NET и Dapper

Для ORM и библиотек поверх ADO.NET есть провайдер. Точка входа — `ClickHouseDataSource` (синглтон), соединения берутся из него:

```csharp
using Dapper;

var dataSource = new ClickHouseDataSource("Host=127.0.0.1;Database=cc_net_adv");
using (var conn = dataSource.OpenConnection())
{
    using var cmd = conn.CreateCommand("SELECT count() FROM sales WHERE city = {city:String}");
    cmd.AddParameter("city", "Oslo");
    Console.WriteLine(await cmd.ExecuteScalarAsync());

    var rows = await conn.QueryAsync<(string City, ulong Items)>(
        "SELECT city, sum(qty) FROM sales WHERE qty >= @min GROUP BY city ORDER BY city", new { min = 2 });
    foreach (var (city, items) in rows) Console.WriteLine($"{city} {items}");
}
```

```text
2
Bern 9
Oslo 12
```

Dapper передаёт параметры как `@min`; драйвер сам переписывает их в серверные `{min:Тип}`, выводя тип из значения. Подробнее о Dapper — в [материале по Dapper](../../../csharp/libraries/dapper/overview.ru.md).

Не создавайте `new ClickHouseConnection(...)` на каждый запрос: у каждого такого соединения свой пул HTTP-соединений, и под нагрузкой кончаются сокеты.

## Внедрение зависимостей

В ASP.NET Core клиент регистрируют синглтоном, а HTTP-соединения отдают `IHttpClientFactory`:

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddHttpClient("ClickHouse", c => c.Timeout = TimeSpan.FromMinutes(5));
services.AddSingleton(sp => new ClickHouseClient(
    "Host=127.0.0.1;Database=cc_net_adv", sp.GetRequiredService<IHttpClientFactory>(), "ClickHouse"));

using var provider = services.BuildServiceProvider();
var fromDi = provider.GetRequiredService<ClickHouseClient>();
Console.WriteLine(await fromDi.ExecuteScalarAsync("SELECT count() FROM sales"));
```

```text
8
```

## Частые ошибки

- ❌ Свойства POCO `City`, колонки `city`, без атрибута → ✅ `[ClickHouseColumn(Name = "city")]` или одинаковые имена.
- ❌ Клиент с `UseSession=true` как общий синглтон → ✅ клиент без сессии, а сессия — для последовательной работы.
- ❌ `new ClickHouseConnection` на каждый запрос → ✅ `ClickHouseDataSource` или `ClickHouseClient` синглтоном.
- ❌ `ExecuteReaderAsync` и ручное чтение для миллионов строк в объекты → ✅ `QueryAsync<T>` (потоком, без упаковки).
- ❌ Много мелких вставок из разных экземпляров сервиса → ✅ пакеты; на сервере их подстрахуют асинхронные вставки (`async_insert = 1`, `wait_for_async_insert = 1` — по умолчанию в 26.8).

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md); [10 · Производительность запросов](../../modules/10-query-performance/overview.ru.md).
- Другие треки: [Dapper](../../../csharp/libraries/dapper/overview.ru.md); [C#: DI, конфигурация, логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md); [Microsoft.Data.SqlClient](../../../mssql/libraries/sqlclient/overview.ru.md).
