// Example: what EF Core infers about relationships from navigations and foreign key properties.
// Module: entity-framework-core/05-relationships (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Conventions
{
    // The foreign key of Order -> Customer that was found by convention.
    public static (string property, bool required, DeleteBehavior onDelete) OrderToCustomer(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var fk = context.Model.FindEntityType(typeof(Order))!
            .GetForeignKeys()
            .Single(k => k.PrincipalEntityType.ClrType == typeof(Customer));
        return (fk.Properties.Single().Name, fk.IsRequired, fk.DeleteBehavior);
    }

    // An optional relationship comes from a nullable foreign key property.
    public static (bool required, DeleteBehavior onDelete) EmployeeToManager(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var fk = context.Model.FindEntityType(typeof(Employee))!.GetForeignKeys().Single();
        return (fk.IsRequired, fk.DeleteBehavior);
    }

    // One-to-one: the foreign key gets a unique index, so a second profile for an author is impossible.
    public static bool ProfileKeyIsUnique(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var fk = context.Model.FindEntityType(typeof(AuthorProfile))!.GetForeignKeys().Single();
        return fk.IsUnique;
    }

    // Many-to-many: the join entity is created by convention and named after both sides.
    public static (string table, string[] columns) JoinTable(LibraryDatabase db)
    {
        using LibraryContext context = db.CreateContext();
        var join = context.Model.GetEntityTypes().Single(t => t.ClrType == typeof(Dictionary<string, object>) && t.Name.Contains("Book") && t.Name.Contains("Tag"));
        return (join.GetTableName()!, join.GetProperties().Select(p => p.Name).Order().ToArray());
    }
}
