---
title: "01 · The runtime and IL: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 01-runtime-and-il
part: 1
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 01 · The runtime and IL: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## What syntax hides

Five short methods and their IL. C# that looks the same gives different instructions.

`app.cs`:

```csharp
Console.WriteLine(Samples.Describe("tea", 3));

public static class Samples
{
    public static string Describe(string name, int count) => $"{name} x{count}";
    public static object Box(int value) => value;
    public static int Length(string text) => text.Length;
    public static int LengthOrZero(string? text) => text?.Length ?? 0;
    public static string Text<T>(T value) where T : notnull => value.ToString()!;
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
ilspycmd -il -t Samples out/app.dll | grep -E 'IL_|static' | sed -E 's/^\s+//; s/\[System\.Runtime\]//g'
```

```text
.method public hidebysig static
IL_0000: ldloca.s 0
IL_0002: ldc.i4.2
IL_0003: ldc.i4.2
IL_0004: call instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::.ctor(int32, int32)
IL_0009: ldloca.s 0
IL_000b: ldarg.0
IL_000c: call instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(string)
IL_0011: ldloca.s 0
IL_0013: ldstr " x"
IL_0018: call instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendLiteral(string)
IL_001d: ldloca.s 0
IL_001f: ldarg.1
IL_0020: call instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted<int32>(!!0)
IL_0025: ldloca.s 0
IL_0027: call instance string System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::ToStringAndClear()
IL_002c: ret
.method public hidebysig static
IL_0000: ldarg.0
IL_0001: box System.Int32
IL_0006: ret
.method public hidebysig static
IL_0000: ldarg.0
IL_0001: callvirt instance int32 System.String::get_Length()
IL_0006: ret
.method public hidebysig static
IL_0000: ldarg.0
IL_0001: brtrue.s IL_0005
IL_0003: ldc.i4.0
IL_0004: ret
IL_0005: ldarg.0
IL_0006: call instance int32 System.String::get_Length()
IL_000b: ret
.method public hidebysig static
IL_0000: ldarga.s 'value'
IL_0002: constrained. !!T
IL_0008: callvirt instance string System.Object::ToString()
IL_000d: ret
```

- **`Describe`**: interpolation is not `string.Format` but a handler struct. The number is inserted through `AppendFormatted<int32>` without boxing.
- **`Box`**: `box System.Int32` means a new object on the heap. Searching for `box` in IL is the fastest way to find hidden [boxing](../03-type-system-and-layout/overview.en.md).
- **`Length`**: `callvirt` calls a method and at the same time checks the reference for `null`.
- **`LengthOrZero`**: `?.` became a branch `brtrue.s`. After it the compiler already knows that the reference is not empty and writes `call`.
- **`Text`**: `constrained.` before `callvirt` allows the runtime to call `ToString` of a struct directly, without boxing.

## Instructions worth recognizing

| Instruction | Means | What to pay attention to |
|---|---|---|
| `newobj` | a new object or a struct value | an allocation if it is a class |
| `newarr` | a new array | a hidden `params` |
| `box`, `unbox.any` | boxing and back | an allocation at every pass of a loop |
| `ldftn` + `newobj` | creating a delegate | captured variables in a lambda |
| `callvirt` | a call that selects a method or checks `null` | |
| `ldsfld`, `stsfld` | a static field | a static constructor may run |
| `isinst`, `castclass` | `as`/`is` and a cast | |
| `leave`, `endfinally` | leaving `try` and `finally` | |
| `switch` | a jump table | |

## Your own method at run time

The example from the [overview](overview.en.md) assembles a method from instructions. Serializers and ORMs work this way: they create a fast method once instead of reflection at every call. Writing IL by hand is rarely needed: expression trees give the same with type checking.

`app.cs`:

```csharp
#:property PublishAot=false
using System.Linq.Expressions;
using System.Reflection;

var order = new Order { Number = 1001, City = "Omsk" };
foreach (var (name, get) in Readers<Order>())
    Console.WriteLine($"{name} = {get(order)}");

static Dictionary<string, Func<T, object?>> Readers<T>() => typeof(T).GetProperties().ToDictionary(p => p.Name, p =>
{
    var item = Expression.Parameter(typeof(T));
    return Expression.Lambda<Func<T, object?>>(Expression.Convert(Expression.Property(item, p), typeof(object)), item).Compile();
});

class Order { public int Number { get; init; } public string City { get; init; } = ""; }
```

```text
Number = 1001
City = Omsk
```

In [Native AOT](../11-native-aot-and-trimming/overview.en.md) machine code cannot be created at run time, so new libraries move to [source generators](../../../roslyn/modules/07-source-generators/overview.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| compiling an expression at every call | milliseconds instead of nanoseconds | cache the delegate |
| looking at the IL of a Debug build | conclusions about superfluous commands | only Release |
| `object` in a signature "for convenience" | boxing at every call | a generic parameter |
| comparing variants by the number of instructions | a wrong choice | measure with [BenchmarkDotNet](../../../csharp/modules/19-performance/overview.en.md) |

## Related materials

- [Assembly loading](../02-assembly-loading/overview.en.md)
- [JIT compilation](../04-jit/overview.en.md)
- [The compiler as a library](../../../roslyn/modules/01-compiler-pipeline/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)

## Sources

- [OpCodes](https://learn.microsoft.com/dotnet/api/system.reflection.emit.opcodes)
- [Expression trees](https://learn.microsoft.com/dotnet/csharp/advanced-topics/expression-trees/)
- [DynamicMethod](https://learn.microsoft.com/dotnet/api/system.reflection.emit.dynamicmethod)
