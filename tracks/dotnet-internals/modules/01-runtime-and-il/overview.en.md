---
title: "01 · The runtime and IL"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 01-runtime-and-il
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 01 · The runtime and IL

🌐 [Русский](overview.ru.md) · **English**

> The C# compiler does not create a program for the processor. It writes intermediate code and a detailed inventory of types, and machine code appears only at run time.

## In brief

The module is about what lies inside a `.dll`, who executes it and how to read IL to understand what a line of C# really does.

## Key ideas

- **The CLR** is the runtime: it loads assemblies, compiles methods, cleans memory, catches errors.
- **An assembly** is a file with code in IL and metadata.
- **IL** is commands for an imaginary machine with a stack, the same for all processors.
- **Metadata** is an inventory of types and methods; reflection, the debugger and the garbage collector rest on it.
- IL answers the questions "is there boxing here" and "what is hidden behind this syntax" but says nothing about speed: the JIT decides it.

## Minimal example

`app.cs`:

```csharp
#:property PublishAot=false
using System.Reflection.Emit;

var method = new DynamicMethod("Total", typeof(int), [typeof(int), typeof(int)]);
ILGenerator il = method.GetILGenerator();
il.Emit(OpCodes.Ldarg_0);      // stack: price
il.Emit(OpCodes.Ldarg_1);      // stack: price, count
il.Emit(OpCodes.Mul);          // stack: product
il.Emit(OpCodes.Ret);
var total = method.CreateDelegate<Func<int, int, int>>();
Console.WriteLine(total(120, 2));

var broken = new DynamicMethod("Broken", typeof(int), []);
broken.GetILGenerator().Emit(OpCodes.Add);      // the stack is empty: nothing to add
broken.GetILGenerator().Emit(OpCodes.Ret);
try { broken.CreateDelegate<Func<int>>()(); }
catch (Exception error) { Console.WriteLine($"{error.GetType().Name}: {error.Message}"); }
```

```text
240
InvalidProgramException: Common Language Runtime detected an invalid program.
```

The first method is assembled from four instructions at run time. The second one adds what is not on the stack, and the runtime refuses to start it.

## When to use it and when not

| Question | Where to look |
|---|---|
| what the compiler made of `foreach`, `await`, interpolation | IL or [lowering in C#](../../../roslyn/modules/01-compiler-pipeline/overview.en.md) |
| is there a superfluous allocation | IL: `box`, `newobj`, `newarr` |
| why it is slow | not IL but a measurement and the [JIT](../04-jit/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the way from C# to the processor, an assembly, reading IL |
| [2. Advanced](advanced.en.md) | calls in IL, boxing, your own method from instructions |
| [3. Expert](expert.en.md) | metadata tables, tokens, `callvirt` and `null`, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 01-runtime-and-il level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 01-runtime-and-il level 6` |

## Related materials

- [Assembly loading](../02-assembly-loading/overview.en.md)
- [JIT compilation](../04-jit/overview.en.md)
- [The compiler as a library](../../../roslyn/modules/01-compiler-pipeline/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)
