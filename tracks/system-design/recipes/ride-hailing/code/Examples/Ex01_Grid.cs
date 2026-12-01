// Example: find nearby drivers with a grid index instead of scanning everyone.
//
// Module: system-design/recipes/ride-hailing (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Grid"
namespace Rides.Examples;

// Coordinates are kilometres on a flat plane to keep the example small.
public readonly record struct Point(double X, double Y)
{
    public double DistanceTo(Point other) => double.Hypot(X - other.X, Y - other.Y);
}

#region grid
public sealed class DriverGrid(double cellKm)
{
    private readonly Dictionary<(int, int), HashSet<string>> _cells = [];
    private readonly Dictionary<string, Point> _drivers = [];

    // How many drivers the last search had to look at.
    public int Examined { get; private set; }

    public void Update(string driver, Point position)
    {
        Remove(driver);
        _drivers[driver] = position;
        var cell = CellOf(position);
        if (!_cells.TryGetValue(cell, out var set)) _cells[cell] = set = [];
        set.Add(driver);
    }

    public void Remove(string driver)
    {
        if (_drivers.Remove(driver, out var old)) _cells[CellOf(old)].Remove(driver);
    }

    public IReadOnlyList<string> Nearby(Point at, double radiusKm)
    {
        var reach = (int)Math.Ceiling(radiusKm / cellKm);
        var (cx, cy) = CellOf(at);
        var candidates = new List<string>();
        // Neighbouring cells too: a driver just across a border is still close.
        for (var x = cx - reach; x <= cx + reach; x++)
            for (var y = cy - reach; y <= cy + reach; y++)
                if (_cells.TryGetValue((x, y), out var set)) candidates.AddRange(set);

        Examined = candidates.Count;
        return candidates
            .Where(d => _drivers[d].DistanceTo(at) <= radiusKm)
            .OrderBy(d => _drivers[d].DistanceTo(at))
            .ThenBy(d => d, StringComparer.Ordinal)
            .ToList();
    }

    private (int, int) CellOf(Point p) => ((int)Math.Floor(p.X / cellKm), (int)Math.Floor(p.Y / cellKm));
}
#endregion
