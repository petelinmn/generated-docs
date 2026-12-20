namespace Examples;

#region custom
public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        // Eager argument check, deferred iteration.
        public IEnumerable<T> EveryNth(int step)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentOutOfRangeException.ThrowIfLessThan(step, 1);
            return Iterate(source, step);

            static IEnumerable<T> Iterate(IEnumerable<T> items, int step)
            {
                var i = 0;
                foreach (var item in items)
                    if (i++ % step == 0) yield return item;
            }
        }

        public bool IsEmpty => !source.Any();
    }
}
#endregion
