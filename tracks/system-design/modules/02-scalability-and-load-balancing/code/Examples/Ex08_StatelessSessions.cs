// Example: why instances behind a balancer must be stateless.
// Module: system-design/02-scalability-and-load-balancing (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Sessions"
using System.Collections.Concurrent;

namespace Scaling.Examples;

// A store of sessions: user name by session id.
public interface ISessionStore
{
    void Save(string sessionId, string user);
    string? Find(string sessionId);
}

// Lives inside one instance: invisible to the others.
public sealed class LocalSessions : ISessionStore
{
    private readonly ConcurrentDictionary<string, string> _sessions = new();
    public void Save(string sessionId, string user) => _sessions[sessionId] = user;
    public string? Find(string sessionId) => _sessions.GetValueOrDefault(sessionId);
}

// One application instance. It does not know whether its store is local or shared.
public sealed class AppInstance(string name, ISessionStore sessions)
{
    public string Login(string sessionId, string user)
    {
        sessions.Save(sessionId, user);
        return $"{name}: logged in as {user}";
    }

    public string Profile(string sessionId) =>
        sessions.Find(sessionId) is { } user
            ? $"{name}: hello, {user}"
            : $"{name}: please log in";
}
