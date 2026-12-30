// Example: records compare by value and are "changed" by creating a copy with "with".
// Module: csharp/05-interfaces-structs-records (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Records"
namespace Examples;

public record Person(string Name, int Age);

public readonly record struct Point(int X, int Y);
