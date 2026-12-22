using System.Text.Json;
using Examples;
using Solutions;

public class CatalogTests
{
    [Fact]
    public void Hierarchies() => Assert.Equal(
    [
        "ArgumentNullException > ArgumentException > SystemException > Exception",
        "FileNotFoundException > IOException > SystemException > Exception",
        "ObjectDisposedException > InvalidOperationException > SystemException > Exception",
        "TaskCanceledException > OperationCanceledException > SystemException > Exception",
        "KeyNotFoundException > SystemException > Exception",
        "OverflowException > ArithmeticException > SystemException > Exception",
    ], Catalog.Hierarchies());

    [Fact]
    public void Causes() => Assert.Equal(
    [
        "NullReferenceException", "IndexOutOfRangeException", "ArgumentOutOfRangeException", "KeyNotFoundException",
        "FormatException", "OverflowException", "InvalidCastException", "DivideByZeroException", "OverflowException",
        "OverflowException", "ArrayTypeMismatchException", "InvalidOperationException", "InvalidOperationException",
        "InvalidOperationException", "ArgumentOutOfRangeException", "FormatException", "ArgumentException",
        "UriFormatException", "InvalidOperationException", "OutOfMemoryException",
    ], Catalog.Causes().Select(c => c.Type));

    [Fact]
    public void Io() => Assert.Equal(
        ["FileNotFoundException", "DirectoryNotFoundException", "UnauthorizedAccessException", "ArgumentException", "IOException"],
        Catalog.IoFailures());
}

public class ThrowHelperTests
{
    [Fact]
    public void Argument() => Assert.Equal(
    [
        "ArgumentNullException(name): Value cannot be null. (Parameter 'name')",
        "ArgumentException(empty): The value cannot be an empty string. (Parameter 'empty')",
        "ArgumentException(blank): The value cannot be an empty string or composed entirely of whitespace. (Parameter 'blank')",
        "ArgumentOutOfRangeException(count): count ('-1') must be a non-negative value. (Parameter 'count')",
        "ArgumentOutOfRangeException(zero): zero ('0') must be a non-zero value. (Parameter 'zero')",
        "ArgumentOutOfRangeException(count): count ('-1') must be a non-negative and non-zero value. (Parameter 'count')",
        "ArgumentOutOfRangeException(count): count ('-1') must be less than or equal to '-5'. (Parameter 'count')",
        "ArgumentOutOfRangeException(count): count ('-1') must be greater than '-1'. (Parameter 'count')",
        "ArgumentOutOfRangeException(count): count ('-1') must not be equal to '-1'. (Parameter 'count')",
        "ArgumentOutOfRangeException(count): count ('-1') must be equal to '0'. (Parameter 'count')",
    ], ThrowHelpers.Argument());

    [Fact] public void Disposed() => Assert.Equal("Connection: Cannot access a disposed object.", ThrowHelpers.Disposed());
    [Fact] public void Guard() => Assert.Equal("Requirement failed: items.Count > 0", ThrowHelpers.Guard());
    [Fact] public void ThrowExpression() => Assert.Equal(("a?", "ArgumentNullException:text", "ArgumentOutOfRangeException:kind"), ThrowHelpers.ThrowExpression());
}

public class SyntaxTests
{
    [Fact]
    public void CatchOrder() => Assert.Equal(
        ["ArgumentNull", "Argument(id)", "Argument", "IO or timeout", "IO or timeout", "anything else"], Syntax.CatchOrder());

    [Fact] public void Filters_run_before_finally() => Assert.Equal("filter > inner finally > outer catch", Syntax.TwoPass());

    [Fact]
    public void Finally_rules() => Assert.Equal(
        (1, "TimeoutException: from finally, inner=none", "returned: catch,finally"), Syntax.FinallyRules());

    [Fact] public async Task Await_in_catch() => Assert.Equal("catch boom, finally", await Syntax.AwaitInCatch());
    [Fact] public void Yield_in_try() => Assert.Equal("got 1, iterator finally", Syntax.YieldInTry());

    [Fact]
    public void Using_masking() => Assert.Equal(
        "dispose b > dispose a > caught InvalidOperationException: dispose b", Syntax.UsingMasking());
}

public class AnatomyTests
{
    [Fact] public void Not_thrown() => Assert.Equal((true, true, "System.InvalidOperationException: created only"), Anatomy.NotThrown());

    [Fact]
    public void Properties() => Assert.Equal(
        ("bad value (Parameter 'arg')", "arg", "Thrower", -2147024809, "inner", true), Anatomy.Properties());

    [Fact]
    public void To_string() => Assert.Equal(
    [
        "System.ArgumentException: bad value (Parameter 'arg')",
        " ---> System.Collections.Generic.KeyNotFoundException: inner",
        "   --- End of inner exception stack trace ---",
        "   at Examples.Anatomy.Thrower()",
        "   at Examples.Anatomy.ToStringLines()",
    ], Anatomy.ToStringLines());

    [Fact] public void Hidden_frame() => Assert.Equal((false, true), Anatomy.HiddenFrame());
    [Fact] public void Snapshots() => Assert.Equal((true, true), Anatomy.Snapshots());
    [Fact] public void Chain() => Assert.Equal((3, "TimeoutException"), Anatomy.Chain());
}

public class RethrowTests
{
    [Fact] public void Forms() => Assert.Equal(("Origin < RethrowKeep", "RethrowEx", "RethrowWrapped"), Rethrow.Forms());
    [Fact] public void Dispatch() => Assert.Equal((true, true), Rethrow.Dispatch());
    [Fact] public void Set_trace() => Assert.Equal((true, true, "at Worker.Run()"), Rethrow.SetTrace());
}

public class AsyncErrorTests
{
    [Fact] public async Task Wait_vs_await() => Assert.Equal(("AggregateException(InvalidOperationException)", "InvalidOperationException"), await AsyncErrors.WaitVsAwait());
    [Fact] public async Task When_all() => Assert.Equal(("first", 2, "Faulted"), await AsyncErrors.WhenAll());
    [Fact] public async Task Cancellation() => Assert.Equal(("Canceled", "Faulted", "Canceled", "Canceled", "Faulted"), await AsyncErrors.Cancellation());
    [Fact] public void Throw_on_call() => Assert.Equal((false, true), AsyncErrors.ThrowOnCall());

    [Fact]
    public void Aggregate_operations() => Assert.Equal(
        ("IOException,TimeoutException,InvalidOperationException", "InvalidOperationException", "AggregateException"),
        AsyncErrors.AggregateOps());

    [Fact] public void Parallel_for() => Assert.Equal(("i=1", true), AsyncErrors.ParallelFor());
    [Fact] public async Task From_source() => Assert.Equal("callback timed out / Faulted", await AsyncErrors.FromSource());
    [Fact] public async Task Unobserved() => Assert.Equal("nobody looked", await AsyncErrors.Unobserved());
}

public class HandlerAndSpecialTests
{
    [Fact] public void First_chance() => Assert.Equal((1, 2, 2), Handlers.FirstChance());

    [Fact]
    public void Type_initializer() => Assert.Equal(
        ("TypeInitializationException <- InvalidOperationException: config missing",
         "TypeInitializationException <- InvalidOperationException: config missing", "inner kept"),
        Special.TypeInitializer());

    [Fact] public void Lazy_failures() => Assert.Equal((1, 3), Special.LazyFailures());
    [Fact] public void Multicast() => Assert.Equal(("h1", "h1,h3 + 1 error"), Special.Multicast());
    [Fact] public void Reflection_wrapping() => Assert.Equal(("TargetInvocationException", "InvalidOperationException", "TargetInvocationException"), Special.ReflectionWrapping());
    [Fact] public void Lock_released() => Assert.Equal((false, true), Special.LockReleased());
    [Fact] public void Deep_recursion() => Assert.Equal("InsufficientExecutionStackException", Special.DeepRecursion());
    [Fact] public void Checked() => Assert.Equal((-2147483648, "OverflowException", -1294967296), Special.Checked());
    [Fact] public void Iterator_validation() => Assert.Equal(("created", "thrown at call"), Special.IteratorValidation());
}

public class CustomAndAlternativeTests
{
    [Fact]
    public void Custom() => Assert.Equal(("Balance 10.00 is below the required 25.50.", 15.5m, true, "BillingException"), Examples.Custom.Usage());

    [Fact] public void Standard_base() => Assert.Equal(("iban", "'XX00' is not a valid IBAN. (Parameter 'iban')"), Examples.Custom.StandardBase());
    [Fact] public void Data() => Assert.Equal((17, 2), Examples.Custom.DataBag());
    [Fact] public void Try_pattern() => Assert.Equal((true, 42, false, false), Alternatives.TryDemo());
    [Fact] public void Result() => Assert.Equal(("ok 5.0", "fail div0"), Alternatives.ResultDemo());
    [Fact] public void Unreachable() => Assert.Equal(("stop", "Unknown 7"), Alternatives.UnreachableDemo());
    [Fact] public void Not_available() => Assert.Equal(["NotSupportedException", "NotImplementedException", "none", "ObjectDisposedException"], Alternatives.NotAvailable());
}

public class ReviewTests
{
    [Fact]
    public void Compare() => Assert.Equal(
    [
        "bad missing: ok 80",
        "bad broken: JsonException, inner=JsonReaderException",
        "bad good: ok 8080",
        "fixed missing: ok 80",
        "fixed broken: InvalidDataException, inner=JsonException",
        "fixed good: ok 8080",
        "fixed null: ArgumentNullException, inner=none",
    ], Review.Compare());

    [Fact]
    public void Bad_version_restarts_the_stack_and_fixed_one_keeps_the_cause()
    {
        var path = Path.Combine(Path.GetTempPath(), "learn-08a-" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, "{ not json");
        try
        {
            var bad = Assert.ThrowsAny<Exception>(() => Review.LoadBad(path, []));
            Assert.DoesNotContain("Deserialize", bad.StackTrace);          // the frames below LoadBad are gone
            var fixedOne = Assert.Throws<InvalidDataException>(() => Review.LoadFixed(path));
            Assert.Contains(path, fixedOne.Message);
            Assert.IsAssignableFrom<JsonException>(fixedOne.InnerException);
        }
        finally { File.Delete(path); }
    }
}

public class SolutionTests
{
    // --- Retry
    [Fact]
    public void Retry_returns_after_transient_failures()
    {
        var calls = new List<int>();
        var result = Retry.Run(attempt => { calls.Add(attempt); return attempt < 3 ? throw new TimeoutException() : "ok"; }, 5, e => e is TimeoutException);
        Assert.Equal("ok", result);
        Assert.Equal([1, 2, 3], calls);
    }

    [Fact]
    public void Retry_reports_all_failures()
    {
        var e = Assert.Throws<AggregateException>(() => Retry.Run<int>(a => throw new TimeoutException($"try {a}"), 3, _ => true));
        Assert.Equal(["try 1", "try 2", "try 3"], e.InnerExceptions.Select(x => x.Message));
        Assert.StartsWith("All 3 attempts failed.", e.Message);
    }

    [Fact]
    public void Retry_rethrows_permanent_failure_at_once_with_its_stack()
    {
        var calls = 0;
        static int Boom() => throw new InvalidOperationException("permanent");
        var e = Assert.Throws<InvalidOperationException>(() => Retry.Run(_ => { calls++; return Boom(); }, 5, x => x is TimeoutException));
        Assert.Equal(1, calls);
        Assert.Contains("Boom", e.StackTrace);
    }

    // --- Describe
    [Fact]
    public void Describe_chain_and_aggregate()
    {
        var chain = new Exception("outer", new InvalidOperationException("middle", new TimeoutException("root")));
        Assert.Equal("Exception: outer -> InvalidOperationException: middle -> TimeoutException: root", ErrorText.Describe(chain));

        var agg = new AggregateException("many", new IOException("io"), new Exception("e", new TimeoutException("t")));
        Assert.Equal("AggregateException: many (io) (e) -> [IOException: io | Exception: e -> TimeoutException: t]", ErrorText.Describe(agg));
    }

    // --- DisposeAll
    private sealed class Probe(string name, List<string> log, bool fail = false) : IDisposable
    {
        public void Dispose() { log.Add(name); if (fail) throw new InvalidOperationException(name); }
    }

    [Fact]
    public void DisposeAll_continues_after_failures()
    {
        var log = new List<string>();
        var e = Assert.Throws<AggregateException>(() =>
            Disposer.DisposeAll([new Probe("a", log, true), new Probe("b", log), new Probe("c", log, true)]));
        Assert.Equal(["c", "b", "a"], log);
        Assert.Equal(["c", "a"], e.InnerExceptions.Select(x => x.Message));
    }

    [Fact]
    public void DisposeAll_single_failure_is_not_wrapped()
    {
        var log = new List<string>();
        Assert.Throws<InvalidOperationException>(() => Disposer.DisposeAll([new Probe("a", log), new Probe("b", log, true)]));
        Assert.Equal(["b", "a"], log);
    }

    // --- Outcome
    [Fact]
    public void Outcome_try_map_bind()
    {
        var ok = Outcome<int>.Try(() => int.Parse("21")).Map(x => x * 2);
        Assert.True(ok.IsSuccess);
        Assert.Equal(42, ok.GetOrThrow());

        var bad = Outcome<int>.Try(() => int.Parse("x")).Map(x => x * 2);
        Assert.IsType<FormatException>(bad.Error);
        Assert.Throws<FormatException>(() => bad.GetOrThrow());

        var chained = ok.Bind(x => x > 40 ? Outcome<string>.Success("big") : Outcome<string>.Failure(new ArgumentException("small")));
        Assert.Equal("big", chained.GetOrThrow());
    }

    [Fact]
    public void Outcome_filter_lets_other_exceptions_escape()
    {
        Assert.Throws<DivideByZeroException>(() =>
            Outcome<int>.Try(() => 1 / int.Parse("0"), e => e is FormatException));
    }

    [Fact]
    public void Outcome_map_captures_exception_from_mapping()
    {
        var o = Outcome<int>.Success(0).Map(x => 10 / x);
        Assert.IsType<DivideByZeroException>(o.Error);
    }

    // --- Recorder
    [Fact]
    public void Recorder_lists_every_throw_on_this_thread()
    {
        using var recorder = new ThrowRecorder();
        try { throw new InvalidOperationException(); } catch { }
        try { try { throw new TimeoutException(); } catch { throw; } } catch { }
        Assert.Equal(["InvalidOperationException", "TimeoutException", "TimeoutException"], recorder.Types);
    }

    [Fact]
    public void Recorder_ignores_other_threads_and_stops_after_dispose()
    {
        var recorder = new ThrowRecorder();
        // A dedicated thread: Task.Wait() may run the task inline on the calling thread.
        var thread = new Thread(() => { try { throw new IOException(); } catch { } });
        thread.Start();
        thread.Join();
        recorder.Dispose();
        try { throw new InvalidOperationException(); } catch { }
        Assert.Empty(recorder.Types);
    }

    // --- WhenAllOrThrow
    private static async Task Fail(string message, int delay) { await Task.Delay(delay); throw new InvalidOperationException(message); }

    [Fact]
    public async Task WhenAllOrThrow_reports_all_failures()
    {
        var e = await Assert.ThrowsAsync<AggregateException>(() => TaskExtras.WhenAllOrThrow(Fail("a", 1), Fail("b", 20), Task.CompletedTask));
        Assert.Equal(["a", "b"], e.InnerExceptions.Select(x => x.Message).Order());
    }

    [Fact]
    public async Task WhenAllOrThrow_single_failure_is_unwrapped()
    {
        var e = await Assert.ThrowsAsync<InvalidOperationException>(() => TaskExtras.WhenAllOrThrow(Fail("only", 1), Task.CompletedTask));
        Assert.Equal("only", e.Message);
    }

    [Fact]
    public async Task WhenAllOrThrow_cancellation_stays_cancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => TaskExtras.WhenAllOrThrow(Task.Delay(1000, cts.Token), Task.CompletedTask));
    }

    [Fact]
    public async Task WhenAllOrThrow_succeeds_when_all_succeed() => await TaskExtras.WhenAllOrThrow(Task.Delay(1), Task.CompletedTask);
}
