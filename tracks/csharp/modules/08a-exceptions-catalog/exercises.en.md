---
title: "Exercises: Exceptions Reference for .NET"
lang: en
track: csharp
kind: module
doc: exercises
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, exception-dispatch-info, aggregate-exception, result-pattern, first-chance-exception]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exercises: Exceptions Reference for .NET

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~SolutionTests"` in the `code/` folder.

## 1. 🟢 Retry that respects the cause

**Task:** `Retry.Run(action, attempts, isTransient)` calls `action(attemptNumber)` up to `attempts` times. A transient failure (`isTransient` returned `true`) leads to a new attempt. A permanent failure is thrown at once, **with the stack of the original exception**. If all attempts ended with transient failures, throw an `AggregateException` with all the errors.

<details><summary>Hint</summary>

Two `catch` blocks in a row: the first with the filter `when (isTransient(e))`, the second for the rest. Throw without losing the stack with `ExceptionDispatchInfo`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

The `when` filter is evaluated before the stack is unwound and does not change the exception; for a permanent failure `ExceptionDispatchInfo` keeps the original stack, and the `catch` does not wrap the error. The test `Retry_rethrows_permanent_failure_at_once_with_its_stack` checks that the original method is in the stack.

</details>

## 2. 🟢 Describing a chain

**Task:** `ErrorText.Describe(e)` returns a string like `Exception: outer -> InvalidOperationException: middle -> TimeoutException: root`. For an `AggregateException` the child exceptions are written in square brackets separated by ` | `.

<details><summary>Hint</summary>

Take the first line of `Message` (an `ArgumentException` message is multi-line). Implement it recursively and handle `AggregateException` in a separate `switch` branch.

</details>

<details><summary>Solution</summary>

```csharp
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
```

</details>

## 3. 🟡 DisposeAll

**Task:** `Disposer.DisposeAll(items)` closes resources in reverse order and **does not stop** at a failure. If one failed, throw it as is; if several, an `AggregateException`.

<details><summary>Hint</summary>

Put errors in a list (create it lazily) and decide what to throw after the loop. Throw a single failure with `ExceptionDispatchInfo`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

Unlike nested `using` blocks, where a `Dispose` failure replaces the exception from the body, `DisposeAll` does not lose a single error.

</details>

## 4. 🟡 Outcome

**Task:** an `Outcome<T>` type holding a value or an exception. `Try(func, accept)` turns the exceptions accepted by the filter into a value (the others propagate); `Map`, `Bind`; `GetOrThrow()` returns the value or throws the exception **keeping the original stack**.

<details><summary>Hint</summary>

`Try` is `try`/`catch (Exception e) when (...)`. `Map` must itself turn an exception from the mapping function into an error. A struct cannot capture `this` in a lambda: copy the value.

</details>

<details><summary>Solution</summary>

```csharp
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
```

</details>

## 5. 🔴 ThrowRecorder

**Task:** `ThrowRecorder` is an `IDisposable` scope that records the type names of all exceptions **thrown on the current thread** since its creation (including caught ones and rethrows). After `Dispose` the recording stops.

<details><summary>Hint</summary>

`AppDomain.CurrentDomain.FirstChanceException`; do not forget to unsubscribe and to compare the thread id.

</details>

<details><summary>Solution</summary>

```csharp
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
```

The test for "another thread" uses a `Thread`, not `Task.Run(...).Wait()`: waiting may run the task on the current thread ([the gotcha](expert.en.md#taskwait-can-run-a-task-inline)).

</details>

## 6. 🔴 WhenAllOrThrow

**Task:** `TaskExtras.WhenAllOrThrow(params Task[] tasks)` waits for all tasks. If one failed, throw its exception as is; if several, an `AggregateException` with all of them; if there were only cancellations, an `OperationCanceledException`.

<details><summary>Hint</summary>

`await Task.WhenAll(...)` in a `try`, and in `catch` collect errors from `Exception.InnerExceptions` of every faulted task. If there are no faulted tasks, it was a cancellation: `throw;`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

</details>
