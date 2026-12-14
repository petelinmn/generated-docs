// Example: the rows of all examples.
// Module: blazor/libraries/quickgrid (basics)
namespace Examples;

public sealed record Person(int Id, string Name, string City, DateOnly Joined, decimal Salary);

public static class People
{
    public static IReadOnlyList<Person> Make(int count) =>
    [
        .. Enumerable.Range(1, count).Select(i => new Person(
            i,
            $"Person {i:000}",
            i % 3 == 0 ? "Riga" : i % 3 == 1 ? "Tallinn" : "Vilnius",
            new DateOnly(2020, 1, 1).AddDays(i),
            1000 + i * 37 % 900))
    ];
}
