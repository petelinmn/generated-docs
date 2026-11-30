// Solutions to the chat messenger exercises.
//
// Module: system-design/recipes/chat-messenger (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
namespace Chat.Solutions;

public static class Exercises
{
    #region key
    // Exercise 1: the same direct conversation id whoever writes first.
    public static string DirectChatId(string a, string b) =>
        string.CompareOrdinal(a, b) <= 0 ? $"{a}:{b}" : $"{b}:{a}";
    #endregion

    #region route
    // Exercise 2: group the recipients of a message by gateway - one call per gateway.
    public static IReadOnlyDictionary<string, List<string>> Route(
        IEnumerable<string> members, Func<string, IReadOnlyList<string>> gatewaysOf, out List<string> offline)
    {
        var routes = new Dictionary<string, List<string>>();
        offline = [];
        foreach (var member in members)
        {
            var gateways = gatewaysOf(member);
            if (gateways.Count == 0) offline.Add(member);
            foreach (var gateway in gateways)
            {
                if (!routes.TryGetValue(gateway, out var users)) routes[gateway] = users = [];
                users.Add(member);
            }
        }
        return routes;
    }
    #endregion

    #region storage
    // Exercise 3: storage per year, in terabytes (10^12 bytes).
    public static double TerabytesPerYear(long messagesPerDay, int bytesPerMessage, int replicas) =>
        messagesPerDay * 365.0 * bytesPerMessage * replicas / 1e12;
    #endregion
}
