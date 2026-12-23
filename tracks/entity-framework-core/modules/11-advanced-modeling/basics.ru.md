---
title: "Продвинутое моделирование: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, value-converters, shadow-properties, value-object]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Продвинутое моделирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Основы моделирования](../02-modeling-basics/basics.ru.md), [05 · Связи](../05-relationships/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 02](../02-modeling-basics/basics.ru.md) модель описывалась просто: класс — таблица, свойство — столбец. Реальные модели богаче. Адрес из улицы и города хочется хранить как один объект, но не отдельной таблицей. Электронная почта в коде должна быть типом `Email`, а в базе — обычной строкой. Время последнего входа нужно хранить в таблице, но не засорять им класс. Этот модуль показывает три инструмента для таких случаев: владеемые типы, конвертеры значений и теневые свойства.

Модуль отвечает на вопросы:

1. **Как хранить объект-значение** (адрес) в таблице владельца.
2. **Как преобразовывать тип при записи и чтении** (конвертер значений).
3. **Как хранить столбец без свойства** в классе (теневое свойство).
4. **Как фильтровать** по таким данным в запросах.

После модуля можно описывать в модели составные значения, свои типы-обёртки и служебные поля. Следующий шаг — [сырой SQL](../12-raw-sql/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) с пакетом `Microsoft.EntityFrameworkCore.Sqlite`. Положите рядом с `Program.cs` файлы `Mem.cs` и `Ex02_Owned.cs` ([code/Examples/](code/Examples/)); тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Помощник `Mem` создаёт контекст над базой SQLite в памяти и умеет показать столбцы таблицы (`Columns`), чтобы результаты моделирования были видны в схеме:

```csharp
// Helper: a context over a private in-memory SQLite database that lives as long as the helper.
// Module: entity-framework-core/11-advanced-modeling
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public sealed class Mem<TContext> : IDisposable where TContext : DbContext
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");
    readonly Func<DbContextOptions<TContext>, TContext> _factory;

    public Mem(Func<DbContextOptions<TContext>, TContext> factory)
    {
        _factory = factory;
        _connection.Open();
        using TContext context = Create();
        context.Database.EnsureCreated();
    }

    public TContext Create(Action<string>? log = null)
    {
        var builder = new DbContextOptionsBuilder<TContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return _factory(builder.Options);
    }

    // The columns of a table, in order.
    public string[] Columns(string table)
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>($"SELECT name AS \"Value\" FROM pragma_table_info('{table}') ORDER BY cid").ToArray();
    }

    public string[] Tables()
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name").ToArray();
    }

    public void Dispose() => _connection.Dispose();
}
```

## Владеемые типы

Аналогия: визитка внутри анкеты. Адрес не живёт сам по себе: у него нет собственного номера, он существует только как часть клиента. В модели такой объект называется **объектом-значением** (value object): два адреса с одинаковыми улицей и городом — одно и то же. В EF Core его описывают как **владеемый тип** (owned type): он не имеет ключа и по умолчанию хранится в столбцах таблицы владельца.

```mermaid
flowchart LR
    subgraph Client["Класс Client"]
        N["Name"]
        H["Home: Address<br/>(Street, City)"]
    end
    subgraph T["Таблица Clients"]
        C1["Name"]
        C2["Home_Street"]
        C3["Home_City"]
    end
    N --> C1
    H --> C2
    H --> C3
```

Файл `Ex02_Owned.cs` содержит модель и все примеры модуля:

```csharp
// Example: owned types, value conversions and shadow properties.
// Module: entity-framework-core/11-advanced-modeling (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public record Address(string Street, string City);

public record Email(string Value);

public enum Tier { Basic, Gold }

public class Client
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public Address? Home { get; set; }

    public Email? Contact { get; set; }

    public Tier Tier { get; set; }
}

public class ClientContext(DbContextOptions<ClientContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(b =>
        {
            b.OwnsOne(c => c.Home);
            b.Property(c => c.Contact).HasConversion(e => e!.Value, s => new Email(s));
            b.Property(c => c.Tier).HasConversion<string>();
            b.Property<DateTime>("LastSeen");
        });
    }
}

public static class OwnedExamples
{
    public static Mem<ClientContext> Db() => new(o => new ClientContext(o));

    // The owned type shares the table of its owner; columns are prefixed with the navigation name.
    public static string[] OwnedColumns()
    {
        using var db = Db();
        return db.Columns("Clients");
    }

    // The value object is stored as plain text and the enum as its name.
    public static (string contact, string tier) ConvertedValues()
    {
        using var db = Db();
        using ClientContext context = db.Create();
        context.Clients.Add(new Client { Name = "Ada", Contact = new Email("ada@example.com"), Tier = Tier.Gold, Home = new Address("1 Main", "London") });
        context.SaveChanges();
        string contact = context.Database.SqlQueryRaw<string>("SELECT Contact AS \"Value\" FROM Clients").Single();
        string tier = context.Database.SqlQueryRaw<string>("SELECT Tier AS \"Value\" FROM Clients").Single();
        return (contact, tier);
    }

    // An owned type is loaded together with its owner; no Include is needed.
    public static string? OwnedIsAlwaysLoaded()
    {
        using var db = Db();
        using (ClientContext seed = db.Create())
        {
            seed.Clients.Add(new Client { Name = "Ada", Home = new Address("1 Main", "London") });
            seed.SaveChanges();
        }

        using ClientContext context = db.Create();
        return context.Clients.Single().Home?.City;
    }

    // Queries can filter on owned properties and converted values.
    public static string[] FilterOnOwnedAndConverted()
    {
        using var db = Db();
        using ClientContext context = db.Create();
        context.Clients.AddRange(
            new Client { Name = "Ada", Tier = Tier.Gold, Home = new Address("1 Main", "London") },
            new Client { Name = "Linus", Tier = Tier.Basic, Home = new Address("2 Side", "Helsinki") });
        context.SaveChanges();
        return context.Clients.Where(c => c.Home!.City == "London" && c.Tier == Tier.Gold).Select(c => c.Name).ToArray();
    }

    // A shadow property has a column but no CLR property; it is read and written through EF.Property/Entry.
    public static (DateTime stored, string[] clrProperties) ShadowProperty()
    {
        using var db = Db();
        using ClientContext context = db.Create();
        var client = new Client { Name = "Ada" };
        context.Clients.Add(client);
        var stamp = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc);
        context.Entry(client).Property("LastSeen").CurrentValue = stamp;
        context.SaveChanges();
        DateTime stored = context.Clients.Select(c => EF.Property<DateTime>(c, "LastSeen")).Single();
        string[] clr = typeof(Client).GetProperties().Select(p => p.Name).Order().ToArray();
        return (stored, clr);
    }
}
```

Часть `Program.cs`:

```csharp
using Examples;

Console.WriteLine(string.Join(", ", OwnedExamples.OwnedColumns()));
Console.WriteLine(OwnedExamples.OwnedIsAlwaysLoaded());
Console.WriteLine(string.Join(", ", OwnedExamples.FilterOnOwnedAndConverted()));
```

```text
Id, Name, Home_Street, Home_City, Contact, Tier, LastSeen
London
Ada
```

Разбор:

- Столбцы таблицы `Clients`: `Id`, `Name`, а свойства адреса `Street` и `City` получили имена `Home_Street` и `Home_City` — префикс по имени навигации `Home`. Отдельной таблицы нет. Остальные столбцы (`Contact`, `Tier`, `LastSeen`) разобраны ниже.
- `London`: владеемый объект всегда загружается вместе с владельцем, `Include` не нужен: он часть строки.
- `Ada`: свойства владеемого типа доступны в запросе как обычные, `Where(c => c.Home!.City == "London")` превращается в условие по столбцу `Home_City`. Знак `!` нужен, потому что `Home` может быть `null` (адрес не задан), и компилятору надо сообщить, что в запросе это допустимо.

Запись `public record Address(...)` описывает неизменяемый объект-значение: `record` сравнивается по содержимому, что хорошо подходит для такого типа. Владеемый тип обязан принадлежать ровно одному владельцу: один и тот же объект `Address` нельзя подставить двум клиентам. Если владеемому типу всё же нужна своя таблица (например, коллекция адресов), этот вариант и хранение в JSON-столбце разобраны в [экспертной теории](expert.ru.md).

## Конвертеры значений

Типы в коде и в базе не всегда совпадают. В коде почта — `Email` (тип-обёртка, чтобы строка не путалась с другими строками), а в базе — `TEXT`. Перечисление `Tier` в коде хранится числом, но в базе удобнее читать имя. **Конвертер значений** (value converter) — пара функций «в базу» и «из базы», которую EF Core применяет при записи, чтении и в запросах.

```csharp
b.Property(c => c.Contact).HasConversion(e => e!.Value, s => new Email(s));
b.Property(c => c.Tier).HasConversion<string>();
```

Первая строка задаёт функции явно: `Email → string` и обратно. Вторая использует встроенный конвертер `enum → string`. Проверка, что записано в базе, делается сырым SQL (подробнее — в [модуле 12](../12-raw-sql/basics.ru.md)):

```csharp
Console.WriteLine(OwnedExamples.ConvertedValues());
```

```text
(ada@example.com, Gold)
```

В столбце `Contact` лежит строка `ada@example.com`, в `Tier` — слово `Gold`, а не число `1`. Фильтровать можно по исходному типу: `c.Tier == Tier.Gold` EF Core переводит в сравнение со строкой: запрос из `FilterOnOwnedAndConverted` превращается в

```text
SELECT "c"."Id", "c"."Contact", "c"."LastSeen", "c"."Name", "c"."Tier", "c"."Home_City", "c"."Home_Street"
FROM "Clients" AS "c"
WHERE "c"."Home_City" = 'London' AND "c"."Tier" = 'Gold'
```

Встроенные конвертеры покрывают типичные случаи: `enum` ↔ строка, `bool` ↔ число, `Guid` ↔ строка, `DateTime` ↔ число. Свои конвертеры пишут для типов-обёрток (идентификатор, адрес почты, деньги). Если значение в базе `null`, а тип-обёртка не допускает его, конвертер надо писать с учётом `null`; здесь `e!.Value` допустимо, потому что EF Core не передаёт `null` в конвертер.

## Теневые свойства

Иногда в таблице нужен столбец, а в классе свойства быть не должно: время последнего изменения, пользователь, версия строки. Такой столбец описывается как **теневое свойство** (shadow property): оно известно EF Core, но не объявлено в классе.

```csharp
b.Property<DateTime>("LastSeen");
```

Чтение и запись идут через трекер, а в запросах — через `EF.Property`:

```csharp
var (stored, clrProperties) = OwnedExamples.ShadowProperty();
Console.WriteLine($"{stored:O} [{string.Join(", ", clrProperties)}]");
```

```text
2026-05-01T00:00:00.0000000 [Contact, Home, Id, Name, Tier]
```

Значение `LastSeen` записано и прочитано, хотя среди свойств класса `Client` его нет (список в скобках: `Contact`, `Home`, `Id`, `Name`, `Tier`). Столбец `LastSeen` виден и в схеме (первый вывод). Код присваивает значение через `context.Entry(client).Property("LastSeen").CurrentValue`, а выбирает через `EF.Property<DateTime>(c, "LastSeen")`: так запрос остаётся запросом к базе, а не к классу. Теневыми часто делают внешние ключи, когда класс не должен их показывать (см. [модуль 05](../05-relationships/basics.ru.md)), и служебные поля аудита ([модуль 16](../16-interceptors-and-auditing/basics.ru.md)).

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Адрес, период, деньги (сумма и валюта) | владеемый тип |
| Строго типизированный идентификатор или почта | конвертер значений |
| Перечисление должно читаться в базе | `HasConversion<string>()` |
| Служебное поле (кто и когда изменил), не нужное коду | теневое свойство |
| Объект с собственным жизненным циклом, на который ссылаются | обычная сущность со связью |
| Данные произвольной формы | столбец JSON (см. [экспертную теорию](expert.ru.md)) |

| Критерий | Владеемый тип | Обычная сущность | Конвертер |
|---|---|---|---|
| Свой ключ | нет | да | не нужен |
| Своя таблица | нет (по умолчанию) | да | нет |
| Может быть общим для нескольких владельцев | нет | да | да (значение) |
| Запрос по свойствам | да | да | да, по исходному типу |
| Подходит для | объекта-значения | сущности предметной области | замены типа в столбце |

В других технологиях аналогами владеемых типов служат embedded-документы в MongoDB и составные типы PostgreSQL; конвертеры значений — это то же, что `TypeHandler` в Dapper и `AttributeConverter` в JPA.

## Попробуйте сами

<details>
<summary>1. Какие столбцы получит таблица <code>Clients</code>, если убрать <code>b.OwnsOne(c =&gt; c.Home)</code>?</summary>

Модель не построится: при первом обращении к контексту EF Core бросит `InvalidOperationException` («The entity type 'Address' requires a primary key to be defined»). Свойство `Home` со сложным типом он считает связью с сущностью, а у сущности должен быть ключ. Решения: вернуть `OwnsOne`, сделать `Address` настоящей сущностью с ключом или пометить свойство `[NotMapped]`, и тогда оно не попадёт в схему.

</details>

<details>
<summary>2. Что запишется в столбец <code>Tier</code>, если убрать <code>HasConversion&lt;string&gt;()</code>?</summary>

Число: `Tier.Gold` имеет значение `1`, и в `Tier` попадёт `1` (тип столбца — целое). Чтение старых данных после смены конвертера сломается: строка `'Gold'` не превращается в число, поэтому менять способ хранения перечисления нужно миграцией данных.

</details>

<details>
<summary>3. Как прочитать теневое свойство у уже загруженного объекта?</summary>

Через трекер: `context.Entry(client).Property("LastSeen").CurrentValue`. В запросе — `EF.Property<DateTime>(c, "LastSeen")`. Обычное обращение `client.LastSeen` не скомпилируется: в классе такого члена нет.

</details>

## Типичные ошибки новичков

- ❌ Делать отдельную сущность и таблицу для адреса «на всякий случай» → ✅ если у объекта нет собственной идентичности, это владеемый тип.
- ❌ Один и тот же экземпляр владеемого типа назначить двум владельцам → ✅ создавайте по экземпляру на владельца.
- ❌ Конвертер, не учитывающий `null` → ✅ проверьте, допускает ли свойство `null`.
- ❌ Фильтровать по теневому свойству как по члену класса → ✅ `EF.Property<T>(entity, "Name")`.
- ❌ Менять способ хранения (число → строка) без миграции данных → ✅ готовьте миграцию, преобразующую уже записанные значения.
- ❌ Конвертировать то, что можно хранить как есть → ✅ конвертер усложняет запросы; берите его, когда тип действительно отличается.

## Итоги

- Владеемый тип хранит объект-значение в столбцах таблицы владельца и загружается вместе с ним.
- Конвертер значений превращает тип при записи и чтении; запросы по исходному типу работают.
- Теневое свойство — столбец без свойства в классе; доступ через `Entry(...).Property(...)` и `EF.Property`.
- Выбор между владеемым типом и сущностью — вопрос идентичности: нужен ли у объекта свой ключ и жизненный цикл.

**Дальше:** все запросы до сих пор строил EF Core. Когда его возможностей мало или нужен готовый SQL, помогает [сырой SQL](../12-raw-sql/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — наследование (TPH, TPT, TPC); [экспертная](expert.ru.md) — фильтры запросов, JSON-столбцы
- До этого: [10 · Транзакции](../10-transactions/basics.ru.md)
- Следующий модуль: [12 · Сырой SQL](../12-raw-sql/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [Основы моделирования](../02-modeling-basics/basics.ru.md)

## Источники

- [Owned Entity Types](https://learn.microsoft.com/en-us/ef/core/modeling/owned-entities)
- [Value Conversions](https://learn.microsoft.com/en-us/ef/core/modeling/value-conversions)
- [Shadow and Indexer Properties](https://learn.microsoft.com/en-us/ef/core/modeling/shadow-properties)
