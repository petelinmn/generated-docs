// Example: the class under test for the first unit tests
// Module: csharp/16-testing-unit (basics)
// Tests: dotnet test --filter "FullyQualifiedName~CalculatorTests"
namespace Examples;

public class Calculator
{
    public int Add(int a, int b) => a + b;

    public int Divide(int a, int b) => b == 0 ? throw new DivideByZeroException("b is zero") : a / b;
}
