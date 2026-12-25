// Example: mixing a large batch index with a small index of recent queries,
// and making visually identical strings compare as equal.
//
// Module: system-design/recipes/search-autocomplete (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Fresh"
using System.Text;

namespace Suggest.Examples;

#region fresh
public static class FreshSuggestions
{
    // "é" can be one code point or "e" plus a combining accent.
    public static string Canonical(string text) =>
        text.Trim().Normalize(NormalizationForm.FormKC).ToLowerInvariant();

    // Both inputs are the top lists of their own index for the same prefix.
    public static IReadOnlyList<string> Merge(
        IEnumerable<Phrase> batch, IEnumerable<Phrase> recent, double boost, int size) =>
        batch.Concat(recent.Select(p => p with { Weight = (long)(p.Weight * boost) }))
            .GroupBy(p => Canonical(p.Text))
            .Select(g => new Phrase(g.Key, g.Sum(p => p.Weight)))
            .OrderByDescending(p => p.Weight)
            .ThenBy(p => p.Text, StringComparer.Ordinal)
            .Take(size)
            .Select(p => p.Text)
            .ToList();
}
#endregion
