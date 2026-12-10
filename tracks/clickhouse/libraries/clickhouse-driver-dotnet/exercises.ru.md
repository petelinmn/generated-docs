---
title: "Упражнения: ClickHouse.Driver"
lang: ru
track: clickhouse
kind: library
doc: exercises
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp]
status: draft
updated: 2026-12-10
---

# Упражнения: ClickHouse.Driver

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на сервере из [обзора трека](../../overview.ru.md) с ClickHouse.Driver 1.7 в консольном проекте .NET (`dotnet new console`, `dotnet add package ClickHouse.Driver`). Код — операторы верхнего уровня `Program.cs`. Подсказки и решения — под спойлерами.

Заготовка:

```csharp
using System.Globalization;
using ClickHouse.Driver;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

using var admin = new ClickHouseClient("Host=127.0.0.1");
await admin.ExecuteNonQueryAsync("DROP DATABASE IF EXISTS cc_net_ex");
await admin.ExecuteNonQueryAsync("CREATE DATABASE cc_net_ex");
using var client = new ClickHouseClient("Host=127.0.0.1;Database=cc_net_ex");
await client.ExecuteNonQueryAsync(
    "CREATE TABLE orders (ts DateTime, city LowCardinality(String), qty UInt32) ENGINE = MergeTree ORDER BY (city, ts)");
```

## 1. Вставка записей

Приложение отдаёт заказы как массив кортежей. Вставьте их одним вызовом и выведите сумму `qty` по городам.

```csharp
var events = new (DateTime Ts, string City, uint Qty)[]
{
    (new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc), "Oslo", 2),
    (new DateTime(2026, 12, 1, 9, 5, 0, DateTimeKind.Utc), "Riga", 1),
    (new DateTime(2026, 12, 1, 9, 9, 0, DateTimeKind.Utc), "Oslo", 5),
};
```

<details><summary>Подсказка</summary>

`InsertBinaryAsync` ждёт `IEnumerable<object[]>` и список колонок. См. [вставку](basics.ru.md#вставка).

</details>

<details><summary>Решение</summary>

```csharp
await client.InsertBinaryAsync("orders", ["ts", "city", "qty"],
    events.Select(e => new object[] { e.Ts, e.City, e.Qty }));
using (var r = await client.ExecuteReaderAsync("SELECT city, sum(qty) FROM orders GROUP BY city ORDER BY city"))
    while (r.Read()) Console.WriteLine($"{r.GetString(0)} {r.GetFieldValue<ulong>(1)}");
```

```text
Oslo 7
Riga 1
```

</details>

## 2. Отчёт с параметрами

Напишите `CitiesWithAtLeast(minQty)`: города, где суммарное `qty` не меньше `minQty`. Значение передайте серверным параметром.

<details><summary>Подсказка</summary>

`HAVING sum(qty) >= {minQty:UInt32}` и `ClickHouseParameterCollection`. См. [параметры](basics.ru.md#параметры-запроса).

</details>

<details><summary>Решение</summary>

```csharp
async Task<List<string>> CitiesWithAtLeast(uint minQty)
{
    var ps = new ClickHouseParameterCollection();
    ps.AddParameter("minQty", minQty);
    var cities = new List<string>();
    using var r = await client.ExecuteReaderAsync(
        "SELECT city FROM orders GROUP BY city HAVING sum(qty) >= {minQty:UInt32} ORDER BY city", ps);
    while (r.Read()) cities.Add(r.GetString(0));
    return cities;
}

Console.WriteLine($"{string.Join(",", await CitiesWithAtLeast(1))} | {string.Join(",", await CitiesWithAtLeast(5))}");
```

```text
Oslo,Riga | Oslo
```

</details>

## 3. Загрузка пакетами

Сгенерируйте 2000 заказов и вставьте их пакетами по 500 строк одним вызовом, без пробного запроса схемы перед каждым следующим вызовом. Выведите число вставленных строк и общее число строк в таблице.

<details><summary>Подсказка</summary>

`InsertOptions { BatchSize = 500, UseSchemaCache = true }`. См. [`InsertOptions`](advanced.ru.md#пакетная-вставка-insertoptions).

</details>

<details><summary>Решение</summary>

```csharp
var start = new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc);
string[] cityNames = ["Oslo", "Riga", "Bern"];
var generated = Enumerable.Range(0, 2000).Select(i => new object[] { start, cityNames[i % 3], (uint)(i % 7) });

var options = new InsertOptions { BatchSize = 500, UseSchemaCache = true };
long inserted = await client.InsertBinaryAsync("orders", ["ts", "city", "qty"], generated, options);
Console.WriteLine($"{inserted} {await client.ExecuteScalarAsync("SELECT count() FROM orders")}");
```

```text
2000 2003
```

</details>

## 4. Чтение в объекты

Опишите класс `CityTotal` и прочитайте в него сумму `qty` по городам через `QueryAsync<T>`. Выведите города в порядке убывания суммы.

<details><summary>Подсказка</summary>

`RegisterPocoType<CityTotal>()` и `[ClickHouseColumn(Name = "...")]` для имён в нижнем регистре. См. [POCO](advanced.ru.md#poco-вставка-и-чтение-объектов).

</details>

<details><summary>Решение</summary>

```csharp
public class CityTotal
{
    [ClickHouseColumn(Name = "city")] public string City { get; set; } = "";
    [ClickHouseColumn(Name = "total")] public ulong Total { get; set; }
}
```

```csharp
client.RegisterPocoType<CityTotal>();
await foreach (var t in client.QueryAsync<CityTotal>(
    "SELECT city, sum(qty) AS total FROM orders GROUP BY city ORDER BY total DESC"))
    Console.WriteLine($"{t.City} {t.Total}");
```

```text
Oslo 2005
Riga 2001
Bern 1997
```

</details>

## 5. Время без сюрпризов

Вставьте заказ со временем `2026-12-03 08:30` UTC так, чтобы результат не зависел от часового пояса машины, и прочитайте его как `DateTimeOffset`. Убедитесь, что прочитанное значение равно записанному.

<details><summary>Подсказка</summary>

`DateTimeOffset` с нулевым смещением при вставке и `GetDateTimeOffset(i)` при чтении. См. [подвох с `DateTimeKind`](expert.ru.md#1-datetimekind-решает-как-трактуется-время).

</details>

<details><summary>Решение</summary>

```csharp
var moment = new DateTimeOffset(2026, 12, 3, 8, 30, 0, TimeSpan.Zero);
await client.InsertBinaryAsync("orders", ["ts", "city", "qty"], new[] { new object[] { moment, "Oslo", 1u } });
using (var r = await client.ExecuteReaderAsync("SELECT max(ts) FROM orders"))
{
    r.Read();
    var read = r.GetDateTimeOffset(0);
    Console.WriteLine($"{read:yyyy-MM-dd HH:mm zzz} {read == moment}");
}
```

```text
2026-12-03 08:30 +00:00 True
```

</details>
