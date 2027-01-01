---
title: "01 · The compiler as a library: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 01-compiler-pipeline
part: 1
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 01 · The compiler as a library: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## Lowering

Between binding and emit there is a stage absent from the public API, lowering: complex constructs are rewritten through simple ones. It can be seen by its result.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Reflection;

string source = """
    using System.Collections.Generic;
    public class Cart
    {
        public IEnumerable<int> Prices() { yield return 5; yield return 12; }
        public string Text(int total) => $"total: {total}";
        public record Line(string Name);
    }
    """;
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source)], references,
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
using var stream = new MemoryStream();
compilation.Emit(stream);

Assembly assembly = Assembly.Load(stream.ToArray());
foreach (Type type in assembly.GetTypes().Where(type => type.FullName!.StartsWith("Cart")))
    Console.WriteLine(type.FullName);
Console.WriteLine(assembly.GetType("Cart+Line")!.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Length);
```

```text
Cart
Cart+Line
Cart+<Prices>d__0
8
```

- `yield return` turned into the class `<Prices>d__0`, a state machine. A name with angle brackets cannot be written in C#, so it will not clash with yours.
- One line `record Line(string Name)` gave eight public methods: comparison, `ToString`, `Deconstruct`, access to the property.
- The string with `$` did not create a new type: it became a method call.

Hence a consequence: an analyzer sees the code as it is written and not as it runs. To see the whole lowering, the code is opened in ILSpy or on sharplab.io.

## A deterministic build

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Security.Cryptography;

var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
string Hash(bool deterministic)
{
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("public class Cart { }")], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, deterministic: deterministic));
    using var stream = new MemoryStream();
    compilation.Emit(stream);
    return Convert.ToHexString(SHA256.HashData(stream.ToArray()));
}
Console.WriteLine($"deterministic: {Hash(true) == Hash(true)}");
Console.WriteLine($"default:       {Hash(false) == Hash(false)}");
```

```text
deterministic: True
default:       False
```

By default a unique identifier of the module and the time are written into the assembly, and two equal sources give different files. With `deterministic: true` they are derived from the content. In SDK projects the `Deterministic` option is on, while in `CSharpCompilationOptions` you have to set it yourself. Paths to files also affect reproducibility: `PathMap` replaces them.

## Laziness and order

`Create` checks nothing. From there every request computes what it needs and remembers it:

| Request | What runs |
|---|---|
| `tree.GetRoot()` | parsing of one file |
| `compilation.GlobalNamespace` | the list of declarations without method bodies |
| `GetTypeByMetadataName("Shop.Cart")` | the search for one type |
| `GetSemanticModel(tree)` | almost nothing; binding happens on a question to the model |
| `GetDeclarationDiagnostics()` | errors of declarations |
| `GetDiagnostics()` | everything except emit |
| `Emit()` | everything |

Some errors exist only at emit, for example a name too long for the metadata. So "`GetDiagnostics` is empty" does not yet guarantee that `Emit` succeeds.

## Packages

| Package | Contains |
|---|---|
| `Microsoft.CodeAnalysis.Common` | common types: `Compilation`, `Diagnostic`, `ISymbol` |
| `Microsoft.CodeAnalysis.CSharp` | parsing and compilation of C# |
| `Microsoft.CodeAnalysis.CSharp.Workspaces` | solutions, fixes, formatting |
| `Microsoft.CodeAnalysis.Workspaces.MSBuild` | reading `.csproj` files and solutions |
| `Microsoft.CodeAnalysis.CSharp.Scripting` | running scripts |
| `Microsoft.CodeAnalysis.Analyzers` | rules for the authors of analyzers |
| `Microsoft.Net.Compilers.Toolset` | the compiler itself for building a project |

The package version is tied to the version of the SDK and Visual Studio. This matters for analyzers: a build with an old SDK will not load an analyzer built with a new package ([module 10](../10-packaging/overview.en.md)).

## `EmitOptions` and the parameters of `Emit`

| Parameter | Purpose |
|---|---|
| `pdbStream` | debug information separately |
| `DebugInformationFormat.Embedded` | debug information inside the `.dll` |
| `xmlDocumentationStream` | the documentation file |
| `metadataOnly: true` | descriptions only, no bodies: a quick check or a reference assembly |
| `manifestResources` | embedded resources |
| `embeddedTexts` | sources inside the PDB: debugging code from memory |

## Gotchas

- **No references:**

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("class Cart { int count; }")]);
foreach (Diagnostic diagnostic in compilation.GetDiagnostics().Where(item => item.Severity == DiagnosticSeverity.Error).DistinctBy(item => item.Id))
    Console.WriteLine($"{diagnostic.Id}: {diagnostic.GetMessage()}");
```

```text
CS0518: Predefined type 'System.Object' is not defined or imported
CS5001: Program does not contain a static 'Main' method suitable for an entry point
CS1729: 'object' does not contain a constructor that takes 0 arguments
```

The matter is not the `Cart` class but the empty list of assemblies. `CS5001` is visible too: the default kind of output is a program with `Main`.

- **`LanguageVersion.Latest` and `Default`** depend on the version of the package: after an update the same code may be parsed differently. Tests set the version explicitly.
- **Errors in broken code** multiply: one forgotten bracket gives several diagnostics. Show the syntax ones first.
- **Loading into `AssemblyLoadContext.Default`** is forever: every compilation of a rule adds an assembly until the end of the process. Take a collectible context.
- **`Location.None`** belongs to diagnostics without a place in the code: `GetLineSpan()` returns an empty path.

## Interview questions

<details>
<summary>How does a `SyntaxTree` differ from a `Compilation`?</summary>

The first is the parsed text of one file, without knowledge of types. The second is all files, references and options; it answers questions about types.

</details>

<details>
<summary>Will `tree.GetDiagnostics()` find a reference to a variable that does not exist?</summary>

No. That is a binding error, given by `compilation.GetDiagnostics()` or `SemanticModel.GetDiagnostics()`.

</details>

<details>
<summary>Why are the objects of Roslyn immutable?</summary>

One snapshot is safe to read from many threads, and a new version reuses the unchanged parts.

</details>

<details>
<summary>What does the lowering stage do?</summary>

It rewrites `yield`, `async`, `foreach`, lambdas and records through simple constructs. It is absent from the public API.

</details>

<details>
<summary>Why does the same code give different `.dll` files?</summary>

Without `deterministic` a random module identifier and the time get into the file.

</details>

<details>
<summary>Why does a compilation not know `int`?</summary>

No references were passed: the basic types are described in the `System.Runtime` assembly and the core one.

</details>

<details>
<summary>How does `Info` differ from `Hidden`?</summary>

`Info` is visible in the editor as a hint, `Hidden` is not visible, but a fix may exist for it.

</details>

<details>
<summary>Is it safe to run a user's formula through `Emit`?</summary>

No: the code gets all rights of the process, .NET has no sandbox. A separate restricted process is needed, or an inspection of the tree with an allowed set of nodes.

</details>

<details>
<summary>How to speed up the check of a thousand small texts?</summary>

Create the references and a base compilation once, then `ReplaceSyntaxTree` or `AddSyntaxTrees` for every text; check in parallel.

</details>

<details>
<summary>Can a compilation refer to a project that is not built yet?</summary>

Yes: `otherCompilation.ToMetadataReference()` gives a reference to a compilation without a file on disk.

</details>

## Code review checklist

- The results of `With…` and `Add…` are used.
- `EmitResult.Success` is checked before loading.
- References are created once.
- The language version and the options come from the project or are set explicitly.
- `Id`s are compared, not texts.
- Foreign code is not run in the process.
- Loading goes into a collectible context.

## Related materials

- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [C#: the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)

## Sources

- [Compiler API model: compilation](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/compiler-api-model)
- [C# compiler options: code generation (Deterministic)](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-options/code-generation)
- [Compilation.Emit](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.compilation.emit)
- [Roslyn NuGet packages](https://github.com/dotnet/roslyn/blob/main/docs/wiki/NuGet-packages.md)
