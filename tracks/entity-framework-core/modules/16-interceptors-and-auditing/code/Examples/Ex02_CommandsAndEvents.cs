// Example: command interceptor (query tag) and the lighter-weight context and change tracker events.
// Module: entity-framework-core/16-interceptors-and-auditing (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class CommandAndEventExamples
{
    // The interceptor edits the command text before it reaches the database.
    public static (int commands, bool tagged, string firstLine) CommandTag()
    {
        var tag = new CommandTagInterceptor("learn-app");
        using var db = new Mem<NotesContext>(o => new NotesContext(o), b => b.AddInterceptors(tag));
        using NotesContext context = db.Create();
        tag.Commands.Clear();
        _ = context.Notes.Count();
        return (tag.Commands.Count, tag.Commands.All(c => c.StartsWith("-- source: learn-app")), tag.Commands[0].Split('\n')[0].TrimEnd());
    }

    // The built-in alternative for one query: TagWith.
    public static string TagWith()
    {
        using var db = new Mem<NotesContext>(o => new NotesContext(o));
        using NotesContext context = db.Create();
        return context.Notes.TagWith("dashboard: recent notes").ToQueryString().Split('\n').First(l => l.StartsWith("-- ")).TrimEnd();
    }

    // Events: no subclassing, but they see less than an interceptor and cannot change the result.
    public static string[] Events()
    {
        List<string> log = [];
        using var db = new Mem<NotesContext>(o => new NotesContext(o));
        using (NotesContext seed = db.Create())
        {
            seed.Notes.Add(new Note { Title = "seed" });
            seed.SaveChanges();
        }

        using NotesContext context = db.Create();
        context.SavingChanges += (_, _) => log.Add("SavingChanges");
        context.SavedChanges += (_, e) => log.Add($"SavedChanges({e.EntitiesSavedCount})");
        context.ChangeTracker.Tracked += (_, e) => log.Add($"Tracked({e.Entry.State}, fromQuery={e.FromQuery})");
        context.ChangeTracker.StateChanged += (_, e) => log.Add($"StateChanged({e.OldState}->{e.NewState})");

        Note note = context.Notes.Single();
        note.Title = "edited";
        context.SaveChanges();
        return log.ToArray();
    }

    // SaveChangesFailed fires on an exception; the exception still propagates.
    public static (string[] log, bool threw) Failure()
    {
        List<string> log = [];
        using var db = new Mem<NotesContext>(o => new NotesContext(o));
        using NotesContext context = db.Create();
        context.SaveChangesFailed += (_, e) => log.Add($"SaveChangesFailed({e.Exception.GetType().Name})");
        // A required column left null: SQLite refuses it.
        context.Notes.Add(new Note { Title = null! });
        bool threw = false;
        try
        {
            context.SaveChanges();
        }
        catch (DbUpdateException)
        {
            threw = true;
        }

        return (log.ToArray(), threw);
    }
    // ExecuteUpdate skips SaveChanges: the stamp interceptor never runs, the command interceptor still does.
    public static (bool stamped, int taggedCommands) ExecuteUpdateBypass()
    {
        var clock = new ManualClock(SaveInterceptorExamples.Start);
        var tag = new CommandTagInterceptor("bulk");
        using var db = new Mem<NotesContext>(o => new NotesContext(o), b => b.AddInterceptors(new AuditStampInterceptor(clock), tag));
        using NotesContext context = db.Create();
        context.Notes.Add(new Note { Title = "old" });
        context.SaveChanges();

        clock.Now = SaveInterceptorExamples.Start.AddDays(5);
        tag.Commands.Clear();
        context.Notes.ExecuteUpdate(s => s.SetProperty(n => n.Title, "new"));
        Note note = context.Notes.AsNoTracking().Single();
        return (note.UpdatedAt != SaveInterceptorExamples.Start.UtcDateTime, tag.Commands.Count(c => c.Contains("UPDATE")));
    }

    // The same interceptor instance sees the saves of different contexts.
    public static int SharedInstance()
    {
        var counter = new SaveCounterInterceptor();
        using var db = new Mem<NotesContext>(o => new NotesContext(o), b => b.AddInterceptors(counter));
        for (int i = 0; i < 2; i++)
        {
            using NotesContext context = db.Create();
            context.Notes.Add(new Note { Title = $"n{i}" });
            context.SaveChanges();
        }

        return counter.Count;
    }
}
