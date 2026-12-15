// Example: a service under test, a fake clock, a rollback per test and a command-count guard.
// Module: entity-framework-core/14-testing (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

// A clock the test controls. In production use TimeProvider.System.
public sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

public class BlogService(BlogContext context, TimeProvider clock)
{
    // Returns false when the e-mail is taken (the unique index is the last line of defence).
    public bool Register(string email)
    {
        if (context.Users.Any(u => u.Email == email))
        {
            return false;
        }

        context.Users.Add(new User { Email = email });
        context.SaveChanges();
        return true;
    }

    public Post Publish(string email, string title)
    {
        User user = context.Users.Single(u => u.Email == email);
        var post = new Post { User = user, Title = title, CreatedAt = clock.GetUtcNow() };
        context.Posts.Add(post);
        context.SaveChanges();
        return post;
    }

    // Deliberately bad: one query per user (N+1).
    public Dictionary<string, int> PostCountsSlow() =>
        context.Users.ToList().ToDictionary(u => u.Email, u => context.Posts.Count(p => p.UserId == u.Id));

    public Dictionary<string, int> PostCounts() =>
        context.Users.Select(u => new { u.Email, Count = u.Posts.Count }).ToDictionary(x => x.Email, x => x.Count);
}

public static class TestPatterns
{
    // The same date goes in and comes out: the test does not depend on the real clock.
    public static DateTimeOffset FixedTime()
    {
        var now = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);
        using Mem<BlogContext> db = new(o => new BlogContext(o));
        using BlogContext context = db.Create();
        var service = new BlogService(context, new FixedClock(now));
        service.Register("ada@x");
        return service.Publish("ada@x", "Hello").CreatedAt;
    }

    // Rollback isolation: the test writes inside a transaction that is never committed.
    public static (int inside, int after) RollbackPerTest()
    {
        using Mem<BlogContext> db = new(o => new BlogContext(o));
        using BlogContext context = db.Create();
        int inside;
        using (var transaction = context.Database.BeginTransaction())
        {
            new BlogService(context, TimeProvider.System).Register("ada@x");
            inside = context.Users.Count();
            transaction.Rollback();
        }

        return (inside, db.Create().Users.Count());
    }

    // A command-count guard: the test fails when someone brings back N+1.
    public static (int slow, int fast) CommandCounts()
    {
        using Mem<BlogContext> db = new(o => new BlogContext(o));
        using (BlogContext seed = db.Create())
        {
            var service = new BlogService(seed, TimeProvider.System);
            foreach (string email in new[] { "a@x", "b@x", "c@x" })
            {
                service.Register(email);
            }
        }

        int Count(Func<BlogService, Dictionary<string, int>> action)
        {
            int n = 0;
            using BlogContext c = db.Create(_ => n++);
            action(new BlogService(c, TimeProvider.System));
            return n;
        }

        return (Count(s => s.PostCountsSlow()), Count(s => s.PostCounts()));
    }
}
