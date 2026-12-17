// Task 03: each problem is shown on the original code and checked on the fixed one.
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Old = Review.ProductSearch;
using New = Review.ProductSearch.Fixed;

public class ProductSearchTests
{
    private static readonly string[] Names =
        ["Tea black", "tea green", "Coffee", "100% juice", "Juice_apple", "Teapot", "Cocoa"];

    private static (T Db, SqliteConnection Connection) Create<T>(Func<DbContextOptions<T>, T> create, Action<T> seed)
        where T : DbContext
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var db = create(new DbContextOptionsBuilder<T>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        seed(db);
        db.SaveChanges();
        db.ChangeTracker.Clear();
        return (db, connection);
    }

    private static (Old.StoreDb, SqliteConnection) Original(IEnumerable<string>? names = null) =>
        Create<Old.StoreDb>(o => new(o), db => db.Products.AddRange((names ?? Names).Select(n => new Old.Product { Name = n })));

    private static (New.StoreDb, SqliteConnection) Fixed(IEnumerable<string>? names = null) =>
        Create<New.StoreDb>(o => new(o), db => db.Products.AddRange((names ?? Names).Select(n => new New.Product { Name = n })));

    [Fact]
    public async Task The_term_is_pasted_into_the_sql()
    {
        var (original, connection1) = Original();
        using var _1 = connection1;
        var all = await Old.Search.Find(original, "zzz' OR 1=1 OR Name LIKE '", 0, 100);
        Assert.Equal(Names.Length, all.Count);

        var (fixedDb, connection2) = Fixed();
        using var _2 = connection2;
        Assert.Empty(await New.Search.Find(fixedDb, "zzz' OR 1=1 OR Name LIKE '", 0, 100));
    }

    [Fact]
    public async Task Wildcards_in_the_term_match_everything()
    {
        var (original, connection1) = Original();
        using var _1 = connection1;
        Assert.Equal(Names.Length, (await Old.Search.Find(original, "%", 0, 100)).Count);

        var (fixedDb, connection2) = Fixed();
        using var _2 = connection2;
        Assert.Equal(["100% juice"], (await New.Search.Find(fixedDb, "%", 0, 100)).Select(p => p.Name));
        Assert.Equal(["Juice_apple"], (await New.Search.Find(fixedDb, "_", 0, 100)).Select(p => p.Name));
    }

    [Fact]
    public async Task Case_is_ignored_and_the_order_is_by_name_then_id()
    {
        var (fixedDb, connection) = Fixed();
        using var _ = connection;
        var found = await New.Search.Find(fixedDb, "TEA", 0, 100);
        Assert.Equal(["Tea black", "Teapot", "tea green"], found.Select(p => p.Name));
    }

    [Fact]
    public async Task Without_an_order_the_pages_follow_insertion_order()
    {
        var (original, connection1) = Original();
        using var _1 = connection1;
        var firstPage = await Old.Search.Find(original, "", 0, 2);
        Assert.Equal(["Tea black", "tea green"], firstPage.Select(p => p.Name));

        var (fixedDb, connection2) = Fixed();
        using var _2 = connection2;
        var fixedPage = await New.Search.Find(fixedDb, "", 0, 2);
        Assert.Equal(["100% juice", "Cocoa"], fixedPage.Select(p => p.Name));
    }

    [Fact]
    public async Task The_page_size_is_not_limited()
    {
        var many = Enumerable.Range(1, 150).Select(i => $"item {i:000}").ToList();
        var (original, connection1) = Original(many);
        using var _1 = connection1;
        Assert.Equal(150, (await Old.Search.Find(original, "item", 0, 10_000)).Count);

        var (fixedDb, connection2) = Fixed(many);
        using var _2 = connection2;
        Assert.Equal(100, (await New.Search.Find(fixedDb, "item", 0, 10_000)).Count);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => New.Search.Find(fixedDb, "item", 0, 0));
    }

    [Fact]
    public async Task Products_are_tracked_by_the_original()
    {
        var (original, connection1) = Original();
        using var _1 = connection1;
        await Old.Search.Find(original, "tea", 0, 10);
        Assert.NotEmpty(original.ChangeTracker.Entries());

        var (fixedDb, connection2) = Fixed();
        using var _2 = connection2;
        await New.Search.Find(fixedDb, "tea", 0, 10);
        Assert.Empty(fixedDb.ChangeTracker.Entries());
    }
}
