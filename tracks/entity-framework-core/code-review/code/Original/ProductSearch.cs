using Microsoft.EntityFrameworkCore;

namespace Review.ProductSearch;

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
    public static async Task<List<Product>> Find(StoreDb db, string term, int page, int pageSize)
    {
        var sql = "SELECT * FROM Products WHERE Name LIKE '%" + term + "%'";
        return await db.Products
            .FromSqlRaw(sql)
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
