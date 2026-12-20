// Example: System.Collections.Immutable — ImmutableArray, ImmutableList, ImmutableDictionary, builders.
// Module: csharp/06a-collections-catalog (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Immutable"
using System.Collections.Immutable;

namespace Examples;

public static class Immutable
{
    #region versions
    // Every "change" returns a new collection; the old version stays valid and shares nodes.
    public static (int V1, int V2, int V3) Versions()
    {
        var v1 = ImmutableList.Create(1, 2, 3);
        var v2 = v1.Add(4);
        var v3 = v2.RemoveAt(0);
        return (v1.Count, v2.Count, v3.Count);
    }
    #endregion

    #region builder
    // Many changes: a builder mutates in place, ToImmutable seals the result.
    public static ImmutableDictionary<string, int> Index(IEnumerable<string> words)
    {
        var builder = ImmutableDictionary.CreateBuilder<string, int>();
        foreach (var w in words) builder[w] = builder.GetValueOrDefault(w) + 1;
        return builder.ToImmutable();
    }

    // MoveToImmutable hands the builder's array over without copying; Count must equal Capacity.
    public static ImmutableArray<int> Squares(int n)
    {
        var builder = ImmutableArray.CreateBuilder<int>(n);
        for (var i = 1; i <= n; i++) builder.Add(i * i);
        return builder.MoveToImmutable();
    }
    #endregion

    #region snapshot
    // A shared configuration that readers use without locks: swap the whole reference.
    public sealed class FeatureFlags
    {
        private ImmutableHashSet<string> _enabled = [];

        public bool IsOn(string flag) => _enabled.Contains(flag); // reads see one consistent version

        public void Enable(string flag) =>
            ImmutableInterlocked.Update(ref _enabled, (set, f) => set.Add(f), flag); // CAS retry loop
    }
    #endregion
}
