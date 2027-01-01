---
title: "09 · Exceptions and the stack"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 09-exceptions-and-stacks
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 09 · Exceptions and the stack

🌐 [Русский](overview.ru.md) · **English**

> An exception walks the stack twice: first the runtime looks for who catches it, and only then it unwinds the methods and runs `finally`.

## In brief

The module is about what happens between `throw` and `catch`, how much it costs and which failures cannot be caught.

## Key ideas

- Two passes: the search for a handler (with `when` filters), then unwinding the stack.
- `throw;` keeps the place of the error, `throw error;` erases it.
- An exception costs microseconds, an ordinary check nanoseconds.
- A stack overflow and `FailFast` end the process without `catch` and `finally`.
- An unhandled exception in any thread ends the program; a dump can be taken automatically.

## Minimal example

`app.cs`:

```csharp
try { Outer(); }
catch (Exception error) when (Log($"filter: {error.Message}")) { Console.WriteLine("catch"); }

static void Outer()
{
    try { Inner(); }
    finally { Console.WriteLine("finally of Outer"); }
}
static void Inner()
{
    try { throw new InvalidOperationException("no tea"); }
    finally { Console.WriteLine("finally of Inner"); }
}
static bool Log(string text) { Console.WriteLine(text); return true; }
```

```text
filter: no tea
finally of Inner
finally of Outer
catch
```

The filter ran earlier than both `finally` blocks: the stack is still whole at that moment.

## When to use it and when not

| Situation | What to choose |
|---|---|
| a failure nobody expected | an exception |
| a wrong input of a customer | `TryParse`, a result |
| a programmer's mistake in an argument | `ArgumentException` |
| going on is dangerous | `Environment.FailFast` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the way of an exception, `finally`, `throw` and `throw error` |
| [2. Advanced](advanced.en.md) | the price of an exception, filters, exceptions between threads |
| [3. Expert](expert.en.md) | stack overflow, a crash dump, what cannot be caught, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 09-exceptions-and-stacks level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 09-exceptions-and-stacks level 6` |

## Related materials

- [Diagnostics tools](../10-diagnostics-tools/overview.en.md)
- [How async works](../08-async-internals/overview.en.md)
- [Exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)
