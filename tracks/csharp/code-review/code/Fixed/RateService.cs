// Fixed version of task 02. Tests: dotnet test --filter "FullyQualifiedName~RateTests"
using System.Collections.Concurrent;
using System.Net.Http.Json;

namespace Shop.Billing.Fixed;

public sealed record Payment(string Currency, decimal Amount);

public sealed record RateResponse(decimal Rate);

public sealed class RateService(HttpClient http, TimeProvider time)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    private readonly ConcurrentDictionary<string, (decimal Rate, DateTimeOffset LoadedAt)> _cache = new();

    public async Task<decimal> GetRateAsync(string from, string to, CancellationToken ct = default)
    {
        var key = from + to;

        if (_cache.TryGetValue(key, out var cached) && time.GetUtcNow() - cached.LoadedAt < Lifetime)
        {
            return cached.Rate;
        }

        // Throws on a non-success status, so a failure never reaches the cache.
        var body = await http.GetFromJsonAsync<RateResponse>($"rates/{from}/{to}", ct);

        _cache[key] = (body!.Rate, time.GetUtcNow());
        return body.Rate;
    }

    public async Task<IReadOnlyList<decimal>> ConvertAllAsync(
        IEnumerable<Payment> payments, string to, CancellationToken ct = default)
    {
        // WhenAll keeps the order of the input. For large batches, limit the number of parallel requests.
        return await Task.WhenAll(payments.Select(async payment =>
            payment.Amount * await GetRateAsync(payment.Currency, to, ct)));
    }
}
