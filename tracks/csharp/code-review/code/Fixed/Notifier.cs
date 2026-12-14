// Fixed version of task 08. Tests: dotnet test --filter "FullyQualifiedName~NotifierTests"
using System.Net;
using System.Net.Http.Json;

namespace Shop.Notifications.Fixed;

public sealed record Notification(string UserId, string Text);

public sealed class Notifier(HttpClient http, TimeProvider time)
{
    private const int MaxAttempts = 3;

    public async Task<bool> SendAsync(Notification notification, CancellationToken ct = default)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            // A request object can be sent only once, so every attempt gets a new one.
            using var request = new HttpRequestMessage(HttpMethod.Post, "notifications")
            {
                Content = JsonContent.Create(notification),
            };

            try
            {
                using var response = await http.SendAsync(request, ct);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                if (!IsTransient(response.StatusCode))
                {
                    return false;
                }
            }
            catch (HttpRequestException)
            {
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                // HttpClient.Timeout, not a cancellation by the caller.
            }

            if (attempt < MaxAttempts)
            {
                await Task.Delay(TimeSpan.FromSeconds(attempt), time, ct);
            }
        }

        return false;
    }

    private static bool IsTransient(HttpStatusCode status) =>
        status is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests
        || (int)status >= 500;
}
