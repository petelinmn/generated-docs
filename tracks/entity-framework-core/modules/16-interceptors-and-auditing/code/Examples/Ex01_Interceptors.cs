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
