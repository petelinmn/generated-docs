// Example: reading the model that EF Core builds, and its services.
// Module: entity-framework-core/15-internals (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Examples;

public static class ModelInspection
{
    // The model is built once per context type and then cached.
    public static (string table, string key, string[] properties) Product(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        IEntityType entity = c.Model.FindEntityType(typeof(Product))!;
        return (entity.GetTableName()!, entity.FindPrimaryKey()!.Properties.Single().Name,
                entity.GetProperties().Select(p => $"{p.Name}:{p.ClrType.Name}").ToArray());
    }

    public static (string[] foreignKeys, string deleteBehavior) ForeignKeys(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        IEntityType entity = c.Model.FindEntityType(typeof(Product))!;
        return (entity.GetForeignKeys().Select(f => $"{f.Properties.Single().Name}->{f.PrincipalEntityType.ClrType.Name}").ToArray(),
                entity.GetForeignKeys().Single().DeleteBehavior.ToString());
    }

    public static string[] EntityTypes(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        return c.Model.GetEntityTypes().Select(e => e.ClrType.Name).Order().ToArray();
    }

    // Two contexts of one type share one model instance (the model is cached by context type).
    public static bool ModelIsShared(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        using ShopContext b = db.CreateContext();
        return ReferenceEquals(a.Model, b.Model);
    }

    // The internal services behind a context are reachable through IInfrastructure.
    public static (bool hasModel, bool hasSqlGenerator) Services(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        IServiceProvider services = ((IInfrastructure<IServiceProvider>)c).Instance;
        return (services.GetService(typeof(Microsoft.EntityFrameworkCore.Metadata.IModel)) is not null,
                services.GetService(typeof(Microsoft.EntityFrameworkCore.Query.IQuerySqlGeneratorFactory)) is not null);
    }
}
