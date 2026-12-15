// Example: a zero-downtime rename (expand, migrate, contract), the cost of Down, and scripts.
// Module: entity-framework-core/18-migrations-in-production (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Examples;

public static class ExpandContractExamples
{
    // Three releases against one live database: old app, bridge app, new app.
    public static (string[] afterExpand, string[] oldAppSees, string[] newAppSees, string[] afterContract) RenameColumn()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Create);
        using (OldAppContext old = db.App<OldAppContext>())
        {
            old.Customers.Add(new OldCustomer { Name = "Ada" });
            old.SaveChanges();
        }

        // Expand: the old release is still running and does not notice the new column.
        db.MigrateTo(Ids.Expand);
        string[] afterExpand = db.Columns();
        using (OldAppContext old = db.App<OldAppContext>())
        {
            old.Customers.Add(new OldCustomer { Name = "Linus" });
            old.SaveChanges();
        }

        // The bridge release writes both columns, so new rows are complete in both.
        using (BridgeAppContext bridge = db.App<BridgeAppContext>())
        {
            bridge.Customers.Add(new BridgeCustomer { Name = "Grace", FullName = "Grace" });
            bridge.SaveChanges();
        }

        string[] oldAppSees;
        using (OldAppContext old = db.App<OldAppContext>())
        {
            oldAppSees = old.Customers.OrderBy(c => c.Id).Select(c => c.Name).ToArray();
        }

        // Rows the old release wrote after the migration still need the copy: a second backfill.
        using (BridgeAppContext bridge = db.App<BridgeAppContext>())
        {
            bridge.Customers.Where(c => c.FullName == null).ExecuteUpdate(s => s.SetProperty(c => c.FullName, c => c.Name));
        }

        // Contract: the old columns go away only after the old release is retired.
        db.MigrateTo(Ids.Contract);
        string[] afterContract = db.Columns();
        using SchemaContext schema = db.Schema();
        string[] newAppSees = schema.Customers.OrderBy(c => c.Id).Select(c => c.FullName).ToArray();
        return (afterExpand, oldAppSees, newAppSees, afterContract);
    }

    // Contracting too early breaks the release that is still running.
    public static string ContractTooEarly()
    {
        using var db = new MigratedDb();
        db.MigrateTo(null);
        using OldAppContext old = db.App<OldAppContext>();
        try
        {
            _ = old.Customers.ToList();
            return "no error";
        }
        catch (Microsoft.Data.Sqlite.SqliteException e)
        {
            return e.Message;
        }
    }

    // Down brings back the column's shape, not its data.
    public static (string[] before, string[] after) DownLosesData()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Expand);
        using (SchemaContext context = db.Schema())
        {
            context.Database.ExecuteSql($"INSERT INTO Customers (Name, FullName) VALUES ('Ada', 'Ada')");
        }

        string[] before = ReadName(db);
        db.MigrateTo(Ids.Contract);
        db.MigrateTo(Ids.Expand);
        return (before, ReadName(db));
    }

    static string[] ReadName(MigratedDb db)
    {
        using SchemaContext context = db.Schema();
        return context.Database.SqlQueryRaw<string>("SELECT Name AS \"Value\" FROM Customers").ToArray();
    }

    // The migration list: what is applied and what is pending.
    public static (string[] applied, string[] pending) Status()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Expand);
        using SchemaContext context = db.Schema();
        return (context.Database.GetAppliedMigrations().ToArray(), context.Database.GetPendingMigrations().ToArray());
    }

    // The script between two migrations: what a DBA would review before the release.
    public static string[] ScriptBetween()
    {
        using var db = new MigratedDb();
        using SchemaContext context = db.Schema();
        IMigrator migrator = context.GetService<IMigrator>();
        string script = migrator.GenerateScript(Ids.Create, Ids.Contract);
        return script.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith("--")).ToArray();
    }

    // Not every provider can write an idempotent script.
    public static string IdempotentOnSqlite()
    {
        using var db = new MigratedDb();
        using SchemaContext context = db.Schema();
        IMigrator migrator = context.GetService<IMigrator>();
        try
        {
            migrator.GenerateScript(Ids.Create, Ids.Expand, MigrationsSqlGenerationOptions.Idempotent);
            return "generated";
        }
        catch (NotSupportedException e)
        {
            return e.Message;
        }
    }
}
