using System.Runtime.ExceptionServices;

namespace Solutions;

#region retry
public static class Retry
{
    // Runs the action up to `attempts` times. A non-transient failure is rethrown at once with its
    // original stack; when every attempt fails with a transient error, all of them are reported.
    public static T Run<T>(Func<int, T> action, int attempts, Func<Exception, bool> isTransient)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(isTransient);
        ArgumentOutOfRangeException.ThrowIfLessThan(attempts, 1);

        var failures = new List<Exception>();
        for (var attempt = 1; attempt <= attempts; attempt++)
        {
            try { return action(attempt); }
            catch (Exception e) when (isTransient(e)) { failures.Add(e); }
            catch (Exception e) { ExceptionDispatchInfo.Capture(e).Throw(); }
        }
        throw new AggregateException($"All {attempts} attempts failed.", failures);
    }
}
#endregion

#region describe
public static class ErrorText
{
    // "Type: first line of the message", the inner exceptions after "->", aggregate children in [a | b].
    public static string Describe(Exception e)
    {
        var head = $"{e.GetType().Name}: {e.Message.Split('\n')[0].TrimEnd()}";
        return e switch
        {
            AggregateException { InnerExceptions.Count: > 0 } agg =>
                head + " -> [" + string.Join(" | ", agg.InnerExceptions.Select(Describe)) + "]",
            { InnerException: { } inner } => head + " -> " + Describe(inner),
            _ => head,
        };
    }
}
#endregion

#region dispose-all
public static class Disposer
{
    // Disposes in reverse order and never stops at a failure. One failure is rethrown as it was,
    // several are combined into an AggregateException.
    public static void DisposeAll(IEnumerable<IDisposable> items)
    {
        List<Exception>? errors = null;
        foreach (var item in items.Reverse())
        {
            try { item.Dispose(); }
            catch (Exception e) { (errors ??= []).Add(e); }
        }

        if (errors is null) return;
        if (errors.Count == 1) ExceptionDispatchInfo.Capture(errors[0]).Throw();
        throw new AggregateException(errors);
    }
}
#endregion

#region outcome
public readonly struct Outcome<T>
{
    private readonly T? _value;
    private readonly Exception? _error;
    private Outcome(T? value, Exception? error) { _value = value; _error = error; }

    public bool IsSuccess => _error is null;
    public Exception? Error => _error;

    public static Outcome<T> Success(T value) => new(value, null);
    public static Outcome<T> Failure(Exception error) => new(default, error);

    // Runs the function and turns the exceptions accepted by the filter into a value.
    public static Outcome<T> Try(Func<T> func, Func<Exception, bool>? accept = null)
    {
        try { return Success(func()); }
        catch (Exception e) when (accept?.Invoke(e) ?? true) { return Failure(e); }
    }

    public Outcome<TOut> Map<TOut>(Func<T, TOut> map) =>
        _error is null ? Outcome<TOut>.Try(MapValue(map, _value!)) : Outcome<TOut>.Failure(_error);

    // A copy of the value for the lambda: structs cannot capture `this`.
    private static Func<TOut> MapValue<TOut>(Func<T, TOut> map, T value) => () => map(value);

    public Outcome<TOut> Bind<TOut>(Func<T, Outcome<TOut>> next) =>
        _error is null ? next(_value!) : Outcome<TOut>.Failure(_error);

    // Back to exceptions at the boundary: the original stack is kept.
    public T GetOrThrow()
    {
        if (_error is not null) ExceptionDispatchInfo.Capture(_error).Throw();
        return _value!;
    }
}
#endregion

#region recorder
public sealed class ThrowRecorder : IDisposable
{
    private readonly int _thread = Environment.CurrentManagedThreadId;
    private readonly List<string> _types = [];

    public ThrowRecorder() => AppDomain.CurrentDomain.FirstChanceException += OnThrown;

    // Only the throws made on the thread that created the recorder: other threads and tests do not leak in.
    private void OnThrown(object? sender, FirstChanceExceptionEventArgs e)
    {
        if (Environment.CurrentManagedThreadId == _thread) _types.Add(e.Exception.GetType().Name);
    }

    public IReadOnlyList<string> Types => _types;
    public void Dispose() => AppDomain.CurrentDomain.FirstChanceException -= OnThrown;
}
#endregion

#region when-all
public static class TaskExtras
{
    // Waits for every task; reports all failures (WhenAll awaits only the first one).
    public static async Task WhenAllOrThrow(params Task[] tasks)
    {
        try { await Task.WhenAll(tasks); }
        catch
        {
            var errors = tasks.Where(t => t.IsFaulted).SelectMany(t => t.Exception!.InnerExceptions).ToList();
            if (errors.Count == 0) throw;                       // only cancellations: keep the cancellation
            if (errors.Count == 1) ExceptionDispatchInfo.Capture(errors[0]).Throw();
            throw new AggregateException(errors);
        }
    }
}
#endregion
