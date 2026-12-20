using static Examples.Data;

namespace Examples;

public static class Generation
{
    #region range
    public static (string, string, int) RangeRepeatEmpty() =>
        (Join(Enumerable.Range(5, 3)), Join(Enumerable.Repeat("ha", 3)), Enumerable.Empty<int>().Count());
    #endregion

    #region sequence
    public static (string, string, string) Sequences() =>
        (
            Join(Enumerable.Sequence(0, 10, 3)),                  // end is inclusive: "0 3 6 9"
            Join(Enumerable.Sequence(5, 1, -2)),                  // "5 3 1"
            Join(Enumerable.InfiniteSequence(1L, 10L).Take(3)));  // "1 11 21"
    #endregion
}
