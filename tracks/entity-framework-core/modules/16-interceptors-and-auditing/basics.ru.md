---
title: "Перехватчики и аудит: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, audit, soft-delete, savechanges-interceptor, global-query-filters]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Перехватчики и аудит: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Сохранение данных](../04-saving-data/basics.ru.md), [08 · Отслеживание изменений](../08-change-tracking/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Во многих приложениях есть правила, которые должны выполняться при каждом сохранении: у каждой строки есть время создания и изменения, удалённые записи не стираются, а помечаются, все изменения попадают в журнал. Если реализовывать их в каждом месте, где вызывается `SaveChanges`, правило обязательно забудут в одном из сотни мест. Этот модуль показывает, как задать такое правило один раз с помощью перехватчика (interceptor) и как EF Core применяет его ко всем сохранениям.

Модуль отвечает на вопросы:

1. **Что такое перехватчик** и как его подключить.
2. **Как автоматически проставлять метки времени** создания и изменения.
3. **Как реализовать мягкое удаление** (пометка вместо `DELETE`).
4. **Как вести журнал аудита** в той же транзакции, что и данные.
5. **Что перехватчик не перехватывает.**

После модуля можно вынести сквозные правила сохранения из прикладного кода в одно место. Следующий шаг — [шаблоны и архитектура](../17-patterns-and-architecture/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) с пакетом `Microsoft.EntityFrameworkCore.Sqlite`. Положите рядом с `Program.cs` файлы `Mem.cs`, `Notes.cs`, `Interceptors.cs`, `Ex01_Interceptors.cs` и `Ex02_CommandsAndEvents.cs` из [code/Examples/](code/Examples/); тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Модель — заметки (`Note`), которые аудируются, удаляются мягко и принадлежат арендатору. Помощник `Mem<TContext>` создаёт базу SQLite в памяти и принимает дополнительную настройку параметров (чтобы подключить перехватчики):

```csharp
// Helper: a context over a private in-memory SQLite database that lives as long as the helper.
// Module: entity-framework-core/16-interceptors-and-auditing
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public sealed class Mem<TContext> : IDisposable where TContext : DbContext
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");
    readonly Func<DbContextOptions<TContext>, TContext> _factory;
    readonly Action<DbContextOptionsBuilder<TContext>>? _configure;

    public Mem(Func<DbContextOptions<TContext>, TContext> factory, Action<DbContextOptionsBuilder<TContext>>? configure = null)
    {
        _factory = factory;
        _configure = configure;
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

        _configure?.Invoke(builder);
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

Модель:

```csharp
// Shared model for the examples: notes that are audited, soft-deleted and owned by a tenant.
// Module: entity-framework-core/16-interceptors-and-auditing
using Microsoft.EntityFrameworkCore;

namespace Examples;

public interface IAuditable
{
    DateTime CreatedAt { get; set; }

    DateTime UpdatedAt { get; set; }
}

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }

    DateTime? DeletedAt { get; set; }
}

public interface ITenantOwned
{
    string TenantId { get; set; }
}

// The context tells interceptors which tenant is current.
public interface ITenantContext
{
    string TenantId { get; }
}

public class Note : IAuditable, ISoftDeletable, ITenantOwned
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string TenantId { get; set; } = "t1";
}

public class AuditEntry
{
    public int Id { get; set; }

    public required string Entity { get; set; }

    public string? Key { get; set; }

    public required string Action { get; set; }

    public string Changes { get; set; } = "";
}

public class NotesContext(DbContextOptions<NotesContext> options) : DbContext(options), ITenantContext
{
    // A filter may read instance members of the context: EF turns them into query parameters.
    public string TenantId { get; set; } = "t1";

    public DbSet<Note> Notes => Set<Note>();

    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Note>(b =>
        {
            b.HasQueryFilter("Tenant", n => n.TenantId == TenantId);
            b.HasQueryFilter("SoftDelete", n => !n.IsDeleted);
        });
    }
}

// A clock the tests can move: interceptors take TimeProvider instead of DateTime.UtcNow.
public sealed class ManualClock(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;

    public override DateTimeOffset GetUtcNow() => Now;
}
```

Свойства `CreatedAt`/`UpdatedAt`, `IsDeleted`/`DeletedAt` и `TenantId` описаны интерфейсами, чтобы один перехватчик работал со всеми сущностями, которые их реализуют. `ManualClock` — управляемые часы: перехватчики берут время из `TimeProvider`, а не из `DateTime.UtcNow`, потому что иначе результат нельзя проверить тестом.

## Что такое перехватчик

Аналогия: таможенный пост на дороге. Каждая машина проезжает через него, и инспектор может поставить штамп, осмотреть груз или не пропустить. Водителю не нужно вспоминать про пост: он стоит на дороге всегда. **Перехватчик** (interceptor) — класс, методы которого EF Core вызывает сам в определённый момент: до и после сохранения, при выполнении команды, при открытии соединения. Его регистрируют один раз в параметрах контекста:

```csharp
optionsBuilder.AddInterceptors(new AuditStampInterceptor(TimeProvider.System));
```

```mermaid
flowchart LR
    A["context.SaveChanges()"] --> I1["Перехватчик:<br/>SavingChanges"]
    I1 --> C["EF Core строит и<br/>отправляет команды"]
    C --> I2["Перехватчик:<br/>SavedChanges"]
    I2 --> R["Возврат в код"]
```

Для сохранения базовый класс — `SaveChangesInterceptor`. Метод `SavingChanges` вызывается до записи, `SavedChanges` — после; у каждого есть асинхронная пара (`SavingChangesAsync`). Через `eventData.Context` перехватчик получает контекст и его `ChangeTracker` ([модуль 08](../08-change-tracking/basics.ru.md)): так он видит все объекты, которые сейчас будут записаны.

Файл `Interceptors.cs` содержит все перехватчики модуля, файл `Ex01_Interceptors.cs` — примеры их применения:

```csharp
// Interceptors used by the examples: audit stamps, soft delete, audit log, tenant stamp, command tag, read-only guard.
// Module: entity-framework-core/16-interceptors-and-auditing
using System.Data.Common;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

// Fills CreatedAt/UpdatedAt for every IAuditable entity being saved.
public sealed class AuditStampInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Stamp(eventData.Context);
        return ValueTask.FromResult(result);
    }

    void Stamp(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        DateTime now = clock.GetUtcNow().UtcDateTime;
        foreach (var entry in context.ChangeTracker.Entries<IAuditable>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }
}

// The same stamping, but only the synchronous method is overridden: SaveChangesAsync is not intercepted.
public sealed class SyncOnlyStampInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        foreach (var entry in eventData.Context!.ChangeTracker.Entries<IAuditable>().Where(e => e.State == EntityState.Added))
        {
            entry.Entity.CreatedAt = clock.GetUtcNow().UtcDateTime;
        }

        return result;
    }
}

// Turns Remove into an UPDATE that sets IsDeleted.
public sealed class SoftDeleteInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Convert(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Convert(eventData.Context);
        return ValueTask.FromResult(result);
    }

    void Convert(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<ISoftDeletable>().Where(e => e.State == EntityState.Deleted))
        {
            entry.State = EntityState.Modified;
            entry.Entity.IsDeleted = true;
            entry.Entity.DeletedAt = clock.GetUtcNow().UtcDateTime;
        }
    }
}

// Writes one AuditEntry per changed Note in the same SaveChanges, so both succeed or fail together.
public sealed class AuditLogInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Log(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Log(eventData.Context);
        return ValueTask.FromResult(result);
    }

    static void Log(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        List<AuditEntry> entries = [];
        foreach (var entry in context.ChangeTracker.Entries<Note>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            {
                string changes = entry.State switch
                {
                    EntityState.Added => $"Title={entry.Property(n => n.Title).CurrentValue}",
                    EntityState.Deleted => $"Title={entry.Property(n => n.Title).OriginalValue}",
                    _ => string.Join(", ", entry.Properties
                        .Where(p => p.IsModified && !Equals(p.OriginalValue, p.CurrentValue))
                        .Select(p => $"{p.Metadata.Name}: {Show(p.OriginalValue)} -> {Show(p.CurrentValue)}")),
                };

                // The key of an Added row is not known yet (generated by the database).
                string? key = entry.State == EntityState.Added ? null : entry.Entity.Id.ToString();
                entries.Add(new AuditEntry { Entity = nameof(Note), Key = key, Action = entry.State.ToString(), Changes = changes });
            }
        }

        context.Set<AuditEntry>().AddRange(entries);
    }

    // Culture-independent text, so the audit trail reads the same on every server.
    static string Show(object? value) => value is null ? "null" : Convert.ToString(value, CultureInfo.InvariantCulture)!;
}

// Sets TenantId on new rows from the context, so application code cannot forget it.
public sealed class TenantStampInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is ITenantContext tenant)
        {
            foreach (var entry in eventData.Context.ChangeTracker.Entries<ITenantOwned>().Where(e => e.State == EntityState.Added))
            {
                entry.Entity.TenantId = tenant.TenantId;
            }
        }

        return result;
    }
}

// Appends a comment to every query so the DBA can tell where it came from; records the final text.
public sealed class CommandTagInterceptor(string tag) : DbCommandInterceptor
{
    public List<string> Commands { get; } = [];

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        command.CommandText = $"-- source: {tag}{Environment.NewLine}{command.CommandText}";
        Commands.Add(command.CommandText);
        return result;
    }

    // INSERT, UPDATE and DELETE (SaveChanges, ExecuteUpdate) go through ExecuteNonQuery, not through the reader.
    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
    {
        command.CommandText = $"-- source: {tag}{Environment.NewLine}{command.CommandText}";
        Commands.Add(command.CommandText);
        return result;
    }
}

// Cancels SaveChanges without an error: the caller gets 0 rows and nothing is written.
public sealed class ReadOnlyInterceptor : SaveChangesInterceptor
{
    public bool Enabled { get; set; } = true;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        => Enabled ? InterceptionResult<int>.SuppressWithResult(0) : result;
}

// Counts saves. One instance is registered once and serves every context built from those options.
public sealed class SaveCounterInterceptor : SaveChangesInterceptor
{
    int _count;

    public int Count => _count;

    // Interlocked: several contexts may save at the same time through the same instance.
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Interlocked.Increment(ref _count);
        return result;
    }
}
```

```csharp
// Example: SaveChanges interceptors - audit stamps, soft delete, audit log, tenant stamp, read-only guard.
// Module: entity-framework-core/16-interceptors-and-auditing (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public static class SaveInterceptorExamples
{
    public static readonly DateTimeOffset Start = new(2026, 1, 1, 10, 0, 0, TimeSpan.Zero);

    public static Mem<NotesContext> Db(params IInterceptor[] interceptors)
        => new(o => new NotesContext(o), b => b.AddInterceptors(interceptors));

    // CreatedAt is set once, UpdatedAt on every change.
    public static (DateTime created, DateTime updated) Stamps()
    {
        var clock = new ManualClock(Start);
        using var db = Db(new AuditStampInterceptor(clock));
        using NotesContext context = db.Create();
        var note = new Note { Title = "first" };
        context.Notes.Add(note);
        context.SaveChanges();

        clock.Now = Start.AddDays(1);
        note.Title = "second";
        context.SaveChanges();
        return (note.CreatedAt, note.UpdatedAt);
    }

    // Remove() becomes UPDATE ... SET IsDeleted = 1; the global filter hides the row.
    public static (string[] visible, string[] all, bool deletedFlag) SoftDelete()
    {
        var clock = new ManualClock(Start);
        using var db = Db(new SoftDeleteInterceptor(clock));
        using NotesContext context = db.Create();
        context.Notes.AddRange(new Note { Title = "keep" }, new Note { Title = "drop" });
        context.SaveChanges();

        Note drop = context.Notes.Single(n => n.Title == "drop");
        context.Notes.Remove(drop);
        context.SaveChanges();

        string[] visible = context.Notes.OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        string[] all = context.Notes.IgnoreQueryFilters(["SoftDelete"]).OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        return (visible, all, drop.IsDeleted);
    }

    // The audit rows are written by the same SaveChanges as the data they describe.
    public static string[] AuditLog()
    {
        var clock = new ManualClock(Start);
        using var db = Db(new SoftDeleteInterceptor(clock), new AuditStampInterceptor(clock), new AuditLogInterceptor());
        using NotesContext context = db.Create();
        var note = new Note { Title = "draft" };
        context.Notes.Add(note);
        context.SaveChanges();

        clock.Now = Start.AddHours(1);
        note.Title = "final";
        context.SaveChanges();

        context.Notes.Remove(note);
        context.SaveChanges();
        return context.AuditEntries.OrderBy(a => a.Id).AsEnumerable().Select(a => $"{a.Action} {a.Key ?? "-"} {a.Changes}").ToArray();
    }

    // Each context stamps its own tenant and sees only its rows.
    public static (string[] t1, string[] t2, string[] everyone, string stamped) Tenants()
    {
        using var db = Db(new TenantStampInterceptor());
        using (NotesContext a = db.Create())
        {
            a.TenantId = "t1";
            a.Notes.AddRange(new Note { Title = "a1" }, new Note { Title = "a2" });
            a.SaveChanges();
        }

        using (NotesContext b = db.Create())
        {
            b.TenantId = "t2";
            b.Notes.Add(new Note { Title = "b1" });
            b.SaveChanges();
        }

        using NotesContext reader = db.Create();
        reader.TenantId = "t1";
        string[] t1 = reader.Notes.OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        reader.TenantId = "t2";
        // Same context, new tenant: the filter value is re-read for each query.
        string[] t2 = reader.Notes.OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        string[] everyone = reader.Notes.IgnoreQueryFilters(["Tenant"]).OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        return (t1, t2, everyone, reader.Notes.IgnoreQueryFilters().Single(n => n.Title == "b1").TenantId);
    }

    // SuppressWithResult cancels the save: no exception, no row.
    public static (int returned, int rows) ReadOnly()
    {
        using var db = Db(new ReadOnlyInterceptor());
        using NotesContext context = db.Create();
        context.Notes.Add(new Note { Title = "blocked" });
        int returned = context.SaveChanges();
        return (returned, context.Notes.IgnoreQueryFilters().Count());
    }

    // Overriding only the sync method leaves SaveChangesAsync unintercepted.
    public static async Task<(bool syncStamped, bool asyncStamped)> SyncOnlyMissesAsync()
    {
        var clock = new ManualClock(Start);
        using var db = Db(new SyncOnlyStampInterceptor(clock));
        using NotesContext context = db.Create();
        var viaSync = new Note { Title = "sync" };
        context.Notes.Add(viaSync);
        context.SaveChanges();

        var viaAsync = new Note { Title = "async" };
        context.Notes.Add(viaAsync);
        await context.SaveChangesAsync();
        return (viaSync.CreatedAt != default, viaAsync.CreatedAt != default);
    }
}
```

## Метки времени

Перехватчик `AuditStampInterceptor` перебирает все объекты `IAuditable` в трекере: у новых ставит `CreatedAt` и `UpdatedAt`, у изменённых только `UpdatedAt`. Часть `Program.cs`:

```csharp
using Examples;

var (created, updated) = SaveInterceptorExamples.Stamps();
Console.WriteLine($"{created:yyyy-MM-dd HH:mm} / {updated:yyyy-MM-dd HH:mm}");
```

```text
2026-01-01 10:00 / 2026-01-02 10:00
```

Метод `Stamps` добавляет заметку в 10:00 первого января и меняет её заголовок на следующий день: `CreatedAt` остался на первой дате, `UpdatedAt` сдвинулся на вторую. Код приложения не упоминает метки: достаточно `Add` и `SaveChanges`. Время берётся из `TimeProvider` (в тесте это `ManualClock`), поэтому результат повторяем.

## Мягкое удаление

**Мягкое удаление** (soft delete) — вместо `DELETE` строка помечается флагом `IsDeleted`: данные остаются для восстановления и истории. Перехватчик `SoftDeleteInterceptor` превращает состояние `Deleted` в `Modified` и ставит флаг и время:

```csharp
entry.State = EntityState.Modified;
entry.Entity.IsDeleted = true;
entry.Entity.DeletedAt = now;
```

Чтобы помеченные строки не попадали в обычные запросы, на сущность вешают **глобальный фильтр запроса** (global query filter): условие, которое EF Core добавляет в каждый запрос по этой сущности. В `NotesContext` это `HasQueryFilter("SoftDelete", n => !n.IsDeleted)` (подробности фильтров — в [экспертной теории модуля 11](../11-advanced-modeling/expert.ru.md)).

```csharp
var (visible, all, flag) = SaveInterceptorExamples.SoftDelete();
Console.WriteLine($"[{string.Join(", ", visible)}] [{string.Join(", ", all)}] {flag}");
```

```text
[keep] [keep, drop] True
```

После `Remove` обычный запрос вернул `[keep]`: удалённая заметка скрыта фильтром. Запрос с `IgnoreQueryFilters(["SoftDelete"])` вернул обе заметки: строка на месте. Флаг `IsDeleted` у объекта равен `True`. Для кода приложения всё выглядит как обычное удаление.

## Журнал аудита

**Журнал аудита** (audit log) — таблица, где записано, кто, когда и что изменил. Если писать его отдельным вызовом после `SaveChanges`, возможны рассинхронизации: данные сохранились, а запись об этом нет (или наоборот). Перехватчик `AuditLogInterceptor` добавляет записи `AuditEntry` в контекст во время `SavingChanges`, поэтому они уходят **той же командой сохранения, в той же транзакции** ([модуль 10](../10-transactions/basics.ru.md)): либо данные и журнал вместе, либо ничего.

```csharp
foreach (var line in SaveInterceptorExamples.AuditLog())
    Console.WriteLine(line);
```

```text
Added - Title=draft
Modified 1 Title: draft -> final, UpdatedAt: 01/01/2026 10:00:00 -> 01/01/2026 11:00:00
Modified 1 DeletedAt: null -> 01/01/2026 11:00:00, IsDeleted: False -> True
```

Разбор: три сохранения дали три записи. Добавление не знает ключа (`-`): его выдаёт база уже после записи. Правка показывает, какие свойства изменились и как (`Title: draft -> final`), в том числе служебные `UpdatedAt`. Удаление записано как изменение: перехватчик мягкого удаления сработал первым и превратил `Deleted` в `Modified` (порядок регистрации перехватчиков имеет значение). Значения форматируются независимо от региональных настроек сервера (`CultureInfo.InvariantCulture`), чтобы журнал читался одинаково везде.

## Арендаторы, защита и команды

Тот же приём решает и другие сквозные задачи. Метод `Tenants` показывает **многоарендность** (multitenancy): несколько клиентов (арендаторов) делят одну базу, и каждый видит только свои строки. Перехватчик `TenantStampInterceptor` ставит `TenantId` из контекста у новых строк, а глобальный фильтр `n.TenantId == TenantId` скрывает чужие:

```csharp
var t = SaveInterceptorExamples.Tenants();
Console.WriteLine($"[{string.Join(", ", t.t1)}] [{string.Join(", ", t.t2)}] [{string.Join(", ", t.everyone)}] {t.stamped}");
```

```text
[a1, a2] [b1] [a1, a2, b1] t2
```

Арендатор `t1` видит свои две заметки, `t2` — одну; без фильтра видны все три, а `b1` проставлен арендатор `t2`. `ReadOnlyInterceptor` возвращает `SuppressWithResult(0)`: сохранение отменяется без исключения (результат `(0, 0)` — `SaveChanges` вернул `0` и строк в базе нет), так делают режим «только чтение». Наконец, `CommandTagInterceptor` (из `Ex02_CommandsAndEvents.cs`) дописывает к каждой команде комментарий об источнике, чтобы администратор базы видел, откуда пришёл запрос: `(1, True, -- source: learn-app)`.

## Что перехватчик делает не всегда

Перехватчик срабатывает только на тех путях, которые он перекрывает. Две типичные ловушки:

```csharp
Console.WriteLine(await SaveInterceptorExamples.SyncOnlyMissesAsync());
Console.WriteLine(CommandAndEventExamples.ExecuteUpdateBypass());
```

```text
(True, False)
(False, 1)
```

- `(True, False)`: перехватчик `SyncOnlyStampInterceptor` переопределяет только синхронный `SavingChanges`. Метка проставилась при `SaveChanges()` и **не проставилась** при `await SaveChangesAsync()`. Правило: переопределяйте и синхронную, и асинхронную версии.
- `(False, 1)`: `ExecuteUpdate` не проходит через `SaveChanges`, поэтому перехватчик меток не вызван (`False`: `UpdatedAt` не изменился), а перехватчик команд сработал (`1` команда `UPDATE`). Массовые операции нужно обрабатывать отдельно (в SQL или через перехватчик команд) — см. [экспертную теорию](expert.ru.md).

Перехватчик регистрируется для параметров контекста целиком, а не для отдельных запросов; один экземпляр обслуживает все контексты, созданные из этих параметров, поэтому его состояние должно быть потокобезопасным.

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Метки `CreatedAt`/`UpdatedAt` на всех таблицах | `SaveChangesInterceptor` + интерфейс |
| «Удалённые» записи нужно восстанавливать | мягкое удаление: перехватчик + глобальный фильтр |
| Журнал «кто и что изменил» | перехватчик, пишущий в ту же транзакцию |
| Несколько клиентов в одной базе | `TenantId` + фильтр + перехватчик |
| Логирование, комментарии, повторы команд | `DbCommandInterceptor` |
| Разовое правило в одном месте | обычный код, перехватчик не нужен |
| Поведение должно быть и в SQL-скриптах, и вне приложения | триггеры базы данных |

| Критерий | Перехватчик EF Core | Триггер БД | Код в сервисе |
|---|---|---|---|
| Где живёт | в приложении | в базе | в приложении, в каждом месте |
| Видит ли изменения вне приложения | нет | да | нет |
| Покрытие `ExecuteUpdate` / сырой SQL | нет (для `SaveChanges`) | да | нет |
| Версионирование и тестирование | вместе с кодом | отдельно, сложнее | вместе с кодом |
| Риск забыть правило | низкий | нет | высокий |

В других технологиях похожие приёмы: события `SaveChanges` в Entity Framework 6, `@PrePersist`/`@PreUpdate` в JPA, middleware и сигналы (`post_save`) в Django.

## Попробуйте сами

<details>
<summary>1. Что произойдёт, если зарегистрировать <code>AuditStampInterceptor</code> и вызвать <code>ExecuteUpdate</code> для заметок?</summary>

Метки не обновятся: `ExecuteUpdate` идёт мимо `SaveChanges`, и `SavingChanges` не вызывается (результат `ExecuteUpdateBypass` — `False`). Время нужно проставлять прямо в `SetProperty` команды.

</details>

<details>
<summary>2. Что вернёт <code>SaveChanges()</code> с <code>ReadOnlyInterceptor</code>, если добавлена одна заметка?</summary>

`0`, исключения нет: `SuppressWithResult(0)` отменяет сохранение. Заметка в базу не попадёт (`(0, 0)`).

</details>

<details>
<summary>3. Почему в журнале аудита у добавленной записи нет ключа?</summary>

Ключ выдаёт база при вставке, а перехватчик работает до неё: в момент `SavingChanges` у новой заметки `Id` ещё `0`. Чтобы записать ключ, журнал дополняют после сохранения (`SavedChanges`) или используют ключ, выданный приложением (например, `Guid`).

</details>

## Типичные ошибки новичков

- ❌ Переопределить только `SavingChanges` без `SavingChangesAsync` → ✅ реализуйте обе версии.
- ❌ Брать время из `DateTime.UtcNow` внутри перехватчика → ✅ `TimeProvider`, чтобы тест мог подменить часы.
- ❌ Хранить в перехватчике изменяемое состояние без защиты → ✅ один экземпляр обслуживает много контекстов: используйте `Interlocked` или сделайте его без состояния.
- ❌ Ждать, что перехватчик сработает на `ExecuteUpdate` → ✅ массовые операции обрабатывайте отдельно.
- ❌ Мягкое удаление без глобального фильтра → ✅ иначе «удалённые» строки попадут в запросы.
- ❌ Писать журнал аудита отдельным `SaveChanges` → ✅ в том же сохранении, чтобы данные и журнал были согласованы.

## Итоги

- Перехватчик — класс, который EF Core вызывает сам до и после сохранения, при выполнении команд и в других точках; регистрируется один раз в параметрах контекста.
- `SaveChangesInterceptor` позволяет менять объекты в трекере перед записью: метки времени, мягкое удаление, журнал, арендатор.
- Журнал аудита, добавленный в `SavingChanges`, сохраняется в одной транзакции с данными.
- Перехватчик не видит `ExecuteUpdate`/`ExecuteDelete` и синхронный путь, если не переопределён асинхронный.
- Время берут из `TimeProvider`, а состояние перехватчика делают безопасным для параллельных контекстов.

**Дальше:** сквозные правила вынесены из прикладного кода. Как организовать сам код приложения вокруг `DbContext` (репозитории, агрегаты, границы слоёв) — в [шаблонах и архитектуре](../17-patterns-and-architecture/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — журнал аудита, арендаторы, команды, события
- До этого: [15 · Внутреннее устройство](../15-internals/basics.ru.md)
- Следующий модуль: [17 · Шаблоны и архитектура](../17-patterns-and-architecture/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)

## Источники

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [Global query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
