using System.Runtime.CompilerServices;

namespace Examples;

public static class Special
{
    #region type-initializer
    private static class Broken
    {
        public static readonly int Value = Compute();
        private static int Compute() => throw new InvalidOperationException("config missing");
        public static int Read() => Value;
    }

    // A failed static constructor poisons the type: every later use throws TypeInitializationException.
    public static (string, string, string) TypeInitializer()
    {
        string Run()
        {
            try { Broken.Read(); return "no exception"; }
            catch (TypeInitializationException e) { return $"{e.GetType().Name} <- {e.InnerException!.GetType().Name}: {e.InnerException.Message}"; }
        }
        return (Run(), Run(), Run().Contains("config missing") ? "inner kept" : "inner lost");
    }
    #endregion

    #region lazy
    // Lazy<T> caches an exception in the default mode, but not in PublicationOnly.
    public static (int, int) LazyFailures()
    {
        int Calls(LazyThreadSafetyMode mode)
        {
            var calls = 0;
            var lazy = new Lazy<int>(() => { calls++; if (calls < 3) throw new InvalidOperationException(); return 1; }, mode);
            for (var i = 0; i < 3; i++) { try { _ = lazy.Value; } catch (InvalidOperationException) { } }
            return calls;
        }
        return (Calls(LazyThreadSafetyMode.ExecutionAndPublication), Calls(LazyThreadSafetyMode.PublicationOnly));
    }
    #endregion

    #region multicast
    // One failing handler stops the rest of the multicast delegate; GetInvocationList isolates them.
    public static (string, string) Multicast()
    {
        var log = new List<string>();
        Action handlers = () => log.Add("h1");
        handlers += () => throw new InvalidOperationException("h2");
        handlers += () => log.Add("h3");

        try { handlers(); } catch (InvalidOperationException) { }
        var plain = string.Join(",", log);

        log.Clear();
        var errors = new List<Exception>();
        foreach (var h in handlers.GetInvocationList().Cast<Action>())
        {
            try { h(); } catch (Exception e) { errors.Add(e); }
        }
        return (plain, $"{string.Join(",", log)} + {errors.Count} error");
    }
    #endregion

    #region lock
    // lock is try/finally over Monitor: an exception inside does not leave the lock taken.
    public static (bool, bool) LockReleased()
    {
        var gate = new object();
        try { lock (gate) { throw new InvalidOperationException(); } } catch (InvalidOperationException) { }
        return (Monitor.IsEntered(gate), Task.Run(() => Monitor.TryEnter(gate, 0)).Result);
    }
    #endregion

    #region stack-guard
    // EnsureSufficientExecutionStack converts a would-be stack overflow into a catchable exception.
    private static int Depth(int n)
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        return Depth(n + 1) + 1;
    }

    public static string DeepRecursion()
    {
        try { return Depth(0).ToString(); }
        catch (InsufficientExecutionStackException e) { return e.GetType().Name; }
    }

    // TryEnsureSufficientExecutionStack returns false instead of throwing.
    public static bool CanRecurse() => RuntimeHelpers.TryEnsureSufficientExecutionStack();
    #endregion

    #region checked-context
    public static (int, string, int) Checked()
    {
        var max = int.MaxValue;
        var wrapped = unchecked(max + 1);                                  // the default for ordinary code
        string error;
        try { error = checked(max + 1).ToString(); } catch (OverflowException e) { error = e.GetType().Name; }
        var converted = unchecked((int)3_000_000_000L);                    // conversions are unchecked by default too
        return (wrapped, error, converted);
    }
    #endregion

    #region deferred-iterator
    // An iterator method runs nothing at the call; argument checks inside it fire on the first MoveNext.
    private static IEnumerable<int> Numbers(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        for (var i = 0; i < count; i++) yield return i;
    }

    private static IEnumerable<int> NumbersEager(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        return Core(count);
        static IEnumerable<int> Core(int count) { for (var i = 0; i < count; i++) yield return i; }
    }

    public static (string, string) IteratorValidation()
    {
        string At(Func<IEnumerable<int>> make)
        {
            try { var q = make(); return "created"; } catch (ArgumentOutOfRangeException) { return "thrown at call"; }
        }
        return (At(() => Numbers(-1)), At(() => NumbersEager(-1)));
    }
    #endregion

    #region reflection
    private static void Fails() => throw new InvalidOperationException("inside");

    // Reflection wraps whatever the called method throws, unless asked not to.
    public static (string, string, string) ReflectionWrapping()
    {
        var method = typeof(Special).GetMethod(nameof(Fails), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
        string Name(Action a) { try { a(); return "none"; } catch (Exception e) { return e.GetType().Name; } }
        return (
            Name(() => method.Invoke(null, null)),                                                      // TargetInvocationException
            Name(() => method.Invoke(null, System.Reflection.BindingFlags.DoNotWrapExceptions, null, null, null)),   // the original
            Name(() => ((Action)Fails).DynamicInvoke()));                                               // wrapped as well
    }
    #endregion
}
