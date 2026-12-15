// Example: backfill a big table in batches and lint migrations for destructive operations.
// Module: entity-framework-core/18-migrations-in-production (advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Examples;

public static class BatchExamples
{
    // Backfill FullName from Name, a slice of ids at a time: short locks, restartable, measurable.
    public static (int rows, int batches, int stillNull) Backfill(int total, int batchSize)
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Expand);
        using (SchemaContext seed = db.Schema())
        {
            // 'total' rows written by the old release: Name filled, FullName empty.
            seed.Database.ExecuteSql($"WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < {total}) INSERT INTO Customers (Name, FullName) SELECT 'c' || i, NULL FROM n");
        }

        int batches = 0;
        using BridgeAppContext context = db.App<BridgeAppContext>();
        int maxId = context.Customers.Max(c => c.Id);
        for (int from = 0; from < maxId; from += batchSize)
        {
            int low = from, high = from + batchSize;
            context.Customers
                .Where(c => c.Id > low && c.Id <= high && c.FullName == null)
                .ExecuteUpdate(s => s.SetProperty(c => c.FullName, c => c.Name));
            batches++;
        }

        return (context.Customers.Count(), batches, context.Customers.Count(c => c.FullName == null));
    }
}

// A CI check: report operations that need the expand/contract treatment.
public static class MigrationLinter
{
    public static string[] Check(Migration migration)
    {
        List<string> warnings = [];
        foreach (MigrationOperation operation in migration.UpOperations)
        {
            switch (operation)
            {
                case DropTableOperation drop:
                    warnings.Add($"DropTable {drop.Name}: data is lost");
                    break;
                case DropColumnOperation drop:
                    warnings.Add($"DropColumn {drop.Table}.{drop.Name}: breaks releases that still read it");
                    break;
                case SqlOperation sql when sql.Sql.Contains("DROP ", StringComparison.OrdinalIgnoreCase):
                    warnings.Add($"Sql: contains DROP, review by hand: {sql.Sql}");
                    break;
                case RenameColumnOperation rename:
                    warnings.Add($"RenameColumn {rename.Table}.{rename.Name}: breaks the running release; use expand/contract");
                    break;
                case AlterColumnOperation alter when !alter.IsNullable:
                    warnings.Add($"AlterColumn {alter.Table}.{alter.Name}: NOT NULL fails on existing nulls");
                    break;
            }
        }

        return warnings.ToArray();
    }

    public static string[] CheckAll(params Migration[] migrations) => migrations.SelectMany(Check).ToArray();
}
