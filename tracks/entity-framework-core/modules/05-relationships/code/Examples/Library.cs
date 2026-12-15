// Second model: a small library (one-to-one, many-to-many, self-reference, explicit delete behaviors).
// Module: entity-framework-core/05-relationships
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Author
{
    public int Id { get; set; }

    public required string Name { get; set; }

    // One-to-one: the dependent (AuthorProfile) holds the foreign key.
    public AuthorProfile? Profile { get; set; }

    public List<Book> Books { get; set; } = [];
}

public class AuthorProfile
{
    public int Id { get; set; }

    public string? Bio { get; set; }

    public int AuthorId { get; set; }

    public Author? Author { get; set; }
}

public class Book
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public int AuthorId { get; set; }

    public Author? Author { get; set; }

    // Many-to-many through a skip navigation: EF Core creates the join table itself.
    public List<Tag> Tags { get; set; } = [];
}

public class Tag
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public List<Book> Books { get; set; } = [];
}

public class Employee
{
    public int Id { get; set; }

    public required string Name { get; set; }

    // Optional self-reference: the boss has no manager.
    public int? ManagerId { get; set; }

    public Employee? Manager { get; set; }

    public List<Employee> Reports { get; set; } = [];
}

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();

    public DbSet<AuthorProfile> Profiles => Set<AuthorProfile>();

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Deleting an author with books must fail instead of cascading.
        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Deleting a manager keeps the reports and clears their ManagerId.
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Manager)
            .WithMany(m => m.Reports)
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public sealed class LibraryDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public LibraryDatabase()
    {
        _connection.Open();
        using LibraryContext context = CreateContext();
        context.Database.EnsureCreated();
        Seed(context);
    }

    public LibraryContext CreateContext(Action<string>? log = null)
    {
        DbContextOptionsBuilder<LibraryContext> builder = new DbContextOptionsBuilder<LibraryContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return new LibraryContext(builder.Options);
    }

    static void Seed(LibraryContext context)
    {
        var dotnet = new Tag { Name = "dotnet" };
        var data = new Tag { Name = "data" };
        var intro = new Tag { Name = "intro" };

        var jon = new Author { Name = "Jon", Profile = new AuthorProfile { Bio = "Writes about C#" } };
        var julie = new Author { Name = "Julie" };

        context.Authors.AddRange(jon, julie);
        context.Books.AddRange(
            new Book { Title = "C# in Depth", Author = jon, Tags = [dotnet, intro] },
            new Book { Title = "EF Core in Action", Author = jon, Tags = [dotnet, data] },
            new Book { Title = "Programming EF", Author = julie, Tags = [data] });

        var boss = new Employee { Name = "Boss" };
        context.Employees.AddRange(
            boss,
            new Employee { Name = "Ann", Manager = boss },
            new Employee { Name = "Bob", Manager = boss });
        context.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();
}
