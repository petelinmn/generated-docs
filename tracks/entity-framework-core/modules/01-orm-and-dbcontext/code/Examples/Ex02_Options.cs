// Example: looking at what EF Core sends to the database — ToQueryString, LogTo and the generated schema.
// Module: entity-framework-core/01-orm-and-dbcontext (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public static class Diagnostics
{
    // ToQueryString shows the SQL without running the query.
    public static string QuerySql(ShopContext context, string name) =>
        context.Customers.Where(c => c.Name == name).ToQueryString();

    // LogTo receives every log message; the filter keeps only executed commands.
    public static ShopContext CreateLogged(SqliteConnection connection, List<string> log)
    {
        DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(connection)
            .LogTo(log.Add, [RelationalEventId.CommandExecuted])
            .Options;
        return new ShopContext(options);
    }

    public static List<string> CapturedCommands()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        var log = new List<string>();
        using ShopContext context = CreateLogged(connection, log);

        context.Database.EnsureCreated();
        log.Clear(); // drop the CREATE TABLE commands, keep the demo short

        context.Customers.Add(new Customer { Name = "Ada" });
        context.SaveChanges();
        _ = context.Customers.Count();

        // A message is "info: <time> <event> ...", then the SQL on the following lines: keep only the SQL.
        return log.Select(m => string.Join(' ', m.Split('\n').Skip(1).Select(l => l.Trim()))).ToList();
    }

    // The script EF Core would run for the current model.
    public static string CreateScript()
    {
        using SqliteConnection connection = FirstContext.OpenInMemory();
        using ShopContext context = FirstContext.Create(connection);
        return context.Database.GenerateCreateScript();
    }
}
