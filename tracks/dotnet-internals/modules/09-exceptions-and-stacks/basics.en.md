---
title: "09 · Exceptions and the stack: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 09-exceptions-and-stacks
part: 3
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 09 · Exceptions and the stack: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md), [JIT compilation](../04-jit/overview.en.md) · **Time:** ~50 min

## What this module is about

The log of the order service has an error "no tea", and the place given is the handler that wrote it down. Where it happened is unknown. Another time the service disappeared without a single record. After the module the reader can:

- tell step by step what the runtime does after `throw`;
- keep the place of an error;
- tell a failure that can be caught from one that cannot.

## Model: a fire alarm in a tower

In a tower every floor is a called method. There is a fire on the top one. The officer on duty first **phones** down the floors: "who can put out such a fire?" Nobody moves yet. The floor is found, and only then people go down to it, closing windows and doors on the way (`finally`). If the call reached the ground and nobody answered, the building is closed.

```mermaid
flowchart TD
  T["throw"] --> S["pass 1: search<br/>does catch fit? when = true?"]
  S -->|found| U["pass 2: unwinding<br/>finally on the way"]
  U --> C["catch"]
  S -->|not found| X["the process is ended"]
```

## Two passes

Let us return to the [example from the overview](overview.en.md):

1. `Inner` throws an exception. The runtime goes along the stack: `Inner` and `Outer` have no `catch`, the main method has one, with a filter.
2. The `when` filter runs. It returned `true`.
3. Only now the `finally` blocks of `Inner` and `Outer` run.
4. Then the body of `catch`.

That is why a filter is the best place for a log: a dump taken in it shows the variables of the place of the error. And that is why a filter must not rely on `finally` having closed everything.

## Keeping the place of an error

`app.cs`:

```csharp
Show("throw;      ", Keep);
Show("throw error;", Lose);

static void Keep() { try { Shop.Reserve(); } catch (Exception) { throw; } }
#pragma warning disable CA2200
static void Lose() { try { Shop.Reserve(); } catch (Exception error) { throw error; } }

static void Show(string title, Action action)
{
    try { action(); }
    catch (Exception error) { Console.WriteLine($"{title} the source is visible: {error.StackTrace!.Contains("Shop.Reserve")}"); }
}

static class Shop { public static void Reserve() => throw new InvalidOperationException("no tea"); }
```

```text
throw;       the source is visible: True
throw error; the source is visible: False
```

`throw;` passes the exception on with the former trace. `throw error;` starts the trace anew from this line; the compiler warns about it (CA2200).

To add meaning, wrap it: `throw new OrderException("order 1042", error)`. The original error stays in `InnerException`.

## What is in a trace

A trace is a list of methods from the place of the error upwards. Line numbers come from the `.pdb` file: without it there are no numbers. Some methods may be missing in a trace: the JIT [inlined](../04-jit/overview.en.md) them into the caller. This is normal.

## What cannot be caught

| Failure | `catch` | `finally` |
|---|---|---|
| an ordinary exception | yes | yes |
| a stack overflow | no | no |
| `Environment.FailFast` | no | no |
| access to foreign memory | no | no |
| the system kills the process | no | no |

`app.cs`:

```csharp
#:property PublishAot=false
try { Console.WriteLine(Depth(1)); }
catch (Exception) { Console.WriteLine("this line is never printed"); }
finally { Console.WriteLine("and this one"); }

static int Depth(int level) => Depth(level + 1) + 1;
```

```bash
dotnet build app.cs -c Debug -o out > build.txt 2>&1
dotnet out/app.dll > log.txt 2>&1 || echo "the process failed"
cut -c1-90 log.txt | head -4
```

```text
the process failed
Stack overflow.
Repeated 24061 times:
--------------------------------
   at Program.<<Main>$>g__Depth|0_0(Int32)
```

Neither `catch` nor `finally` ran. But the runtime printed the repeating method, and this is enough to find an endless recursion.

## When to use

| A way to report a failure | Fits | Does not fit |
|---|---|---|
| an exception | a rare failure, all the work has to be broken off | an ordinary outcome |
| `bool TryX(out …)` | parsing, a search | the reason is needed |
| `null` | "not found" | several reasons |
| a result object | checking a form, known refusals | a network failure deep inside |

In Go and Rust an error is a returned value ([a comparison](../../../golang/overview.en.md)); in C# exceptions are the main way for the unexpected.

## Try it yourself

<details>
<summary>Let the filter return `false`. What does the first example print?</summary>


The line of the filter, then the message about an unhandled exception. Whether `finally` runs is not promised: the process is ending.


</details>

<details>
<summary>Put `return` into `finally`. What happens?</summary>


The compile error CS0157: leaving `finally` is not allowed.


</details>

<details>
<summary>Throw an exception inside `finally`. Which one does `catch` see?</summary>


The new one; the former is lost. So cleaning up must not throw.


</details>

## Beginner mistakes

- ❌ `catch (Exception) { }` → ✅ catch what you can fix.
- ❌ `throw error;` → ✅ `throw;`.
- ❌ `int.Parse` in a `try` for user input → ✅ `TryParse`.
- ❌ Catching `StackOverflowException` → ✅ limit the depth.
- ❌ A log at every level → ✅ once, where it is decided what to do next.

## Summary

- First the search and the filters, then `finally`, then `catch`.
- `throw;` keeps the trace.
- Some failures end the process at once.

**Next:** which tools look inside a running program is in [module 10](../10-diagnostics-tools/overview.en.md).

## Related materials

- [Diagnostics tools](../10-diagnostics-tools/overview.en.md)
- [How async works](../08-async-internals/overview.en.md)
- [Exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)

## Sources

- [Exception-handling statements](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/exception-handling-statements)
- [Best practices for exceptions](https://learn.microsoft.com/dotnet/standard/exceptions/best-practices-for-exceptions)
- [StackOverflowException](https://learn.microsoft.com/dotnet/api/system.stackoverflowexception)
