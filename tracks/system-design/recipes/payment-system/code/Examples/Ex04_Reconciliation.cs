// Example: reconciliation - compare our records with the provider's report.
//
// Module: system-design/recipes/payment-system (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Reconciliation"
namespace Payments.Examples;

public sealed record Record(string Reference, long AmountCents);

public sealed record Difference(string Reference, long? Ours, long? Theirs);

#region reconcile
public static class Reconciliation
{
    public static IReadOnlyList<Difference> Compare(IEnumerable<Record> ours, IEnumerable<Record> theirs)
    {
        var mine = ours.ToDictionary(r => r.Reference, r => r.AmountCents);
        var report = theirs.ToDictionary(r => r.Reference, r => r.AmountCents);

        return mine.Keys.Union(report.Keys)
            .Order(StringComparer.Ordinal)
            .Select(k => new Difference(
                k,
                mine.TryGetValue(k, out var a) ? a : null,
                report.TryGetValue(k, out var b) ? b : null))
            .Where(d => d.Ours != d.Theirs)
            .ToList();
    }
}
#endregion
