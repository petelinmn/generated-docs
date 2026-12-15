// Solutions to the exercises of module entity-framework-core/02-modeling-basics.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Solutions;

// Exercise 1: configure with data annotations.
public class Author
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Name { get; set; } = "";

    public string? Bio { get; set; }
}

// Exercise 2: configure the same shape with the Fluent API in a configuration class.
public class Publisher
{
    public int PublisherId { get; set; }

    public required string Name { get; set; }

    public required string Country { get; set; }

    public string? Website { get; set; }
}

public class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
{
    public void Configure(EntityTypeBuilder<Publisher> builder)
    {
        builder.ToTable("publishers");
        builder.Property(p => p.Name).HasMaxLength(120);
        builder.Property(p => p.Country).HasMaxLength(2).IsFixedLength();
        builder.HasIndex(p => new { p.Name, p.Country }).IsUnique();
        builder.Ignore(p => p.Website);
    }
}

// Exercise 3: a many-to-many link table with a composite key.
public class Enrollment
{
    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public DateOnly EnrolledOn { get; set; }
}

public class SchoolContext(DbContextOptions<SchoolContext> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();

    public DbSet<Publisher> Publishers => Set<Publisher>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PublisherConfiguration());
        modelBuilder.Entity<Enrollment>().HasKey(e => new { e.StudentId, e.CourseId });
    }
}

public static class Exercises
{
    static SchoolContext Create(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<SchoolContext>().UseSqlite(connection).Options);

    public static string Script()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        using SchoolContext context = Create(connection);
        return context.Database.GenerateCreateScript();
    }

    // Exercise 4: describe what the model knows about a property.
    public static (bool nullable, int? maxLength) Describe(string entity, string property)
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        using SchoolContext context = Create(connection);
        var p = context.Model.GetEntityTypes().Single(e => e.ClrType.Name == entity).FindProperty(property)!;
        return (p.IsNullable, p.GetMaxLength());
    }
}
