// Example: retries with exponential backoff and a dead letter list.
//
// Module: system-design/recipes/notification-service (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Retry"
namespace Notify.Examples;

public sealed class TransientException(string message) : Exception(message);

#region retry
public sealed class Sender(
    Func<Notification, CancellationToken, Task> provider,
    TimeProvider clock,
    int maxAttempts = 4)
{
    private readonly List<(Notification Notification, string Reason)> _dead = [];

    public IReadOnlyList<(Notification Notification, string Reason)> DeadLetters => _dead;

    public static TimeSpan Backoff(int attempt) => TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));

    public async Task<bool> SendAsync(Notification notification, CancellationToken token = default)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await provider(notification, token);
                return true;
            }
            catch (TransientException e) when (attempt >= maxAttempts)
            {
                _dead.Add((notification, e.Message));
                return false;
            }
            catch (TransientException)
            {
                // Real services add random jitter so that retries do not arrive together.
                await Task.Delay(Backoff(attempt), clock, token);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                _dead.Add((notification, e.Message));   // a permanent error: retrying cannot help
                return false;
            }
        }
    }
}
#endregion
