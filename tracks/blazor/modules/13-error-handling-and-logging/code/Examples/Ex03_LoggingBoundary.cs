// Example: a boundary that records what it caught.
// Module: blazor/13-error-handling-and-logging (advanced)
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;

namespace Examples;

public sealed partial class Ex03_LoggingBoundary : ErrorBoundary
{
    [Inject] private ILogger<Ex03_LoggingBoundary> Logger { get; set; } = default!;

    [Parameter] public string Area { get; set; } = "page";

    protected override Task OnErrorAsync(Exception exception)
    {
        LogFailure(Logger, exception, Area);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "UI failure in {Area}")]
    private static partial void LogFailure(ILogger logger, Exception exception, string area);
}
