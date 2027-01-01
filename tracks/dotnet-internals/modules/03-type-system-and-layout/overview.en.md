---
title: "03 · Types in memory"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 03-type-system-and-layout
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 03 · Types in memory

🌐 [Русский](overview.ru.md) · **English**

> Every object on the heap has two service parts and its fields. Knowing their size, one can say beforehand how much memory a million orders takes and why walking an array of structs is faster than an array of objects.

## In brief

The module is about the layout of objects, structs, strings and arrays in memory, about boxing and about how to compute a size without guessing.

## Key ideas

- An object = a header (8 bytes) + a type pointer (8 bytes) + fields; on x64 at least 24 bytes.
- A struct has no service parts: it lies where it is declared.
- Fields are aligned, and gaps appear between them.
- Boxing is a copy of a struct in a new heap object.
- A reference takes 8 bytes and leads to another place in memory; the processor waits at every such step.

## Minimal example

`app.cs`:

```csharp
#:property NoWarn=CS0649

Show("warm-up", () => new object());
Show("new object()", () => new object());
Show("class with int", () => new WithInt());
Show("class with int and long", () => new WithIntAndLong());
Show("string \"tea\"", () => new string('t', 3));
Show("byte[0]", () => new byte[0]);
Show("byte[1]", () => new byte[1]);
Show("int[10]", () => new int[10]);
Show("string[10]", () => new string[10]);
Show("boxed int", () => (object)Environment.TickCount);

static void Show(string title, Func<object> create)
{
    create();                                   // the first call may allocate more
    long before = GC.GetAllocatedBytesForCurrentThread();
    object item = create();
    Console.WriteLine($"{title,-25} {GC.GetAllocatedBytesForCurrentThread() - before} bytes");
    GC.KeepAlive(item);
}

class WithInt { public int A; }
class WithIntAndLong { public int A; public long B; }
```

```text
warm-up                   1488 bytes
new object()              24 bytes
class with int            24 bytes
class with int and long   32 bytes
string "tea"              32 bytes
byte[0]                   24 bytes
byte[1]                   32 bytes
int[10]                   64 bytes
string[10]                104 bytes
boxed int                 24 bytes
```

An empty object takes as much as an object with one `int`. One byte in an array costs 32.

## When to use it and when not

| Situation | What knowing the layout gives |
|---|---|
| millions of small objects | several times less memory |
| a hot loop over an array | less waiting for memory |
| exchange with a C library | an obligatory condition |
| an ordinary class of a form or a request | nothing: write clearly |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what an object consists of, how much it takes, boxing |
| [2. Advanced](advanced.en.md) | the order of fields, arrays of structs, `InlineArray`, static fields |
| [3. Expert](expert.en.md) | the header and the type pointer, shared code of generics, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 03-type-system-and-layout level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 03-type-system-and-layout level 6` |

## Related materials

- [Assembly loading](../02-assembly-loading/overview.en.md)
- [JIT compilation](../04-jit/overview.en.md)
- [Memory and the garbage collector](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Interop and unsafe](../../../csharp/modules/20a-interop-and-unsafe/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
