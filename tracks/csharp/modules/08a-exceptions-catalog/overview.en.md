---
title: "Exceptions and Error Handling Reference for .NET"
lang: en
track: csharp
kind: module
doc: overview
slug: 08a-exceptions-catalog
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [exceptions, exception-hierarchy, exception-filters, exception-dispatch-info, aggregate-exception, first-chance-exception, result-pattern, try-pattern]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exceptions and Error Handling Reference for .NET

🌐 [Русский](overview.ru.md) · **English**

## In brief

A reference to errors in .NET 11: which exception the standard library throws and why, how the exception itself is built (stack, `Data`, `InnerException`), how the forms of rethrowing differ, what happens to exceptions in `async` code, `Lazy`, static constructors and multicast delegates, how much a throw costs and what to replace it with. An introduction to `try`/`catch`/`finally` is in [module 08](../08-exceptions/overview.en.md).

## Key ideas

- The exception type follows from the error: `list[5]` gives `ArgumentOutOfRangeException`, `array[5]` — `IndexOutOfRangeException`, `dict["x"]` — `KeyNotFoundException`.
- Validate arguments with `ThrowIf…` methods: they fill in the parameter name themselves.
- `throw;` keeps the stack, `throw ex;` truncates it, `ExceptionDispatchInfo` carries it across time.
- An exception from `finally` and `Dispose` replaces the original; `await` throws the original exception, `Wait()` throws `AggregateException`; `WhenAll` shows only the first.
- A throw costs microseconds against nanoseconds for `TryParse`, and `FirstChanceException` also fires for caught exceptions.
- For expected outcomes use the `Try…` pattern or a result type.

## Minimal example

```csharp
try { ArgumentNullException.ThrowIfNull((string?)null, "name"); }
catch (ArgumentNullException e) { Console.WriteLine(e.Message); }
// Value cannot be null. (Parameter 'name')
```

## When to use and when not to

- ✅ Choose the right exception type, understand a foreign stack, prepare for a review and an interview.
- ✅ Understand why an error disappeared or lost its stack (`finally`, `Dispose`, `async`, `Lazy`).
- ❌ A first acquaintance with `try`/`catch` — start with [module 08](../08-exceptions/basics.en.md).
- ❌ Errors in a web API (`ProblemDetails` responses, `IExceptionHandler`) — [ASP.NET Core](../../../aspnet-core/modules/08-error-handling/overview.en.md).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the hierarchy, typical causes, I/O errors, `ThrowIf…` methods, a custom `Require`, the throw expression |
| [2. Advanced](advanced.en.md) | `catch` order and filters, the rules of `finally`, the anatomy of an exception, rethrowing, `async` and `AggregateException`, custom types, alternatives |
| [3. Expert](expert.en.md) | `FirstChanceException`, unhandled and forgotten exceptions, special cases, the cost of a throw, a reference of types and hooks, gotchas, code review, 15 questions |
| [4. Self-check](quiz.en.md) | 13 questions and [6 exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Catalog.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [08 · Exceptions](../08-exceptions/overview.en.md)
- Nearby: [10a · Async reference](../10a-async-catalog/overview.en.md), [18b · Synchronization mechanisms](../18b-synchronization-catalog/overview.en.md), [12 · Memory and GC](../12-memory-and-gc/overview.en.md), [19 · Performance](../19-performance/overview.en.md)
- ASP.NET Core: [Error handling](../../../aspnet-core/modules/08-error-handling/overview.en.md)
- In other languages: [Errors in Go](../../../golang/modules/05-errors/overview.en.md), [Error handling in Rust](../../../rust/modules/05-error-handling/overview.en.md)
