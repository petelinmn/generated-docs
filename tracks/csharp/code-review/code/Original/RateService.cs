using System.Net.Http.Json;

namespace Shop.Billing;

public sealed record Payment(string Currency, decimal Amount);

public sealed record RateResponse(decimal Rate);

public sealed class RateService(HttpClient http, TimeProvider time)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    private readonly Dictionary<string, (decimal Rate, DateTimeOffset LoadedAt)> _cache = new();

    public async Task<decimal> GetRateAsync(string from, string to, CancellationToken ct = default)
    {
        var key = from + to;

        if (_cache.TryGetValue(key, out var cached) && time.GetUtcNow() - cached.LoadedAt < Lifetime)
        {
            return cached.Rate;
        }

        var response = await http.GetAsync($"rates/{from}/{to}");
        var body = await response.Content.ReadFromJsonAsync<RateResponse>(ct);

        _cache[key] = (body!.Rate, time.GetUtcNow());
        return body.Rate;
    }

    public async Task<IReadOnlyList<decimal>> ConvertAllAsync(
        IEnumerable<Payment> payments, string to, CancellationToken ct = default)
    {
        var results = new List<decimal>();

        payments.ToList().ForEach(async payment =>
        {
            var rate = await GetRateAsync(payment.Currency, to, ct);
            results.Add(payment.Amount * rate);
        });

        return results;
    }
}
