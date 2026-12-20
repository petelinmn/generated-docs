namespace Examples;

#region data
public record Person(string Name, string City, int Age);
public record Order(int Id, string Customer, decimal Total);

public static class Data
{
    public static readonly Person[] People =
    [
        new("Ann", "Oslo", 31), new("Bob", "Rome", 25), new("Cid", "Oslo", 42),
        new("Dee", "Kyiv", 25), new("Eve", "Rome", 37),
    ];

    public static readonly Order[] Orders =
    [
        new(1, "Ann", 30m), new(2, "Cid", 5m), new(3, "Ann", 12m), new(4, "Zed", 9m),
    ];

    public static string Join<T>(IEnumerable<T> items) => string.Join(" ", items);
}
#endregion
