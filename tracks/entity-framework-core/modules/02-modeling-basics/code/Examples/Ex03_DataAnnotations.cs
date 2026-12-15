// Example: the same kind of configuration with data annotations, and what wins when both are used.
// Module: entity-framework-core/02-modeling-basics (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

[Table("books")]
public class Book
{
    [Key]
    public int BookNumber { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Column("isbn13", TypeName = "TEXT"), StringLength(13, MinimumLength = 13)]
    public string? Isbn { get; set; }

    [Precision(10, 2)]
    public decimal Price { get; set; }

    [NotMapped]
    public string Label => $"{Title} ({Isbn})";
}

public class AnnotationsContext(DbContextOptions<AnnotationsContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
}

// The Fluent API overrides annotations: here the annotation says 200, the fluent call says 50.
public class OverrideContext(DbContextOptions<OverrideContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Book>().Property(b => b.Title).HasMaxLength(50);
}

public static class Annotations
{
    public static string Script()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using var context = new AnnotationsContext(new DbContextOptionsBuilder<AnnotationsContext>().UseSqlite(connection).Options);
        return context.Database.GenerateCreateScript();
    }

    public static (int? fromAnnotation, int? afterFluent) TitleMaxLength()
    {
        using SqliteConnection connection = ModelingHelpers.Open();
        using var plain = new AnnotationsContext(new DbContextOptionsBuilder<AnnotationsContext>().UseSqlite(connection).Options);
        using var overridden = new OverrideContext(new DbContextOptionsBuilder<OverrideContext>().UseSqlite(connection).Options);
        int? Length(DbContext c) => c.Model.FindEntityType(typeof(Book))!.FindProperty(nameof(Book.Title))!.GetMaxLength();
        return (Length(plain), Length(overridden));
    }
}
