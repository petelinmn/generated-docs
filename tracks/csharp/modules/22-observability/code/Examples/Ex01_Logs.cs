// Example: logs written inside an activity carry its trace context
// Module: csharp/22-observability (basics)
// Tests: dotnet test --filter "FullyQualifiedName~LogTests"
using System.Diagnostics;

namespace Examples;

public static class CorrelatedLogging
{
    // Returns the trace id that was current while the message was logged.
    public static string? LogInside(ActivitySource source, ILogger log)
    {
        using var act = source.StartActivity("Work");
        log.LogInformation("inside activity");
        return act?.TraceId.ToString();          // Activity.Current == act here
    }
}
