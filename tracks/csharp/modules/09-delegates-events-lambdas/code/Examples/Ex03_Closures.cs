// Example: a lambda captures the variable itself, not a copy of its value.
// Module: csharp/09-delegates-events-lambdas (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Closures"
namespace Examples;

public static class Closures
{
    public static int Increment()
    {
        int counter = 0;
        Action inc = () => counter++;
        inc();
        inc();
        return counter;                 // the lambda changed the outer variable
    }
}
