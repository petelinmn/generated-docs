// Example: snapshots, DetectChanges and the stages of a query, seen from outside.
// Module: entity-framework-core/15-internals (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public static class Internals
{
    // Snapshot change tracking: the state changes only after DetectChanges (called by SaveChanges, Entries, Local ...).
    public static (EntityState before, EntityState after) DetectChangesIsLazy(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        c.ChangeTracker.AutoDetectChangesEnabled = false;
        Product robot = c.Products.Single(p => p.Name == "Robot");
        robot.Price = 99m;
        EntityState before = c.Entry(robot).State;       // Entry() does not call DetectChanges when auto-detect is off
        c.ChangeTracker.DetectChanges();
        return (before, c.Entry(robot).State);
    }

    // The original value is kept in the snapshot, the current one on the object.
    public static (decimal original, decimal current) Snapshot(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        Product robot = c.Products.Single(p => p.Name == "Robot");
        robot.Price = 99m;
        var entry = c.Entry(robot);
        return (entry.OriginalValues.GetValue<decimal>(nameof(Product.Price)), entry.CurrentValues.GetValue<decimal>(nameof(Product.Price)));
    }

    // The query pipeline leaves traces in the log: compilation starts once, then the command runs.
    public static string[] QueryEvents(ShopDatabase db)
    {
        var events = new List<string>();
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(db.Connection)
            .EnableServiceProviderCaching(false)
            .AddInterceptors(new EventLog(events))
            .Options;
        using var c = new ShopContext(options);
        _ = c.Products.Where(p => p.Stock > 5).ToList();
        return events.ToArray();
    }

    sealed class EventLog(List<string> events) : DbCommandInterceptor
    {
        public override InterceptionResult<System.Data.Common.DbDataReader> ReaderExecuting(System.Data.Common.DbCommand command, CommandEventData eventData, InterceptionResult<System.Data.Common.DbDataReader> result)
        {
            events.Add("ReaderExecuting");
            return result;
        }

        public override System.Data.Common.DbDataReader ReaderExecuted(System.Data.Common.DbCommand command, CommandExecutedEventData eventData, System.Data.Common.DbDataReader result)
        {
            events.Add("ReaderExecuted");
            return result;
        }
    }

    // A query is lazy: building it sends nothing; the command goes out on enumeration.
    public static (int afterBuild, int afterToList) Deferred(ShopDatabase db)
    {
        int n = 0;
        using ShopContext c = db.CreateContext(_ => n++);
        IQueryable<Product> query = c.Products.Where(p => p.Stock > 5).OrderBy(p => p.Name);
        int afterBuild = n;
        _ = query.ToList();
        return (afterBuild, n);
    }

    // Identity resolution: one row, one instance per context.
    public static bool SameInstance(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        Product a = c.Products.Single(p => p.Name == "Robot");
        Product b = c.Products.Single(p => p.Id == a.Id);
        return ReferenceEquals(a, b);
    }
}
