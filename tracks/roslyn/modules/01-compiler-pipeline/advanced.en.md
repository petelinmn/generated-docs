---
title: "01 · The compiler as a library: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 01-compiler-pipeline
part: 1
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 01 · The compiler as a library: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~45 min

## Immutability and reuse

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var first = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("class Cart { Product p; }")], references);
var second = first.AddSyntaxTrees(CSharpSyntaxTree.ParseText("class Product { }"));

Console.WriteLine(first.GetDiagnostics().Count(item => item.Severity == DiagnosticSeverity.Error));
Console.WriteLine(second.GetDiagnostics().Count(item => item.Severity == DiagnosticSeverity.Error));
Console.WriteLine(ReferenceEquals(first.SyntaxTrees[0], second.SyntaxTrees[0]));
```

```text
2
1
True
```

`AddSyntaxTrees` did not change `first`: the type `Product` is still unknown there. `second` is a new object that shares the parsed tree and the loaded references with the first one. That is why an IDE can create a new compilation on every key press, and several threads can read one compilation without locks.

Hence the rule: the result of the `With…`, `Add…`, `Replace…` methods has to be kept, otherwise the call gives nothing.

| Method | What it changes |
|---|---|
| `AddSyntaxTrees`, `RemoveSyntaxTrees` | files |
| `ReplaceSyntaxTree` | one file; the rest are reused |
| `AddReferences`, `WithReferences` | assemblies |
| `WithOptions` | options |
| `WithAssemblyName` | the name |

## Options: of parsing and of compilation

Some options are needed already when the text is read, others when it is checked. That is why there are two objects.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

string source = """
    #if DEBUG
    #warning debug build
    #endif
    class Cart
    {
        string? note;
        int Length() => note.Length;
    }
    """;
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
Show("default", new CSharpParseOptions(), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
Show("project", new CSharpParseOptions(preprocessorSymbols: ["DEBUG"]),
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable)
        .WithSpecificDiagnosticOptions([new("CS8602", ReportDiagnostic.Error)]));
Show("old language", new CSharpParseOptions(LanguageVersion.CSharp7), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

void Show(string name, CSharpParseOptions parse, CSharpCompilationOptions options)
{
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source, parse)], references, options);
    Console.WriteLine($"{name}: {string.Join(", ", compilation.GetDiagnostics().Select(item => $"{item.Id} {item.Severity}").Order())}");
}
```

```text
default: CS0649 Warning, CS8632 Warning
project: CS0649 Warning, CS1030 Warning, CS8602 Error
old language: CS0649 Warning, CS8107 Error
```

- `CSharpParseOptions`: the language version and the `#if` symbols. Without `DEBUG` the lines with `#warning` do not exist for the parser.
- `CSharpCompilationOptions`: the kind of the output, the `null` check, `unsafe`, the severity of diagnostics.
- Without `nullableContextOptions` the notation `string?` causes the warning `CS8632`, while the real danger, `note.Length`, goes unnoticed.
- In the second line `CS8602` became an error: this is how `<WarningsAsErrors>` works in a project.

If a tool checks someone else's project, these options have to come from the project, otherwise the errors will differ from those of `dotnet build`. `MSBuildWorkspace` does that, see [module 12](../12-tooling/overview.en.md).

## References to assemblies

| Way | When |
|---|---|
| `TRUSTED_PLATFORM_ASSEMBLIES` | experiments and scripts: the same assemblies as the process has |
| the `Basic.Reference.Assemblies` package | tests: a set for the needed .NET version inside a package |
| the `packs/Microsoft.NETCore.App.Ref` folder of the SDK | a tool on a developer's machine |
| `MSBuildWorkspace` | a real project with all its packages |
| `compilation.ToMetadataReference()` | a compilation refers to another compilation |

`MetadataReference.CreateFromFile` reads the description of types and not the code, and the result is worth keeping: hundreds of files for every compilation are wasted megabytes.

## Severity of diagnostics

| `Severity` | Where it is visible | Stops the build |
|---|---|---|
| `Error` | everywhere | yes |
| `Warning` | the build output and the editor | no, unless `TreatWarningsAsErrors` |
| `Info` | the editor | no |
| `Hidden` | nowhere; gives a place for a fix | no |

`DefaultSeverity` is what the author assigned, `Severity` takes the options into account. `GetDiagnostics()` also returns those suppressed by `#pragma` if `ReportSuppressedDiagnostics` is on; their `IsSuppressed` is `true`.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| not keeping the result of `AddSyntaxTrees` | the file does not take part | `compilation = compilation.Add…` |
| no `OutputKind` for a library | `CS5001` about `Main` | `DynamicallyLinkedLibrary` |
| the default language version of your own | errors that the project does not have | `LanguageVersion` from the project |
| comparing the text of errors | breaks with another system language | compare the `Id` |
| creating references in a loop | memory | one shared array |

## Related materials

- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [C#: the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)

## Sources

- [CSharpParseOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpparseoptions)
- [CSharpCompilationOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpcompilationoptions)
- [C# compiler options: errors and warnings](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-options/errors-warnings)
