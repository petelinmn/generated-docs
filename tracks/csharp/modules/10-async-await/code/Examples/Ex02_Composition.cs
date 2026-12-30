// Example: sequential awaits add up, WhenAll overlaps them, WhenAny returns the first finished task.
// Module: csharp/10-async-await (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Composition"
namespace Examples;

public static class Composition
{
    public static async Task<int> Work(int id) { await Task.Delay(200); return id * 10; }

    public static Task<int[]> BothAsync() => Task.WhenAll(Work(1), Work(2));   // ~200 ms in total

    public static async Task<bool> FastWinsAsync()
    {
        var slow = Task.Delay(TimeSpan.FromSeconds(30));
        var fast = Task.Delay(50);
        return await Task.WhenAny(slow, fast) == fast;
    }
}
