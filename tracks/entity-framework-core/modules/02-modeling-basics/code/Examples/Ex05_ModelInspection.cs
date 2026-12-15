// Example: reading the model back — metadata of entities and properties, and the debug view.
// Module: entity-framework-core/02-modeling-basics (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex05"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Examples;

public static class Inspection
{
    public static List<string> DescribeProperties<TContext>(TContext context, Type entity) where TContext : DbContext
    {
        IEntityType type = context.Model.FindEntityType(entity)!;
        return type.GetProperties()
            .Select(p => $"{p.Name}: {(Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType).Name}{(p.IsNullable ? "?" : "")}"
                + (p.GetMaxLength() is int max ? $" max={max}" : "")
                + (p.IsPrimaryKey() ? " [key]" : ""))
            .ToList();
    }

    public static List<string> ProductProperties()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using ConventionsContext context = new(new DbContextOptionsBuilder<ConventionsContext>().UseSqlite(connection).Options);
        return DescribeProperties(context, typeof(Product));
    }

    // The short debug view lists entities, properties and keys in a compact form.
    public static string ShortDebugView()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using FluentContext context = Fluent.Create(connection);
        return context.GetService<IDesignTimeModel>().Model.ToDebugString();
    }
}
