namespace Examples;

public static class Handlers
{
    #region first-chance
    // FirstChanceException fires on every throw, before any catch decides anything.
    public static (int, int, int) FirstChance()
    {
        var count = 0;
        var thread = Environment.CurrentManagedThreadId;
        void OnFirstChance(object? s, System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs e)
        {
            if (Environment.CurrentManagedThreadId == thread) count++;
        }

        AppDomain.CurrentDomain.FirstChanceException += OnFirstChance;
        try
        {
            try { throw new Exception("a"); } catch { }                                      // one throw
            var afterOne = count;
            try { try { throw new Exception("b"); } catch { throw; } } catch { }             // throw + rethrow
            var afterRethrow = count;
            try { try { throw new Exception("c"); } catch (Exception e) { throw new InvalidOperationException("w", e); } } catch { }
            return (afterOne, afterRethrow - afterOne, count - afterRethrow);
        }
        finally { AppDomain.CurrentDomain.FirstChanceException -= OnFirstChance; }
    }
    #endregion
}
