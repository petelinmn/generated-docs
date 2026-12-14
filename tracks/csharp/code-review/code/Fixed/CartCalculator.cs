// Fixed version of task 01. Tests: dotnet test --filter "FullyQualifiedName~CartTests"
namespace Shop.Checkout.Fixed;

public sealed record CartLine(string Sku, decimal Price, int Quantity);

public sealed record Cart(IReadOnlyList<CartLine> Lines);

// DateOnly says what the business means: a day, not a moment.
public sealed record PromoCode(string Code, int Percent, DateOnly ValidUntil);

public sealed class CartCalculator
{
    private readonly Dictionary<string, PromoCode> _promoCodes;

    public CartCalculator(IEnumerable<PromoCode> promoCodes)
    {
        _promoCodes = promoCodes.ToDictionary(p => p.Code, StringComparer.OrdinalIgnoreCase);
    }

    public decimal CalculateTotal(Cart cart, string? code, DateTime now)
    {
        decimal total = 0;

        foreach (var line in cart.Lines)
        {
            if (line.Quantity <= 0)
            {
                throw new ArgumentException($"Invalid quantity for {line.Sku}", nameof(cart));
            }

            total += line.Price * line.Quantity;
        }

        if (code != null
            && _promoCodes.TryGetValue(code, out var promo)
            && DateOnly.FromDateTime(now) <= promo.ValidUntil)
        {
            total -= total * promo.Percent / 100;
        }

        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}
