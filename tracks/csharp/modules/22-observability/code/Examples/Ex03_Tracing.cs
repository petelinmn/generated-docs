// Example: parent and child spans, tags, events and an error status
// Module: csharp/22-observability (basics)
// Tests: dotnet test --filter "FullyQualifiedName~TracingTests"
using System.Diagnostics;

namespace Examples;

public static class Tracing
{
    public static void PlaceOrder(ActivitySource source)
    {
        using var parent = source.StartActivity("PlaceOrder", ActivityKind.Server);
        parent?.SetTag("order.id", 42);
        using (var child = source.StartActivity("SaveToDb"))
        {
            child?.SetTag("db.system", "sqlite");
            child?.AddEvent(new ActivityEvent("saved"));
        }
        using (var failing = source.StartActivity("Notify"))
        {
            failing?.SetStatus(ActivityStatusCode.Error, "smtp down");
        }
    }
}
