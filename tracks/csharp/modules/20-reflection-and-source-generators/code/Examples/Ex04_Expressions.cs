// Example: an expression tree is code as data that can be compiled
// Module: csharp/20-reflection-and-source-generators (basics)
// Tests: dotnet test --filter "FullyQualifiedName~ExpressionTests"
using System.Linq.Expressions;

namespace Examples;

public static class Expressions
{
    public static Expression<Func<int, int>> DoublePlusOne() => x => x * 2 + 1;
}
