// Example: a stand-in for a remote data source.
// Module: blazor/libraries/quickgrid (advanced)
namespace Examples;

public sealed record Page<T>(IReadOnlyList<T> Items, int Total);

public sealed class PeopleApi
{
    private readonly IReadOnlyList<Person> data = People.Make(1000);

    public List<string> Requests { get; } = [];

    public Task<Page<Person>> GetAsync(
        int skip, int take, string? sortBy, bool descending, CancellationToken cancellationToken = default)
    {
        Requests.Add($"skip={skip} take={take} sort={sortBy ?? "-"} desc={descending}");

        IEnumerable<Person> query = sortBy switch
        {
            "Name" => descending ? data.OrderByDescending(p => p.Name) : data.OrderBy(p => p.Name),
            "Salary" => descending ? data.OrderByDescending(p => p.Salary) : data.OrderBy(p => p.Salary),
            _ => data
        };
        return Task.FromResult(new Page<Person>([.. query.Skip(skip).Take(take)], data.Count));
    }
}
