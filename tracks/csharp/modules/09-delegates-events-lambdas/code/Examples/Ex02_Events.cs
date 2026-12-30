// Example: multicast delegates and the standard event pattern.
// Module: csharp/09-delegates-events-lambdas (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Events"
using System.Text;

namespace Examples;

public class Counter
{
    public event Action? Clicked;                  // the event

    public void Click() => Clicked?.Invoke();      // only the owner raises it
}

public class ValueEventArgs(int value) : EventArgs
{
    public int Value { get; } = value;
}

public class Publisher
{
    public event EventHandler<ValueEventArgs>? Changed;

    public void Set(int v) => Changed?.Invoke(this, new ValueEventArgs(v));
}

public static class Multicast
{
    public static string Run()
    {
        var output = new StringBuilder();
        Action act = () => output.Append('A');
        act += () => output.Append('B');
        act += () => output.Append('C');
        act();
        return output.ToString();
    }
}
