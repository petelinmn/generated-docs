// Example: reconnect delays that keep thousands of clients from returning at the same instant.
//
// Module: system-design/recipes/chat-messenger (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Reconnect"
namespace Chat.Examples;

#region reconnect
public static class ReconnectDelay
{
    // "Full jitter": a random point between zero and the exponential ceiling.
    // The random source is a parameter so that the behaviour can be tested.
    public static TimeSpan For(int attempt, Random random, double baseSeconds = 1, double capSeconds = 60)
    {
        var ceiling = Math.Min(capSeconds, baseSeconds * Math.Pow(2, attempt));
        return TimeSpan.FromSeconds(random.NextDouble() * ceiling);
    }
}
#endregion
