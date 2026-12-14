// Example: two implementations registered under keys.
// Module: blazor/09-dependency-injection-and-state (expert)
namespace Examples;

public interface IGreeter
{
    string Greet(string name);
}

public sealed class FormalGreeter : IGreeter
{
    public string Greet(string name) => $"Good day, {name}";
}

public sealed class CasualGreeter : IGreeter
{
    public string Greet(string name) => $"Hi, {name}";
}
