namespace Examples;

public static class Syntax
{
    #region catch-order
    // The first matching catch wins; a filter that returns false is "no match".
    public static string[] CatchOrder()
    {
        static string Run(Exception e)
        {
            try { throw e; }
            catch (ArgumentNullException) { return "ArgumentNull"; }
            catch (ArgumentException ex) when (ex.ParamName == "id") { return "Argument(id)"; }
            catch (ArgumentException) { return "Argument"; }
            catch (Exception ex) when (ex is IOException or TimeoutException) { return "IO or timeout"; }
            catch { return "anything else"; }   // also non-CLS objects; here equal to catch (Exception)
        }

        return
        [
            Run(new ArgumentNullException("x")),
            Run(new ArgumentException("m", "id")),
            Run(new ArgumentException("m", "other")),
            Run(new FileNotFoundException()),
            Run(new TimeoutException()),
            Run(new InvalidCastException()),
        ];
    }
    #endregion

    #region two-pass
    // Pass 1 finds a handler and runs filters; pass 2 unwinds and runs finally blocks.
    public static string TwoPass()
    {
        var log = new List<string>();
        void Inner()
        {
            try { throw new InvalidOperationException(); }
            finally { log.Add("inner finally"); }
        }

        try
        {
            try { Inner(); }
            catch (InvalidOperationException) when (Log(log, "filter")) { log.Add("never"); }
        }
        catch (InvalidOperationException) { log.Add("outer catch"); }

        return string.Join(" > ", log);

        static bool Log(List<string> log, string text) { log.Add(text); return false; }   // false: keep searching
    }
    #endregion

    #region finally-rules
    private static int ReturnBeforeFinally()
    {
        var x = 1;
        try { return x; }          // the value 1 is saved here
        finally { x = 99; }        // changing the local does not change the result
    }

    private static string FinallyReplaces()
    {
        try
        {
            try { throw new InvalidOperationException("original"); }
            finally { throw new TimeoutException("from finally"); }   // the original is lost
        }
        catch (Exception e) { return $"{e.GetType().Name}: {e.Message}, inner={(e.InnerException?.Message ?? "none")}"; }
    }

    private static string FinallyAfterReturnInCatch()
    {
        var log = new List<string>();
        string Local()
        {
            try { throw new Exception(); }
            catch { log.Add("catch"); return "returned"; }
            finally { log.Add("finally"); }
        }
        return Local() + ": " + string.Join(",", log);
    }

    public static (int, string, string) FinallyRules() => (ReturnBeforeFinally(), FinallyReplaces(), FinallyAfterReturnInCatch());
    #endregion

    #region await-in-catch
    // await is allowed in catch and finally since C# 6.
    public static async Task<string> AwaitInCatch()
    {
        var log = new List<string>();
        try
        {
            await Task.Delay(1);
            throw new InvalidOperationException("boom");
        }
        catch (InvalidOperationException e)
        {
            await Task.Delay(1);
            log.Add("catch " + e.Message);
        }
        finally
        {
            await Task.Delay(1);
            log.Add("finally");
        }
        return string.Join(", ", log);
    }
    #endregion

    #region yield
    // yield return is allowed in try/finally, not in try with catch (compiler error CS1626).
    private static IEnumerable<int> WithFinally(List<string> log)
    {
        try { yield return 1; yield return 2; }
        finally { log.Add("iterator finally"); }
    }

    public static string YieldInTry()
    {
        var log = new List<string>();
        foreach (var x in WithFinally(log)) { log.Add($"got {x}"); break; }   // Dispose runs the finally block
        return string.Join(", ", log);
    }
    #endregion

    #region using-masking
    private sealed class Res(string name, bool failOnDispose, List<string> log) : IDisposable
    {
        public void Dispose()
        {
            log.Add("dispose " + name);
            if (failOnDispose) throw new InvalidOperationException("dispose " + name);
        }
    }

    // An exception from Dispose replaces the one from the body; the resources close in reverse order.
    public static string UsingMasking()
    {
        var log = new List<string>();
        try
        {
            using var a = new Res("a", false, log);
            using var b = new Res("b", true, log);
            throw new ArgumentException("body");
        }
        catch (Exception e) { log.Add($"caught {e.GetType().Name}: {e.Message}"); }
        return string.Join(" > ", log);
    }
    #endregion
}
