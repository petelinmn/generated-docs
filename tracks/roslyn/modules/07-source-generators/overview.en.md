---
title: "07 · Incremental generators"
lang: en
track: roslyn
kind: module
doc: overview
slug: 07-source-generators
part: 2
levels: [1, 2, 3, 4]
tags: [roslyn, source-generators, incremental-generators, code-generation, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 07 · Incremental generators

🌐 [Русский](overview.ru.md) · **English**

> A generator reads code during a build and adds new files to it. Monotonous code is written by the compiler and not by a human.

## In brief

The module is about `IIncrementalGenerator`: how to find marked types, build a model from them and emit source code that is compiled together with the project.

## Key ideas

- A generator only adds files; it cannot change existing code.
- The work is described as a pipeline: what to select, what to turn it into, what to emit.
- Types are found by an attribute through `ForAttributeWithMetadataName`.
- Simple data is passed along the pipeline and not nodes and symbols.
- A generator is connected to a project in the same way as an analyzer.

## Minimal example

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

Run(new VersionGenerator(), "class Program { public string Text => ShopInfo.Name; }");

static void Run(IIncrementalGenerator generator, string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source, path: "Shop.cs")], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator)
        .RunGeneratorsAndUpdateCompilation(compilation, out Compilation result, out ImmutableArray<Diagnostic> reported);
    foreach (SyntaxTree tree in driver.GetRunResult().GeneratedTrees)
        Console.WriteLine($"// {Path.GetFileName(tree.FilePath)}\n{tree}");
    foreach (Diagnostic diagnostic in reported.Concat(result.GetDiagnostics()).Where(item => item.Severity >= DiagnosticSeverity.Warning))
        Console.WriteLine(diagnostic);
}

[Generator]
class VersionGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterPostInitializationOutput(output =>
            output.AddSource("ShopInfo.g.cs", "static class ShopInfo { public const string Name = \"Tea shop\"; }"));
}
```

```text
// ShopInfo.g.cs
static class ShopInfo { public const string Name = "Tea shop"; }
```

## When to use it and when not

| Situation | Solution |
|---|---|
| monotonous code based on the types of a project | a generator |
| replacing reflection at run time, Native AOT | a generator |
| change an existing method | a code fix or an interceptor |
| code from an external schema that rarely changes | a separate tool, a file in the repository |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the first generator: an attribute, a model, a new file at build time |
| [2. Advanced](advanced.en.md) | data sources, your own diagnostics, project files, collecting over the program |
| [3. Expert](expert.en.md) | failures, edge cases, a review example, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 07-source-generators level 5` |
| 6. Tests | not created yet — `/learn roslyn 07-source-generators level 6` |

## Related materials

- [03 · The semantic model](../03-semantic-model/overview.en.md)
- [05 · Analyzers](../05-analyzers/overview.en.md)
- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [.NET internals: Native AOT and trimming](../../../dotnet-internals/modules/11-native-aot-and-trimming/overview.en.md)
