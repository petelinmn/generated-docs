// Solutions to the exercises of module entity-framework-core/16-interceptors-and-auditing.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Solutions;

// Exercise 1: refuse to save a note with a blank title.
public sealed class ValidationInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        foreach (var entry in eventData.Context!.ChangeTracker.Entries<Note>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified && string.IsNullOrWhiteSpace(entry.Entity.Title))
            {
                throw new InvalidOperationException("A note needs a title.");
            }
        }

        return result;
    }
}

public static class Exercises
{
    // Exercise 1: the message of the error raised for a blank title, and whether the row was written.
    public static (string message, int rows) BlankTitle()
    {
        using var db = SaveInterceptorExamples.Db(new ValidationInterceptor());
        using NotesContext context = db.Create();
        context.Notes.Add(new Note { Title = "  " });
        string message = Assert(() => context.SaveChanges());
        context.ChangeTracker.Clear();
        return (message, context.Notes.IgnoreQueryFilters().Count());
    }

    // Exercise 2: restore a soft-deleted note (clear the flag) and show it is visible again.
    public static (int before, int after) Restore()
    {
        var clock = new ManualClock(SaveInterceptorExamples.Start);
        using var db = SaveInterceptorExamples.Db(new SoftDeleteInterceptor(clock));
        using NotesContext context = db.Create();
        var note = new Note { Title = "back" };
        context.Notes.Add(note);
        context.SaveChanges();
        context.Notes.Remove(note);
        context.SaveChanges();
        int before = context.Notes.Count();

        Note deleted = context.Notes.IgnoreQueryFilters(["SoftDelete"]).Single();
        deleted.IsDeleted = false;
        deleted.DeletedAt = null;
        context.SaveChanges();
        return (before, context.Notes.Count());
    }

    // Exercise 3: how many audit rows does one SaveChanges with two edits write?
    public static int AuditRows()
    {
        using var db = SaveInterceptorExamples.Db(new AuditLogInterceptor());
        using NotesContext context = db.Create();
        Note a = new() { Title = "a" }, b = new() { Title = "b" };
        context.Notes.AddRange(a, b);
        context.SaveChanges();
        context.AuditEntries.RemoveRange(context.AuditEntries);
        context.SaveChanges();

        a.Title = "a2";
        b.Title = "b2";
        context.SaveChanges();
        return context.AuditEntries.Count(e => e.Action == "Modified");
    }

    // Exercise 4: notes visible to a tenant after another tenant added its own.
    public static int VisibleTo(string tenant)
    {
        using var db = SaveInterceptorExamples.Db(new TenantStampInterceptor());
        foreach (string t in new[] { "t1", "t1", "t2" })
        {
            using NotesContext writer = db.Create();
            writer.TenantId = t;
            writer.Notes.Add(new Note { Title = $"{t}-note" });
            writer.SaveChanges();
        }

        using NotesContext reader = db.Create();
        reader.TenantId = tenant;
        return reader.Notes.Count();
    }

    static string Assert(Action action)
    {
        try
        {
            action();
        }
        catch (InvalidOperationException e)
        {
            return e.Message;
        }

        return "";
    }
}
