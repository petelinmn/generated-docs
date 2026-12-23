---
title: "Связи: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 05-relationships
part: 1
tags: [ef-core, relationships, foreign-key, navigation, fixup, one-to-many]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Связи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Основы моделирования](../02-modeling-basics/basics.ru.md), [04 · Сохранение данных](../04-saving-data/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Данные в реляционной базе почти никогда не живут по одной таблице: у заказа есть клиент, у книги автор, у позиции товар. Эти ссылки называют **связями** (relationships). В модуле 04 заказ сохранялся вместе с позициями, и EF Core сам проставил внешний ключ. Этот модуль объясняет, как он это понимает и как управлять результатом.

Модуль отвечает на вопросы:

1. **Из чего состоит связь** (главная и зависимая стороны, внешний ключ, навигации).
2. **Что EF Core определяет сам** по соглашениям, а что нужно настраивать.
3. **Как соединить объекты** (по навигации, по ключу, через коллекцию).
4. **Что такое fix-up** и почему коллекция иногда заполняется «сама».

После модуля можно описать связь «один-ко-многим» (самая частая), понять, какие ограничения создаст EF Core, и безопасно связывать объекты в коде. «Один-к-одному», «многие-ко-многим», поведение при удалении и самоссылки разобраны в [продвинутой теории](advanced.ru.md). Следующий шаг — [миграции](../06-migrations/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка). Примеры используют две небольшие модели. Магазин (клиенты, заказы, позиции) — тот же файл `Shop.cs`, что в [модуле 03](../03-querying-with-linq/basics.ru.md#подготовка). Библиотека (авторы, книги, теги, сотрудники) — файл `Library.cs`, он полностью приведён ниже:

```csharp
// Second model: a small library (one-to-one, many-to-many, self-reference, explicit delete behaviors).
// Module: entity-framework-core/05-relationships
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Author
{
    public int Id { get; set; }

    public required string Name { get; set; }

    // One-to-one: the dependent (AuthorProfile) holds the foreign key.
    public AuthorProfile? Profile { get; set; }

    public List<Book> Books { get; set; } = [];
}

public class AuthorProfile
{
    public int Id { get; set; }

    public string? Bio { get; set; }

    public int AuthorId { get; set; }

    public Author? Author { get; set; }
}

public class Book
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public int AuthorId { get; set; }

    public Author? Author { get; set; }

    // Many-to-many through a skip navigation: EF Core creates the join table itself.
    public List<Tag> Tags { get; set; } = [];
}

public class Tag
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public List<Book> Books { get; set; } = [];
}

public class Employee
{
    public int Id { get; set; }

    public required string Name { get; set; }

    // Optional self-reference: the boss has no manager.
    public int? ManagerId { get; set; }

    public Employee? Manager { get; set; }

    public List<Employee> Reports { get; set; } = [];
}

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();

    public DbSet<AuthorProfile> Profiles => Set<AuthorProfile>();

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Deleting an author with books must fail instead of cascading.
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Deleting a manager keeps the reports and clears their ManagerId.
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Manager)
            .WithMany(m => m.Reports)
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public sealed class LibraryDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public LibraryDatabase()
    {
        _connection.Open();
        using LibraryContext context = CreateContext();
        context.Database.EnsureCreated();
        Seed(context);
    }

    public LibraryContext CreateContext(Action<string>? log = null)
    {
        DbContextOptionsBuilder<LibraryContext> builder = new DbContextOptionsBuilder<LibraryContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return new LibraryContext(builder.Options);
    }

    static void Seed(LibraryContext context)
    {
        var dotnet = new Tag { Name = "dotnet" };
        var data = new Tag { Name = "data" };
        var intro = new Tag { Name = "intro" };

        var jon = new Author { Name = "Jon", Profile = new AuthorProfile { Bio = "Writes about C#" } };
        var julie = new Author { Name = "Julie" };

        context.Authors.AddRange(jon, julie);
        context.Books.AddRange(
            new Book { Title = "C# in Depth", Author = jon, Tags = [dotnet, intro] },
            new Book { Title = "EF Core in Action", Author = jon, Tags = [dotnet, data] },
            new Book { Title = "Programming EF", Author = julie, Tags = [data] });

        var boss = new Employee { Name = "Boss" };
        context.Employees.AddRange(
            boss,
            new Employee { Name = "Ann", Manager = boss },
            new Employee { Name = "Bob", Manager = boss });
        context.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();
}
```

Файлы `Shop.cs`, `Library.cs`, `Ex02_Conventions.cs` и `Ex03_Fixup.cs` положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). `Program.cs` собирается по частям.

## Из чего состоит связь

Аналогия: ссылка в записной книжке. В заказе записан «номер клиента»: по нему находится карточка клиента. Сам заказ не копирует данные клиента, а ссылается на него. В базе это **внешний ключ** (foreign key): столбец, значения которого должны совпадать с ключом строки в другой таблице.

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : "CustomerId"
    ORDER ||--o{ ORDERLINE : "OrderId"
```

- **Главная сторона (principal)** — та, на чей ключ ссылаются (`Customer`).
- **Зависимая сторона (dependent)** — та, где лежит внешний ключ (`Order.CustomerId`).
- **Внешний ключ (foreign key)** — свойство или столбец зависимой стороны, указывающее на ключ главной (`CustomerId`).
- **Навигация (navigation)** — свойство, по которому из объекта доходят до связанного: `Order.Customer` (ссылка на один объект) и `Customer.Orders` (коллекция).

Связь «один-ко-многим» (one-to-many) означает: у одного клиента много заказов, у заказа один клиент. В классах это пара навигаций и свойство внешнего ключа; в базе только внешний ключ, навигаций в таблицах нет.

## Что определяется по соглашениям

Если у класса есть навигация и свойство внешнего ключа `<Навигация>Id` (или `<ТипГлавной>Id`), EF Core строит связь сам. Файл `Ex02_Conventions.cs` спрашивает у модели, что она вывела:

```csharp
// Example: what EF Core infers about relationships from navigations and foreign key properties.
// Module: entity-framework-core/05-relationships (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Conventions
{
    // The foreign key of Order -> Customer that was found by convention.
    public static (string property, bool required, DeleteBehavior onDelete) OrderToCustomer(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var fk = context.Model.FindEntityType(typeof(Order))!
            .GetForeignKeys()
            .Single(k => k.PrincipalEntityType.ClrType == typeof(Customer));
        return (fk.Properties.Single().Name, fk.IsRequired, fk.DeleteBehavior);
    }

    // An optional relationship comes from a nullable foreign key property.
    public static (bool required, DeleteBehavior onDelete) EmployeeToManager(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var fk = context.Model.FindEntityType(typeof(Employee))!.GetForeignKeys().Single();
        return (fk.IsRequired, fk.DeleteBehavior);
    }

    // One-to-one: the foreign key gets a unique index, so a second profile for an author is impossible.
    public static bool ProfileKeyIsUnique(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var fk = context.Model.FindEntityType(typeof(AuthorProfile))!.GetForeignKeys().Single();
        return fk.IsUnique;
    }

    // Many-to-many: the join entity is created by convention and named after both sides.
    public static (string table, string[] columns) JoinTable(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var join = context.Model.GetEntityTypes().Single(t => t.ClrType == typeof(Dictionary<string, object>) && t.Name.Contains("Book") && t.Name.Contains("Tag"));
        return (join.GetTableName()!, join.GetProperties().Select(p => p.Name).Order().ToArray());
    }
}
```

Начало `Program.cs`:

```csharp
using Examples;
using Microsoft.EntityFrameworkCore;

// 1. What EF Core infers for Order -> Customer in the shop model.
using (var shop = new ShopDatabase())
{
    var (property, required, onDelete) = Conventions.OrderToCustomer(shop);
    Console.WriteLine($"Order -> Customer: foreign key {property}, required {required}, on delete {onDelete}");
}
```

```text
Order -> Customer: foreign key CustomerId, required True, on delete Cascade
```

Разбор. Связь `Order → Customer` найдена по соглашениям: внешний ключ `CustomerId`, **обязательный** (заказ без клиента невозможен) и с каскадным удалением: при удалении клиента база удалит и его заказы. Обязательность определяет тип свойства: `int CustomerId` — обязательная связь, `int? ManagerId` — необязательная. Поведение при удалении (`DeleteBehavior`) для обязательной связи по умолчанию каскадное, а для необязательной — нет; настраивается явно и подробно разобрано в [продвинутой теории](advanced.ru.md#поведение-при-удалении).

Ключи, которые `Library.cs` настраивает явно, видны в схеме. Продолжение `Program.cs`:

```csharp
using var library = new LibraryDatabase();

// 2. Foreign keys in the library schema.
using (LibraryContext context = library.CreateContext())
{
    foreach (string line in context.Database.GenerateCreateScript().Split('\n').Where(l => l.Contains("FOREIGN KEY")))
        Console.WriteLine(line.Trim());
}
var (empRequired, empOnDelete) = Conventions.EmployeeToManager(library);
Console.WriteLine($"Employee -> Manager: required {empRequired}, on delete {empOnDelete}");
```

```text
CONSTRAINT "FK_Employees_Employees_ManagerId" FOREIGN KEY ("ManagerId") REFERENCES "Employees" ("Id") ON DELETE SET NULL
CONSTRAINT "FK_Books_Authors_AuthorId" FOREIGN KEY ("AuthorId") REFERENCES "Authors" ("Id") ON DELETE RESTRICT
CONSTRAINT "FK_Profiles_Authors_AuthorId" FOREIGN KEY ("AuthorId") REFERENCES "Authors" ("Id") ON DELETE CASCADE
CONSTRAINT "FK_BookTag_Books_BooksId" FOREIGN KEY ("BooksId") REFERENCES "Books" ("Id") ON DELETE CASCADE,
CONSTRAINT "FK_BookTag_Tags_TagsId" FOREIGN KEY ("TagsId") REFERENCES "Tags" ("Id") ON DELETE CASCADE
Employee -> Manager: required False, on delete SetNull
```

Разбор. В схеме четыре таблицы со связями. У сотрудника `ManagerId` типа `int?`: связь необязательная (у директора менеджера нет), а в `OnModelCreating` задано `SetNull`. Книга ссылается на автора с `RESTRICT`: удалить автора с книгами нельзя. Профиль автора (один-к-одному) и таблица `BookTag` (многие-ко-многим, её создал EF Core сам по навигациям `Book.Tags` и `Tag.Books`) показаны для знакомства, подробно их разбирает [продвинутая теория](advanced.ru.md).

## Три способа соединить объекты

Связать книгу с автором можно тремя способами: по навигации, по ключу и добавлением в коллекцию. Файл `Ex03_Fixup.cs`:

```csharp
// Example: navigation fix-up and the three ways to connect objects.
// Module: entity-framework-core/05-relationships (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Fixup
{
    // Connect by navigation, by foreign key, or by adding to the collection: all end in the same row.
    public static int[] ThreeWaysToConnect(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author julie = context.Authors.Single(a => a.Name == "Julie");

        var byNavigation = new Book { Title = "A", Author = julie };
        var byKey = new Book { Title = "B", AuthorId = julie.Id };
        var byCollection = new Book { Title = "C" };
        julie.Books.Add(byCollection);

        context.Books.AddRange(byNavigation, byKey);
        context.SaveChanges();
        return [byNavigation.AuthorId, byKey.AuthorId, byCollection.AuthorId];
    }

    // Fix-up: after DetectChanges the navigation on the other side is filled in, without any query.
    public static (bool inCollection, bool referenceSet) FixupWorksWithoutQuery(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author jon = context.Authors.Single(a => a.Name == "Jon");

        var book = new Book { Title = "New" , AuthorId = jon.Id };
        context.Books.Add(book);
        return (jon.Books.Contains(book), ReferenceEquals(book.Author, jon));
    }

    // A new parent with new children: one SaveChanges inserts the parent first and fills the keys.
    public static (int authorId, int[] bookAuthorIds) NewGraph(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var author = new Author { Name = "Eric", Books = [new Book { Title = "X" }, new Book { Title = "Y" }] };
        context.Authors.Add(author);
        context.SaveChanges();
        return (author.Id, author.Books.Select(b => b.AuthorId).ToArray());
    }
}

public static class OneToOneFixup
{
    // Gotcha: in ONE context a second dependent replaces the tracked one, so no unique-index error appears.
    public static (int saved, int profiles, string bio) SecondProfileReplacesFirst(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        Author jon = context.Authors.Include(a => a.Profile).Single(a => a.Name == "Jon");
        context.Profiles.Add(new AuthorProfile { AuthorId = jon.Id, Bio = "replacement" });
        int saved = context.SaveChanges();
        return (saved, context.Profiles.Count(), context.Profiles.Single().Bio!);
    }
}
```

Продолжение `Program.cs`:

```csharp
// 3. Three ways to connect a book to an author.
Console.WriteLine("author ids: " + string.Join(", ", Fixup.ThreeWaysToConnect(library)));
```

```text
author ids: 2, 2, 2
```

Разбор. В `ThreeWaysToConnect` книга A связана через навигацию `Author = julie`, книга B через ключ `AuthorId = julie.Id`, книга C добавлением в `julie.Books`. После `SaveChanges` во всех трёх строках в `AuthorId` лежит `2`, ключ Джули. Выбор способа зависит от того, что под рукой: ключ удобен, когда объекта-родителя в памяти нет (например, пришёл только идентификатор), навигация — когда объект уже загружен.

## Fix-up

Для объектов, которые уже отслеживает контекст, EF Core сам синхронизирует концы связи: это называется **fix-up** («подгонка»). Продолжение `Program.cs`:

```csharp
// 4. Fix-up keeps both ends in sync without a query.
var (inCollection, referenceSet) = Fixup.FixupWorksWithoutQuery(library);
Console.WriteLine($"fix-up: in collection {inCollection}, reference set {referenceSet}");
```

```text
fix-up: in collection True, reference set True
```

Разбор. Книга создана только с ключом `AuthorId = jon.Id` и добавлена в контекст. Запроса к базе не было, но у отслеживаемого Джона в коллекции `Books` книга появилась, а в `book.Author` теперь стоит ссылка на него. Fix-up работает только с тем, что отслеживается: объект, не загруженный в контекст, в коллекции не появится. Поэтому коллекция `customer.Orders` без загрузки остаётся пустой: чтобы заполнить её данными из базы, нужен явный `Include` ([модуль 07](../07-loading-related-data/basics.ru.md)).

## Граф целиком

Добавление родителя с новыми детьми вставляет всех и проставляет ключи. Конец `Program.cs`:

```csharp
// 5. A new parent with new children.
var (authorId, bookAuthorIds) = Fixup.NewGraph(library);
Console.WriteLine($"graph: author id {authorId}, books point to {string.Join(", ", bookAuthorIds)}");
```

```text
graph: author id 3, books point to 3, 3
```

Разбор. Один `SaveChanges` вставил автора и две его книги. Сначала вставляется родитель, база выдаёт ему `Id = 3`, и EF Core записывает это значение в `AuthorId` обеих книг ([модуль 04](../04-saving-data/basics.ru.md#граф-объектов)).

## Когда использовать

| Ситуация | Что взять |
|---|---|
| Одна сущность принадлежит нескольким другим (заказы клиента) | один-ко-многим, внешний ключ на стороне «многих» |
| Нужен идентификатор родителя, а объект не загружен | присвоить внешний ключ (`AuthorId`), не загружая объект |
| Создаёте родителя и детей вместе | граф: `Add` родителя, ключи проставятся сами |
| Связь по смыслу необязательная | `int?` в ключе и `?` у навигации |
| Нужно описать один-к-одному или многие-ко-многим | [продвинутая теория](advanced.ru.md#один-к-одному) |
| Хранить ссылки без связи на уровне базы | просто столбец без внешнего ключа (нет гарантий целостности) |

| Критерий | Внешний ключ + навигации (EF Core) | Только внешний ключ | Вложенный документ (JSON) |
|---|---|---|---|
| Целостность в базе | да | да | нет |
| Удобство в коде | высокое (`order.Customer`) | требует запросов | высокое |
| Запросы по связанным данным | JOIN | JOIN вручную | зависит от базы |
| Подходит для | основных связей | простых случаев | данных, которые читаются целиком |

Подробнее о внешних ключах и ограничениях в самой базе — в треке [SQL](../../../sql/overview.ru.md), а о документных хранилищах — в [MongoDB](../../../mongodb/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что изменится в схеме, если объявить <code>public int? CustomerId</code> в <code>Order</code>?</summary>

Связь станет необязательной: столбец `CustomerId` допускает `NULL`, а каскадного удаления по умолчанию не будет. В базе появятся заказы без клиента («сироты»): так делают, только если заказ без клиента допустим по смыслу.

</details>

<details>
<summary>2. Что произойдёт, если назвать ключ нестандартно, например <code>OwnerRef</code>, и не указать <code>HasForeignKey</code>?</summary>

EF Core не узнает в `OwnerRef` внешний ключ и создаст второй, **теневой** (shadow, существует только в модели и базе, а в классе его нет) ключ `CustomerId` по имени навигации; он допускает `NULL`, то есть связь становится необязательной. `OwnerRef` останется обычным столбцом, и данные окажутся в двух разных столбцах. Нестандартное имя ключа всегда указывают через `HasForeignKey`.

</details>

<details>
<summary>3. Почему <code>customer.Orders.Count</code> равен 0 для только что загруженного клиента, хотя заказы в базе есть?</summary>

Контекст загружает только то, что запрошено. Fix-up связывает лишь уже отслеживаемые объекты, а заказы не загружались. Нужен `Include(c => c.Orders)` или отдельный запрос ([модуль 07](../07-loading-related-data/basics.ru.md)).

</details>

## Типичные ошибки новичков

- ❌ Ждать, что `customer.Orders` заполнится сама → ✅ нужен `Include` или явная загрузка ([модуль 07](../07-loading-related-data/basics.ru.md)).
- ❌ Объявить внешний ключ с `int?` «чтобы не мучиться» → ✅ связь станет необязательной, а в базе появятся «сироты».
- ❌ Назвать ключ нестандартно без `HasForeignKey` → ✅ EF Core создаст второй, теневой ключ.
- ❌ Присваивать и ключ, и навигацию с разными значениями → ✅ выбрать один способ связывания.
- ❌ Считать, что каскадное удаление включено везде → ✅ проверять `DeleteBehavior`; для необязательных связей оно другое.
- ❌ Выбирать «один-к-одному» по привычке, когда на самом деле «один-ко-многим» → ✅ определить кратность по смыслу предметной области.

## Итоги

- Связь состоит из главной и зависимой сторон, внешнего ключа на зависимой стороне и навигаций.
- По соглашениям EF Core находит связь по навигации и свойству `<Навигация>Id`; обязательность определяется типом ключа (`int` или `int?`).
- Объекты можно связать по навигации, по ключу или добавлением в коллекцию: результат одинаков.
- Fix-up синхронизирует навигации только у отслеживаемых объектов; связанные данные не загружаются сами.
- При `Add` родителя с новыми детьми ключи проставляются автоматически, а вставка идёт одной транзакцией.

**Дальше:** связи описаны в коде, но схему базы нужно создавать и изменять. [Миграции](../06-migrations/basics.ru.md) показывают, как EF Core ведёт историю изменений схемы.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — удаление, один-к-одному, многие-ко-многим, самоссылка
- До этого: [04 · Сохранение данных](../04-saving-data/basics.ru.md)
- Следующий модуль: [06 · Миграции](../06-migrations/basics.ru.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL: внешние ключи](../../../sql/overview.ru.md)

## Источники

- [Relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships)
- [Foreign and principal keys](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/foreign-and-principal-keys)
- [Relationship conventions](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/conventions)
