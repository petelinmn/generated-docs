// Example: global query filters (soft delete) and JSON columns.
// Module: entity-framework-core/11-advanced-modeling (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Doc
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public bool IsDeleted { get; set; }

    public DocSettings Settings { get; set; } = new();
}

public class DocSettings
{
    public string Theme { get; set; } = "light";

    public List<string> Tags { get; set; } = [];
}

public class DocContext(DbContextOptions<DocContext> options) : DbContext(options)
{
    public DbSet<Doc> Docs => Set<Doc>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doc>(b =>
        {
            b.HasQueryFilter("SoftDelete", d => !d.IsDeleted);
            b.OwnsOne(d => d.Settings, s => s.ToJson());
        });
    }
}

public static class FilterJsonExamples
{
    static Mem<DocContext> Db()
    {
        var db = new Mem<DocContext>(o => new DocContext(o));
        using DocContext context = db.Create();
        context.Docs.AddRange(
            new Doc { Title = "keep", Settings = new DocSettings { Theme = "dark", Tags = ["a", "b"] } },
            new Doc { Title = "gone", IsDeleted = true });
        context.SaveChanges();
        return db;
    }

    // The filter is applied to every query on the entity automatically.
    public static (string[] visible, string[] ignoringFilter) SoftDelete()
    {
        using var db = Db();
        using DocContext context = db.Create();
        return (context.Docs.OrderBy(d => d.Id).Select(d => d.Title).ToArray(),
                context.Docs.IgnoreQueryFilters().OrderBy(d => d.Id).Select(d => d.Title).ToArray());
    }

    // A named filter can be switched off by name while others stay on.
    public static string[] IgnoreByName()
    {
        using var db = Db();
        using DocContext context = db.Create();
        return context.Docs.IgnoreQueryFilters(["SoftDelete"]).OrderBy(d => d.Id).Select(d => d.Title).ToArray();
    }

    // The filter shows in the SQL of every query.
    public static string FilterSql()
    {
        using var db = Db();
        var log = new List<string>();
        using DocContext context = db.Create(log.Add);
        _ = context.Docs.ToList();
        return string.Join(' ', log.Single().Split('\n').Skip(1).Select(l => l.Trim()));
    }

    // The settings are one JSON document in a single column and still queryable.
    public static (string[] columns, string json, string[] withTagA) JsonColumn()
    {
        using var db = Db();
        using DocContext context = db.Create();
        string json = context.Database.SqlQueryRaw<string>("SELECT Settings AS \"Value\" FROM Docs WHERE IsDeleted = 0").Single();
        string[] withTag = context.Docs.Where(d => d.Settings.Tags.Contains("a")).Select(d => d.Title).ToArray();
        return (db.Columns("Docs"), json, withTag);
    }

    // The filter does not apply to ExecuteUpdate? It does: filtered rows are not touched.
    public static int ExecuteUpdateRespectsFilter()
    {
        using var db = Db();
        using DocContext context = db.Create();
        return context.Docs.ExecuteUpdate(s => s.SetProperty(d => d.Title, "x"));
    }
}
