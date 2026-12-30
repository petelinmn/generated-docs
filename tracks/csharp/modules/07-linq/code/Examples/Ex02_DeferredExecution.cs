// Example: a query runs when it is enumerated; ToList() takes a snapshot.
// Module: csharp/07-linq (basics)
// Tests: dotnet test --filter "FullyQualifiedName~DeferredTests"
namespace Examples;

public static class Deferred
{
    public static (string Query, int Snapshot, int QueryAgain) Run()
    {
        var nums = new List<int> { 1, 2, 3 };
        var q = nums.Where(x => x > 1);      // nothing has run yet
        nums.Add(4);
        var seen = string.Join(",", q);      // the query sees the later Add
        var snap = q.ToList();               // a snapshot
        nums.Add(5);
        return (seen, snap.Count, q.Count()); // the query is evaluated again
    }
}
