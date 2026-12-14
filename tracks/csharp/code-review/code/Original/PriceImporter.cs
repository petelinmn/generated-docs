namespace Shop.Catalog;

public sealed record ImportResult(
    IReadOnlyDictionary<string, decimal> Prices, IReadOnlyList<string> Errors);

public static class PriceImporter
{
    public static ImportResult Import(IReadOnlyList<string> lines)
    {
        var prices = new Dictionary<string, decimal>();
        var errors = new List<string>();

        for (var i = 1; i < lines.Count; i++)
        {
            try
            {
                var parts = lines[i].Split(';');
                var price = decimal.Parse(parts[1]);

                prices.Add(parts[0], price);
            }
            catch (FormatException)
            {
                errors.Add($"Line {i}: invalid price");
            }
        }

        return new ImportResult(prices, errors);
    }
}
