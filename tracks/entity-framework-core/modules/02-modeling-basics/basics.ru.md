---
title: "Основы моделирования: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 02-modeling-basics
part: 1
tags: [ef-core, modeling, conventions, fluent-api, data-annotations, keys]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Основы моделирования: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · ORM и DbContext](../01-orm-and-dbcontext/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-orm-and-dbcontext/basics.ru.md) EF Core создал таблицу `Customers` из класса `Customer`, и столбцы, ключ и обязательность появились сами. Это работа **модели** (model): описания того, какие таблицы, столбцы, ключи и связи соответствуют классам. Если модель описана неточно, ошибки всплывают поздно: столбец оказывается `NULL` вместо `NOT NULL`, строка получает неограниченную длину, нужный индекс не создан, а исправлять это приходится миграцией на живой базе.

Модуль отвечает на вопросы:

1. **Что EF Core выводит сам** из обычного класса (соглашения).
2. **Как изменить поведение** атрибутами на классе или методами Fluent API.
3. **Что главнее**, если настройки противоречат друг другу.
4. **Как проверить результат**, не открывая базу.

После модуля можно описать сущность так, чтобы схема совпала с замыслом, и проверить это по сгенерированному скрипту. Следующий шаг — [запросы LINQ](../03-querying-with-linq/basics.ru.md): как читать данные из этих таблиц.

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) (`dotnet new console` и пакет `Microsoft.EntityFrameworkCore.Sqlite`). Файлы `Ex01_Conventions.cs`, `Ex03_DataAnnotations.cs` и `Ex02_FluentApi.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Помощник `ModelingHelpers.Open()` (открывает базу SQLite в памяти) определён в конце `Ex01_Conventions.cs`. `Program.cs` собирается по частям. Во всех примерах нужно, чтобы в проекте был включён `<Nullable>enable</Nullable>` (так по умолчанию в шаблоне консольного проекта).

## Соглашения: модель без настройки

Аналогия: бланк заявления с уже заполненными полями по умолчанию. Заполнять приходится только то, что отличается от типового. EF Core при построении модели применяет **соглашения** (conventions): набор правил вида «свойство с именем `Id` — ключ». Соглашения читают класс и выводят схему, а три способа настройки ниже перекрывают их по очереди:

```mermaid
flowchart LR
    A["Класс C#"] --> B["1. Соглашения<br/>(по умолчанию)"]
    B --> C["2. Атрибуты<br/>(на классе)"]
    C --> D["3. Fluent API<br/>(OnModelCreating)"]
    D --> E["Модель → схема"]
```

Файл `Ex01_Conventions.cs` содержит две сущности без единой настройки и контекст:

```csharp
// Example: what EF Core infers from a plain class without any configuration (conventions).
// Module: entity-framework-core/02-modeling-basics (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Product
{
    public int Id { get; set; }                  // primary key by convention: "Id" or "<Type>Id"

    public required string Name { get; set; }    // non-nullable reference type -> NOT NULL

    public string? Description { get; set; }     // nullable reference type -> NULL

    public decimal Price { get; set; }           // value type -> NOT NULL

    public int? StockLevel { get; set; }         // nullable value type -> NULL

    public DateTime CreatedUtc { get; set; }

    public bool IsActive { get; set; }

    public Category Category { get; set; } = null!;   // navigation, not a column

    public int CategoryId { get; set; }               // foreign key by convention: "<Navigation>Id"
}

public class Category
{
    public int CategoryId { get; set; }          // "<Type>Id" is also recognised as the key

    public required string Title { get; set; }

    public List<Product> Products { get; set; } = [];
}

public class ConventionsContext(DbContextOptions<ConventionsContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    // Category has no DbSet, but it is reachable from Product, so EF Core adds it to the model.
}

public static class Conventions
{
    public static string Script()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using ConventionsContext context = new(new DbContextOptionsBuilder<ConventionsContext>().UseSqlite(connection).Options);
        return context.Database.GenerateCreateScript();
    }

    // Tables in the model: Category was discovered through the navigation, its table is named after the class.
    public static List<string> TableNames()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using ConventionsContext context = new(new DbContextOptionsBuilder<ConventionsContext>().UseSqlite(connection).Options);
        return context.Model.GetEntityTypes().Select(e => e.GetTableName()!).Order().ToList();
    }
}

public static class ModelingHelpers
{
    public static SqliteConnection Open()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }
}
```

`Script()` печатает схему по модели (метод `GenerateCreateScript()` из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#какой-sql-уходит-в-базу)), `TableNames()` — имена таблиц в модели. Начало `Program.cs`:

```csharp
using Examples;

// 1. A class without any configuration.
Console.WriteLine(Conventions.Script());
Console.WriteLine("tables: " + string.Join(", ", Conventions.TableNames()));
```

```text
CREATE TABLE "Category" (
    "CategoryId" INTEGER NOT NULL CONSTRAINT "PK_Category" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL
);

CREATE TABLE "Products" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Products" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Description" TEXT NULL,
    "Price" TEXT NOT NULL,
    "StockLevel" INTEGER NULL,
    "CreatedUtc" TEXT NOT NULL,
    "IsActive" INTEGER NOT NULL,
    "CategoryId" INTEGER NOT NULL,
    CONSTRAINT "FK_Products_Category_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "Category" ("CategoryId") ON DELETE CASCADE
);

CREATE INDEX "IX_Products_CategoryId" ON "Products" ("CategoryId");

tables: Category, Products
```

Разбор:

- **Ключ.** Свойство `Id` (или `<Тип>Id`, как `CategoryId` в `Category`) становится первичным ключом; для `int` это автоинкремент (`PRIMARY KEY AUTOINCREMENT`).
- **Обязательность** берётся из типа: `string` без `?` и типы значений (`decimal`, `bool`, `DateTime`) дают `NOT NULL`, а `string?` и `int?` — `NULL` (`Description`, `StockLevel`). Для этого в проекте должен быть включён `<Nullable>enable</Nullable>`; без него все ссылочные типы считаются допускающими `null`.
- **Навигация + внешний ключ.** Свойство `Category` («навигация», ссылка на связанный объект) и `CategoryId` вместе дают внешний ключ `FK_Products_Category_CategoryId`. Обязательная связь по умолчанию удаляет зависимые строки вместе с главной (`ON DELETE CASCADE`): подробнее в [модуле 05](../05-relationships/basics.ru.md). Индекс по внешнему ключу `IX_Products_CategoryId` EF Core добавил сам.
- **Найденные сущности.** У `Category` нет своего `DbSet`, но она достижима из `Product`, поэтому попала в модель. Таблицы называются `Category` (по имени класса, потому что `DbSet` нет) и `Products` (по имени свойства `DbSet`), как показала последняя строка.
- **Типы SQLite.** `decimal` и `DateTime` записаны как `TEXT`: SQLite хранит их так, а в серверных базах будут `decimal(18,2)` и `datetime2`. Тип столбца зависит от провайдера.

## Атрибуты (data annotations)

Когда соглашения не подходят, настройку можно написать прямо на классе, **атрибутами** из пространств имён `System.ComponentModel.DataAnnotations` и `...Schema`. Файл `Ex03_DataAnnotations.cs`:

```csharp
// Example: the same kind of configuration with data annotations, and what wins when both are used.
// Module: entity-framework-core/02-modeling-basics (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

[Table("books")]
public class Book
{
    [Key]
    public int BookNumber { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Column("isbn13", TypeName = "TEXT"), StringLength(13, MinimumLength = 13)]
    public string? Isbn { get; set; }

    [Precision(10, 2)]
    public decimal Price { get; set; }

    [NotMapped]
    public string Label => $"{Title} ({Isbn})";
}

public class AnnotationsContext(DbContextOptions<AnnotationsContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
}

// The Fluent API overrides annotations: here the annotation says 200, the fluent call says 50.
public class OverrideContext(DbContextOptions<OverrideContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Book>().Property(b => b.Title).HasMaxLength(50);
}

public static class Annotations
{
    public static string Script()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using var context = new AnnotationsContext(new DbContextOptionsBuilder<AnnotationsContext>().UseSqlite(connection).Options);
        return context.Database.GenerateCreateScript();
    }

    public static (int? fromAnnotation, int? afterFluent) TitleMaxLength()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using var plain = new AnnotationsContext(new DbContextOptionsBuilder<AnnotationsContext>().UseSqlite(connection).Options);
        using var overridden = new OverrideContext(new DbContextOptionsBuilder<OverrideContext>().UseSqlite(connection).Options);
        int? Length(DbContext c) => c.Model.FindEntityType(typeof(Book))!.FindProperty(nameof(Book.Title))!.GetMaxLength();
        return (Length(plain), Length(overridden));
    }
}
```

Основные атрибуты: `[Key]` (ключ), `[Required]` (обязательное), `[MaxLength]` и `[StringLength]` (длина), `[Table]` и `[Column]` (имена таблицы и столбца), `[Precision]` (точность `decimal`), `[NotMapped]` (свойство не хранится). Продолжение `Program.cs`:

```csharp
// 2. Data annotations.
Console.WriteLine(Annotations.Script());
```

```text
CREATE TABLE "books" (
    "BookNumber" INTEGER NOT NULL CONSTRAINT "PK_books" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL,
    "isbn13" TEXT NULL,
    "Price" TEXT NOT NULL
);
```

Разбор. Таблица названа `books`, как указал `[Table]`; ключом стало `BookNumber`, хотя имя не `Id`, благодаря `[Key]`; столбец `isbn13` получил имя из `[Column]`; свойство `Label` помечено `[NotMapped]` и столбца не имеет. Длина (`MaxLength(200)`, `StringLength(13...)`) в схеме SQLite не видна: тип `TEXT` не имеет длины, но значение хранится в модели и на серверных базах попадает в тип столбца (`nvarchar(200)`, `varchar(200)`). Минус атрибутов — доменные классы зависят от пространств имён `System.ComponentModel.DataAnnotations`; кроме того, атрибуты умеют не всё (составные ключи, индексы, значения по умолчанию задают иначе).

## Fluent API

**Fluent API** — вызовы `ModelBuilder` в методе `OnModelCreating`. Он умеет всё, что умеют атрибуты, и больше: составные ключи, индексы, значения по умолчанию, точность, сложные связи. Чтобы метод не разрастался, настройку каждой сущности выносят в отдельный класс, реализующий `IEntityTypeConfiguration<T>`. Файл `Ex02_FluentApi.cs`:

```csharp
// Example: configuring the model with the Fluent API and IEntityTypeConfiguration<T>.
// Module: entity-framework-core/02-modeling-basics (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Examples;

public class Customer
{
    public int Id { get; set; }

    public required string FullName { get; set; }

    public required string Email { get; set; }

    public string? InternalNote { get; set; }

    public decimal CreditLimit { get; set; }

    public DateTime RegisteredUtc { get; set; }

    // Computed from other data: no column is needed.
    public string Display => $"{FullName} <{Email}>";
}

// One class per entity keeps OnModelCreating short and the configuration discoverable.
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.FullName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(254).HasColumnName("email_address");
        builder.HasIndex(c => c.Email).IsUnique();

        builder.Property(c => c.CreditLimit).HasPrecision(18, 2).HasDefaultValue(100m);
        builder.Property(c => c.RegisteredUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Ignore(c => c.InternalNote);
        builder.Ignore(c => c.Display);
    }
}

public class FluentContext(DbContextOptions<FluentContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        // Finds every IEntityTypeConfiguration<T> in the assembly; one call replaces N lines.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FluentContext).Assembly, c => c.Namespace == typeof(CustomerConfiguration).Namespace && c.Name == nameof(CustomerConfiguration));
}

public static class Fluent
{
    public static FluentContext Create(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<FluentContext>().UseSqlite(connection).Options);

    public static string Script()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using FluentContext context = Create(connection);
        return context.Database.GenerateCreateScript();
    }

    // A database default is applied only if the property still holds the CLR default (0 for decimal);
    // after SaveChanges EF Core reads the generated value back into the object.
    public static (decimal beforeSave, decimal afterSave, decimal afterReload) DefaultValueBehaviour()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using FluentContext context = Create(connection);
        context.Database.EnsureCreated();
        var customer = new Customer { FullName = "Ada Lovelace", Email = "ada@example.com" };
        decimal before = customer.CreditLimit;
        context.Customers.Add(customer);
        context.SaveChanges();

        using FluentContext other = Create(connection);
        return (before, customer.CreditLimit, other.Customers.Single().CreditLimit);
    }
}
```

`CustomerConfiguration.Configure` перечисляет настройки: таблица `customers`, длины, имя столбца `email_address`, уникальный индекс, точность и значение по умолчанию (`HasDefaultValue(100m)`, `HasDefaultValueSql("CURRENT_TIMESTAMP")`), а два свойства исключены из модели (`Ignore`). Вызов `ApplyConfigurationsFromAssembly` в контексте находит все такие классы в сборке, и перечислять их в `OnModelCreating` не нужно. Продолжение `Program.cs`:

```csharp
// 3. Fluent API in a configuration class.
Console.WriteLine(Fluent.Script());
var (before, afterSave, afterReload) = Fluent.DefaultValueBehaviour();
Console.WriteLine($"CreditLimit: before {before}, after SaveChanges {afterSave}, reloaded {afterReload}");
```

```text
CREATE TABLE "customers" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_customers" PRIMARY KEY AUTOINCREMENT,
    "FullName" TEXT NOT NULL,
    "email_address" TEXT NOT NULL,
    "CreditLimit" TEXT NOT NULL DEFAULT '100.0',
    "RegisteredUtc" TEXT NOT NULL DEFAULT (CURRENT_TIMESTAMP)
);

CREATE UNIQUE INDEX "IX_customers_email_address" ON "customers" ("email_address");

CreditLimit: before 0, after SaveChanges 100.0, reloaded 100.0
```

Разбор. В схеме есть всё, что задано в конфигурации: имя таблицы, переименованный столбец, значения по умолчанию, уникальный индекс. `InternalNote` и `Display` столбцов не имеют. Последняя строка показывает тонкость значений по умолчанию: пока объект не сохранён, у `CreditLimit` значение `0`, то есть значение по умолчанию языка для `decimal`. Именно по этому «нулю» EF Core понимает, что значение не задано, и не отправляет его в `INSERT`, чтобы база подставила своё; после `SaveChanges` прочитанное значение `100.0` записывается обратно в объект. Побочный эффект: явно присвоить такому свойству `0` нельзя, оно будет заменено значением по умолчанию.

## Кто главнее

Если одно и то же свойство настроено несколькими способами, побеждает более «позднее»: Fluent API перекрывает атрибуты, а те — соглашения. Продолжение `Program.cs`:

```csharp
// 4. Fluent API wins over annotations.
var (fromAnnotation, afterFluent) = Annotations.TitleMaxLength();
Console.WriteLine($"Title max length: annotation {fromAnnotation}, with fluent call {afterFluent}");
```

```text
Title max length: annotation 200, with fluent call 50
```

Разбор. На классе `Book` стоит `[MaxLength(200)]`, а второй контекст дополнительно вызывает `HasMaxLength(50)`: итоговая длина 50. Поэтому разные способы можно сочетать: простое задают атрибутами или соглашениями, а нестандартное и то, что нужно переопределить, — Fluent API.

## Когда использовать

| Способ | Когда подходит |
|---|---|
| Соглашения | всё, что они делают правильно: ключ `Id`, обязательность по типу, связи по именам |
| Атрибуты | простые случаи, когда зависимость домена от пространства имён не мешает; удобно, что настройка видна рядом со свойством |
| Fluent API | индексы, составные ключи, точность, значения по умолчанию, всё нестандартное; домен остаётся «чистым» |
| Классы `IEntityTypeConfiguration<T>` | сущностей много: по классу конфигурации на сущность |

| Критерий | Соглашения | Атрибуты | Fluent API |
|---|---|---|---|
| Объём кода | нет | малый | больше |
| Возможностей | базовые | часть | все |
| Зависимость домена от EF/атрибутов | нет | есть | нет |
| Где видно настройку | в самом классе | рядом со свойством | в отдельном месте |
| Перекрывает другие | нет | соглашения | соглашения и атрибуты |

Пример выбора: приложение с несколькими десятками сущностей обычно использует соглашения и `IEntityTypeConfiguration<T>`; небольшой сервис или прототип — атрибуты. Связи и каскады — в [модуле 05](../05-relationships/basics.ru.md), сложное моделирование (наследование, owned-типы) — в [модуле 11](../11-advanced-modeling/basics.ru.md). Типы данных и ограничения в самой базе — в треке [SQL](../../../sql/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что изменится в схеме <code>Products</code>, если у <code>Description</code> убрать <code>?</code> (<code>string Description</code>)?</summary>

Столбец станет `"Description" TEXT NOT NULL`: тип без `?` при включённых nullable-контекстах означает обязательное значение. Правило совпадает с тем, что разобрано в [модуле 01](../01-orm-and-dbcontext/basics.ru.md): обязательность выводится из типа.

</details>

<details>
<summary>2. Что произойдёт при сохранении клиента, у которого <code>CreditLimit = 0</code> задан явно?</summary>

В базе окажется `100.0`: значение `0` совпадает со значением по умолчанию типа `decimal`, EF Core считает его «не заданным», не отправляет в `INSERT`, и база подставляет своё. Чтобы разрешить явный ноль, свойство делают `decimal?` или меняют значение по умолчанию.

</details>

<details>
<summary>3. Как задать составной ключ с помощью атрибутов?</summary>

Атрибутом `[PrimaryKey(nameof(OrderId), nameof(LineNumber))]` на классе (начиная с EF Core 7) или через Fluent API: `HasKey(l => new { l.OrderId, l.LineNumber })`. Когда ключ составной, атрибут `[Key]` на свойствах не используют. Виды ключей — в [продвинутой теории](advanced.ru.md#виды-ключей).

</details>

## Типичные ошибки новичков

- ❌ Забыть ключ у сущности → ✅ `InvalidOperationException: The entity type 'A' requires a primary key to be defined...`: добавьте свойство `Id` или `HasKey`; для сущности без ключа есть `HasNoKey` (отдельная тема).
- ❌ Не включить nullable-контекст → ✅ без `<Nullable>enable</Nullable>` все ссылочные типы допускают `null`, и `string` даст столбец `NULL`.
- ❌ Настраивать то, что делает соглашение → ✅ смотреть `GenerateCreateScript()`, прежде чем добавлять настройку.
- ❌ Ожидать, что `[MaxLength]` проверит ввод → ✅ он влияет на схему, а `SaveChanges` значения не валидирует; проверка вводимых данных — отдельный слой.
- ❌ Присваивать явный ноль свойству со значением по умолчанию в базе → ✅ использовать `nullable`-тип или убрать значение по умолчанию.
- ❌ Размазывать настройки одной сущности по разным местам → ✅ один класс `IEntityTypeConfiguration<T>` на сущность.

## Итоги

- Модель определяет схему: EF Core строит её из классов по соглашениям, а атрибуты и Fluent API её уточняют.
- Соглашения дают ключ по имени `Id`/`<Тип>Id`, обязательность по типу (с включённым nullable) и внешние ключи по навигациям.
- Атрибуты удобны для простого, но привязывают домен к пространствам имён; Fluent API умеет всё и перекрывает остальные способы.
- Настройку сущностей выносят в классы `IEntityTypeConfiguration<T>`, а `ApplyConfigurationsFromAssembly` их находит.
- Результат всегда можно проверить по `GenerateCreateScript()` без базы.

**Дальше:** схема таблиц готова, и теперь из неё нужно читать данные. [Запросы LINQ](../03-querying-with-linq/basics.ru.md) показывают, как фильтры, проекции и сортировка превращаются в SQL.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — классы конфигурации, приоритет, значения по умолчанию, виды ключей
- До этого: [01 · ORM и DbContext](../01-orm-and-dbcontext/basics.ru.md)
- Следующий модуль: [03 · Запросы LINQ](../03-querying-with-linq/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [C# · Типы и переменные](../../../csharp/modules/02-types-and-variables/overview.ru.md)
- [SQL: схема и ограничения](../../../sql/overview.ru.md)

## Источники

- [Creating and Configuring a Model](https://learn.microsoft.com/en-us/ef/core/modeling/)
- [Entity Properties](https://learn.microsoft.com/en-us/ef/core/modeling/entity-properties)
- [Keys](https://learn.microsoft.com/en-us/ef/core/modeling/keys)
