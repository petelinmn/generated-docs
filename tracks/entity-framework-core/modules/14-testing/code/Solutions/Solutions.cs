// Solutions to the exercises of module entity-framework-core/14-testing.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: does a duplicate e-mail fail on the chosen provider?
    public static bool DuplicateEmailFails(bool sqlite)
    {
        using Mem<BlogContext>? db = sqlite ? Providers.Sqlite() : null;
        using BlogContext context = sqlite ? db!.Create() : Providers.InMemory();
        context.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
        try
        {
            context.SaveChanges();
            return false;
        }
        catch (DbUpdateException)
        {
            return true;
        }
    }

    // Exercise 2: a test of Register with a duplicate; the second call returns false.
    public static (bool first, bool second, int rows) RegisterTwice()
    {
        using Mem<BlogContext> db = new(o => new BlogContext(o));
        using BlogContext context = db.Create();
        var service = new BlogService(context, TimeProvider.System);
        return (service.Register("a@x"), service.Register("a@x"), context.Users.Count());
    }

    // Exercise 3: a post is dated by the fake clock.
    public static DateTimeOffset PostDate(DateTimeOffset now)
    {
        using Mem<BlogContext> db = new(o => new BlogContext(o));
        using BlogContext context = db.Create();
        var service = new BlogService(context, new FixedClock(now));
        service.Register("a@x");
        return service.Publish("a@x", "t").CreatedAt;
    }

    // Exercise 4: the number of commands for the N+1 version and the fixed one.
    public static (int slow, int fast) NPlusOne() => TestPatterns.CommandCounts();
}
