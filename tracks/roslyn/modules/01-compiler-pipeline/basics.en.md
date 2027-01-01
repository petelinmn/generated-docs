---
title: "01 · The compiler as a library: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 01-compiler-pipeline
part: 1
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 01 · The compiler as a library: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md), [reflection and generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md) · **Time:** ~1 h

## What this module is about

The code of an online shop has agreements: money is `decimal` only, there are no empty `catch` blocks, time comes from `TimeProvider`. Agreements are forgotten, and a review does not always catch them. A program that understands C# can check such things. There is no need to write your own parser of the language: the compiler already has one.

After the module the reader can:

- name the stages of compilation and what is available at each;
- get the errors of a program from their own code;
- build an assembly in memory and call a method from it.

## Model: a compiler with transparent walls

The old compiler was a black box: files in, a `.dll` out. Roslyn is the same conveyor with transparent walls: after every section the part can be taken, examined and asked about.

```mermaid
flowchart LR
  T["the .cs text"] --> P["parsing<br>SyntaxTree"]
  P --> D["declarations<br>symbols"]
  D --> B["binding<br>SemanticModel"]
  B --> E["emit<br>.dll and .pdb"]
  R["references<br>and options"] --> D
```

- **Parsing** turns the text into a tree: a class, a method, an expression. Knowledge of other files is not needed.
- **Declarations:** the compiler collects all types and members. Each has a matching symbol.
- **Binding** connects names with symbols: which `Save` exactly is called, what type an expression has.
- **Emit** creates the IL bytecode.

## Setup

The examples of the track are one file `app.cs` run with `dotnet run app.cs`. The `#:package` line at the top brings in a package, no project is needed. The texts of errors come in the language of the system; here they are in English.

## First errors

There is a file with three lines, two of them with errors.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

string source = """
    using System;

    int total = 5 + 12;
    int count = "two";
    Console.WriteLine(totl);
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source, path: "Order.cs");
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);

Console.WriteLine($"syntax errors: {tree.GetDiagnostics().Count()}");
foreach (Diagnostic diagnostic in compilation.GetDiagnostics().Where(item => item.Severity == DiagnosticSeverity.Error))
    Console.WriteLine($"{diagnostic.Id} line {diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1}: {diagnostic.GetMessage()}");
```

```text
syntax errors: 0
CS0029 line 4: Cannot implicitly convert type 'string' to 'int'
CS0103 line 5: The name 'totl' does not exist in the current context
```

Line by line:

- `ParseText` parsed the file. There are no syntax errors: brackets and semicolons are in place. The grammar does not forbid assigning a string to a number.
- `references` are the assemblies the program refers to. Without them the compiler does not know even `int`. Here all assemblies that the example itself runs with are taken.
- `CSharpCompilation.Create` joined the tree and the references. Nothing is computed at this point: the work starts on request.
- `GetDiagnostics()` made the compiler bind the names and check the types. That is how `CS0029` and `CS0103` appeared.

A diagnostic has an `Id`, a `Severity`, a `Location` and a text. Lines in `Location` are counted from zero, which is why one is added.

## An assembly in memory

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using System.Runtime.Loader;

string source = """
    public static class Price
    {
        public static decimal WithDiscount(decimal price) => price * 0.9m;
    }
    """;
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create(
    "Discounts",
    [CSharpSyntaxTree.ParseText(source)],
    references,
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

using var stream = new MemoryStream();
EmitResult result = compilation.Emit(stream);
Console.WriteLine($"success: {result.Success}, more than a kilobyte: {stream.Length > 1024}");

stream.Position = 0;
var context = new AssemblyLoadContext("discounts", isCollectible: true);
var type = context.LoadFromStream(stream).GetType("Price")!;
Console.WriteLine(type.GetMethod("WithDiscount")!.Invoke(null, [200m]));
context.Unload();
```

```text
success: True, more than a kilobyte: True
180.0
```

- `OutputKind.DynamicallyLinkedLibrary` says that a library is being built. The default is a console program, and without `Main` there will be an error.
- `Emit` writes the `.dll` into any stream. The result tells about the success and carries the diagnostics.
- `AssemblyLoadContext` loaded the assembly, and ordinary reflection works from there. `isCollectible` allows unloading.
- `#:property PublishAot=false` removes the warnings about reflection: file-based programs are meant for Native AOT by default.

⚠️ The built code runs with the rights of your program. Text from outsiders must not be run this way.

## Where it already works

| Who | What it takes from Roslyn |
|---|---|
| `dotnet build` | the whole conveyor |
| Visual Studio, VS Code with C# Dev Kit | highlighting, suggestions, renaming |
| analyzers | trees and symbols, they add their own diagnostics |
| generators | trees and symbols, they add new files |
| `dotnet format` | editing trees |

## When to use

**Fits:**

- a rule that depends on types: "`double` in a property with a price";
- code that follows from other code: turning an order into a DTO;
- a bulk replacement of an outdated call that takes overloads into account.

**Does not fit, better take something else:**

- find a text → search;
- learn about a type at run time → [reflection](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md);
- the rule already exists among the ready ones → turn it on in `.editorconfig`.

| | Roslyn | Regular expression | Reflection |
|---|---|---|---|
| Works with | source code | text | a ready assembly |
| Understands types | yes | no | yes |
| Sees comments and method bodies | yes | as text | no |
| When | at build time and in the editor | any time | at run time |
| Complexity | higher | low | medium |

## Try it yourself

<details>
<summary>Remove `references` from the first example. What happens?</summary>

`CS0518` appears: the type `System.Object` is not defined. Even `int` is described in an assembly and not in the compiler.

</details>

<details>
<summary>Add `int x = ;` to the source text. Does `syntax errors` change?</summary>

Yes, it becomes 1: the expression is missing, and that is visible without knowing the types.

</details>

<details>
<summary>In the example with `Emit` replace `0.9m` with `0.9`. What does `Success` return?</summary>

`false`: a `decimal` cannot be multiplied by a `double`, the error is `CS0019`. The stream stays empty and `LoadFromStream` fails. That is why `Success` is checked before loading.

</details>

## Common mistakes

- ❌ Loading an assembly without checking `result.Success` → ✅ print `result.Diagnostics` first.
- ❌ Thinking that `tree.GetDiagnostics()` finds all errors → ✅ it sees syntax only; types are checked by `compilation.GetDiagnostics()`.
- ❌ Passing one file of a project and being surprised by `CS0246` → ✅ a `Compilation` includes all files and all references.

## Summary

- Compilation is parsing, declarations, binding and emit.
- A `SyntaxTree` is one file, a `Compilation` is the whole program.
- Errors are objects with an id and a place.
- `Emit` writes an assembly into a stream, and it can be loaded and called.

**Next:** the tree has stayed opaque so far. What lies in it and how to find the right place is in [module 02](../02-syntax-trees/overview.en.md).

## Related materials

- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [C#: the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)

## Sources

- [Understand the .NET Compiler Platform SDK model](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/compiler-api-model)
- [CSharpCompilation](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpcompilation)
- [File-based apps](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps)
