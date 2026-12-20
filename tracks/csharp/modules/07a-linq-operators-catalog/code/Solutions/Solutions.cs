namespace Solutions;

public record Sale(string Region, string Product, decimal Amount);

#region top-per-group
public static class Reports
{
    // The n largest sales of every region, regions in order of first appearance.
    public static IEnumerable<(string Region, Sale[] Top)> TopPerRegion(IEnumerable<Sale> sales, int n) =>
        sales.GroupBy(s => s.Region)
             .Select(g => (g.Key, g.OrderByDescending(s => s.Amount).Take(n).ToArray()));
}
#endregion

#region frequency
public static class Words
{
    public static (string Word, int Count)[] MostCommon(string text, int n) =>
        text.Split([' ', ',', '.', '!', '?', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
            .CountBy(word => word.ToLowerInvariant())
            .OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key, StringComparer.Ordinal)
            .Take(n)
            .Select(pair => (pair.Key, pair.Value))
            .ToArray();
}
#endregion

public static class SequenceExtensions
{
    #region scan
    // Like Aggregate, but yields every intermediate value, lazily.
    public static IEnumerable<TState> Scan<T, TState>(this IEnumerable<T> source, TState seed, Func<TState, T, TState> step)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(step);
        return Iterate();

        IEnumerable<TState> Iterate()
        {
            var state = seed;
            foreach (var item in source) yield return state = step(state, item);
        }
    }
    #endregion

    #region chunk-while
    // Splits into runs: a new chunk starts when the predicate is false for two neighbours.
    public static IEnumerable<IReadOnlyList<T>> ChunkWhile<T>(this IEnumerable<T> source, Func<T, T, bool> sameChunk)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(sameChunk);
        return Iterate();

        IEnumerable<IReadOnlyList<T>> Iterate()
        {
            List<T>? chunk = null;
            foreach (var item in source)
            {
                if (chunk is not null && !sameChunk(chunk[^1], item))
                {
                    yield return chunk;
                    chunk = null;
                }
                (chunk ??= []).Add(item);
            }
            if (chunk is not null) yield return chunk;
        }
    }
    #endregion

    #region merge-sorted
    // Merges two sorted sequences lazily; works with infinite inputs.
    public static IEnumerable<T> MergeSorted<T>(this IEnumerable<T> first, IEnumerable<T> second, IComparer<T>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        comparer ??= Comparer<T>.Default;
        return Iterate();

        IEnumerable<T> Iterate()
        {
            using var a = first.GetEnumerator();
            using var b = second.GetEnumerator();
            var hasA = a.MoveNext();
            var hasB = b.MoveNext();
            while (hasA && hasB)
            {
                if (comparer.Compare(a.Current, b.Current) <= 0) { yield return a.Current; hasA = a.MoveNext(); }
                else { yield return b.Current; hasB = b.MoveNext(); }
            }
            while (hasA) { yield return a.Current; hasA = a.MoveNext(); }
            while (hasB) { yield return b.Current; hasB = b.MoveNext(); }
        }
    }
    #endregion

    #region batch-async
    // Groups an async stream into arrays of at most `size` elements.
    public static async IAsyncEnumerable<T[]> Batch<T>(
        this IAsyncEnumerable<T> source, int size,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        var batch = new List<T>(size);
        await foreach (var item in source.WithCancellation(cancellationToken))
        {
            batch.Add(item);
            if (batch.Count < size) continue;
            yield return batch.ToArray();
            batch.Clear();
        }
        if (batch.Count > 0) yield return batch.ToArray();
    }
    #endregion
}
