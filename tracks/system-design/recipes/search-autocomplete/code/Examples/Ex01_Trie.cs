// Example: a trie that keeps the best suggestions ready in every node.
//
// Module: system-design/recipes/search-autocomplete (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Trie"
namespace Suggest.Examples;

public sealed record Phrase(string Text, long Weight);

#region trie
public sealed class SuggestionIndex
{
    private sealed class Node
    {
        public readonly Dictionary<char, Node> Next = [];
        public readonly List<Phrase> Top = [];
    }

    private readonly Node _root = new();
    private readonly int _size;

    // The index is built once from aggregated data and then only read.
    public SuggestionIndex(IEnumerable<Phrase> phrases, int size)
    {
        _size = size;
        foreach (var phrase in phrases.OrderByDescending(p => p.Weight).ThenBy(p => p.Text, StringComparer.Ordinal))
        {
            var node = _root;
            Offer(node, phrase);
            foreach (var letter in Normalize(phrase.Text))
            {
                if (!node.Next.TryGetValue(letter, out var next)) node.Next[letter] = next = new Node();
                node = next;
                Offer(node, phrase);
            }
        }
    }

    // Cost depends on the length of the prefix, not on the number of phrases.
    public IReadOnlyList<string> Suggest(string prefix)
    {
        var node = _root;
        foreach (var letter in Normalize(prefix))
            if (!node.Next.TryGetValue(letter, out node)) return [];
        return node.Top.Select(p => p.Text).ToList();
    }

    public static string Normalize(string text) => text.Trim().ToLowerInvariant();

    private void Offer(Node node, Phrase phrase)
    {
        if (node.Top.Count < _size) node.Top.Add(phrase);   // phrases arrive heaviest first
    }
}
#endregion
