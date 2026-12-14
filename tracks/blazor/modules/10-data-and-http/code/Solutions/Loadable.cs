// Solution: exercise 1 - one value that describes the state of a request.
// Module: blazor/10-data-and-http (exercises)
namespace Solutions;

public sealed record Loadable<T>(T? Value, string? Error, bool IsLoading)
{
    public static Loadable<T> Loading() => new(default, null, true);

    public static async Task<Loadable<T>> FromAsync(Func<Task<T>> load)
    {
        try
        {
            return new(await load(), null, false);
        }
        catch (HttpRequestException ex)
        {
            return new(default, ex.Message, false);
        }
    }
}
