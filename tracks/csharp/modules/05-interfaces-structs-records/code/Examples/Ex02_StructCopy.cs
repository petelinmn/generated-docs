// Example: assigning a struct copies its value.
// Module: csharp/05-interfaces-structs-records (basics)
// Tests: dotnet test --filter "FullyQualifiedName~StructCopy"
namespace Examples;

public struct Pt
{
    public int X;
    public int Y;
    public Pt(int x, int y) { X = x; Y = y; }
}

public static class StructCopy
{
    public static (int Original, int Copy) Run()
    {
        var p1 = new Pt(1, 2);
        var p2 = p1;            // a copy
        p2.X = 99;
        return (p1.X, p2.X);
    }
}
