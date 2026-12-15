// Example: what the InMemory provider does not check, and SQLite does.
// Module: entity-framework-core/14-testing (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class User
{
    public int Id { get; set; }

    public string Email { get; set; } = "";

    public List<Post> Posts { get; set; } = [];
}

public class Post
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User? User { get; set; }

    public string Title { get; set; } = "";

    public DateTimeOffset CreatedAt { get; set; }
}

public class BlogContext(DbContextOptions<BlogContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
}

public static class Providers
{
    public static BlogContext InMemory() =>
        new(new DbContextOptionsBuilder<BlogContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    // Each caller owns the returned database and must dispose it.
    public static Mem<BlogContext> Sqlite() => new(o => new BlogContext(o));

    // A unique index: InMemory accepts a duplicate, SQLite rejects it.
    public static (int inMemoryRows, bool sqliteThrows) UniqueIndex()
    {
        using BlogContext memory = InMemory();
        memory.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
        memory.SaveChanges();

        using Mem<BlogContext> db = Sqlite();
        using BlogContext sqlite = db.Create();
        sqlite.Users.AddRange(new User { Email = "a@x" }, new User { Email = "a@x" });
        bool throws = Throws<DbUpdateException>(() => sqlite.SaveChanges());
        return (memory.Users.Count(), throws);
    }

    // A foreign key to a missing parent: InMemory accepts it, SQLite rejects it.
    public static (int inMemoryRows, bool sqliteThrows) ForeignKey()
    {
        using BlogContext memory = InMemory();
        memory.Posts.Add(new Post { UserId = 999, Title = "orphan" });
        memory.SaveChanges();

        using Mem<BlogContext> db = Sqlite();
        using BlogContext sqlite = db.Create();
        sqlite.Posts.Add(new Post { UserId = 999, Title = "orphan" });
        bool throws = Throws<DbUpdateException>(() => sqlite.SaveChanges());
        return (memory.Posts.Count(), throws);
    }

    // Relational features do not exist in InMemory: raw SQL and transactions throw.
    public static (bool rawSqlThrows, bool transactionThrows) RelationalFeatures()
    {
        using BlogContext memory = InMemory();
        bool raw = Throws<InvalidOperationException>(() => memory.Database.ExecuteSqlRaw("SELECT 1"));
        bool tx = Throws<InvalidOperationException>(() => memory.Database.BeginTransaction());
        return (raw, tx);
    }

    static bool Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (TException)
        {
            return true;
        }
    }
}
