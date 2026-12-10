---
title: "ClickHouse.Driver: экспертный уровень"
lang: ru
track: clickhouse
kind: library
doc: expert
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp, dotnet, http-interface, time-zones]
versions: "ClickHouse 26.8; ClickHouse.Driver 1.7.0; .NET 11"
status: draft
updated: 2026-12-10
---

# ClickHouse.Driver: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория; [02 · Типы данных и схема](../../modules/02-data-types-and-schema/overview.ru.md); [C#: дата и время](../../../csharp/modules/09a-date-and-time/overview.ru.md) · **Время:** ~2 ч

Все выводы получены на ClickHouse 26.8.54.12 и ClickHouse.Driver 1.7.0 на .NET 11; часовой пояс сервера — UTC, машины клиента — UTC+4.

```csharp
using System.Globalization;
using ClickHouse.Driver;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

using var admin = new ClickHouseClient("Host=127.0.0.1");
await admin.ExecuteNonQueryAsync("DROP DATABASE IF EXISTS cc_net_exp");
await admin.ExecuteNonQueryAsync("CREATE DATABASE cc_net_exp");
using var client = new ClickHouseClient("Host=127.0.0.1;Database=cc_net_exp");
```

## Справочник

### Строка подключения и `ClickHouseClientSettings`

| Ключ / свойство | По умолчанию | Назначение |
|---|---|---|
| `Host`, `Port` | `localhost`, `8123` (`8443` для https) | адрес HTTP-интерфейса |
| `Protocol` | `http` | `http` или `https` |
| `Username`, `Password`, `Database` | `default`, `""`, `""` | учётные данные и база по умолчанию |
| `Path` | — | путь за обратным прокси (`/clickhouse`) |
| `Timeout` | 2 мин | тайм-аут запроса (в строке — секунды) |
| `Compression` (`UseCompression`) | `true` | сжатие ответов |
| `UseSession`, `SessionId` | `false`, — | серверная сессия; без `SessionId` генерируется GUID |
| `UseCustomDecimals` | `true` | `Decimal` читается как `ClickHouseDecimal` |
| `ReadStringsAsByteArrays` | `false` | `String` как `byte[]` |
| `UseFormDataParameters` | `false` | параметры в теле запроса, а не в URL |
| `Roles` | — | роли ClickHouse через запятую |
| `set_<настройка>` | — | любая настройка сервера для всех запросов |

Только в объекте настроек: `HttpClient`, `HttpClientFactory` и `HttpClientName`, `LoggerFactory`, `SkipServerCertificateValidation` (не для продакшена), `ApplicationInfo` (дописывается в `User-Agent`).

### Методы `ClickHouseClient`

| Метод | Возвращает | Когда |
|---|---|---|
| `ExecuteNonQueryAsync` | `int` | DDL, команды |
| `ExecuteScalarAsync` | `object` | одно значение |
| `ExecuteReaderAsync` | `ClickHouseDataReader` | построчное чтение |
| `QueryAsync<T>` | `IAsyncEnumerable<T>` | чтение в POCO потоком |
| `InsertBinaryAsync`, `InsertBinaryAsync<T>` | `long` — строк вставлено | пакетная вставка `RowBinary` |
| `ExecuteRawResultAsync` | `ClickHouseRawResult` | ответ в любом формате без разбора |
| `InsertRawStreamAsync` | `HttpResponseMessage` | вставка готового CSV/Parquet/JSON потока |
| `PingAsync` | `bool` | проверка доступности |
| `RegisterPocoType<T>`, `RegisterBinaryInsertType<T>` | — | регистрация POCO для чтения и вставки |
| `CreateConnection` | `ClickHouseConnection` | соединение ADO.NET поверх клиента |

### `InsertOptions`

| Свойство | По умолчанию | Назначение |
|---|---|---|
| `BatchSize` | 100 000 | строк в одном запросе |
| `MaxDegreeOfParallelism` | 1 | параллельные пакеты |
| `Format` | `RowBinary` | или `RowBinaryWithDefaults` — с `DEFAULT` для пропущенных значений |
| `Compressor` | zstd, уровень 3 | сжатие тела; `null` — без сжатия |
| `ColumnTypes` | — | типы колонок явно, без пробного запроса |
| `UseSchemaCache` | `false` | кеш схемы таблицы в клиенте |

### Типы

```csharp
using (var r = await client.ExecuteReaderAsync(
    "SELECT [1, NULL] AS a, map('k', 1) AS m, (1, 'x') AS t, toUUID('00000000-0000-0000-0000-000000000001') AS u, " +
    "toIPv4('10.0.0.1') AS ip, toInt128(5) AS big, 'a'::Enum8('a' = 1) AS e, CAST(NULL, 'Nullable(String)') AS n"))
{
    r.Read();
    for (int i = 0; i < r.FieldCount; i++)
        Console.WriteLine($"{r.GetName(i)} {r.GetDataTypeName(i)} -> {r.GetValue(i).GetType().Name}");
}
```

```text
a Array(Nullable(UInt8)) -> Nullable`1[]
m Map(String, UInt8) -> Dictionary`2
t Tuple(UInt8,String) -> Tuple`2
u UUID -> Guid
ip IPv4 -> IPAddress
big Int128 -> BigInteger
e Enum8('a' = 1) -> String
n Nullable(String) -> DBNull
```

## Внутреннее устройство

### HTTP и `RowBinary`

Каждый вызов — HTTP-запрос. SQL идёт в теле, настройки и параметры — в URL (`max_threads=1`, `param_user=1`), сессия — параметром `session_id`. Результаты драйвер запрашивает в `RowBinaryWithNamesAndTypes` и разбирает построчно по типам из заголовка ответа. Вставка — `INSERT ... FORMAT RowBinary` с телом, которое драйвер кодирует сам и сжимает zstd. Соединения берутся из пула `HttpClient`, поэтому синглтон клиента переиспользует TCP- и TLS-соединения.

### Пробный запрос схемы при вставке

Чтобы закодировать `RowBinary`, нужны точные типы колонок. Перед вставкой драйвер выполняет `SELECT <колонки> FROM <таблица> WHERE 1=0` и берёт типы из ответа; `UseSchemaCache` или `ColumnTypes` убирают этот запрос. Поэтому несовпадение значения и типа обнаруживается на клиенте, до отправки, а опечатка в имени колонки — ошибкой сервера на пробном запросе.

### Параметры

Сервер подставляет `{имя:Тип}` сам, значения уходят в URL как `param_имя`. Плейсхолдеры `@имя` (их порождают Dapper и ORM) драйвер переписывает в `{имя:Тип}`, выводя тип из значения .NET. Тип `Identifier` подставляет имя таблицы или колонки безопасно:

```csharp
await client.ExecuteNonQueryAsync("CREATE TABLE t (n UInt8, ts DateTime, oslo DateTime('Europe/Oslo')) ENGINE = Memory");
await client.ExecuteNonQueryAsync("INSERT INTO t (n) VALUES (1), (2), (3)");
var ps = new ClickHouseParameterCollection();
ps.AddParameter("n", 2);
ps.AddParameter("tbl", "t");
Console.WriteLine(await client.ExecuteScalarAsync("SELECT count() FROM {tbl:Identifier} WHERE n >= @n", ps));
await client.ExecuteNonQueryAsync("TRUNCATE TABLE t");
```

```text
2
```

Длинные списки в параметрах раздувают URL; для них включают `UseFormDataParameters=true` или передают значения через временную таблицу.

## Подвохи

### 1. `DateTimeKind` решает, как трактуется время

```csharp
var unspecified = new DateTime(2026, 12, 1, 10, 0, 0);
var local = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Local);
var utc = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
await client.InsertBinaryAsync("t", ["n", "ts", "oslo"], new[]
{
    new object[] { (byte)1, unspecified, unspecified },
    new object[] { (byte)2, local, local },
    new object[] { (byte)3, utc, utc },
});
using (var r = await client.ExecuteReaderAsync("SELECT n, toString(ts), toString(oslo), ts FROM t ORDER BY n"))
    while (r.Read())
        Console.WriteLine($"{r.GetValue(0)} {r.GetString(1)} | {r.GetString(2)} | {r.GetDateTime(3).Kind}");
```

```text
1 2026-12-01 10:00:00 | 2026-12-01 10:00:00 | Unspecified
2 2026-12-01 06:00:00 | 2026-12-01 07:00:00 | Unspecified
3 2026-12-01 10:00:00 | 2026-12-01 11:00:00 | Unspecified
```

**Почему:** `Utc` и `Local` — это момент времени, и драйвер сохраняет его: 10:00 по местному времени машины (UTC+4) — это 06:00 UTC и 07:00 в Осло. `Unspecified` — «время на часах» в поясе колонки: в колонке `oslo` 10:00 стали 10:00 по Осло, то есть другим моментом, чем в колонке `ts`. При чтении `DateTime` приходит с `Kind = Unspecified` — это время в поясе колонки; `GetDateTimeOffset(i)` возвращает его со смещением. Правило: пишите `DateTimeKind.Utc` или `DateTimeOffset`, храните в UTC.

### 2. `Decimal` читается как `ClickHouseDecimal`

```csharp
var d = await client.ExecuteScalarAsync("SELECT toDecimal64('19.99', 2)");
Console.WriteLine($"{d!.GetType().Name} {d}");
using var plain = new ClickHouseClient("Host=127.0.0.1;UseCustomDecimals=false");
var p = await plain.ExecuteScalarAsync("SELECT toDecimal64('19.99', 2)");
Console.WriteLine($"{p!.GetType().Name} {p}");
```

```text
ClickHouseDecimal 19.99
Decimal 19.99
```

**Почему:** у ClickHouse `Decimal` бывает до 76 знаков, а у .NET `decimal` — 28–29. По умолчанию драйвер отдаёт свой `ClickHouseDecimal`, и `(decimal)reader.GetValue(i)` падает с `InvalidCastException`. Используйте `reader.GetDecimal(i)` или `UseCustomDecimals=false`, если точность укладывается в `decimal`.

### 3. Значение не того типа — ошибка на клиенте

```csharp
try
{
    await client.InsertBinaryAsync("t", ["n"], new[] { new object[] { (byte)4 }, new object[] { "abc" } });
}
catch (ClickHouse.Driver.Copy.ClickHouseBulkCopySerializationException e)
{
    Console.WriteLine($"row {e.RowIndex}: {e.Message}");
}
```

```text
row 1: Error when serializing data
```

**Почему:** драйвер кодирует `RowBinary` по типам из пробного запроса и не может превратить `"abc"` в `UInt8`. Исключение указывает строку (`RowIndex`) и её значения (`Row`); причина — во `InnerException`.

### 4. Регистр имён в POCO

`QueryAsync<T>` и `InsertBinaryAsync<T>` сопоставляют свойства с колонками с учётом регистра. Свойство `City` без атрибута при вставке превращается в пробный запрос `SELECT City ...`, и сервер отвечает `UNKNOWN_IDENTIFIER` (код 47). Решение — `[ClickHouseColumn(Name = "city")]` ([продвинутая теория](advanced.ru.md#poco-вставка-и-чтение-объектов)).

### 5. Сессия и параллельность

Клиент с `UseSession=true` сериализует работу на сервере: второй одновременный запрос получает `SESSION_IS_LOCKED` (код 373), а параллельная вставка (`MaxDegreeOfParallelism > 1`) с сессией несовместима. Сессия на сервере живёт 60 секунд простоя.

## Компромиссы и альтернативы

| Клиент | Протокол | Когда |
|---|---|---|
| `ClickHouseClient` (HTTP) | HTTP + `RowBinary` | по умолчанию: стабилен, ADO.NET, Dapper, linq2db, EF Core |
| `ClickHouseTcpClient` | родной TCP (9000) | экспериментальный; быстрее (до ~2× на чтении), колоночные блоки, прогресс выполнения |
| `Octonica.ClickHouseClient` | родной TCP | сторонний ADO.NET-провайдер по родному протоколу |
| `ClickHouse.Ado` | родной TCP | сторонний, старый |
| [clickhouse-connect](../clickhouse-connect/overview.ru.md) | HTTP + `Native` | то же для Python |

## Вопросы с собеседований

<details><summary>1. По какому протоколу работает ClickHouseClient?</summary>

HTTP (8123/8443); данные вставки — `RowBinary`, результаты — `RowBinaryWithNamesAndTypes`. Родной TCP — отдельный экспериментальный `ClickHouseTcpClient`.

</details>

<details><summary>2. Можно ли создавать ClickHouseClient на каждый запрос?</summary>

Нельзя: у каждого экземпляра свой пул HTTP-соединений, это лишние TCP- и TLS-рукопожатия и риск исчерпать сокеты. Клиент потокобезопасен — нужен синглтон.

</details>

<details><summary>3. Как передать значение в запрос безопасно?</summary>

Серверный параметр `{имя:Тип}` и `AddParameter`; значение уходит отдельно от SQL. Плейсхолдеры `@имя` драйвер переписывает в такие же параметры.

</details>

<details><summary>4. Ловушка: вставили 10:00, в таблице 06:00. Почему?</summary>

`DateTime` был с `Kind = Local` на машине в UTC+4 — драйвер сохранил момент времени, то есть 06:00 UTC. Передавайте `DateTimeKind.Utc` или `DateTimeOffset`.

</details>

<details><summary>5. Почему `(decimal)reader.GetValue(i)` падает?</summary>

По умолчанию `Decimal` читается как `ClickHouseDecimal` (`UseCustomDecimals=true`). Нужен `GetDecimal(i)` или `UseCustomDecimals=false`.

</details>

<details><summary>6. Что делает драйвер перед `InsertBinaryAsync`?</summary>

Пробный запрос `SELECT ... WHERE 1=0`, чтобы узнать типы колонок. `UseSchemaCache` или `ColumnTypes` убирают его.

</details>

<details><summary>7. Как ускорить большую загрузку?</summary>

Крупные пакеты (`BatchSize` по умолчанию 100 000), `MaxDegreeOfParallelism > 1` без сессии, кеш схемы, Server GC в консольных сервисах вставки; либо `InsertRawStreamAsync` с готовым файлом.

</details>

<details><summary>8. Почему временная таблица «пропала» после создания?</summary>

Сессии по умолчанию выключены, каждый запрос живёт отдельно. Нужен клиент с `UseSession=true`.

</details>

<details><summary>9. Чем `QueryAsync<T>` лучше ручного чтения через ридер?</summary>

Он читает поток и заполняет объекты без упаковки значений в `object`, отдавая `IAsyncEnumerable<T>`.

</details>

<details><summary>10. Как подключить драйвер к Dapper?</summary>

Через ADO.NET: `ClickHouseDataSource` → соединение → методы Dapper. Параметры `@имя` драйвер переписывает в `{имя:Тип}`.

</details>

<details><summary>11. Когда выбрать TCP-клиент?</summary>

Когда важна скорость чтения и записи, нужны колоночные блоки или прогресс выполнения и можно мириться с экспериментальным API. Для ADO.NET, ORM, форматов CSV/Parquet и Bearer-аутентификации — HTTP-клиент.

</details>

<details><summary>12. Что вернёт `GetValue` для `NULL`?</summary>

`DBNull.Value`; проверяйте `IsDBNull(i)` перед типизированными методами.

</details>

## Шпаргалка

```text
client    new ClickHouseClient("Host=..;Port=8123;Username=..;Password=..;Database=..")   // singleton
read      ExecuteScalarAsync | ExecuteReaderAsync (using) | QueryAsync<T> after RegisterPocoType<T>()
write     InsertBinaryAsync(table, columns, rows, new InsertOptions { BatchSize, UseSchemaCache })
params    "WHERE id = {id:UInt32}" + ps.AddParameter("id", 7u)
settings  "set_max_threads=2" in the connection string | new QueryOptions { CustomSettings = .. }
session   UseSession=true for temp tables; never share it between parallel calls
time      DateTimeKind.Utc or DateTimeOffset; reads come back as Kind=Unspecified (column time zone)
decimal   reader.GetDecimal(i) or UseCustomDecimals=false
ado.net   ClickHouseDataSource (singleton) -> OpenConnection -> Dapper
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [02 · Типы данных и схема](../../modules/02-data-types-and-schema/overview.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md).
- Другие треки: [C#: дата и время](../../../csharp/modules/09a-date-and-time/overview.ru.md); [Dapper](../../../csharp/libraries/dapper/overview.ru.md).

## Источники

- [C# client overview](https://clickhouse.com/docs/integrations/language-clients/csharp/overview)
- [C# HTTP client](https://clickhouse.com/docs/integrations/language-clients/csharp/http)
- [clickhouse-cs on GitHub](https://github.com/ClickHouse/clickhouse-cs)
- [HTTP interface](https://clickhouse.com/docs/interfaces/http)
