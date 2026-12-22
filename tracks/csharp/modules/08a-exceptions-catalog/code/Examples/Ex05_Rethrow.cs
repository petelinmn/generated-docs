using System.Runtime.ExceptionServices;

namespace Examples;

public static class Rethrow
{
    private static void Origin() => throw new InvalidOperationException("origin");

    private static void RethrowKeep() { try { Origin(); } catch { throw; } }
    // CA2200 flags `throw ex;`: here it is the point of the example.
#pragma warning disable CA2200
    private static void RethrowEx() { try { Origin(); } catch (Exception ex) { throw ex; } }
#pragma warning restore CA2200
    private static void RethrowWrapped() { try { Origin(); } catch (Exception ex) { throw new ApplicationException("wrapped", ex); } }

    private static string[] Frames(Action action)
    {
        try { action(); }
        catch (Exception e)
        {
            return (e.StackTrace ?? "").Split('\n').Select(l => l.Trim()).Where(l => l.StartsWith("at ", StringComparison.Ordinal))
                .Select(l => l[3..].Split('(')[0].Replace("Examples.Rethrow.", "")).Where(n => n == "Origin" || n.StartsWith("Rethrow", StringComparison.Ordinal)).ToArray();
        }
        return [];
    }

    #region throw-forms
    // Frames of the stack trace for each form of rethrowing (innermost first).
    public static (string, string, string) Forms() => (
        string.Join(" < ", Frames(RethrowKeep).Take(3)),       // throw;       the origin is kept
        string.Join(" < ", Frames(RethrowEx).Take(3)),         // throw ex;    the trace restarts here
        string.Join(" < ", Frames(RethrowWrapped).Take(3)));   // wrapped:     a new exception, the old one is Inner
    #endregion

    #region dispatch-info
    // ExceptionDispatchInfo keeps the original trace even when the exception is thrown later and elsewhere.
    public static (bool, bool) Dispatch()
    {
        ExceptionDispatchInfo? captured = null;
        try { Origin(); } catch (Exception e) { captured = ExceptionDispatchInfo.Capture(e); }

        try { captured!.Throw(); }
        catch (Exception e)
        {
            var trace = e.StackTrace!;
            return (trace.Contains(nameof(Origin)), trace.Contains("End of stack trace from previous location"));
        }
        return default;
    }
    #endregion

    #region set-trace
    // SetCurrentStackTrace gives a never-thrown exception the stack of the place where it is created.
    public static (bool, bool, string) SetTrace()
    {
        var created = new InvalidOperationException("created, not thrown");
        var before = created.StackTrace is null;
        ExceptionDispatchInfo.SetCurrentStackTrace(created);
        var after = created.StackTrace!.Contains(nameof(SetTrace));

        // SetRemoteStackTrace attaches text, for example a trace received from another process.
        var remote = ExceptionDispatchInfo.SetRemoteStackTrace(new TimeoutException("remote"), "   at Worker.Run()");
        try { throw remote; }
        catch (Exception e) { return (before, after, e.StackTrace!.Split('\n')[0].Trim()); }
    }
    #endregion
}
