// Example: which gateway holds a user's connection, with expiry for silent disconnects.
//
// Module: system-design/recipes/chat-messenger (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Presence"
namespace Chat.Examples;

#region presence
public sealed class Presence(TimeProvider clock, TimeSpan timeToLive)
{
    private readonly Dictionary<(string User, string Device), (string Gateway, DateTimeOffset Expires)> _sessions = [];

    // Called on connect and on every heartbeat.
    public void Beat(string user, string device, string gateway) =>
        _sessions[(user, device)] = (gateway, clock.GetUtcNow() + timeToLive);

    public IReadOnlyList<string> GatewaysOf(string user) =>
        _sessions.Where(s => s.Key.User == user && s.Value.Expires > clock.GetUtcNow())
            .Select(s => s.Value.Gateway)
            .Distinct()
            .Order()
            .ToList();
}
#endregion
