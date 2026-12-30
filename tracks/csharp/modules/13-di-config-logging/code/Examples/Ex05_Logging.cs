// Example: structured logging with message templates
// Module: csharp/13-di-config-logging (basics)
// Tests: dotnet test --filter "FullyQualifiedName~LoggingTests"
using Microsoft.Extensions.Logging;

namespace Examples;

public class PurchaseService(ILogger<PurchaseService> log)
{
    public void Place(int userId, int count) =>
        log.LogInformation("User {UserId} bought {Count} items", userId, count);
}
