---
title: "Миграции: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 06-migrations
part: 1
tags: [ef-core, migrations, dotnet-ef, schema, database-update]
versions: "EF Core 11.0, .NET 11 (код и команды проверены на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Миграции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Основы моделирования](../02-modeling-basics/basics.ru.md), [05 · Связи](../05-relationships/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-orm-and-dbcontext/basics.ru.md) схема создавалась методом `EnsureCreated()`. Он годится для тестов, но не умеет менять существующую базу: если в класс добавить свойство, `EnsureCreated` ничего не сделает, потому что база уже есть. А настоящие приложения живут годами, и схема меняется вместе с кодом, при этом **данные должны сохраниться**. Для этого служат **миграции** (migrations): пошаговая история изменений схемы, которая хранится вместе с кодом.

Модуль отвечает на вопросы:

1. **Что такое миграция** и из каких файлов она состоит.
2. **Как создать и применить миграцию** инструментом `dotnet ef` и из кода.
3. **Как EF Core узнаёт, что уже применено** (таблица истории).
4. **Как откатить миграцию** и как вставлять в неё изменения данных.

После модуля можно вести схему базы из кода: добавлять свойство в класс, получать миграцию, применять её, смотреть SQL и откатывать. Следующий шаг — [загрузка связанных данных](../07-loading-related-data/basics.ru.md): снова чтение, но уже по связям из [модуля 05](../05-relationships/basics.ru.md).

## Подготовка

Нужен .NET SDK. Создайте консольный проект с провайдером SQLite и пакетом `Microsoft.EntityFrameworkCore.Design`, который нужен инструменту `dotnet ef`, и установите сам инструмент в проект как локальный (его версия должна совпадать с версией EF Core):

```bash
dotnet new console -o blog
cd blog
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet new tool-manifest
dotnet tool install dotnet-ef
```

Проект, из которого запускается `dotnet ef`, должен быть исполняемым (как этот) или указываться через `--startup-project`. Первая версия модели — блог с одним классом `Post`. Кроме того, инструменту нужно знать, как создать контекст во время разработки, а `DbContext` с параметрами в конструкторе он создать не может. Для этого служит **фабрика времени разработки** `IDesignTimeDbContextFactory<T>`. Файл `Blog.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

public class Post
{
    public int Id { get; set; }

    public required string Title { get; set; }
}

public class BlogContext(DbContextOptions<BlogContext> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
}

// Used only by the dotnet-ef tool to create the context at design time.
public class BlogContextFactory : Microsoft.EntityFrameworkCore.Design.IDesignTimeDbContextFactory<BlogContext>
{
    public BlogContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<BlogContext>().UseSqlite("DataSource=blog.db").Options);
}
```

Готовые файлы с миграциями и тестами для части про код — в [code/Examples/](code/Examples/) и [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Подробный пошаговый сценарий (от пустого терминала до очистки) приведён здесь командами и выводом.

## Что такое миграция

Аналогия: журнал коммитов в git, но для схемы базы. Каждый коммит — небольшой шаг («создать таблицу», «добавить столбец»), и последовательность всех шагов приводит пустую базу к актуальной схеме. Миграция состоит из трёх частей:

- **класс миграции** с методами `Up` (применить изменение) и `Down` (отменить его);
- **снимок модели** (`BlogContextModelSnapshot.cs`): описание модели после последней миграции; по нему EF Core вычисляет разницу при создании следующей;
- **запись в таблице истории** `__EFMigrationsHistory`, появляется в базе после применения.

```mermaid
flowchart LR
    A["Изменили модель<br/>(класс C#)"] --> B["dotnet ef migrations add"]
    B --> C["Файл миграции<br/>Up / Down"]
    C --> D["dotnet ef database update"]
    D --> E[("База: схема +<br/>__EFMigrationsHistory")]
```

## Создание миграции

Первая миграция создаёт таблицу по текущей модели:

```bash
dotnet ef migrations add Initial
```

```text
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

В папке `Migrations` появились три файла: `20261223165305_Initial.cs` (класс миграции), `20261223165305_Initial.Designer.cs` (служебный) и `BlogContextModelSnapshot.cs` (снимок). Имя файла начинается с метки времени: по ней миграции упорядочиваются. Метод `Up` описывает создание таблицы, а `Down` — её удаление:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.CreateTable(
        name: "Posts",
        columns: table => new
        {
            Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
            Title = table.Column<string>(type: "TEXT", nullable: false)
        },
        constraints: table =>
        {
            table.PrimaryKey("PK_Posts", x => x.Id);
        });
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropTable(
        name: "Posts");
}
```

Теперь модель меняется: в `Post` добавляется свойство `public int Views { get; set; }`, и создаётся вторая миграция:

```bash
dotnet ef migrations add AddViews
```

EF Core сравнил модель со снимком и записал только разницу:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.AddColumn<int>(
        name: "Views",
        table: "Posts",
        type: "INTEGER",
        nullable: false,
        defaultValue: 0);
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropColumn(
        name: "Views",
        table: "Posts");
}
```

Столбец `NOT NULL` для существующих строк получил значение по умолчанию `0`: без него база не смогла бы добавить столбец в непустую таблицу. **Всегда читайте созданную миграцию**: инструмент угадывает намерение по разнице, и переименование свойства он может понять как «удалить столбец и создать новый», то есть потерять данные.

## Применение

Список миграций показывает, какие ещё не применены:

```bash
dotnet ef migrations list
```

```text
20261223165305_Initial (Pending)
20261223165330_AddViews (Pending)
```

Применяет их `database update`:

```bash
dotnet ef database update
```

```text
Applying migration '20261223165305_Initial'.
Applying migration '20261223165330_AddViews'.
Done.
```

Базы `blog.db` до этого не было, и команда создала её, выполнив обе миграции по порядку. Если снова вызвать `dotnet ef migrations list`, пометок `(Pending)` не будет. Что именно отправится в базу, можно посмотреть заранее в виде скрипта:

```bash
dotnet ef migrations script
```

```text
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;
CREATE TABLE "Posts" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Posts" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261223165305_Initial', '10.0.0');

COMMIT;

BEGIN TRANSACTION;
ALTER TABLE "Posts" ADD "Views" INTEGER NOT NULL DEFAULT 0;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261223165330_AddViews', '10.0.0');

COMMIT;
```

Скрипт показывает всё: таблицу истории `__EFMigrationsHistory` (по строке на применённую миграцию, с `ProductVersion` EF Core), саму схему и запись в историю после каждой миграции, и каждая миграция выполняется в отдельной транзакции. По таблице истории EF Core решает, что уже применено, а что нет. Скрипты нужны, когда базу в продакшене меняет не приложение, а администратор или процесс выкладки ([продвинутая теория](advanced.ru.md#sql-скрипты)).

## Откат

Чтобы вернуться к предыдущей миграции, `database update` получает её имя:

```bash
dotnet ef database update Initial
```

```text
Reverting migration '20261223165330_AddViews'.
Done.
```

Выполнился метод `Down` миграции `AddViews`: столбец `Views` удалён вместе с его данными. Теперь `dotnet ef migrations list` покажет `AddViews (Pending)`. Если миграция ещё **не применена** и не нужна, её убирает команда `remove` (она же возвращает снимок модели):

```bash
dotnet ef migrations remove
```

```text
Removing migration '20261223165330_AddViews'.
Reverting the model snapshot.
Done.
```

Удалять файл миграции руками нельзя: снимок модели останется прежним, и следующая миграция получится неверной. Применённую миграцию редактировать не нужно, вместо этого создаётся новая.

## Применение из кода

Применить миграции можно и из программы, без `dotnet ef`: метод `Database.Migrate()`. Файл `Blog.cs` из репозитория дополняет первую версию (свойство `Views`), а `Ex02_Migrate.cs` показывает работу с миграциями через API; сами миграции лежат в папке `Migrations` рядом. Файл `Blog.cs` проекта в каталоге `code/`:

```csharp
// Model for the migrations module: a tiny blog, versioned through migrations.
// Module: entity-framework-core/06-migrations
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Post
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public int Views { get; set; }
}

public class BlogContext(DbContextOptions<BlogContext> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
}

// Used only by the dotnet-ef tool to create the context at design time.
public class BlogContextFactory : Microsoft.EntityFrameworkCore.Design.IDesignTimeDbContextFactory<BlogContext>
{
    public BlogContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<BlogContext>().UseSqlite("DataSource=design.db").Options);
}
```

Файл `Ex02_Migrate.cs`:

```csharp
// Example: applying, listing and rolling back migrations through the API.
// Module: entity-framework-core/06-migrations (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Examples;

// A fresh in-memory database per instance: one open connection keeps it alive.
public sealed class BlogDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public BlogDatabase() => _connection.Open();

    public BlogContext CreateContext() =>
        new(new DbContextOptionsBuilder<BlogContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}

public static class MigrateExamples
{
    // Before Migrate everything is pending; after it nothing is.
    public static (int pendingBefore, int pendingAfter, int applied) PendingAndApplied(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        int before = context.Database.GetPendingMigrations().Count();
        context.Database.Migrate();
        return (before, context.Database.GetPendingMigrations().Count(), context.Database.GetAppliedMigrations().Count());
    }

    // The history table stores one row per applied migration.
    public static string[] HistoryRows(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        context.Database.Migrate();
        return context.Database
            .SqlQueryRaw<string>("SELECT \"MigrationId\" AS \"Value\" FROM \"__EFMigrationsHistory\" ORDER BY 1")
            .AsEnumerable()
            .Select(id => id[(id.IndexOf('_') + 1)..])
            .ToArray();
    }

    // Migrate(target) goes both ways: forward to a given migration or back (running Down).
    public static (string[] columnsAtInitial, string[] columnsAfter) MigrateToTarget(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        IMigrator migrator = context.GetService<IMigrator>();
        string initial = context.Database.GetMigrations().First();
        migrator.Migrate(initial);
        string[] atInitial = Columns(context);
        migrator.Migrate();
        return (atInitial, Columns(context));
    }

    // Rolling back to "0" removes every table created by the migrations.
    public static (int tablesBefore, int tablesAfter) RollbackEverything(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        context.Database.Migrate();
        int before = Tables(context);
        context.GetService<IMigrator>().Migrate("0");
        return (before, Tables(context));
    }

    // The data migration (raw SQL inside Up) ran on rows that existed before it.
    public static int[] DataMigrationBackfills(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        IMigrator migrator = context.GetService<IMigrator>();
        string addViews = context.Database.GetMigrations().ElementAt(1);
        migrator.Migrate(addViews);
        context.Database.ExecuteSqlRaw("INSERT INTO \"Posts\" (\"Title\") VALUES ('hello'), ('hi')");
        migrator.Migrate();
        return context.Posts.OrderBy(p => p.Title).Select(p => p.Views).ToArray();
    }

    static string[] Columns(BlogContext context) =>
        context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM pragma_table_info('Posts') ORDER BY cid").ToArray();

    static int Tables(BlogContext context) =>
        context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS \"Value\" FROM sqlite_master WHERE type = 'table' AND name = 'Posts'").Single();
}
```

В этом проекте три миграции: `Initial`, `AddViews` и `BackfillViews`. Третья содержит **миграцию данных**: SQL внутри `Up`, который заполняет значения для уже существующих строк:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    // Data migration: give existing posts a starting value.
    migrationBuilder.Sql("UPDATE \"Posts\" SET \"Views\" = length(\"Title\")");
}
```

Следующий `Program.cs` запускает все методы (папку `Migrations` положите рядом с `Blog.cs`):

```csharp
using Examples;

// 1. Everything is pending until Migrate runs.
using (var db = new BlogDatabase())
{
    var (pendingBefore, pendingAfter, applied) = MigrateExamples.PendingAndApplied(db);
    Console.WriteLine($"pending before {pendingBefore}, after {pendingAfter}, applied {applied}");
}

// 2. The history table.
using (var db = new BlogDatabase())
{
    Console.WriteLine("history: " + string.Join(", ", MigrateExamples.HistoryRows(db)));
}

// 3. Going to a given migration and back.
using (var db = new BlogDatabase())
{
    var (atInitial, after) = MigrateExamples.MigrateToTarget(db);
    Console.WriteLine($"columns at Initial: {string.Join(", ", atInitial)}");
    Console.WriteLine($"columns after Migrate: {string.Join(", ", after)}");
}

// 4. Rolling back everything.
using (var db = new BlogDatabase())
{
    var (before, afterRollback) = MigrateExamples.RollbackEverything(db);
    Console.WriteLine($"Posts table before rollback: {before}, after: {afterRollback}");
}

// 5. A data migration changes rows that already exist.
using (var db = new BlogDatabase())
{
    Console.WriteLine("views after the data migration: " + string.Join(", ", MigrateExamples.DataMigrationBackfills(db)));
}
```

```text
pending before 3, after 0, applied 3
history: Initial, AddViews, BackfillViews
columns at Initial: Id, Title
columns after Migrate: Id, Title, Views
Posts table before rollback: 1, after: 0
views after the data migration: 5, 2
```

Разбор:

- До `Migrate()` все три миграции в ожидании (`GetPendingMigrations`), после — ни одной, а применённых три.
- В таблице истории по строке на миграцию: `Initial`, `AddViews`, `BackfillViews`.
- `IMigrator.Migrate(цель)` умеет идти и вперёд, и назад: на миграции `Initial` в `Posts` только `Id`, `Title`; после повторного `Migrate()` снова `Id`, `Title`, `Views`.
- Цель `"0"` откатывает всё, включая удаление таблиц: таблица `Posts` исчезла.
- Миграция данных выполнилась над существующими строками: до неё в таблице лежали записи `hello` и `hi`, после `Views` равно длине заголовка (5 и 2).

## Когда использовать

| Ситуация | Что взять |
|---|---|
| Приложение живёт долго, схема меняется вместе с кодом | миграции |
| Тесты и одноразовые примеры, схема каждый раз создаётся заново | `EnsureCreated()` |
| Выкладка в продакшен контролируется администратором | SQL-скрипт из `dotnet ef migrations script` |
| Миграции применяются автоматически при выкладке | пакет миграции (bundle) или шаг CI/CD ([продвинутая теория](advanced.ru.md#пакеты-bundles)) |
| Небольшое приложение, один экземпляр | `Database.Migrate()` при запуске |
| Приложение запущено в нескольких экземплярах | отдельный шаг выкладки, не запуск из кода каждого экземпляра |
| Схемой владеет другая команда, а у вас только чтение | не ведите миграции, описывайте только модель |

| Критерий | EF Core миграции | `EnsureCreated` | Ручные SQL-скрипты (Flyway, DbUp) |
|---|---|---|---|
| Изменение существующей базы | да | нет | да |
| Описание изменений | генерируется из модели | нет | пишется вручную |
| Откат | `Down` | нет | зависит от скрипта |
| Контроль над SQL | через скрипт и ручную правку | нет | полный |
| Привязка к модели в коде | да | да | нет |
| Подходит для | основной сценарий | тесты и прототипы | команды, где схема отдельный артефакт |

Нельзя использовать `EnsureCreated` вместе с миграциями: база, созданная первым способом, не имеет таблицы истории. О работе в команде, конфликтах миграций и выкладке в продакшен — в [продвинутой теории](advanced.ru.md#работа-в-команде) и в [модуле 18](../18-migrations-in-production/basics.ru.md). Сама схема, типы и ограничения — в треках [SQL](../../../sql/overview.ru.md) и [PostgreSQL](../../../postgresql/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Что произойдёт, если переименовать свойство <code>Title</code> в <code>Name</code> и создать миграцию?</summary>

Инструмент, скорее всего, создаст `DropColumn("Title")` и `AddColumn("Name")`, то есть данные столбца потеряются: по разнице моделей он не знает, что это то же поле. Перед применением замените эти две операции на `migrationBuilder.RenameColumn(name: "Title", table: "Posts", newName: "Name")` и проверьте остальное в миграции.

</details>

<details>
<summary>2. Что покажет <code>dotnet ef migrations list</code> после <code>dotnet ef database update Initial</code>?</summary>

Обе миграции остаются в списке, но у `AddViews` появится пометка `(Pending)`: она откатана, и `Initial` считается последней применённой. Новое `database update` без параметров применит её снова.

</details>

<details>
<summary>3. Почему в миграции <code>AddViews</code> у столбца есть <code>defaultValue: 0</code>?</summary>

Столбец объявлен `NOT NULL`, а в таблице уже могут быть строки. Чтобы база приняла такой столбец, существующим строкам нужно значение: EF Core подставляет `0`, значение по умолчанию для `int`. Другое стартовое значение задаётся в миграции вручную или отдельной миграцией данных.

</details>

## Типичные ошибки новичков

- ❌ Править уже применённую миграцию → ✅ создать новую: другие базы её уже применили.
- ❌ Удалять файл миграции руками → ✅ `dotnet ef migrations remove` (только для неприменённой).
- ❌ Не читать созданную миграцию → ✅ проверять, что переименование не превратилось в «удалить и создать».
- ❌ Применять `EnsureCreated` вместе с миграциями → ✅ выбрать одно из двух.
- ❌ Забывать, что `Down` нужно проверять → ✅ автоматически создаётся только для структурных операций, данные при откате не возвращаются.
- ❌ Версия `dotnet-ef` не совпадает с версией EF Core → ✅ ставить одну и ту же.

## Итоги

- Миграция — шаг в истории схемы: класс с `Up` и `Down`, снимок модели и запись в таблице `__EFMigrationsHistory`.
- `dotnet ef migrations add` сравнивает модель со снимком и создаёт миграцию, `database update` применяет, а с именем миграции откатывает.
- `dotnet ef migrations script` показывает SQL, который выполнят миграции; `migrations remove` убирает неприменённую.
- Из кода миграции применяют методом `Database.Migrate()`, а через `IMigrator` можно идти к любой цели.
- Миграцию нужно читать после создания, а в неё можно добавлять SQL для изменения данных.

**Дальше:** схема и данные записаны, и теперь нужно читать связанные данные: заказ вместе с клиентом и позициями. [Загрузка связанных данных](../07-loading-related-data/basics.ru.md) показывает `Include` и проблему «N+1».

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — SQL-скрипты, пакеты (bundles), миграции данных, работа в команде
- До этого: [05 · Связи](../05-relationships/basics.ru.md)
- Следующий модуль: [07 · Загрузка связанных данных](../07-loading-related-data/basics.ru.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [Migrations overview](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [EF Core tools reference (.NET CLI)](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)
