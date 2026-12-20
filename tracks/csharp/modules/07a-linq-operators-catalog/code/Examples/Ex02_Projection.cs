using static Examples.Data;

namespace Examples;

public static class Projection
{
    #region select
    public static (string, string) Select()
    {
        var names = People.Select(p => p.Name.ToUpperInvariant());
        var numbered = People.Take(3).Select((p, i) => $"{i + 1}.{p.Name}");
        return (Join(names), Join(numbered));
    }
    #endregion

    #region select-many
    public static (string, string) SelectMany()
    {
        string[] lines = ["a b", "", "c"];
        var words = lines.SelectMany(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var pairs = new[] { 1, 2 }.SelectMany(n => new[] { "x", "y" }, (n, s) => n + s);
        return (Join(words), Join(pairs));               // "a b c", "1x 1y 2x 2y"
    }
    #endregion

    #region index
    public static string Index() =>
        Join(new[] { "a", "b" }.Index().Select(x => $"{x.Index}:{x.Item}"));   // "0:a 1:b"
    #endregion

    #region zip
    public static (string, string) Zip()
    {
        int[] ids = [1, 2, 3];
        string[] names = ["a", "b"];
        var pairs = ids.Zip(names);                       // stops at the shorter input
        var triples = ids.Zip(names, new[] { true, false, true });
        return (Join(pairs), Join(triples));
    }
    #endregion

    #region chunk
    public static string Chunk() =>
        string.Join(" | ", Enumerable.Range(1, 7).Chunk(3).Select(chunk => Join(chunk)));
    #endregion
}
