// Schema used by the examples: hand-written migrations for a Customers table that renames Name to FullName.
// Module: entity-framework-core/18-migrations-in-production
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Examples;

// The context the migrations belong to; its model describes the final schema.
public class SchemaContext(DbContextOptions<SchemaContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
}

public class Customer
{
    public int Id { get; set; }

    public required string FullName { get; set; }
}

// Stage 1 application: knows only Name.
public class OldAppContext(DbContextOptions<OldAppContext> options) : DbContext(options)
{
    public DbSet<OldCustomer> Customers => Set<OldCustomer>();
}

public class OldCustomer
{
    public int Id { get; set; }

    public required string Name { get; set; }
}

// Stage 2 application (the "expand" release): writes both columns.
public class BridgeAppContext(DbContextOptions<BridgeAppContext> options) : DbContext(options)
{
    public DbSet<BridgeCustomer> Customers => Set<BridgeCustomer>();
}

public class BridgeCustomer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? FullName { get; set; }
}

public static class Ids
{
    public const string Create = "20260101000000_Create";
    public const string Expand = "20260102000000_AddFullName";
    public const string Contract = "20260103000000_DropName";
}

[DbContext(typeof(SchemaContext))]
[Migration(Ids.Create)]
public class M001_Create : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
        => migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_Customers", c => c.Id));

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("Customers");
}

// Expand: add the new column as nullable (cheap, old code keeps working) and copy the data.
[DbContext(typeof(SchemaContext))]
[Migration(Ids.Expand)]
public class M002_AddFullName : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "FullName", table: "Customers", nullable: true);
        migrationBuilder.Sql("UPDATE Customers SET FullName = Name");
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropColumn("FullName", "Customers");
}

// Contract: remove the old column once no running version reads it.
[DbContext(typeof(SchemaContext))]
[Migration(Ids.Contract)]
public class M003_DropName : Migration
{
    // The EF Core SQLite provider needs the model to rebuild a table for DropColumn; these hand-written
    // migrations have none, so the provider-specific statement is written directly.
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("ALTER TABLE Customers DROP COLUMN Name");

    // Down cannot bring the data back: it only restores the column's shape.
    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.AddColumn<string>(name: "Name", table: "Customers", nullable: false, defaultValue: "");
}

// A database that lives as long as the helper; contexts of every stage share its connection.
public sealed class MigratedDb : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public MigratedDb() => _connection.Open();

    public SqliteConnection Connection => _connection;

    public SchemaContext Schema()
    {
        return new SchemaContext(new DbContextOptionsBuilder<SchemaContext>().UseSqlite(_connection).Options);
    }

    public TContext App<TContext>() where TContext : DbContext
        => (TContext)Activator.CreateInstance(typeof(TContext), new DbContextOptionsBuilder<TContext>().UseSqlite(_connection).Options)!;

    // Migrate up (or down) to a target migration; null means the latest.
    public void MigrateTo(string? target)
    {
        using SchemaContext context = Schema();
        IMigrator migrator = context.GetService<IMigrator>();
        migrator.Migrate(target);
    }

    public string[] Columns()
    {
        using SchemaContext context = Schema();
        return context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM pragma_table_info('Customers') ORDER BY cid").ToArray();
    }

    public void Dispose() => _connection.Dispose();
}
