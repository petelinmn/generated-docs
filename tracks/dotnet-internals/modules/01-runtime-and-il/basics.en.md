---
title: "01 · The runtime and IL: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 01-runtime-and-il
part: 1
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 01 · The runtime and IL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md), [OOP in C#](../../../csharp/modules/04-oop-basics/overview.en.md) · **Time:** ~1 h

## What this module is about

The order service of an online shop is built with `dotnet build`. The result is a file `app.dll` that works the same on Windows, Linux and on x64 and Arm processors. How does one file suit everybody? After the module the reader can:

- name the steps from a line of C# to a command of the processor;
- explain what is stored in an assembly;
- open the IL of a method and read it.

## Model: a recipe and a cook

An assembly is like a recipe: the steps are written in a common language any cook understands. The cook is the **runtime** (Common Language Runtime, CLR). It reads the recipe in its own kitchen and cooks on the stove that is there. Another kitchen has another stove, and the recipe is the same.

```mermaid
flowchart LR
  A["Price.cs<br/>C#"] -->|"dotnet build<br/>the Roslyn compiler"| B["app.dll<br/>IL + metadata"]
  B -->|"start<br/>loading the assembly"| C["CLR"]
  C -->|"first call of a method<br/>JIT"| D["machine code<br/>x64 or Arm64"]
```

- **IL** (Intermediate Language) is the steps of the recipe.
- **Metadata** is a list of everything in the assembly: types, methods, their parameters.
- **The JIT** (just-in-time compiler) is the part of the runtime that translates a method to machine code on its first call. [Module 04](../04-jit/overview.en.md) is devoted to it.

## What a build produces

`app.cs`:

```csharp
Console.WriteLine(Price.Total(120m, 2));

static class Price
{
    public static decimal Total(decimal price, int count) => count > 10 ? price * count * 0.9m : price * count;
    public static int Sum(int first, int second)
    {
        int result = first + second;
        return result;
    }
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
ls out | grep -v pdb
dotnet out/app.dll
```

```text
app.deps.json
app.dll
app.exe
app.runtimeconfig.json
240
```

| File | What for |
|---|---|
| `app.dll` | the assembly itself: IL and metadata |
| `app.exe` | a small native program: it finds .NET and starts `app.dll`; on Linux it is `app` |
| `app.runtimeconfig.json` | which version of .NET is needed |
| `app.deps.json` | which libraries are needed and where they are |

The last two are covered in [module 02](../02-assembly-loading/overview.en.md).

## Reading IL

The program `ilspycmd` shows the contents of an assembly. It is installed once: `dotnet tool install -g ilspycmd`.

```bash
ilspycmd -il -t Price out/app.dll | sed -n '/ Sum (/,/end of method/p'
```

```text
		int32 Sum (
			int32 first,
			int32 second
		) cil managed
	{
		// Method begins at RVA 0x209c
		// Header size: 1
		// Code size: 4 (0x4)
		.maxstack 8

		IL_0000: ldarg.0
		IL_0001: ldarg.1
		IL_0002: add
		IL_0003: ret
	} // end of method Price::Sum
```

IL is executed by an imaginary machine with a **stack**, a pile of values. Commands put values on it and take them off.

| Instruction | What it does | The stack after it (for 2 and 3) |
|---|---|---|
| `ldarg.0` | put the first argument | 2 |
| `ldarg.1` | put the second one | 2, 3 |
| `add` | take two, put the sum | 5 |
| `ret` | return the top value | empty |

- `IL_0000` is the offset of an instruction in bytes. The whole method took 4 bytes.
- There is no variable `result`: in a Release build the compiler removed it. In a Debug build it would stay so that the debugger sees it.
- There is no real stack for this. From these commands the JIT understands that two registers have to be added.

## Metadata: the inventory of an assembly

`app.cs`:

```csharp
using System.Reflection;
using System.Runtime.InteropServices;

Console.WriteLine($"runtime: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"core library: {typeof(object).Assembly.GetName().Name}");
Type type = typeof(Order);
foreach (MemberInfo member in type.GetMembers(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly))
    Console.WriteLine($"{member.MemberType,-11} {member}");

class Order(int number)
{
    public int Number { get; } = number;
    public decimal Total { get; set; }
}
```

```text
runtime: .NET 11.0.1
core library: System.Private.CoreLib
Method      Int32 get_Number()
Method      System.Decimal get_Total()
Method      Void set_Total(System.Decimal)
Constructor Void .ctor(Int32)
Property    Int32 Number
Property    System.Decimal Total
Field       Int32 <Number>k__BackingField
Field       System.Decimal <Total>k__BackingField
```

The program knew nothing about the class `Order` beforehand: it asked the metadata. It shows what C# has under the hood:

- a property is methods `get_…` and `set_…` and a field with a name that cannot be written in C#;
- a constructor is a method named `.ctor`.

Such reading is called [reflection](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md). The runtime itself needs metadata too: from it the runtime decides how much memory to give an object and where the references in it are.

## When libraries are loaded

`app.cs`:

```csharp
Show("start");
Parse();
Show("after JSON");

static void Parse() => System.Text.Json.JsonDocument.Parse("""{ "order": 1001 }""").Dispose();

static void Show(string title) => Console.WriteLine($"{title}: " +
    string.Join(", ", AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetName().Name).Order()));
```

```text
start: System.Console, System.Linq, System.Private.CoreLib, System.Runtime, app
after JSON: System.Collections, System.Console, System.IO.Pipelines, System.Linq, System.Memory, System.Numerics.Vectors, System.Private.CoreLib, System.Runtime, System.Runtime.InteropServices, System.Text.Encoding.Extensions, System.Text.Json, System.Threading, app
```

The assembly for JSON appeared only when it was needed. `System.Private.CoreLib` is always there: it has `object`, `string`, `int`. The program itself refers to `System.Runtime`, a signpost assembly with almost no code but with marks "this type lies over there".

## When to use

IL is read when the question is **what** code does and not **how fast**.

| Tool | What it shows | When to take it |
|---|---|---|
| [sharplab.io](https://sharplab.io/) | lowered C#, IL, assembler | a quick experiment in a browser |
| `ilspycmd`, ILSpy | IL and restored C# of a ready assembly | someone else's library |
| reflection | types and methods from a program | plugins, binding by names |
| `DOTNET_JitDisasm` | machine code | questions of speed |

**Does not fit:** reading IL to speed up ordinary code. Measure first.

## Try it yourself

<details>
<summary>Build the example without `-c Release` and open `Sum` again. What changes?</summary>


`.locals init`, `stloc.0`, `ldloc.0` and empty `nop` appear: the debugger needs them for breakpoints and for viewing variables.


</details>

<details>
<summary>Add a `readonly` field to `Order`. How does metadata tell it from an ordinary one?</summary>


By the flag `initonly`. The compiler checks the ban on writing by this flag.


</details>

<details>
<summary>Copy `app.dll` from Windows to Linux and run `dotnet app.dll`. Does it work?</summary>


Yes, if the needed .NET is installed. The file `app.exe` does not start there: it is native for Windows.


</details>

## Beginner mistakes

- ❌ ".NET executes IL line by line" → ✅ a whole method is translated to machine code.
- ❌ "A `dll` is a library, an `exe` is a program" → ✅ the code of a program is in a `dll` too.
- ❌ "Fewer IL instructions means faster" → ✅ the JIT decides.
- ❌ Keeping passwords in code → ✅ anyone can read strings from an assembly.

## Summary

- C# → IL and metadata → machine code on the first call.
- IL is commands over a stack, the same for all processors.
- Metadata describes types; reflection and the runtime itself rest on it.
- Libraries are loaded as they are needed.

**Next:** where an assembly comes from, what happens if it is absent and how to load a plugin is in [module 02](../02-assembly-loading/overview.en.md).

## Related materials

- [Assembly loading](../02-assembly-loading/overview.en.md)
- [JIT compilation](../04-jit/overview.en.md)
- [The compiler as a library](../../../roslyn/modules/01-compiler-pipeline/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)

## Sources

- [What is managed code](https://learn.microsoft.com/dotnet/standard/managed-code)
- [Assemblies in .NET](https://learn.microsoft.com/dotnet/standard/assembly/)
- [Metadata and self-describing components](https://learn.microsoft.com/dotnet/standard/metadata-and-self-describing-components)
