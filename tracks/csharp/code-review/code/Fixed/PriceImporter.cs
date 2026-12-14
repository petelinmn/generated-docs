// Fixed version of task 05. Tests: dotnet test --filter "FullyQualifiedName~PriceTests"
using System.Globalization;

namespace Shop.Catalog.Fixed;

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
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            // Numbers in messages are what a person sees in an editor: the header is line 1.
            var number = i + 1;
            var parts = lines[i].Split(';', StringSplitOptions.TrimEntries);

            if (parts.Length != 2 || parts[0].Length == 0)
            {
                errors.Add($"Line {number}: expected 'sku;price'");
            }
            // NumberStyles.Float has no thousands separator, so "10,5" is an error and not 105.
            else if (!decimal.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var price)
                     || price <= 0)
            {
                errors.Add($"Line {number}: invalid price");
            }
            else
            {
                prices[parts[0]] = price;
            }
        }

        return new ImportResult(prices, errors);
    }
}
