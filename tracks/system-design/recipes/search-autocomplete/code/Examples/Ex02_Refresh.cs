// Example: rebuild the index in the background and swap it in one step.
//
// Module: system-design/recipes/search-autocomplete (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Refresh"
namespace Suggest.Examples;

#region refresh
public sealed class SuggestionService(int size, IReadOnlySet<string> blocked)
{
    private SuggestionIndex _index = new([], size);

    // Readers never wait: they use whichever complete index is current.
    public IReadOnlyList<string> Suggest(string prefix) => Volatile.Read(ref _index).Suggest(prefix);

    public void Rebuild(IEnumerable<Phrase> counts)
    {
        var allowed = counts.Where(p => !blocked.Contains(SuggestionIndex.Normalize(p.Text)));
        var next = new SuggestionIndex(allowed, size);
        Volatile.Write(ref _index, next);
    }

    // Old popularity fades, so that last year's trend does not stay on top for ever.
    public static IEnumerable<Phrase> Merge(
        IEnumerable<Phrase> previous, IEnumerable<Phrase> today, double decay) =>
        previous.Select(p => p with { Weight = (long)(p.Weight * decay) })
            .Concat(today)
            .GroupBy(p => SuggestionIndex.Normalize(p.Text))
            .Select(g => new Phrase(g.Key, g.Sum(p => p.Weight)))
            .Where(p => p.Weight > 0);
}
#endregion
