// Solution: exercise 3 - a short code that links a user's complaint to a log record.
// Module: blazor/13-error-handling-and-logging (exercises)
using Microsoft.Extensions.Logging;

namespace Solutions;

public static class ErrorReport
{
    public static string Log(ILogger logger, Exception exception)
    {
        var code = Guid.NewGuid().ToString("N")[..8];
        logger.LogError(exception, "Failure {ErrorCode}", code);
        return code;
    }
}
