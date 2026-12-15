// Example: configuring the model with the Fluent API and IEntityTypeConfiguration<T>.
// Module: entity-framework-core/02-modeling-basics (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Examples;

public class Customer
{
    public int Id { get; set; }

    public required string FullName { get; set; }

    public required string Email { get; set; }

    public string? InternalNote { get; set; }

    public decimal CreditLimit { get; set; }

    public DateTime RegisteredUtc { get; set; }

    // Computed from other data: no column is needed.
    public string Display => $"{FullName} <{Email}>";
}

// One class per entity keeps OnModelCreating short and the configuration discoverable.
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.FullName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(254).HasColumnName("email_address");
        builder.HasIndex(c => c.Email).IsUnique();

        builder.Property(c => c.CreditLimit).HasPrecision(18, 2).HasDefaultValue(100m);
        builder.Property(c => c.RegisteredUtc).HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Ignore(c => c.InternalNote);
        builder.Ignore(c => c.Display);
    }
}

public class FluentContext(DbContextOptions<FluentContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        // Finds every IEntityTypeConfiguration<T> in the assembly; one call replaces N lines.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FluentContext).Assembly, c => c.Namespace == typeof(CustomerConfiguration).Namespace && c.Name == nameof(CustomerConfiguration));
}

public static class Fluent
{
    public static FluentContext Create(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<FluentContext>().UseSqlite(connection).Options);

    public static string Script()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using FluentContext context = Create(connection);
        return context.Database.GenerateCreateScript();
    }

    // A database default is applied only if the property still holds the CLR default (0 for decimal);
    // after SaveChanges EF Core reads the generated value back into the object.
    public static (decimal beforeSave, decimal afterSave, decimal afterReload) DefaultValueBehaviour()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using FluentContext context = Create(connection);
        context.Database.EnsureCreated();
        var customer = new Customer { FullName = "Ada Lovelace", Email = "ada@example.com" };
        decimal before = customer.CreditLimit;
        context.Customers.Add(customer);
        context.SaveChanges();

        using FluentContext other = Create(connection);
        return (before, customer.CreditLimit, other.Customers.Single().CreditLimit);
    }
}
