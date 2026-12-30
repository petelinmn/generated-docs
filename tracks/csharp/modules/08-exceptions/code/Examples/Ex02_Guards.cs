// Example: argument checks with throw helpers and a custom exception that carries data.
// Module: csharp/08-exceptions (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Guards"
namespace Examples;

public class OrderException(int orderId, string message) : InvalidOperationException(message)
{
    public int OrderId { get; } = orderId;
}

public static class Guards
{
    public static void Process(string name, int count)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentException.ThrowIfNullOrEmpty(name);
    }

    public static string Require(string? input) => input ?? throw new ArgumentNullException(nameof(input));

    public static void Reject(int orderId) => throw new OrderException(orderId, "bad order");
}
