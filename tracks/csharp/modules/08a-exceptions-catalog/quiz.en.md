---
title: "Quiz: Exceptions Reference for .NET"
lang: en
track: csharp
kind: module
doc: quiz
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, exception-filters, aggregate-exception, exception-dispatch-info]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Quiz: Exceptions Reference for .NET

🌐 [Русский](quiz.ru.md) · **English**

> Marks: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which exception does `new List<int> { 1 }[5]` throw?

- A. `IndexOutOfRangeException`
- B. `ArgumentOutOfRangeException`
- C. `KeyNotFoundException`
- D. `InvalidOperationException`

<details><summary>Answer</summary>

**B.** The `List<T>` indexer throws `ArgumentOutOfRangeException`; `IndexOutOfRangeException` belongs to arrays. `KeyNotFoundException` belongs to a dictionary. → [Basics](basics.en.md#typical-causes)

</details>

## 2. 🟢 Does `catch (ArgumentException)` catch `ArgumentNullException`?

<details><summary>Answer</summary>

**Yes.** `ArgumentNullException` inherits from `ArgumentException`, so the general handler matches too. → [Basics](basics.en.md#hierarchy)

</details>

## 3. 🟢 How does `ArgumentNullException.ThrowIfNull(name)` know the parameter name for the message?

- A. From reflection over the call stack.
- B. From the `CallerArgumentExpression` attribute: the compiler substitutes the text of the expression.
- C. From the method name.
- D. It must be passed as the second argument, otherwise the name is empty.

<details><summary>Answer</summary>

**B.** The compiler substitutes the text of the expression `name`. That is why for the literal `ThrowIfNullOrEmpty("")` the message will contain `""`, not a parameter name. → [Basics](basics.en.md#argument-validation-with-throwif-methods)

</details>

## 4. 🟢 What does the method return?

```csharp
static int M()
{
    var x = 1;
    try { return x; }
    finally { x = 99; }
}
```

<details><summary>Answer</summary>

**`1`.** The return value is saved before `finally`; assigning the local variable does not affect it. → [Advanced](advanced.en.md#rules-of-finally)

</details>

## 5. 🟢 Which of these cannot be caught in `catch`?

- A. `OutOfMemoryException`
- B. `StackOverflowException`
- C. `InvalidCastException`
- D. `TypeInitializationException`

<details><summary>Answer</summary>

**B.** On a stack overflow the process terminates. `OutOfMemoryException` can be caught (in the example, an array that is too large). `RuntimeHelpers.EnsureSufficientExecutionStack()` protects in advance. → [Expert](expert.en.md#deep-recursion)

</details>

## 6. 🟡 How does `throw;` differ from `throw ex;`?

<details><summary>Answer</summary>

`throw;` keeps the original stack; `throw ex;` starts the stack again at the place of the rethrow (in the measurement: `Origin < RethrowKeep` against a single `RethrowEx`). `ExceptionDispatchInfo.Capture(ex).Throw()` lets you throw later and elsewhere while keeping the stack. → [Advanced](advanced.en.md#rethrowing)

</details>

## 7. 🟡 In what order is the text printed?

```csharp
try
{
    try
    {
        try { throw new InvalidOperationException(); }
        finally { Console.Write("finally "); }
    }
    catch (InvalidOperationException) when (Log()) { }
}
catch (InvalidOperationException) { Console.Write("catch"); }

static bool Log() { Console.Write("filter "); return false; }
```

<details><summary>Answer</summary>

**`filter finally catch`.** First the filter (the search for a handler), then `finally` while unwinding the stack, then the outer `catch`. → [Advanced](advanced.en.md#two-passes-filters-run-before-finally)

</details>

## 8. 🟡 Two tasks failed with different exceptions. What does the `catch` after `await Task.WhenAll(a, b)` get, and where are the other errors?

<details><summary>Answer</summary>

The first exception (of the original type, not `AggregateException`). All errors are kept in `whenAllTask.Exception.InnerExceptions`. → [Advanced](advanced.en.md#whenall)

</details>

## 9. 🟡 Which exception type does `catch (InvalidOperationException)` around `FailAsync().Wait()` catch, if `FailAsync` throws `InvalidOperationException`?

- A. It catches the original.
- B. It does not catch: `Wait()` throws `AggregateException`.
- C. It catches only in `Debug`.
- D. It catches only with `ConfigureAwait(false)`.

<details><summary>Answer</summary>

**B.** `Wait()` and `Result` wrap the exception in `AggregateException`; `await` and `GetAwaiter().GetResult()` throw the original. → [Advanced](advanced.en.md#wait-and-await)

</details>

## 10. 🟡 In `using var a = …; using var b = …;` the body throws `ArgumentException`, `Dispose` of `b` throws `InvalidOperationException`. Which exception reaches `catch`, and in what order are the resources closed?

<details><summary>Answer</summary>

`InvalidOperationException` from `Dispose` reaches it — it replaces the exception from the body. Resources are closed in reverse order: `b` first, then `a`. → [Advanced](advanced.en.md#using-and-an-exception-from-dispose)

</details>

## 11. 🔴 A `Lazy<int>` whose factory throws twice in a row and then returns a value. How many times is the factory called for five accesses to `Value` in the `ExecutionAndPublication` and `PublicationOnly` modes (every access is wrapped in `try`)?

<details><summary>Answer</summary>

In the default mode — **once**: the exception is cached and thrown on every access. In `PublicationOnly` — **three times** (two failures and one success), after that the value is cached. → [Expert](expert.en.md#lazy-and-a-failing-factory)

</details>

## 12. 🔴 How many times does `FirstChanceException` fire for the code `try { try { throw new Exception(); } catch { throw; } } catch { }`?

- A. 0, because the exception is caught
- B. 1
- C. 2
- D. 3

<details><summary>Answer</summary>

**C.** The event occurs on every throw, including the rethrow `throw;`, and does not depend on whether the exception will be caught. Wrapping in a new exception gives the same number (two). → [Expert](expert.en.md#first-chance-firstchanceexception)

</details>

## 13. 🔴 `Task.Run(async () => { await Task.Yield(); throw new OperationCanceledException(otherToken); })`. What is the task's status?

- A. `Faulted`, the token does not match
- B. `Canceled`
- C. `RanToCompletion`
- D. depends on whether `otherToken` is canceled

<details><summary>Answer</summary>

**B.** For an `async` delegate any `OperationCanceledException` gives `Canceled`. For `Task.Run(Action)` with a foreign token it would be `Faulted`. → [Advanced](advanced.en.md#cancellation-is-not-a-failure)

</details>
