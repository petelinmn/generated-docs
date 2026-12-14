// Solution: exercise 3 - apply a requested sort to a query by an allow list.
// Module: blazor/libraries/quickgrid (exercises)
using Examples;

namespace Solutions;

public static class S03_Sorting
{
    public static IQueryable<Person> Apply(IQueryable<Person> query, string? property, bool descending) =>
        property switch
        {
            "Name" => descending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "Salary" => descending ? query.OrderByDescending(p => p.Salary) : query.OrderBy(p => p.Salary),
            // Unknown names never reach the database.
            _ => query.OrderBy(p => p.Id)
        };
}
