using static Examples.Data;

namespace Examples;

public static class Sets
{
    #region sets
    public static (string, string, string, string) SetOperations()
    {
        int[] a = [1, 2, 2, 3];
        int[] b = [3, 4, 4];
        return (
            Join(a.Union(b)),        // "1 2 3 4"
            Join(a.Intersect(b)),    // "3"
            Join(a.Except(b)),       // "1 2": duplicates are removed too
            Join(a.Concat(b)));      // "1 2 2 3 3 4 4": keeps everything
    }
    #endregion

    #region by
    public static (string, string, string) ByKey()
    {
        string[] banned = ["Rome"];
        var newcomers = new[] { new Person("Fay", "Oslo", 20), new Person("Ann", "Lima", 50) };
        return (
            Join(People.ExceptBy(banned, p => p.City).Select(p => p.Name)),        // one per key
            Join(People.IntersectBy(banned, p => p.City).Select(p => p.Name)),
            Join(People.Take(2).UnionBy(newcomers, p => p.Name).Select(p => p.Name)));
    }
    #endregion

    #region append
    public static (string, string) AppendPrepend()
    {
        int[] source = [2, 3];
        var extended = source.Prepend(1).Append(4);
        return (Join(extended), Join(source));               // the source is unchanged
    }
    #endregion
}
