namespace Shop.Checkout;

public sealed record CartLine(string Sku, decimal Price, int Quantity);

public sealed record Cart(IReadOnlyList<CartLine> Lines);

public sealed record PromoCode(string Code, int Percent, DateTime ValidUntil);

public sealed class CartCalculator
{
    private readonly Dictionary<string, PromoCode> _promoCodes;

    public CartCalculator(IEnumerable<PromoCode> promoCodes)
    {
        _promoCodes = promoCodes.ToDictionary(p => p.Code);
    }

    public decimal CalculateTotal(Cart cart, string? code, DateTime now)
    {
        try
        {
            decimal total = 0;

            foreach (var line in cart.Lines)
            {
                if (line.Quantity <= 0)
                {
                    throw new ArgumentException($"Invalid quantity for {line.Sku}");
                }

                total += line.Price * line.Quantity;
            }

            if (code != null && _promoCodes.TryGetValue(code, out var promo))
            {
                if (now <= promo.ValidUntil)
                {
                    total -= total * (promo.Percent / 100);
                }
            }

            return Math.Round(total, 2);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to calculate total: {ex.Message}");
            return 0;
        }
    }
}
