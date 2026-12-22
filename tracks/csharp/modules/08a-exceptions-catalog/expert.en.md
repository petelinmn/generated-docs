---
title: "Exceptions Reference for .NET: Expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, first-chance-exception, unhandled-exception, performance, interview-questions, code-review]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exceptions Reference for .NET: Expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md), [08 · expert](../08-exceptions/expert.en.md) · **Time:** ~3 h

What the runtime and the process see at a throw, special cases, the cost, a reference of types and hooks, gotchas, code review, questions. Measurements — .NET 11.0.1, x64, Windows 11, Release. The IL handling blocks and the two-pass model are described in detail in the [expert theory of module 08](../08-exceptions/expert.en.md#under-the-hood); here is what is missing there.

## Under the hood

### First chance: FirstChanceException

The `AppDomain.FirstChanceException` event occurs on **every throw**, before the search for a handler. An exception that will be caught later is still seen by it.

```csharp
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
```

Result: `(1, 2, 2)`. One throw — one event; `throw;` in `catch` — one more (two in total); wrapping into a new exception — also two (the old and the new). Consequences:

- A counter of first-chance exceptions in monitoring is not equal to the number of errors: it shows **throws**, including those caught inside libraries.
- The event handler is called on the thread where the throw happened; let it work fast and not throw exceptions itself.
- Do not log "errors" here: you will get noise from normal operation (the framework's internal `try`/`catch`). What you need goes through a `when` filter or a handling boundary.

The `ThrowRecorder` type from [exercise 5](exercises.en.md) packages this as an `IDisposable` scope.

### Unhandled exceptions

An exception that nobody caught terminates the process. Before that, `AppDomain.UnhandledException` is called — for logging, not rescue: the process will terminate anyway (in the example `IsTerminating` is `true`). Checked by running (a file-based app, `dotnet run unhandled.cs`):

```csharp
AppDomain.CurrentDomain.UnhandledException += (s, e) =>
    Console.WriteLine($"UnhandledException: {((Exception)e.ExceptionObject).Message}, terminating={e.IsTerminating}");
AppDomain.CurrentDomain.ProcessExit += (s, e) => Console.WriteLine("ProcessExit");
try { throw new InvalidOperationException("caught one"); } catch { Console.WriteLine("caught"); }
Console.WriteLine("before");
var t = new Thread(() => throw new InvalidOperationException("from thread"));
t.Start(); t.Join();
Console.WriteLine("after (not reached)");
```

```text
caught
before
UnhandledException: from thread, terminating=True
Unhandled exception. System.InvalidOperationException: from thread
   at Program.<>c.<<Main>$>b__0_2() in …\unhandled.cs:line 6
   at System.Threading.Thread.StartCallback(Thread* pThread)
```

An unhandled exception in a secondary thread, as in the example, kills the process just like one in the main thread. `ProcessExit` is **not** called. Two related situations:

| Call | `finally` | `ProcessExit` | What is in stderr |
|---|---|---|---|
| an unhandled exception | not run | no | `Unhandled exception.` and the stack |
| `Environment.FailFast("fatal")` | no | no | `Process terminated.`, the message, the stack |
| `Environment.Exit(3)` | no | yes | — |

`Environment.FailFast` is for when the process state is corrupted and continuing is dangerous: it runs neither `finally` nor finalizers. `Environment.Exit` ends the process normally, but it does not run the `finally` of the calling code either.

### Unobserved task exceptions

A task that failed with an exception nobody read (no `await`, `Wait`, `Result`) reports it when the task is finalized, through the `TaskScheduler.UnobservedTaskException` event. Since .NET Framework 4.5 the process is **not** terminated because of this.

```csharp
// A faulted task nobody awaited reports its exception through TaskScheduler.UnobservedTaskException
// when the task is finalized. Since .NET 4.5 the process is not terminated.
public static async Task<string> Unobserved()
{
    string? seen = null;
    void Handler(object? s, UnobservedTaskExceptionEventArgs e) { if (e.Exception.InnerExceptions.Any(x => x.Message == "nobody looked")) seen = "nobody looked"; e.SetObserved(); }
    TaskScheduler.UnobservedTaskException += Handler;
    try
    {
        Forget();
        for (var i = 0; i < 20 && seen is null; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            await Task.Delay(10);
        }
        return seen ?? "not reported";
    }
    finally { TaskScheduler.UnobservedTaskException -= Handler; }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static void Forget() => _ = Task.Run(() => throw new InvalidOperationException("nobody looked"));
}
```

Result: `nobody looked`. The event arrives not at once and only after a garbage collection, so you cannot rely on it for error handling; it is good for logging forgotten tasks. The call `e.SetObserved()` marks the exception as observed. The source of the problem is `async void` and "fire and forget": start background work so that the error gets into the log inside the task itself ([Background jobs](../../recipes/background-jobs/overview.en.md)).

### A failing static constructor

If a type initializer threw an exception, the type is **broken for the rest of the process's life**: every access again gives `TypeInitializationException`, and the original error lies in `InnerException`.

```csharp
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
```

Result: `("TypeInitializationException <- InvalidOperationException: config missing", "TypeInitializationException <- InvalidOperationException: config missing", "inner kept")`. The initializer is not run again; only a restart can fix it. Do not read configuration or open connections in static constructors and field initializers.

### Lazy and a failing factory

```csharp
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
```

Result: `(1, 3)`. In the default mode (`ExecutionAndPublication`) the factory's exception is **cached**, and every access to `Value` throws it again without calling the factory again. In `PublicationOnly` mode the exception is not remembered and the factory is called anew (in the example three times, the third one succeeds).

### A multicast delegate

```csharp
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
```

Result: `("h1", "h1,h3 + 1 error")`. The exception of the second handler interrupted the call: `h3` did not run. `GetInvocationList()` lets you call subscribers one by one and collect the errors. For events whose subscribers you do not own, this is a must ([09 · Delegates, events, lambdas](../09-delegates-events-lambdas/overview.en.md)).

### lock and an exception

`lock` is a `try`/`finally` over `Monitor`: an exception inside the block does not leave the lock taken.

```csharp
// lock is try/finally over Monitor: an exception inside does not leave the lock taken.
public static (bool, bool) LockReleased()
{
    var gate = new object();
    try { lock (gate) { throw new InvalidOperationException(); } } catch (InvalidOperationException) { }
    return (Monitor.IsEntered(gate), Task.Run(() => Monitor.TryEnter(gate, 0)).Result);
}
```

Result: `(False, True)`: the current thread does not hold the monitor, another thread takes it at once. But the state that the lock protected may be left **half-changed**: releasing the lock is not enough, the object must stay consistent ([18b · Synchronization mechanisms](../18b-synchronization-catalog/overview.en.md)).

### Deep recursion

`StackOverflowException` cannot be caught: the process terminates. But `RuntimeHelpers.EnsureSufficientExecutionStack()` turns a shortage of stack into an ordinary exception in advance.

```csharp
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
```

Result: `InsufficientExecutionStackException`. Put the check in recursive parsers that accept foreign data (JSON, expressions). `TryEnsureSufficientExecutionStack()` returns `bool`.

### Overflow and the checked context

```csharp
public static (int, string, int) Checked()
{
    var max = int.MaxValue;
    var wrapped = unchecked(max + 1);                                  // the default for ordinary code
    string error;
    try { error = checked(max + 1).ToString(); } catch (OverflowException e) { error = e.GetType().Name; }
    var converted = unchecked((int)3_000_000_000L);                    // conversions are unchecked by default too
    return (wrapped, error, converted);
}
```

Result: `(-2147483648, "OverflowException", -1294967296)`. By default `int` arithmetic and conversions do not check overflow; `checked` turns the check on, and `OverflowException` appears only there. More in [02b · Numbers and math](../02b-numeric-types-and-math/overview.en.md).

### Argument validation in an iterator

A method with `yield return` runs not a single line at the call: the argument check fires at the first `MoveNext`, not where the wrong value was passed.

```csharp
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
```

Result: `("created", "thrown at call")`. The fix is a wrapper without `yield` and a local iterator function, like `NumbersEager`. LINQ operators work the same way: their arguments are checked at once, and the lambdas run during enumeration ([07a](../07a-linq-operators-catalog/expert.en.md#checks-now-work-later)).

### Reflection wraps exceptions

```csharp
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
```

Result: `("TargetInvocationException", "InvalidOperationException", "TargetInvocationException")`. `MethodInfo.Invoke` and `DynamicInvoke` wrap what the called method threw; the `BindingFlags.DoNotWrapExceptions` flag hands over the original. The same happens with `Activator.CreateInstance` for constructor exceptions. See [20 · Reflection](../20-reflection-and-source-generators/overview.en.md).

## Cost

The best of five runs; look at the order of magnitude. The measurement ran in a file-based app with `#:property PublishAot=false`, `dotnet run -c Release`.

| Operation | Time |
|---|---|
| `int.TryParse("x")`: the error as a value | 28 ns |
| `new InvalidOperationException()` without a throw | 36 ns |
| `int.Parse("x")` + `catch (FormatException)` | 4.7 µs |
| throw and catch in the same method (depth 0) | 5.1 µs |
| the same, but with a 10-frame stack | 13.8 µs |
| the same, but with a 100-frame stack | 84 µs |
| throw, `catch { throw; }`, catch above | 9.2 µs |
| `catch` and `throw new …(inner)` above | 10.2 µs |
| a `when` filter returned `false`, catch in a handler above | 5.5 µs |
| throwing a pre-created exception | 3.7 µs |

Conclusions:

- A throw costs **microseconds**, that is two to three orders of magnitude more than returning an error as a value. For expected errors on a hot path use `Try…`.
- The price grows with the stack depth between the throw and the handler: roughly linearly (13.8 µs for 10 frames against 84 µs for 100).
- Every rethrow (`throw;`, a wrapper) is one more full pass; a chain of wrappers on every layer multiplies the price.
- Creating an exception without throwing is cheap; throwing a pre-created object is not much faster than an ordinary one (3.7 against 5.1 µs): the main price is in the handling itself.
- Since .NET 9 the runtime uses the new managed exception handler by default (the documentation promises a 2–4 times speed-up on microbenchmarks); the `DOTNET_LegacyExceptionHandling=1` switch returns the old one. On this machine the measurements with and without the switch differed insignificantly, so check your own scenario.
- A `try` block without a throw did not differ from the loop body in the measurement: about 5 ns per iteration including a delegate call.

## Reference

### Standard library exceptions

| Type | When | Catch it? |
|---|---|---|
| `ArgumentNullException`, `ArgumentException`, `ArgumentOutOfRangeException` | an invalid argument | no: fix the call |
| `InvalidOperationException` | an unsuitable state: an empty collection, a change during enumeration | no if it is a bug; yes if the state depends on the outside world |
| `ObjectDisposedException` | using a disposed object | no: a lifetime bug |
| `NotSupportedException`, `PlatformNotSupportedException` | the operation is not supported by design or on the platform | rarely |
| `NotImplementedException` | not written | no |
| `NullReferenceException`, `IndexOutOfRangeException`, `InvalidCastException`, `ArrayTypeMismatchException` | bugs | no |
| `KeyNotFoundException` | no key in a dictionary | no: `TryGetValue` |
| `FormatException`, `OverflowException`, `DivideByZeroException` | parsing a string, arithmetic | `TryParse`/`checked` instead of catching |
| `OutOfMemoryException` | out of memory or an array larger than allowed | usually no; only if the failure can be handled |
| `InsufficientExecutionStackException` | `EnsureSufficientExecutionStack` | yes, at a parsing boundary |
| `StackOverflowException` | stack overflow | cannot: the process terminates |
| `TypeInitializationException` | a static constructor failure | no: the type is broken |
| `TargetInvocationException` | a failure in a method called through reflection | look at `InnerException` |
| `AggregateException` | several errors: `Task.Wait`, `Parallel`, `WhenAll` | yes, in `Wait` code |
| `OperationCanceledException`, `TaskCanceledException` | cancellation | yes, separately from failures |
| `TimeoutException` | the wait timed out | yes |
| `IOException` and descendants (`FileNotFoundException`, `DirectoryNotFoundException`, `PathTooLongException`, `EndOfStreamException`) | input/output | yes |
| `UnauthorizedAccessException` | no permissions; a path to a folder instead of a file | yes (not a descendant of `IOException`) |
| `InvalidDataException` | wrong data format (an archive, compression, your own checks) | yes |
| `UriFormatException` | an invalid URI | `Uri.TryCreate` |
| `UnreachableException` | an unreachable branch | no: a bug |
| `SynchronizationLockException`, `SemaphoreFullException`, `LockRecursionException` | `Monitor.Exit`/`Wait` without a lock; `Release` over the maximum; a recursive entry the lock does not allow | no: a synchronization bug |
| `ThreadInterruptedException` | a thread was interrupted with `Thread.Interrupt` while waiting | rarely |
| `InvalidEnumArgumentException` | an invalid enum value passed to a method or property | no: fix the call |
| `HttpRequestException` | a failure of `HttpClient` (network, status code via `EnsureSuccessStatusCode`); has `StatusCode` | yes, at the call boundary |
| `ThreadAbortException` | never thrown: `Thread.Abort` is not supported on .NET 5+ and throws `PlatformNotSupportedException` | stop threads with a `CancellationToken` |
| `ExecutionEngineException` | obsolete: the runtime no longer raises it; for an unrecoverable state use `Environment.FailFast` | — |

### Hooks and events

| Event | When | What you can do |
|---|---|---|
| `AppDomain.FirstChanceException` | every throw, before a handler | observe |
| `AppDomain.UnhandledException` | the process is about to terminate | log |
| `TaskScheduler.UnobservedTaskException` | when a "forgotten" task is finalized | log, `SetObserved()` |
| `AppDomain.ProcessExit` | a normal exit (`Exit`, the end of `Main`) | release resources; not called on an unhandled exception and `FailFast` |
| `IExceptionHandler`, `UseExceptionHandler` (ASP.NET Core) | an exception escaped from a request | turn it into a response ([error handling](../../../aspnet-core/modules/08-error-handling/overview.en.md)) |

## Gotchas

### throw ex; truncates the stack

The result of `Forms()`: `throw;` keeps `Origin < RethrowKeep`, `throw ex;` leaves only `RethrowEx`. [More](advanced.en.md#rethrowing).

### Corrupted process state

Exceptions caused by a corrupted process state are not delivered to managed code in .NET Core and .NET 5+: `HandleProcessCorruptedStateExceptionsAttribute` is ignored (and obsolete, SYSLIB0032), and recovery from such a state is not supported. If the process is in doubt, finish it with `Environment.FailFast` instead of trying to continue.

### finally erases the original exception

`(…, "TimeoutException: from finally, inner=none", …)`: the original did not even get into `InnerException`. `Dispose` does the same ([example](advanced.en.md#using-and-an-exception-from-dispose)).

### A filter that throws stays silent

An exception from a `when` filter is suppressed, the filter counts as false and the search goes on; an error in the filter itself is not visible. Checked by running: the handler above received the original `InvalidOperationException`, and the `ApplicationException` from the filter disappeared. Keep filters simple.

### Calling an async method does not throw

`ThrowOnCall()`: `(False, True)`. An argument validation error arrives at `await`, not at the call. If the call was left without `await`, there will be no error at all.

### Cancellation is not always Canceled

`Cancellation()`: `("Canceled", "Faulted", "Canceled", "Canceled", "Faulted")`. For `Task.Run(Action)`, a foreign token in `OperationCanceledException` gives `Faulted`, for an `async` delegate — `Canceled`. If handling depends on the status, check both cases.

### Task.Wait can run a task inline

While writing a test for `ThrowRecorder`, a task started with `Task.Run(...)` and awaited with `Wait()` ran **on the calling thread**: its exception got into the counter of that thread, although another thread was expected. The runtime may run a not yet started task on the waiting thread. To test threads, create a `Thread`.

### GetBaseException on an aggregate

`AggregateOps()` returned `AggregateException`: with several inner exceptions there is no "deepest" one, and the method returns the aggregate itself.

### Lazy and a type remember a failure

`Lazy<T>` in the default mode and a type with a failed static constructor give out **the same** exception on every access: fixed external conditions (a file appeared) will not help.

### The debugger and the first chance

A debugger configured to stop on every throw will also stop on exceptions caught inside the framework: it sees the same first-chance exceptions as `FirstChanceException`. Stop by exception type or only on unhandled ones.

## Code review checklist

1. There is no `throw ex;`, empty `catch`, or `catch (Exception)` without logging or rethrowing.
2. The exception is logged as a whole, with the cause, not only `Message`.
3. Expected outcomes are not made exceptions (`Try…`, a result value); a hot path does not throw.
4. Arguments of public methods are validated in the first lines, in `async` and iterators — in a wrapper.
5. A translation to another abstraction level keeps `InnerException`; `Dispose`/`finally` do not throw.
6. `OperationCanceledException` is handled separately from failures; `AggregateException` is taken into account where there is `Wait`/`Result`.
7. There is no `async void` and no forgotten tasks; cancellation is not lost in `catch`.

### Review example

Task: load settings from a JSON file; if the file is missing, use port 80. The code is from [Ex11_Review.cs](code/Examples/Ex11_Review.cs):

```csharp
// The version under review: errors are logged and rethrown wrongly, an unrelated case is swallowed.
public static Settings LoadBad(string path, List<string> log)
{
    try
    {
        var text = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Settings>(text)!;
    }
    catch (Exception ex)
    {
        log.Add("error: " + ex.Message);
        if (ex is FileNotFoundException) return new Settings(80);   // silently falls back
        throw ex;                                                   // the stack restarts here
    }
}
```

The reviewer's remarks:

1. **`throw ex;`** — the stack starts again at `LoadBad`; the `Deserialize` frames are lost.
2. **`catch (Exception)` and a type check inside** — the one expected exception (`FileNotFoundException`) is mixed with everything else; catch it in a separate `catch`.
3. **Logging and rethrowing** — only `ex.Message` goes to the log, and the same failure will be recorded again higher up. Either log at the boundary or translate into a meaningful exception.
4. **No context** — `JsonException` does not say which file is corrupted.
5. **The argument is not validated** — `null` gives an unclear error from `File`.

The fix:

```csharp
public static Settings LoadFixed(string path)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    string text;
    try { text = File.ReadAllText(path); }
    catch (FileNotFoundException) { return new Settings(80); }      // the one expected case, explicit
    try { return JsonSerializer.Deserialize<Settings>(text) ?? throw new InvalidDataException("Empty settings file."); }
    catch (JsonException e) { throw new InvalidDataException($"Settings file '{path}' is not valid JSON.", e); }
}
```

The result of running both versions on a missing, a corrupted and a correct file:

```text
bad missing: ok 80
bad broken: JsonException, inner=JsonReaderException
bad good: ok 8080
fixed missing: ok 80
fixed broken: InvalidDataException, inner=JsonException
fixed good: ok 8080
fixed null: ArgumentNullException, inner=none
```

In normal operation the behavior is the same; on an error the fixed version says which file is corrupted and keeps the cause.

## Trade-offs and alternatives

| Choice | For | Against |
|---|---|---|
| Exceptions | do not clutter signatures, cannot forget to handle | the cost of a throw, hidden control flow |
| The `Try…` pattern | cheap, visible in the signature | `out` parameters, no reason for the error |
| A result type (`Result<T>`) | the error is a value, convenient chains | boilerplate, unaware of system exceptions |
| Error codes | no allocations | easy to ignore |
| `Environment.FailFast` | safely stops a corrupted process | no `finally`, no chance to save data |
| A global handler | a single point | logging only, not recovery |

## Interview questions

<details>
<summary>1. How does `throw;` differ from `throw ex;`?</summary>

`throw;` rethrows the current exception and keeps the stack; `throw ex;` throws it as new and restarts the stack at this place. To carry it across time or between threads, use `ExceptionDispatchInfo.Capture(ex).Throw()`.

</details>

<details>
<summary>2. In what order do `when` filters and `finally` blocks run?</summary>

Filters first (the first pass, the search for a handler), then the `finally` of inner blocks while unwinding the stack (the second pass). A filter sees the state before unwinding.

</details>

<details>
<summary>3. What happens if `finally` throws an exception while another one is being handled? (a trick question)</summary>

The new one replaces the original, and the original is lost (it does not get into `InnerException`). `Dispose` inside `using` does the same.

</details>

<details>
<summary>4. Why does `await` throw the original exception while `Wait()` throws `AggregateException`?</summary>

`await` unwraps the first inner exception of the task (and uses `ExceptionDispatchInfo` to keep the stack); `Wait()` and `Result` hand out `AggregateException` because a task can contain several errors. `GetAwaiter().GetResult()` behaves like `await`.

</details>

<details>
<summary>5. Which errors does `await Task.WhenAll(...)` see if two tasks failed?</summary>

Only the first; the rest are available in `task.Exception.InnerExceptions`.

</details>

<details>
<summary>6. A task threw `OperationCanceledException`. What is its status? (a trick question)</summary>

It depends. For an `async` method it is `Canceled` with any token. For a `Task.Run(Action)` delegate it is `Canceled` only if the token of the exception matches the token of the task and that token is canceled; otherwise `Faulted`.

</details>

<details>
<summary>7. Can `StackOverflowException` be caught?</summary>

No, the process terminates. You protect yourself in advance: `RuntimeHelpers.EnsureSufficientExecutionStack()` throws a catchable `InsufficientExecutionStackException`.

</details>

<details>
<summary>8. What happens to a type if its static constructor threw an exception?</summary>

The runtime remembers the failure: every access to the type throws `TypeInitializationException` with the original error in `InnerException`. There is no second attempt.

</details>

<details>
<summary>9. What does `Lazy<T>` do if the factory threw an exception?</summary>

In the default mode it caches the exception and throws it on every access; in `PublicationOnly` it does not cache, and the factory is called again.

</details>

<details>
<summary>10. How many times does `FirstChanceException` fire for `throw` + `catch { throw; }`? (a trick question)</summary>

Twice: for the first throw and for the rethrow.

</details>

<details>
<summary>11. What happens to the process on an unhandled exception in a background thread?</summary>

The process terminates after `AppDomain.UnhandledException` is called (`IsTerminating == true`); `ProcessExit` and `finally` blocks do not run.

</details>

<details>
<summary>12. Does an unobserved task exception terminate the process?</summary>

No (since .NET Framework 4.5): when the task is finalized, `UnobservedTaskException` fires and the process keeps running.

</details>

<details>
<summary>13. When is an exception cheaper than returning a value? (a trick question)</summary>

Never in the speed of the failure itself: a throw costs microseconds, returning `false` costs nanoseconds. An exception wins in readability where the error is really exceptional.

</details>

<details>
<summary>14. What does `MethodInfo.Invoke` throw if the called method threw `InvalidOperationException`?</summary>

`TargetInvocationException` with the original in `InnerException`; the `BindingFlags.DoNotWrapExceptions` flag hands over the original.

</details>

<details>
<summary>15. How does `NotSupportedException` differ from `NotImplementedException`?</summary>

The first means "the operation is not intended by design", the second "not written yet".

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| validate an argument | `ArgumentNullException.ThrowIfNull`, `ArgumentOutOfRangeException.ThrowIf…` |
| rethrow | `throw;` |
| throw later or elsewhere | `ExceptionDispatchInfo.Capture(e).Throw()` |
| all errors of `WhenAll` | `task.Exception.InnerExceptions` |
| a flat aggregate | `Flatten()`, `Handle(…)` |
| log without catching | `catch (…) when (Log(e))` returning `false` |
| an expected failure | `Try…` or a result type |
| protection from deep recursion | `RuntimeHelpers.EnsureSufficientExecutionStack()` |
| hide a helper method in the stack | `[StackTraceHidden]` |
| errors of event subscribers | `GetInvocationList()` and a `try` for each |

## Related materials

- Back: [advanced theory](advanced.en.md)
- Self-check: [quiz](quiz.en.md), [exercises](exercises.en.md)
- Nearby: [08 · Exceptions](../08-exceptions/expert.en.md), [19 · Performance](../19-performance/expert.en.md), [22 · Observability](../22-observability/overview.en.md)

## Sources

- [What's new in the .NET 9 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-9/runtime)
- [AppDomain.FirstChanceException](https://learn.microsoft.com/dotnet/api/system.appdomain.firstchanceexception)
- [AppDomain.UnhandledException](https://learn.microsoft.com/dotnet/api/system.appdomain.unhandledexception)
- [TaskScheduler.UnobservedTaskException](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskscheduler.unobservedtaskexception)
- [Environment.FailFast](https://learn.microsoft.com/dotnet/api/system.environment.failfast)
- [RuntimeHelpers.EnsureSufficientExecutionStack](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.runtimehelpers.ensuresufficientexecutionstack)
- [Lazy&lt;T&gt; and exceptions](https://learn.microsoft.com/dotnet/framework/performance/lazy-initialization#ExceptionsInLazyObjects)
- [BindingFlags.DoNotWrapExceptions](https://learn.microsoft.com/dotnet/api/system.reflection.bindingflags)
- [Using standard exception types](https://learn.microsoft.com/dotnet/standard/design-guidelines/using-standard-exception-types)
- [HandleProcessCorruptedStateExceptionsAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.exceptionservices.handleprocesscorruptedstateexceptionsattribute)
- [Thread.Abort](https://learn.microsoft.com/dotnet/api/system.threading.thread.abort)
