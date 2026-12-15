// Example: DbContext lifetime in dependency injection — scoped context, context factory and context pooling.
// Module: entity-framework-core/01-orm-and-dbcontext (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public static class Lifetime
{
    // AddDbContext registers ShopContext as scoped: one instance per scope (per web request).
    public static (bool sameInScope, bool differentAcrossScopes) ScopedBehaviour()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        var services = new ServiceCollection();
        services.AddDbContext<ShopContext>(o => o.UseSqlite(connection));
        using ServiceProvider provider = services.BuildServiceProvider();

        ShopContext a1, a2, b;
        using (IServiceScope scope = provider.CreateScope())
        {
            a1 = scope.ServiceProvider.GetRequiredService<ShopContext>();
            a2 = scope.ServiceProvider.GetRequiredService<ShopContext>();
        }

        using (IServiceScope scope = provider.CreateScope())
        {
            b = scope.ServiceProvider.GetRequiredService<ShopContext>();
        }

        return (ReferenceEquals(a1, a2), !ReferenceEquals(a1, b));
    }

    // A factory creates a context on demand — for singletons, background work and Blazor Server.
    public static int FactoryCreatesFreshContexts()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        var services = new ServiceCollection();
        services.AddDbContextFactory<ShopContext>(o => o.UseSqlite(connection));
        using ServiceProvider provider = services.BuildServiceProvider();
        var factory = provider.GetRequiredService<IDbContextFactory<ShopContext>>();

        using (ShopContext setup = factory.CreateDbContext())
        {
            setup.Database.EnsureCreated();
            setup.Customers.Add(new Customer { Name = "Ada" });
            setup.SaveChanges();
        }

        using ShopContext first = factory.CreateDbContext();
        using ShopContext second = factory.CreateDbContext();
        // Each context has its own change tracker: loading in one does not affect the other.
        _ = first.Customers.ToList();
        return second.ChangeTracker.Entries().Count();
    }

    // With pooling the same ShopContext object is reused after Dispose; EF Core resets its state first.
    public static (bool sameObjectReused, int trackedAfterReuse) PoolingReusesInstances()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        var services = new ServiceCollection();
        services.AddDbContextPool<ShopContext>(o => o.UseSqlite(connection));
        using ServiceProvider provider = services.BuildServiceProvider();

        ShopContext first;
        using (IServiceScope scope = provider.CreateScope())
        {
            first = scope.ServiceProvider.GetRequiredService<ShopContext>();
            first.Database.EnsureCreated();
            first.Customers.Add(new Customer { Name = "Ada" });
            first.SaveChanges();
            _ = first.Customers.ToList(); // the change tracker now holds one entity
        }

        using IServiceScope next = provider.CreateScope();
        var second = next.ServiceProvider.GetRequiredService<ShopContext>();
        return (ReferenceEquals(first, second), second.ChangeTracker.Entries().Count());
    }
}
