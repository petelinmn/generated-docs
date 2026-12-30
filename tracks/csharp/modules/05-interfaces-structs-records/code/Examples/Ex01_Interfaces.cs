// Example: code that depends on an interface works with any implementation.
// Module: csharp/05-interfaces-structs-records (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Interfaces"
namespace Examples;

public interface IShape
{
    string Name { get; }
    double Area();
}

public class Circle(double radius) : IShape
{
    public string Name => "circle";
    public double Area() => Math.PI * radius * radius;
}

public static class Shapes
{
    public static double TotalArea(IEnumerable<IShape> shapes) => shapes.Sum(s => s.Area());
}
