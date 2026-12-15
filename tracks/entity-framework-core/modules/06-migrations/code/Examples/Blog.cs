// Model for the migrations module: a tiny blog, versioned through migrations.
// Module: entity-framework-core/06-migrations
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Post
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public int Views { get; set; }
}

public class BlogContext(DbContextOptions<BlogContext> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
}

// Used only by the dotnet-ef tool to create the context at design time.
public class BlogContextFactory : Microsoft.EntityFrameworkCore.Design.IDesignTimeDbContextFactory<BlogContext>
{
    public BlogContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<BlogContext>().UseSqlite("DataSource=design.db").Options);
}
