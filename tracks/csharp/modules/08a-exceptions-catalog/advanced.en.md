---
title: "Exceptions Reference for .NET: Advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, exception-filters, exception-dispatch-info, aggregate-exception, async-exceptions, custom-exceptions, result-pattern, try-pattern]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exceptions Reference for .NET: Advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [10 · Async/await](../10-async-await/basics.en.md) · **Time:** ~2.5 h

The order of handling, the anatomy of the exception itself, rethrowing without losing the stack, exceptions in asynchronous code, designing custom types, and alternatives to exceptions. The basic rules of `try`/`catch`/`finally` are in [module 08](../08-exceptions/advanced.en.md); here they are checked by running on .NET 11 and extended with what is missing there. The examples are in [code/Examples](code/Examples/Ex03_Syntax.cs).

## Catch order and filters

The first matching `catch` from the top runs. The `when` filter is part of the matching condition: if it returns `false`, the handler does not match and the search goes on.

```csharp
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
```

Result: `ArgumentNull`, `Argument(id)`, `Argument`, `IO or timeout`, `IO or timeout`, `anything else`. Rules:

- A specific type goes above a general one; the compiler rejects the reverse order (error CS0160).
- `catch { }` without a type catches everything that was thrown; in C# it is the same as `catch (Exception)`: exceptions of non-CLS objects are wrapped by the runtime in `RuntimeWrappedException`.
- Several types in one handler are written with `when (e is A or B)`.
- A filter must not throw: an exception from a filter is suppressed and the filter counts as false, and the original exception goes on to the handlers above (checked by running).

## Two passes: filters run before finally

Handling goes in two passes. First the runtime looks for a matching handler up the stack and evaluates filters, and only then unwinds the stack, running `finally` blocks.

```csharp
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
```

Result: `filter > inner finally > outer catch`. Consequences:

- A filter sees the state **before** unwinding: local variables and the stack are still in place. That is why `catch (Exception e) when (Log(e))` with `Log` returning `false` writes to the log without catching the exception and without changing the stack.
- But the `finally` of inner blocks runs later than the filter: a filter must not rely on `finally` having released something.

## Rules of finally

```csharp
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
```

Result: `(1, "TimeoutException: from finally, inner=none", "returned: catch,finally")`.

- The return value is computed **before** `finally`; assigning a local variable in `finally` does not change it (except for a reference type whose fields can be changed).
- An exception from `finally` replaces the current one; the original is **lost** and does not get into `InnerException` (`inner=none`).
- `return` inside `finally` is forbidden (CS0157).
- `finally` also runs after a `return` in `catch`.

## await and yield in blocks

`await` is allowed inside `catch` and `finally`:

```csharp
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
```

Result: `catch boom, finally`. An iterator (`yield return`) has different restrictions: `yield` is not allowed in a `try` block with a `catch` (CS1626) and in `catch`/`finally` themselves, but it is allowed in `try`/`finally`:

```csharp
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
```

Result: `got 1, iterator finally`. The iterator's `finally` runs when `foreach` calls `Dispose` on the enumerator after `break`: this is how resources are released in LINQ.

## using and an exception from Dispose

`using` is a `try`/`finally` that calls `Dispose`. Resources are closed in the reverse order of declaration, and an exception from `Dispose` replaces the exception from the body:

```csharp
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
```

Result: `dispose b > dispose a > caught InvalidOperationException: dispose b`. The original `ArgumentException("body")` is lost. That is why `Dispose` must not throw: catch the expected failures inside it or collect them ([exercise 3](exercises.en.md)). More about releasing resources is in [12 · Memory and GC](../12-memory-and-gc/overview.en.md).

## Anatomy of an exception

An exception that was created but not thrown has neither a stack nor a throw site:

```csharp
// An exception that was created but not thrown has no stack trace and no target site.
public static (bool, bool, string) NotThrown()
{
    var e = new InvalidOperationException("created only");
    return (e.StackTrace is null, e.TargetSite is null, e.ToString());
}
```

Result: `(True, True, "System.InvalidOperationException: created only")`. The stack appears at the moment of the throw. The properties of a thrown exception:

```csharp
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
```

Result: `("bad value (Parameter 'arg')", "arg", "Thrower", -2147024809, "inner", True)`.

| Property | What it is |
|---|---|
| `Message` | text for a human; for `ArgumentException` a line `(Parameter '…')` is added at the end |
| `InnerException` | the cause wrapped in this exception; `GetBaseException()` goes down to the very first one |
| `StackTrace` | frames from the throw site to the catch site; `null` before the throw |
| `TargetSite` | the method that threw the exception |
| `Data` | a dictionary for your own context |
| `HResult` | a numeric code; for `ArgumentException` it is `-2147024809` (`0x80070057`) |
| `Source` | the assembly name (by default) |
| `HelpLink` | an optional link to help |

`ToString()` gathers everything: the type, the message, inner exceptions after `--->`, and the stack frames.

```csharp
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
```

```text
System.ArgumentException: bad value (Parameter 'arg')
 ---> System.Collections.Generic.KeyNotFoundException: inner
   --- End of inner exception stack trace ---
   at Examples.Anatomy.Thrower()
   at Examples.Anatomy.ToStringLines()
```

(In a build with debug information, `in file:line N` is appended to the frames; the example cuts them off.) Log `ex.ToString()` or pass the exception itself to the logger, not only `ex.Message`: otherwise the log has neither the stack nor the cause.

The `[StackTraceHidden]` attribute removes a method from the exception's stack without changing behavior: this is how helper throw methods are hidden.

```csharp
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
```

Result: `(False, True)` — the helper method is hidden, the caller is visible. A stack without an exception comes from `new StackTrace()` and `Environment.StackTrace`:

```csharp
public static (bool, bool) Snapshots()
{
    var trace = new StackTrace();                       // the current stack, no exception needed
    var env = Environment.StackTrace;                   // the same as a string
    return (trace.GetFrame(0)!.GetMethod()!.Name == nameof(Snapshots), env.Contains(nameof(Snapshots)));
}
```

And the `InnerException` chain is walked with a loop:

```csharp
public static (int, string) Chain()
{
    var e = new Exception("outer", new InvalidOperationException("middle", new TimeoutException("root")));
    var depth = 0;
    for (Exception? x = e; x is not null; x = x.InnerException) depth++;
    return (depth, e.GetBaseException().GetType().Name);
}
```

Result: `(3, "TimeoutException")`.

## Rethrowing

Three ways to throw an exception from `catch` give three different results.

```csharp
// Frames of the stack trace for each form of rethrowing (innermost first).
public static (string, string, string) Forms() => (
    string.Join(" < ", Frames(RethrowKeep).Take(3)),       // throw;       the origin is kept
    string.Join(" < ", Frames(RethrowEx).Take(3)),         // throw ex;    the trace restarts here
    string.Join(" < ", Frames(RethrowWrapped).Take(3)));   // wrapped:     a new exception, the old one is Inner
```

Result: `("Origin < RethrowKeep", "RethrowEx", "RethrowWrapped")`.

| Form | Stack | When |
|---|---|---|
| `throw;` | kept: `Origin` and `RethrowKeep` | caught, logged, passed up |
| `throw ex;` | **lost**: starts again at `RethrowEx` | almost never; analyzer CA2200 warns |
| `throw new E("…", ex);` | the new exception has its own stack, `ex` keeps the old one in `InnerException` | translating to a higher level of abstraction |

When an exception has to be thrown later or elsewhere (for example, you saved it in a field and throw it from another thread), use `ExceptionDispatchInfo`:

```csharp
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
```

Result: `(True, True)`: the original frame is kept, and between the old and new parts of the stack there is a line `--- End of stack trace from previous location ---`. This is how `await` propagates an exception from a task.

Two helper methods (`System.Runtime.ExceptionServices`):

```csharp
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
```

Result: `(True, True, "at Worker.Run()")`. `SetCurrentStackTrace` (.NET 5) gives a stack to an exception that was not thrown: for example, when recording an error into a `TaskCompletionSource`. `SetRemoteStackTrace` (.NET 6) sets stack text received from outside (from another process or over the network).

## Exceptions in asynchronous code

Asynchrony is covered in [10a](../10a-async-catalog/overview.en.md); here only what relates to errors.

### Wait and await

```csharp
// Wait() wraps the exception into AggregateException, await rethrows the original.
public static async Task<(string, string)> WaitVsAwait()
{
    var viaWait = "";
    try { Fail("boom", 1).Wait(); }
    catch (Exception e) { viaWait = $"{e.GetType().Name}({e.InnerException!.GetType().Name})"; }

    var viaAwait = "";
    try { await Fail("boom", 1); }
    catch (Exception e) { viaAwait = e.GetType().Name; }

    return (viaWait, viaAwait);
}
```

Result: `("AggregateException(InvalidOperationException)", "InvalidOperationException")`. `Wait()` and `Result` wrap the exception in an `AggregateException`; `await` and `GetAwaiter().GetResult()` throw the original. So `catch (InvalidOperationException)` around `.Wait()` will not work.

### WhenAll

```csharp
// await WhenAll throws only the first exception; the task keeps all of them.
public static async Task<(string, int, string)> WhenAll()
{
    var all = Task.WhenAll(Fail("first", 1), Fail("second", 30), Task.CompletedTask);
    string thrown;
    try { await all; thrown = "no exception"; }
    catch (Exception e) { thrown = e.Message; }
    return (thrown, all.Exception!.InnerExceptions.Count, all.Status.ToString());
}
```

Result: `("first", 2, "Faulted")`. `await Task.WhenAll(...)` throws only the **first** exception, but the task keeps all of them: `all.Exception.InnerExceptions`. If you need the full list, read this property ([exercise 6](exercises.en.md)).

### Cancellation is not a failure

```csharp
// Cancellation is not a failure: the task ends as Canceled, not Faulted - but only if the
// exception carries the token the task was started with.
public static async Task<(string, string, string, string, string)> Cancellation()
{
    using var cts = new CancellationTokenSource();
    var matching = Task.Run(() => { cts.Cancel(); cts.Token.ThrowIfCancellationRequested(); }, cts.Token);
    using var other = new CancellationTokenSource();
    using var mine = new CancellationTokenSource();
    var foreign = Task.Run((Action)(() => throw new OperationCanceledException(other.Token)), mine.Token);   // another token: a plain failure
    var asyncAny = Task.Run(async () => { await Task.Yield(); throw new OperationCanceledException(other.Token); });   // async: any OCE cancels
    var delay = Task.Delay(1000, cts.Token);
    var failed = Fail("x", 1);

    foreach (var t in new[] { matching, foreign, asyncAny, delay, failed })
    {
        try { await t; } catch (Exception) { }
    }
    return (matching.Status.ToString(), foreign.Status.ToString(), asyncAny.Status.ToString(), delay.Status.ToString(), failed.Status.ToString());
}
```

Result: `("Canceled", "Faulted", "Canceled", "Canceled", "Faulted")` — in the order `matching`, `foreign`, `asyncAny`, `delay`, `failed`.

- A task that threw `OperationCanceledException` with **the same token** it was started with gets the status `Canceled`, not `Faulted`.
- `Task.Run(Action)`: a foreign token makes the task `Faulted`. For an `async` delegate, any `OperationCanceledException` gives `Canceled` regardless of the token.
- `Task.Delay` with a canceled token throws `TaskCanceledException`, a descendant of `OperationCanceledException`. Catch the base type.

### The exception arrives at await, not at the call

In an `async` method an exception, including an argument check, lands in the returned task:

```csharp
// An async method does not throw on the call: the exception lands in the returned task.
private static async Task<int> AsyncParse(string? text)
{
    ArgumentNullException.ThrowIfNull(text);
    await Task.Yield();
    return text.Length;
}

// Validating eagerly: check arguments in a plain method and delegate to a local async function.
private static Task<int> EagerParse(string? text)
{
    ArgumentNullException.ThrowIfNull(text);
    return Core(text);
    static async Task<int> Core(string text) { await Task.Yield(); return text.Length; }
}

public static (bool, bool) ThrowOnCall()
{
    bool Throws(Func<Task<int>> f) { try { f(); return false; } catch (ArgumentNullException) { return true; } }
    return (Throws(() => AsyncParse(null)), Throws(() => EagerParse(null)));
}
```

Result: `(False, True)`. `AsyncParse(null)` does **not** throw at the call: the exception will appear at `await`. If you want the error at once, validate arguments in a plain method and delegate the work to a local `async` function. Iterators have the same trap ([expert theory](expert.en.md#argument-validation-in-an-iterator)).

### AggregateException

```csharp
public static (string, string, string) AggregateOps()
{
    var inner = new AggregateException(new IOException("io"), new AggregateException(new TimeoutException("t"), new InvalidOperationException("op")));
    var flat = string.Join(",", inner.Flatten().InnerExceptions.Select(e => e.GetType().Name));

    // Handle: the predicate returns true for the ones that are handled; the rest are rethrown together.
    string left;
    try { inner.Flatten().Handle(e => e is IOException or TimeoutException); left = "all handled"; }
    catch (AggregateException e) { left = string.Join(",", e.InnerExceptions.Select(x => x.GetType().Name)); }

    return (flat, left, inner.GetBaseException().GetType().Name);
}
```

Result: `("IOException,TimeoutException,InvalidOperationException", "InvalidOperationException", "AggregateException")`.

- `Flatten()` unrolls nested `AggregateException`s into one flat list.
- `Handle(predicate)` calls the predicate for every inner exception; unhandled ones (`false`) are thrown again **together** in a new `AggregateException`.
- `GetBaseException()` on an aggregate returns the deepest exception only if there is exactly one inner exception; with several it returns the aggregate itself.

### Parallel and TaskCompletionSource

```csharp
// Parallel.For stops scheduling new iterations after a failure and collects what was thrown.
public static (string, bool) ParallelFor()
{
    try
    {
        Parallel.For(0, 4, new ParallelOptions { MaxDegreeOfParallelism = 1 }, i =>
        {
            if (i == 1) throw new InvalidOperationException("i=1");
        });
        return ("none", false);
    }
    catch (AggregateException e) { return (string.Join(",", e.InnerExceptions.Select(x => x.Message)), true); }
}
```

`Parallel.For`, `Parallel.ForEach` and `Parallel.Invoke` throw `AggregateException`; after a failure new iterations stop being started (in the example the exception came from `i=1`). `TaskCompletionSource` turns an error from a callback into a task in the `Faulted` state:

```csharp
// A TaskCompletionSource turns a callback-style failure into a faulted task.
public static async Task<string> FromSource()
{
    var tcs = new TaskCompletionSource<int>();
    tcs.SetException(new TimeoutException("callback timed out"));
    try { return (await tcs.Task).ToString(); }
    catch (TimeoutException e) { return e.Message + " / " + Task.FromException(new Exception()).Status; }
}
```

Result: `callback timed out / Faulted`.

## Custom exceptions

An exception is part of a method's contract. Design rules:

- Introduce your own type only if the caller will catch it separately or extra data is needed. Otherwise a standard one is enough ([`InvalidOperationException`, `ArgumentException`](basics.en.md#hierarchy)).
- Inherit from the nearest standard type with the same meaning: code that catches `ArgumentException` will also catch your `InvalidIbanException`.
- For a set of related errors, define an abstract base type for the area: `catch (BillingException)` catches everything from billing and nothing extra.
- The name ends with `Exception`; the type is `sealed` by default unless it is inherited.
- Data are properties with typed values, and the message is built in the constructor.

```csharp
// A base type per area lets callers catch "anything from billing" without catching everything.
public abstract class BillingException : Exception
{
    protected BillingException(string message, Exception? inner = null) : base(message, inner) { }
}

public sealed class InsufficientFundsException(decimal balance, decimal required)
    : BillingException($"Balance {balance:0.00} is below the required {required:0.00}.")
{
    public decimal Balance { get; } = balance;
    public decimal Required { get; } = required;
    public decimal Missing => Required - Balance;
}

// Derive from the closest standard type when the meaning is the same: callers already handle it.
public sealed class InvalidIbanException(string value, string? paramName = null)
    : ArgumentException($"'{value}' is not a valid IBAN.", paramName);
```

```csharp
public static (string, decimal, bool, string) Usage()
{
    try { throw new InsufficientFundsException(10m, 25.5m); }
    catch (BillingException e) when (e is InsufficientFundsException f)
    {
        return (f.Message, f.Missing, e is Exception, e.GetType().BaseType!.Name);
    }
}

public static (string, string) StandardBase()
{
    try { throw new InvalidIbanException("XX00", "iban"); }
    catch (ArgumentException e) { return (e.ParamName!, e.Message.Split('\n')[0]); }   // caught as the standard type
}
```

Result: `("Balance 10.00 is below the required 25.50.", 15.5, True, "BillingException")` and `("iban", "'XX00' is not a valid IBAN. (Parameter 'iban')")`. The `[Serializable]` attribute and the serialization constructor are no longer needed: the legacy serialization APIs are obsolete (warning `SYSLIB0051` for the `(SerializationInfo, StreamingContext)` constructor and `GetObjectData`).

`Data` holds context without a new type and survives `throw;`:

```csharp
// Data carries context without a new type; keys should be strings or serializable values.
public static (object?, int) DataBag()
{
    try
    {
        try { throw new InvalidOperationException("db"); }
        catch (Exception e) { e.Data["orderId"] = 17; e.Data["attempt"] = 2; throw; }
    }
    catch (Exception e) { return (e.Data["orderId"], e.Data.Count); }
}
```

Result: `(17, 2)`. Put simple values in `Data` and no secrets: the dictionary ends up in dumps and logs.

## Alternatives to exceptions

An exception is expensive ([the price is in the expert theory](expert.en.md#cost)) and hidden in the signature. For **expected** outcomes use values.

### The Try pattern

```csharp
// The Try pattern: bool result, value in out. The failure is an expected outcome, not an exception.
public static bool TryParsePercent(string? text, out int value)
{
    value = 0;
    if (text is null || !text.EndsWith('%')) return false;
    return int.TryParse(text.AsSpan(0, text.Length - 1), NumberStyles.None, CultureInfo.InvariantCulture, out value) && value <= 100;
}

public static (bool, int, bool, bool) TryDemo()
{
    var ok = TryParsePercent("42%", out var v);
    return (ok, v, TryParsePercent("142%", out _), TryParsePercent(null, out _));
}
```

Result: `(True, 42, False, False)`. The method returns `bool`, hands over the result through `out`, and does not turn an input error (`null`, a wrong format, out of range) into an exception. This is how `int.TryParse`, `Dictionary.TryGetValue` and `Path.TryJoin` work.

### A result type

```csharp
// A small result type: the failure is a value, the caller must look at it.
public readonly record struct Error(string Code, string Message);

public readonly struct Result<T>
{
    private readonly T? _value;
    private readonly Error? _error;
    private Result(T? value, Error? error) { _value = value; _error = error; }

    public bool IsSuccess => _error is null;
    public static Result<T> Ok(T value) => new(value, null);
    public static Result<T> Fail(string code, string message) => new(default, new Error(code, message));

    public TOut Match<TOut>(Func<T, TOut> ok, Func<Error, TOut> fail) => _error is { } e ? fail(e) : ok(_value!);
    public Result<TOut> Map<TOut>(Func<T, TOut> map) => _error is { } e ? Result<TOut>.Fail(e.Code, e.Message) : Result<TOut>.Ok(map(_value!));
}

public static Result<decimal> Divide(decimal a, decimal b) =>
    b == 0 ? Result<decimal>.Fail("div0", "Division by zero") : Result<decimal>.Ok(a / b);

public static (string, string) ResultDemo() => (
    Divide(10, 4).Map(x => x * 2).Match(x => $"ok {x}", e => $"fail {e.Code}"),
    Divide(1, 0).Map(x => x * 2).Match(x => $"ok {x}", e => $"fail {e.Code}"));
```

Result: `("ok 5.0", "fail div0")`. A result type makes the caller look at the error and suits chains well. It does not replace exceptions: unexpected failures (no disk, a broken invariant) still go as exceptions. A working type with a "value ↔ exception" boundary is in [exercise 4](exercises.en.md).

### UnreachableException

```csharp
public enum Light { Red, Yellow, Green }

// UnreachableException (.NET 7) marks a branch that must be impossible; it is a bug if it runs.
public static string Describe(Light light) => light switch
{
    Light.Red => "stop",
    Light.Yellow => "wait",
    Light.Green => "go",
    _ => throw new UnreachableException($"Unknown {light}"),
};

public static (string, string) UnreachableDemo()
{
    try { return (Describe(Light.Green), Describe((Light)7)); }
    catch (UnreachableException e) { return (Describe(Light.Red), e.Message); }
}
```

Result: `("stop", "Unknown 7")`. `UnreachableException` (.NET 7) marks a branch considered impossible (`default` in a `switch` over an enum); when it fires, it is a bug, and it should not be caught.

### Three "not available" exceptions

```csharp
// The three "not available" exceptions mean different things.
public static string[] NotAvailable()
{
    string Name(Action a) { try { a(); return "none"; } catch (Exception e) { return e.GetType().Name; } }
    var readOnly = new System.Collections.ObjectModel.ReadOnlyCollection<int>([1]);
    return
    [
        Name(() => ((IList<int>)readOnly).Add(2)),                    // NotSupportedException: by design, never
        Name(() => throw new NotImplementedException()),             // NotImplementedException: not written yet
        Name(() => new MemoryStream().Dispose()),                    // nothing
        Name(() => { using var s = new MemoryStream(); s.Dispose(); s.ReadByte(); }),   // ObjectDisposedException
    ];
}
```

Result: `["NotSupportedException", "NotImplementedException", "none", "ObjectDisposedException"]`.

| Type | Meaning |
|---|---|
| `NotSupportedException` | the operation is not supported **by design**: writing to a `ReadOnlyCollection`, `Seek` on a stream without positioning; check `CanSeek`, `IsReadOnly` |
| `NotImplementedException` | not written yet; do not leave it in finished code |
| `ObjectDisposedException` | the object is already disposed; a descendant of `InvalidOperationException` |

## Best practices

- Validate arguments in the first lines of a public method with `ThrowIf…` methods.
- Catch specific types; `catch (Exception)` only at a boundary (a request handler, the main loop) and with logging.
- To rethrow use `throw;`; to postpone use `ExceptionDispatchInfo`; when changing the level of abstraction use a new exception with `InnerException`.
- Log the whole exception (`logger.LogError(ex, "…")`), not `ex.Message`.
- Expected outcomes (`not found`, `invalid input`) go through `Try…` or a result type.
- Do not throw from `finally`, `Dispose` and finalizers.

## Common mistakes

| Mistake | Consequence | Fix |
|---|---|---|
| `throw ex;` | the stack is lost | `throw;` |
| `catch (Exception) { }` | the error is swallowed | log, rethrow or catch a specific type |
| `.Wait()` and `catch` of the original type | `AggregateException` is caught, not the original | `await` |
| `await Task.WhenAll` and hope for all errors | only the first is visible | `task.Exception.InnerExceptions` |
| argument checks inside `async`/an iterator | the exception comes at `await`/enumeration, not at the call | check in a wrapper |
| a throw in `Dispose` | replaces the exception from the body | collect errors, do not throw |
| `OperationCanceledException` in a general `catch` | a cancellation is recorded as a failure | `catch (OperationCanceledException)` above the general one |
| an exception for an ordinary outcome | the price of a throw, log noise | the Try pattern |

## Related materials

- Back: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- Nearby: [10a · Async reference](../10a-async-catalog/overview.en.md), [18b · Synchronization](../18b-synchronization-catalog/overview.en.md), [12 · Memory and GC](../12-memory-and-gc/overview.en.md)
- ASP.NET Core: [Error handling](../../../aspnet-core/modules/08-error-handling/overview.en.md)
- The same techniques in other languages: [Errors in Go](../../../golang/modules/05-errors/overview.en.md), [Error handling in Rust](../../../rust/modules/05-error-handling/overview.en.md)

## Sources

- [Best practices for exceptions](https://learn.microsoft.com/dotnet/standard/exceptions/best-practices-for-exceptions)
- [Exception-handling statements](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/exception-handling-statements)
- [ExceptionDispatchInfo](https://learn.microsoft.com/dotnet/api/system.runtime.exceptionservices.exceptiondispatchinfo)
- [Exception handling (Task Parallel Library)](https://learn.microsoft.com/dotnet/standard/parallel-programming/exception-handling-task-parallel-library)
- [Task-based asynchronous pattern: exceptions](https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap)
- [SYSLIB0051](https://learn.microsoft.com/dotnet/fundamentals/syslib-diagnostics/syslib0051)
- [UnreachableException](https://learn.microsoft.com/dotnet/api/system.diagnostics.unreachableexception)
- [CA2200: Rethrow to preserve stack details](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca2200)
