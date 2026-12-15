// Example: three ways to isolate tests that share one database.
// Module: entity-framework-core/14-testing (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Isolation
{
    // Strategy 1: a fresh database per test. The most isolated, the most expensive.
    public static int FreshDatabasePerTest()
    {
        int leaked = 0;
        for (int i = 0; i < 2; i++)
        {
            using Mem<BlogContext> db = new(o => new BlogContext(o));
            using BlogContext context = db.Create();
            leaked += context.Users.Count();      // always 0: nothing from the previous test
            context.Users.Add(new User { Email = $"u{i}@x" });
            context.SaveChanges();
        }

        return leaked;
    }

    // Strategy 2: a shared database and a rolled-back transaction. Fast, but the code under test must not commit its own transaction.
    public static (int firstSees, int secondSees) SharedWithRollback()
    {
        using Mem<BlogContext> db = new(o => new BlogContext(o));
        int Run(string email)
        {
            using BlogContext context = db.Create();
            using var transaction = context.Database.BeginTransaction();
            int before = context.Users.Count();
            context.Users.Add(new User { Email = email });
            context.SaveChanges();
            transaction.Rollback();
            return before;
        }

        return (Run("a@x"), Run("b@x"));
    }

    // Strategy 3: a shared database and a cleanup between tests. Works when the code commits its own transactions.
    public static (int withoutCleanup, int withCleanup) SharedWithCleanup()
    {
        int Second(bool cleanup)
        {
            using Mem<BlogContext> db = new(o => new BlogContext(o));
            using (BlogContext first = db.Create())
            {
                first.Users.Add(new User { Email = "a@x" });
                first.SaveChanges();
            }

            if (cleanup)
            {
                using BlogContext c = db.Create();
                c.Posts.ExecuteDelete();       // children first
                c.Users.ExecuteDelete();
            }

            using BlogContext second = db.Create();
            return second.Users.Count();
        }

        return (Second(false), Second(true));
    }

    // A test that works with a stale tracker: the same context sees its own cached entity.
    public static (string? cached, string? fresh) StaleContext()
    {
        using Mem<BlogContext> db = new(o => new BlogContext(o));
        using BlogContext arrange = db.Create();
        arrange.Users.Add(new User { Email = "old@x" });
        arrange.SaveChanges();

        using (BlogContext other = db.Create())
        {
            other.Users.ExecuteUpdate(s => s.SetProperty(u => u.Email, "new@x"));
        }

        string? cached = arrange.Users.Single().Email;                         // the tracked instance wins
        string? fresh = arrange.Users.AsNoTracking().Single().Email;          // a fresh read sees the change
        return (cached, fresh);
    }
}
