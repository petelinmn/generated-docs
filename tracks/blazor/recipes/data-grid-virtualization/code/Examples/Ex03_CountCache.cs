// Example: the total does not have to be counted on every scroll.
// Module: blazor/recipes/data-grid-virtualization (expert)
namespace Examples;

public sealed class Ex03_CountCache(TimeProvider time, TimeSpan lifetime)
{
    private readonly Dictionary<string, (int Total, DateTimeOffset At)> cache = [];

    public async ValueTask<int> GetAsync(string search, Func<string, Task<int>> count)
    {
        if (cache.TryGetValue(search, out var hit) && time.GetUtcNow() - hit.At < lifetime)
        {
            return hit.Total;
        }
        var total = await count(search);
        cache[search] = (total, time.GetUtcNow());
        return total;
    }
}
