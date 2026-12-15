// Example: a keyless entity over a view, and a scalar database function.
// Module: entity-framework-core/12-raw-sql (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class CategoryStock
{
    public required string Category { get; set; }

    public int Units { get; set; }
}

public class ReportContext(DbContextOptions<ReportContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<CategoryStock> Stock => Set<CategoryStock>();

    // Maps a static method to the SQLite function length().
    [DbFunction("length")]
    public static int Length(string value) => throw new NotSupportedException();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<CategoryStock>().HasNoKey().ToView("CategoryStock");
}

public static class ViewsAndFunctions
{
    static Mem<ReportContext> Db()
    {
        var db = new Mem<ReportContext>(o => new ReportContext(o));
        using ReportContext context = db.Create();
        var books = new Category { Name = "Books" };
        var toys = new Category { Name = "Toys" };
        context.Products.AddRange(
            new Product { Name = "A", Stock = 3, Category = books },
            new Product { Name = "B", Stock = 4, Category = books },
            new Product { Name = "C", Stock = 5, Category = toys });
        context.SaveChanges();
        // EnsureCreated does not create views: we create it ourselves.
        context.Database.ExecuteSql($"""
            CREATE VIEW CategoryStock AS
            SELECT c.Name AS Category, SUM(p.Stock) AS Units FROM Categories c JOIN Products p ON p.CategoryId = c.Id GROUP BY c.Name
            """);
        return db;
    }

    // A keyless entity over a view is queried like a table (read only).
    public static (string, int)[] ViewRows()
    {
        using var db = Db();
        using ReportContext context = db.Create();
        return context.Stock.OrderBy(s => s.Category).AsEnumerable().Select(s => (s.Category, s.Units)).ToArray();
    }

    // A keyless entity cannot be tracked or saved.
    public static string AddToView()
    {
        using var db = Db();
        using ReportContext context = db.Create();
        try
        {
            context.Stock.Add(new CategoryStock { Category = "X", Units = 1 });
            return "added";
        }
        catch (Exception e)
        {
            return e.GetType().Name;
        }
    }

    // The mapped function runs in the database inside LINQ.
    public static string[] DbFunction()
    {
        using var db = Db();
        using ReportContext context = db.Create();
        return context.Products.Where(p => ReportContext.Length(p.Name) == 1).OrderBy(p => p.Name).Select(p => p.Name).ToArray();
    }

    // EF.Functions.Like becomes a LIKE in SQL.
    public static string[] LikeFunction()
    {
        using var db = Db();
        using ReportContext context = db.Create();
        return context.Categories.Where(c => EF.Functions.Like(c.Name, "T%")).Select(c => c.Name).ToArray();
    }
}
