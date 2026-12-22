using System.Diagnostics;

namespace Examples;

public static class Anatomy
{
    #region fresh
    // An exception that was created but not thrown has no stack trace and no target site.
    public static (bool, bool, string) NotThrown()
    {
        var e = new InvalidOperationException("created only");
        return (e.StackTrace is null, e.TargetSite is null, e.ToString());
    }
    #endregion

    #region thrown
    private static void Thrower() => throw new ArgumentException("bad value", "arg", new KeyNotFoundException("inner"));

    public static (string, string, string, int, string, bool) Properties()
    {
        try { Thrower(); }
        catch (ArgumentException e)
        {
            e.Data["requestId"] = 42;                        // Data: free-form key/value pairs
            return (
                e.Message.Split('\n')[0],                    // the framework appends "(Parameter 'arg')" on a new line
                e.ParamName!,
                e.TargetSite!.Name,                          // the method that threw
                e.HResult,                                   // COR_E_ARGUMENT
                e.GetBaseException().Message,                // the innermost
                e.StackTrace!.Contains(nameof(Thrower)));
        }
        return default;
    }
    #endregion

    #region tostring
    public static string[] ToStringLines()
    {
        try { Thrower(); }
        catch (Exception e)
        {
            // Lines of ToString(): type and message, the inner one after "--->", the stack frames.
            return e.ToString().Split('\n').Select(l => l.TrimEnd('\r')).Select(l => l.Contains(" in ") ? l[..l.IndexOf(" in ", StringComparison.Ordinal)] : l).ToArray();
        }
        return [];
    }
    #endregion

    #region hidden
    [StackTraceHidden]
    private static void ThrowHelper() => throw new InvalidOperationException("from helper");

    private static void Caller() => ThrowHelper();

    // [StackTraceHidden] removes the helper from the trace; the caller stays.
    public static (bool, bool) HiddenFrame()
    {
        try { Caller(); }
        catch (Exception e) { return (e.StackTrace!.Contains(nameof(ThrowHelper)), e.StackTrace.Contains(nameof(Caller))); }
        return default;
    }
    #endregion

    #region stack-snapshot
    public static (bool, bool) Snapshots()
    {
        var trace = new StackTrace();                       // the current stack, no exception needed
        var env = Environment.StackTrace;                   // the same as a string
        return (trace.GetFrame(0)!.GetMethod()!.Name == nameof(Snapshots), env.Contains(nameof(Snapshots)));
    }
    #endregion

    #region inner-chain
    public static (int, string) Chain()
    {
        var e = new Exception("outer", new InvalidOperationException("middle", new TimeoutException("root")));
        var depth = 0;
        for (Exception? x = e; x is not null; x = x.InnerException) depth++;
        return (depth, e.GetBaseException().GetType().Name);
    }
    #endregion
}
