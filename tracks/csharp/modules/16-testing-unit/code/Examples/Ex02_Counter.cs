// Example: mutable state that shows test isolation
// Module: csharp/16-testing-unit (basics)
// Tests: dotnet test --filter "FullyQualifiedName~LifecycleTests"
namespace Examples;

public class Counter
{
    public int Value { get; private set; }
    public void Inc() => Value++;
}
