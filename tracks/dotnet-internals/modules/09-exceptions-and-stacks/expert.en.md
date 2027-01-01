---
title: "09 · Exceptions and the stack: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 09-exceptions-and-stacks
part: 3
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 09 · Exceptions and the stack: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## Last words

An unhandled exception ends the process. Before that there are two events and a possibility to save a dump.

`app.cs`:

```csharp
#:property PublishAot=false
AppDomain.CurrentDomain.UnhandledException += (_, e) => Console.WriteLine($"last words: {((Exception)e.ExceptionObject).Message}");
TaskScheduler.UnobservedTaskException += (_, e) => Console.WriteLine($"nobody awaited: {e.Exception.InnerException!.Message}");

Forget();
Thread.Sleep(100);
GC.Collect();
GC.WaitForPendingFinalizers();

Shop.Reserve();

static void Forget() => Task.Run(() => throw new TimeoutException("the bank is silent"));
static class Shop { public static void Reserve() => throw new InvalidOperationException("no tea"); }
```

```bash
dotnet build app.cs -c Release -o out > build.txt 2>&1
DOTNET_DbgEnableMiniDump=1 DOTNET_DbgMiniDumpType=2 DOTNET_DbgMiniDumpName=crash.dmp dotnet out/app.dll > log.txt 2>&1 || echo "the process failed"
head -3 log.txt
ls crash.dmp
dotnet-dump analyze crash.dmp -c "pe" -c exit | tail -14
```

```text
the process failed
nobody awaited: the bank is silent
last words: no tea
[createdump] Writing minidump with heap for process 41240 to file crash.dmp
crash.dmp
Loading core dump: crash.dmp ...
Exception object: 000002176e802278
Exception type:   System.InvalidOperationException
Message:          no tea
InnerException:   <none>
StackTrace (generated):
    SP               IP               Function
    0000004D0537E4C0 00007FFB70754E7F app!Shop.Reserve()+0x3f
    0000004D0537E500 00007FFB7075374D app!Program.<Main>$(System.String[])+0x1bd

StackTraceString: <none>
HResult: 80131509
```

- **`UnobservedTaskException`**: a task failed, nobody awaited it, and the collector removed it. This does **not** end the process. The event comes late and not always: it is a signal and not a handler.
- **`UnhandledException`** is the last chance to write something. The ending cannot be stopped.
- **`DOTNET_DbgEnableMiniDump=1`**: the runtime writes a dump itself. The command `pe` showed the type, the message and the place. `DOTNET_DbgMiniDumpType`: 1 is small, 2 is with the heap, 4 is full.

For a service in a container it is an obligatory setting: there is no other evidence after a crash. The folder for the dump has to outlive the container.

## Deep recursion

The stack of the main thread is 8 MB on Linux, .NET threads on Windows have 1.5 MB (the main one has what is set for the program). A long list or nested JSON from an attacker exhausts it.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

Node list = new(null);
for (var i = 0; i < 1_000_000; i++) list = new(list);
try { Console.WriteLine(Recursive(list)); }
catch (InsufficientExecutionStackException) { Console.WriteLine("too deep, but the process is alive"); }
Console.WriteLine(Loop(list));

static int Recursive(Node? node)
{
    RuntimeHelpers.EnsureSufficientExecutionStack();
    return node is null ? 0 : Recursive(node.Next) + 1;
}
static int Loop(Node? node) { int count = 0; for (; node is not null; node = node.Next) count++; return count; }

class Node(Node? next) { public Node? Next => next; }
```

```text
too deep, but the process is alive
1000001
```

`EnsureSufficientExecutionStack` throws an ordinary exception while there is still room. A loop or an explicit depth limit is more reliable; `JsonSerializer` has one, `MaxDepth`, 64 by default.

## How the runtime finds a handler

For every method the JIT writes a table: the ranges of machine code protected by `try` and the addresses of handlers. So a `try` without an exception is almost free: nobody reads the table. We pay only at `throw`: frame by frame the runtime looks for the method by the return address, for its table, restores registers. Since .NET 9 this mechanism is written in managed code and works several times faster than before.

There is still an indirect price of `try`: a method with it is inlined worse, and variables needed in `catch` live in memory more often.

## Reference

| Means | What for |
|---|---|
| `catch … when (…)` | selection without unwinding |
| `ExceptionDispatchInfo.Throw(e)` | throw keeping the trace |
| `error.Data["order"]` | attach data |
| `Environment.FailFast(text)` | end immediately, with a dump |
| `[DoesNotReturn]` | a hint to the compiler about a method with `throw` |

| Exit code | What it means |
|---|---|
| 134 (Linux) | an unhandled exception, `FailFast`, an overflow: the signal SIGABRT |
| 139 (Linux) | a memory access error |
| 137 (Linux) | killed, most often because of memory |
| `0xE0434352` (Windows) | an unhandled .NET exception |
| `0xC00000FD` (Windows) | a stack overflow |
| `0xC0000005` (Windows) | a memory access error |

## Gotchas

- **A filter that itself threw an exception** counts as having returned `false`; its error disappears.
- **`finally` in an `async` method** runs only if the method was continued.
- **An exception in `Dispose`** replaces the original one.
- **`ThreadAbortException`** no longer exists; cancellation is a `CancellationToken`.
- **A `catch` without a type** also catches what was not thrown by C#.
- **`OutOfMemoryException`** can be caught, but a log needs memory too.

## Interview questions

<details>
<summary>What runs earlier: `when` or the `finally` of an inner method?</summary>


`when`: the search goes before unwinding.


</details>

<details>
<summary>How does `throw` differ from `throw ex`?</summary>


The second starts the trace anew.


</details>

<details>
<summary>Can a stack overflow be caught?</summary>


No, the process ends at once.


</details>

<details>
<summary>Why is `try` almost free and `throw` expensive?</summary>


Handlers are described by tables; they are read only on an exception.


</details>

<details>
<summary>What happens to an exception in a `Task.Run` nobody awaited?</summary>


It stays in the task; later `UnobservedTaskException` may fire. The process lives.


</details>

<details>
<summary>And in a `new Thread`?</summary>


It ends the process.


</details>

<details>
<summary>How to get a dump when a container crashes?</summary>


`DOTNET_DbgEnableMiniDump`, a file name on a mounted volume.


</details>

<details>
<summary>When is `FailFast` appropriate?</summary>


When data in memory is damaged and going on is more dangerous than falling.


</details>

<details>
<summary>How many exceptions does `await Task.WhenAll` of three failed tasks throw?</summary>


One; all three are in `Exception.InnerExceptions`.


</details>

<details>
<summary>Why is a method that was certainly called absent from a trace?</summary>


It was inlined by the JIT, hidden by an attribute or ended with a tail call.


</details>

## Code review checklist

- `throw;` and not `throw error;`.
- There are no empty `catch` blocks.
- Expected outcomes go without exceptions.
- The whole exception goes to the log, once.
- `Dispose` and `finally` do not throw.
- Recursion over foreign data has a limit.
- A crash dump is turned on in production.

## Related materials

- [Diagnostics tools](../10-diagnostics-tools/overview.en.md)
- [How async works](../08-async-internals/overview.en.md)
- [Exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)

## Sources

- [Collect dumps on crash](https://learn.microsoft.com/dotnet/core/diagnostics/collect-dumps-crash)
- [Book of the Runtime: exceptions](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/exceptions.md)
- [What's new in the .NET 9 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-9/runtime)
