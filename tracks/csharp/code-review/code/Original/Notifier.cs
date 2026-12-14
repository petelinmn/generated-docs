using System.Net.Http.Json;

namespace Shop.Notifications;

public sealed record Notification(string UserId, string Text);

public sealed class Notifier(HttpClient http, TimeProvider time)
{
    private const int MaxAttempts = 3;

    public async Task<bool> SendAsync(Notification notification, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "notifications")
        {
            Content = JsonContent.Create(notification),
        };

        for (var attempt = 0; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                var response = await http.SendAsync(request, ct);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            catch (Exception)
            {
            }

            await Task.Delay(TimeSpan.FromSeconds(attempt), time, ct);
        }

        return false;
    }
}
