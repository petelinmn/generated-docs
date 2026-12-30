// Example: filtering, ordering, projection, query syntax and grouping.
// Module: csharp/07-linq (basics)
// Tests: dotnet test --filter "FullyQualifiedName~OperatorsTests"
namespace Examples;

public record P(string Name, string Dept, int Age);

public static class Operators
{
    public static readonly P[] People = [new("Ann", "IT", 30), new("Bob", "HR", 25), new("Cid", "IT", 35)];

    public static List<string> Older() => People
        .Where(p => p.Age > 26)
        .OrderByDescending(p => p.Age)
        .Select(p => p.Name)
        .ToList();                                  // Cid, Ann

    public static List<string> OlderQuerySyntax() =>
        (from p in People
         where p.Age > 26
         orderby p.Age descending
         select p.Name.ToUpperInvariant()).ToList();

    public static List<string> ByDepartment() => People
        .GroupBy(p => p.Dept)
        .Select(g => $"{g.Key}: {g.Count()} — {string.Join("/", g.Select(p => p.Name))}")
        .ToList();
}
