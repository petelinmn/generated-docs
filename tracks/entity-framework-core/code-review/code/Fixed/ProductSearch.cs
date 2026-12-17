using Microsoft.EntityFrameworkCore;

namespace Review.ProductSearch.Fixed;

public sealed class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public sealed class StoreDb(DbContextOptions<StoreDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}

public static class Search
{
    private const int MaxPageSize = 100;

    public static async Task<List<Product>> Find(StoreDb db, string term, int page, int pageSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(page);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        pageSize = Math.Min(pageSize, MaxPageSize);

        var pattern = "%" + term.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
        return await db.Products
            .Where(p => EF.Functions.Like(p.Name, pattern, "\\"))
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip(page * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync();
    }
}
