// Example: user preferences, quiet hours and a per-user limit decide before anything is sent.
//
// Module: system-design/recipes/notification-service (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Policy"
namespace Notify.Examples;

#region policy
public sealed record Preferences(bool MarketingAllowed, TimeOnly QuietFrom, TimeOnly QuietTo);

public enum Decision { Send, Defer, Drop }

public sealed class Policy(TimeProvider clock, int marketingPerDay)
{
    private readonly Dictionary<(string User, DateOnly Day), int> _sent = [];

    public Decision Decide(Notification notification, Preferences preferences)
    {
        // A login code is wanted now: preferences for marketing do not apply to it.
        if (notification.Priority == Priority.Transactional) return Decision.Send;
        if (!preferences.MarketingAllowed) return Decision.Drop;

        var now = clock.GetUtcNow().UtcDateTime;   // a real service converts to the user's time zone
        // IsBetween handles a range that crosses midnight, such as 22:00-08:00.
        if (TimeOnly.FromDateTime(now).IsBetween(preferences.QuietFrom, preferences.QuietTo))
            return Decision.Defer;

        var key = (notification.User, DateOnly.FromDateTime(now));
        var count = _sent.GetValueOrDefault(key);
        if (count >= marketingPerDay) return Decision.Drop;
        _sent[key] = count + 1;
        return Decision.Send;
    }
}
#endregion
