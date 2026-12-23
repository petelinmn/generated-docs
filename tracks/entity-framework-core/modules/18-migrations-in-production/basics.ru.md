---
title: "Миграции в рабочей среде: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, production, expand-contract, idempotent-script, migration-bundle]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Миграции в рабочей среде: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Миграции](../06-migrations/basics.ru.md), [10 · Транзакции](../10-transactions/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 06](../06-migrations/basics.ru.md) миграции применялись командой `dotnet ef database update` на машине разработчика: база тестовая, остановить её не страшно. В рабочей среде (production) всё иначе. Базу меняет конвейер выкатывания, а не человек; работают несколько экземпляров приложения одновременно; у базы миллионы строк; ошибка стоит денег. Этот модуль показывает, как применять миграции безопасно и как менять схему так, чтобы приложение не останавливалось.

Модуль отвечает на вопросы:

1. **Чем production отличается** от среды разработки с точки зрения миграций.
2. **Какими способами применяют миграции** и какой выбрать.
3. **Как проверить миграцию до выката** (скрипт, список применённых).
4. **Как переименовать столбец без остановки** приложения (expand/contract).
5. **Чего не умеют провайдеры** и почему проверять нужно на целевой СУБД.

После модуля можно выкатить изменение схемы так, чтобы не потерять данные и не остановить сервис. Это последний модуль трека; дальше — [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) к нему.

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) с пакетом `Microsoft.EntityFrameworkCore.Sqlite`. Положите рядом с `Program.cs` файлы `Schema.cs` и `Ex01_ExpandContract.cs` из [code/Examples/](code/Examples/); тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Миграции в `Schema.cs` написаны вручную (чтобы не зависеть от инструмента `dotnet ef`) и меняют таблицу `Customers`: переименовывают столбец `Name` в `FullName`. Код миграций читается так же, как сгенерированный в [модуле 06](../06-migrations/basics.ru.md): `Up` применяет изменение, `Down` откатывает. Все контексты разных «версий приложения» работают на общем соединении, имитируя одну живую базу:

```csharp
// Schema used by the examples: hand-written migrations for a Customers table that renames Name to FullName.
// Module: entity-framework-core/18-migrations-in-production
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Examples;

// The context the migrations belong to; its model describes the final schema.
public class SchemaContext(DbContextOptions<SchemaContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
}

public class Customer
{
    public int Id { get; set; }

    public required string FullName { get; set; }
}

// Stage 1 application: knows only Name.
public class OldAppContext(DbContextOptions<OldAppContext> options) : DbContext(options)
{
    public DbSet<OldCustomer> Customers => Set<OldCustomer>();
}

public class OldCustomer
{
    public int Id { get; set; }

    public required string Name { get; set; }
}

// Stage 2 application (the "expand" release): writes both columns.
public class BridgeAppContext(DbContextOptions<BridgeAppContext> options) : DbContext(options)
{
    public DbSet<BridgeCustomer> Customers => Set<BridgeCustomer>();
}

public class BridgeCustomer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? FullName { get; set; }
}

public static class Ids
{
    public const string Create = "20260101000000_Create";
    public const string Expand = "20260102000000_AddFullName";
    public const string Contract = "20260103000000_DropName";
}

[DbContext(typeof(SchemaContext))]
[Migration(Ids.Create)]
public class M001_Create : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
        => migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_Customers", c => c.Id));

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("Customers");
}

// Expand: add the new column as nullable (cheap, old code keeps working) and copy the data.
[DbContext(typeof(SchemaContext))]
[Migration(Ids.Expand)]
public class M002_AddFullName : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "FullName", table: "Customers", nullable: true);
        migrationBuilder.Sql("UPDATE Customers SET FullName = Name");
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropColumn("FullName", "Customers");
}

// Contract: remove the old column once no running version reads it.
[DbContext(typeof(SchemaContext))]
[Migration(Ids.Contract)]
public class M003_DropName : Migration
{
    // The EF Core SQLite provider needs the model to rebuild a table for DropColumn; these hand-written
    // migrations have none, so the provider-specific statement is written directly.
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("ALTER TABLE Customers DROP COLUMN Name");

    // Down cannot bring the data back: it only restores the column's shape.
    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.AddColumn<string>(name: "Name", table: "Customers", nullable: false, defaultValue: "");
}

// A database that lives as long as the helper; contexts of every stage share its connection.
public sealed class MigratedDb : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public MigratedDb() => _connection.Open();

    public SqliteConnection Connection => _connection;

    public SchemaContext Schema()
    {
        return new SchemaContext(new DbContextOptionsBuilder<SchemaContext>().UseSqlite(_connection).Options);
    }

    public TContext App<TContext>() where TContext : DbContext
        => (TContext)Activator.CreateInstance(typeof(TContext), new DbContextOptionsBuilder<TContext>().UseSqlite(_connection).Options)!;

    // Migrate up (or down) to a target migration; null means the latest.
    public void MigrateTo(string? target)
    {
        using SchemaContext context = Schema();
        IMigrator migrator = context.GetService<IMigrator>();
        migrator.Migrate(target);
    }

    public string[] Columns()
    {
        using SchemaContext context = Schema();
        return context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM pragma_table_info('Customers') ORDER BY cid").ToArray();
    }

    public void Dispose() => _connection.Dispose();
}
```

## Что отличает production

Аналогия: ремонт дороги. На пустой улице (разработка) можно перекрыть движение, перекопать и заасфальтировать. На магистрали (production) ремонт ведут по полосам, пропуская транспорт, и заранее проверяют схему объезда. Для миграций это означает четыре отличия:

- **Автоматизация.** Базу меняет конвейер выката с отдельной учётной записью, а не человек с ноутбука.
- **Предварительная проверка.** Изменение смотрят заранее (скрипт), а не «увидят по ходу».
- **Параллельные версии.** Во время выкатывания старая и новая версии приложения работают одновременно с одной базой.
- **Возможность исправления.** Нужен план отката или «исправления вперёд» на случай ошибки.

## Способы применить миграции

| Способ | Когда | Команда или вызов |
|---|---|---|
| Бандл миграций (bundle) | автоматический выкат | `dotnet ef migrations bundle --output artifacts/efbundle`, запуск `efbundle --connection "..."` |
| SQL-скрипт | нужен просмотр, правка или передача администратору БД | `dotnet ef migrations script --idempotent --output artifacts/migrations.sql` |
| `dotnet ef database update` | разработка | не годится для управления production |
| `Migrate()` при старте приложения | прототипы; в production осторожно | `context.Database.Migrate()` |

Бандл — исполняемый файл с миграциями: его собирают на этапе сборки и запускают на этапе выкатывания, ему не нужны ни исходники, ни SDK. Идемпотентный скрипт проверяет по таблице `__EFMigrationsHistory`, что уже применено, и выполняет только недостающее: один и тот же скрипт безопасно запускать повторно. Документация EF Core советует не запускать миграции из точки входа каждой реплики приложения (две реплики начнут менять схему одновременно) и применять их отдельной учётной записью с правами на схему, а не учётной записью самого приложения, у которой должны быть минимальные права.

## Скрипт между двумя миграциями

Скрипт, который можно прочитать до выката, строится между двумя миграциями: `dotnet ef migrations script AddNewTables AddAuditTable`; если `from` новее `to`, получится скрипт отката. То же самое делает сервис `IMigrator` в коде. Файл `Ex01_ExpandContract.cs`:

```csharp
// Example: a zero-downtime rename (expand, migrate, contract), the cost of Down, and scripts.
// Module: entity-framework-core/18-migrations-in-production (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Examples;

public static class ExpandContractExamples
{
    // Three releases against one live database: old app, bridge app, new app.
    public static (string[] afterExpand, string[] oldAppSees, string[] newAppSees, string[] afterContract) RenameColumn()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Create);
        using (OldAppContext old = db.App<OldAppContext>())
        {
            old.Customers.Add(new OldCustomer { Name = "Ada" });
            old.SaveChanges();
        }

        // Expand: the old release is still running and does not notice the new column.
        db.MigrateTo(Ids.Expand);
        string[] afterExpand = db.Columns();
        using (OldAppContext old = db.App<OldAppContext>())
        {
            old.Customers.Add(new OldCustomer { Name = "Linus" });
            old.SaveChanges();
        }

        // The bridge release writes both columns, so new rows are complete in both.
        using (BridgeAppContext bridge = db.App<BridgeAppContext>())
        {
            bridge.Customers.Add(new BridgeCustomer { Name = "Grace", FullName = "Grace" });
            bridge.SaveChanges();
        }

        string[] oldAppSees;
        using (OldAppContext old = db.App<OldAppContext>())
        {
            oldAppSees = old.Customers.OrderBy(c => c.Id).Select(c => c.Name).ToArray();
        }

        // Rows the old release wrote after the migration still need the copy: a second backfill.
        using (BridgeAppContext bridge = db.App<BridgeAppContext>())
        {
            bridge.Customers.Where(c => c.FullName == null).ExecuteUpdate(s => s.SetProperty(c => c.FullName, c => c.Name));
        }

        // Contract: the old columns go away only after the old release is retired.
        db.MigrateTo(Ids.Contract);
        string[] afterContract = db.Columns();
        using SchemaContext schema = db.Schema();
        string[] newAppSees = schema.Customers.OrderBy(c => c.Id).Select(c => c.FullName).ToArray();
        return (afterExpand, oldAppSees, newAppSees, afterContract);
    }

    // Contracting too early breaks the release that is still running.
    public static string ContractTooEarly()
    {
        using var db = new MigratedDb();
        db.MigrateTo(null);
        using OldAppContext old = db.App<OldAppContext>();
        try
        {
            _ = old.Customers.ToList();
            return "no error";
        }
        catch (Microsoft.Data.Sqlite.SqliteException e)
        {
            return e.Message;
        }
    }

    // Down brings back the column's shape, not its data.
    public static (string[] before, string[] after) DownLosesData()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Expand);
        using (SchemaContext context = db.Schema())
        {
            context.Database.ExecuteSql($"INSERT INTO Customers (Name, FullName) VALUES ('Ada', 'Ada')");
        }

        string[] before = ReadName(db);
        db.MigrateTo(Ids.Contract);
        db.MigrateTo(Ids.Expand);
        return (before, ReadName(db));
    }

    static string[] ReadName(MigratedDb db)
    {
        using SchemaContext context = db.Schema();
        return context.Database.SqlQueryRaw<string>("SELECT Name AS \"Value\" FROM Customers").ToArray();
    }

    // The migration list: what is applied and what is pending.
    public static (string[] applied, string[] pending) Status()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Expand);
        using SchemaContext context = db.Schema();
        return (context.Database.GetAppliedMigrations().ToArray(), context.Database.GetPendingMigrations().ToArray());
    }

    // The script between two migrations: what a DBA would review before the release.
    public static string[] ScriptBetween()
    {
        using var db = new MigratedDb();
        using SchemaContext context = db.Schema();
        IMigrator migrator = context.GetService<IMigrator>();
        string script = migrator.GenerateScript(Ids.Create, Ids.Contract);
        return script.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith("--")).ToArray();
    }

    // Not every provider can write an idempotent script.
    public static string IdempotentOnSqlite()
    {
        using var db = new MigratedDb();
        using SchemaContext context = db.Schema();
        IMigrator migrator = context.GetService<IMigrator>();
        try
        {
            migrator.GenerateScript(Ids.Create, Ids.Expand, MigrationsSqlGenerationOptions.Idempotent);
            return "generated";
        }
        catch (NotSupportedException e)
        {
            return e.Message;
        }
    }
}
```

Часть `Program.cs`:

```csharp
using Examples;

foreach (var line in ExpandContractExamples.ScriptBetween())
    Console.WriteLine(line);
```

```text
BEGIN TRANSACTION;
ALTER TABLE "Customers" ADD "FullName" TEXT NULL;
UPDATE Customers SET FullName = Name
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260102000000_AddFullName', '<версия EF Core>');
COMMIT;
BEGIN TRANSACTION;
ALTER TABLE Customers DROP COLUMN Name
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260103000000_DropName', '<версия EF Core>');
COMMIT;
```

Разбор. Скрипт между миграциями `Create` и `DropName` содержит две миграции, каждая обёрнута в свою транзакцию ([модуль 10](../10-transactions/basics.ru.md)): если одна не применится, откатится только она. Строки `INSERT INTO "__EFMigrationsHistory"` фиксируют применённую миграцию (`<версия EF Core>` — версия пакета, у читателя будет своя); такой скрипт читает человек до выката. В выводе опущены пустые строки и комментарии.

## Какие миграции применены

Перед выкатом и после него полезно знать состояние базы:

```csharp
var (applied, pending) = ExpandContractExamples.Status();
Console.WriteLine($"[{string.Join(", ", applied)}] [{string.Join(", ", pending)}]");
```

```text
[20260101000000_Create, 20260102000000_AddFullName] [20260103000000_DropName]
```

`GetAppliedMigrations()` вернул применённые (`Create`, `AddFullName`), `GetPendingMigrations()` — ожидающие (`DropName`). По списку ожидающих можно решить, нужно ли что-то выполнять.

## Переименование столбца без остановки

Простейшее переименование (`RenameColumn`) в рабочей среде опасно: во время выката старая версия приложения ещё читает `Name`, а новая уже ждёт `FullName`. Если столбец переименовать одной миграцией, одна из версий обязательно сломается. Безопасный путь называется **expand/contract** («расширить, затем сжать»): изменение разбивают на несколько совместимых шагов, каждый из которых работает и со старой, и с новой версией приложения.

```mermaid
flowchart LR
    A["Релиз 1: expand<br/>добавить FullName,<br/>скопировать данные"] --> B["Релиз 2: переходный<br/>приложение пишет<br/>оба столбца"] --> C["Релиз 3: contract<br/>удалить Name,<br/>когда старой версии нет"]
```

Метод `RenameColumn` проигрывает все три релиза на одной базе:

```csharp
var (afterExpand, oldAppSees, newAppSees, afterContract) = ExpandContractExamples.RenameColumn();
Console.WriteLine($"[{string.Join(", ", afterExpand)}]");
Console.WriteLine($"[{string.Join(", ", oldAppSees)}]");
Console.WriteLine($"[{string.Join(", ", newAppSees)}]");
Console.WriteLine($"[{string.Join(", ", afterContract)}]");
```

```text
[Id, Name, FullName]
[Ada, Linus, Grace]
[Ada, Linus, Grace]
[Id, FullName]
```

Разбор по строкам:

1. `[Id, Name, FullName]` — после первой миграции (**expand**) в таблице оба столбца: `FullName` добавлен как необязательный (`NULL`), это дешёвая операция, а старая версия приложения её не замечает. Данные скопированы командой `UPDATE Customers SET FullName = Name`.
2. `[Ada, Linus, Grace]` — старая версия по-прежнему видит все три строки через `Name`, в том числе добавленную переходной версией (`Grace`): переходная версия пишет **оба** столбца.
3. `[Ada, Linus, Grace]` — новая версия читает те же имена из `FullName`. Строка `Linus` добавлена старым приложением уже после копирования, у неё `FullName` пуст; её исправил повторный перенос данных (`ExecuteUpdate` с условием `FullName == null`).
4. `[Id, FullName]` — на третьем шаге (**contract**) старый столбец `Name` удалён, когда старой версии в работе уже нет.

Если удалить `Name` слишком рано, пока старая версия ещё работает, она сразу ломается:

```csharp
Console.WriteLine(ExpandContractExamples.ContractTooEarly());
```

```text
SQLite Error 1: 'no such column: c.Name'.
```

Теперь про откат. Метод `Down` у миграции `DropName` возвращает форму столбца, но не данные:

```csharp
var (before, after) = ExpandContractExamples.DownLosesData();
Console.WriteLine($"[{string.Join(", ", before)}] [{string.Join(", ", after)}]");
```

```text
[Ada] []
```

До отката в `Name` лежало `Ada`. После `DropName` и возврата `Down` столбец вернулся, но со значением по умолчанию: вместо `Ada` в нём пустая строка (`[]` в выводе — один элемент `""`). Исходных данных у базы больше нет. Поэтому откат, который удаляет столбцы, нельзя считать откатом данных: перед такими миграциями делают резервную копию, а рабочую среду чаще исправляют новой миграцией вперёд.

## Возможности зависят от провайдера

Идемпотентный скрипт SQLite не поддерживает:

```csharp
Console.WriteLine(ExpandContractExamples.IdempotentOnSqlite());
```

```text
Generating idempotent scripts for migrations is not currently supported for SQLite. See https://go.microsoft.com/fwlink/?LinkId=723262 for more information and examples.
```

Возможности остальных провайдеров свои, их смотрят в документации провайдера. Поэтому проверка миграций только на SQLite не заменяет проверку на целевом сервере (см. [тестирование](../14-testing/basics.ru.md)): типы, блокировки при `ALTER TABLE` и поддержка транзакций DDL у разных СУБД разные.

## Когда использовать

| Ситуация | Что взять |
|---|---|
| Автоматический выкат в конвейере | бандл миграций отдельным шагом |
| Администратор БД должен просмотреть изменения | идемпотентный SQL-скрипт |
| Локальная разработка, тестовые базы | `dotnet ef database update` |
| Прототип с одной репликой | `Migrate()` при старте (осознанно) |
| Переименование или удаление столбца с живой нагрузкой | expand/contract в несколько релизов |
| Большая таблица, длинная операция | пачки и окна обслуживания ([продвинутая теория](advanced.ru.md)) |
| Сервис можно остановить на время выката | одна миграция и остановка (проще) |

| Критерий | Бандл | SQL-скрипт | `Migrate()` при старте |
|---|---|---|---|
| Нужен SDK на сервере | нет | нет | нет (код приложения) |
| Можно просмотреть до выката | нет | да | нет |
| Автоматизация | высокая | средняя | высокая |
| Риск гонки между репликами | нет (один запуск) | нет | да |
| Права | отдельная учётная запись | отдельная | учётная запись приложения (избыточные права) |

Разные подходы к развёртыванию (синее/зелёное, поэтапные выкаты) описаны в треке [CI/CD](../../../cicd/modules/11-deployment-strategies/overview.ru.md); причины, по которым схема и код выкатываются отдельно, — в треке [системного проектирования](../../../system-design/overview.ru.md). В Django и Rails те же шаги называют «безопасными миграциями» (safe migrations), а инструменты вроде Flyway и Liquibase в Java-мире выполняют эту роль для скриптов.

## Попробуйте сами

<details>
<summary>1. Что произойдёт, если выполнить <code>contract</code> (удалить <code>Name</code>) в одном релизе с <code>expand</code>?</summary>

Старая версия приложения, которая ещё работает во время выката, обратится к `Name` и упадёт с «no such column» (как в `ContractTooEarly`). Expand и contract разделяют по релизам именно для того, чтобы между ними старой версии уже не было.

</details>

<details>
<summary>2. Почему <code>Migrate()</code> в <code>Main</code> опасен при нескольких репликах?</summary>

Все реплики стартуют почти одновременно и пытаются применять одни и те же миграции параллельно: возможны гонки и блокировки. К тому же приложению придётся выдать права на изменение схемы. Лучше применять миграции отдельным шагом конвейера (бандл или скрипт) до запуска реплик.

</details>

<details>
<summary>3. Зачем скрипт делают идемпотентным?</summary>

Идемпотентный скрипт проверяет по `__EFMigrationsHistory`, какие миграции уже применены, и пропускает их: его безопасно запускать на любой базе и повторно, независимо от её текущего состояния. Провайдер SQLite такие скрипты не поддерживает.

</details>

## Типичные ошибки новичков

- ❌ `Migrate()` в `Main` при нескольких репликах → ✅ отдельный шаг выката: бандл или скрипт.
- ❌ Переименовать или удалить столбец одной миграцией при работающей старой версии → ✅ expand/contract.
- ❌ Применять миграции учётной записью приложения → ✅ отдельная учётная запись с правами на схему.
- ❌ Считать `Down` резервной копией → ✅ откат формы, но не данных: бэкап до выката.
- ❌ Проверять миграции только на SQLite при другой СУБД в проде → ✅ прогон на целевой СУБД.
- ❌ Не смотреть скрипт перед выкатом → ✅ прочитайте SQL: он покажет блокирующие операции.

## Итоги

- В production миграции применяет конвейер: бандл или идемпотентный скрипт, отдельной учётной записью.
- `database update` — для разработки, `Migrate()` при старте — осознанный компромисс для прототипов.
- Скрипт между миграциями и списки применённых и ожидающих позволяют проверить изменение до выката.
- Опасные изменения схемы (переименование, удаление) делают по схеме expand/contract в несколько релизов.
- `Down` возвращает форму, но не данные; провайдеры отличаются возможностями, поэтому проверяют на целевой СУБД.

**Дальше:** трек пройден. Закрепите материал в [квизе](quiz.ru.md) и [упражнениях](exercises.ru.md) этого модуля, а [продвинутая теория](advanced.ru.md) разбирает заполнение больших таблиц пачками и автоматическую проверку миграций.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — expand/contract в три релиза, заполнение пачками, проверка миграций
- До этого: [17 · Шаблоны и архитектура](../17-patterns-and-architecture/basics.ru.md)
- [06 · Миграции](../06-migrations/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)

## Источники

- [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Managing migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
