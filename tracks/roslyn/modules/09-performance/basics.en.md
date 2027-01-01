---
title: "09 · Performance: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 09 · Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [generators](../07-source-generators/overview.en.md), [testing](../08-testing/overview.en.md) · **Time:** ~45 min

## What this module is about

The [generator](../07-source-generators/overview.en.md) of the shop is right, the [tests](../08-testing/overview.en.md) are green. The project has three hundred types with the attribute, and the editor freezes while code is being typed. Nothing is broken: the same work is simply done again for every key. The module shows how to see this and fix it.

After the module the reader can:

- measure how much time every extension takes;
- explain why a generator repeats work;
- build a model that the cache recognises.

## Model: a till and a receipt

A customer hands over a basket. The cashier compares it with the last receipt: if the goods are the same, there is a receipt already and nothing has to be rung up again. But if the basket itself is compared instead of the goods ("is it another basket?"), the answer is always "another", and the receipt is printed again. The cashier generator compares models. Nodes, symbols and arrays are "baskets": new after every edit although the contents are the same.

```mermaid
flowchart LR
  K["a key is pressed"] --> P["predicate: the changed file"]
  P --> T["transform: all selected types"]
  T --> E{"does the model equal the former one?"}
  E -->|yes| S["stop, the file is the same"]
  E -->|no| O["write the file, compile"]
```

## How much work for twenty keys

Three generators do the same: they write a file for each of 300 marked classes. Only what is passed along the pipeline differs. Then twenty keys are "pressed" in one method.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

foreach (IIncrementalGenerator generator in new IIncrementalGenerator[] { new WholeProgram(), new Nodes(), new Models() })
{
    var trees = Enumerable.Range(0, 300).Select(n => CSharpSyntaxTree.ParseText($"[Map] partial class Type{n} {{ int id; }}")).ToList();
    trees.Add(CSharpSyntaxTree.ParseText("class MapAttribute : System.Attribute { }"));
    var compilation = CSharpCompilation.Create("Shop", trees, [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)]);
    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator).RunGenerators(compilation);

    Work.Files = 0;
    SyntaxTree edited = trees[0];
    for (int key = 0; key < 20; key++) // twenty keystrokes inside one method
    {
        SyntaxTree next = CSharpSyntaxTree.ParseText($"[Map] partial class Type0 {{ int id; void Add() {{ {new string(';', key)} }} }}");
        compilation = compilation.ReplaceSyntaxTree(edited, next);
        edited = next;
        driver = driver.RunGenerators(compilation);
    }
    Console.WriteLine($"{generator.GetType().Name,-12} files written for 20 keystrokes: {Work.Files}");
}

static class Work
{
    public static int Files;
    public static void Write(SourceProductionContext output, string name)
    {
        Files++;
        output.AddSource($"{name}.g.cs", $"partial class {name} {{ public const string TypeName = \"{name}\"; }}");
    }
}

[Generator]
class WholeProgram : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(context.CompilationProvider, (output, compilation) =>
        {
            foreach (var type in compilation.Assembly.GlobalNamespace.GetTypeMembers().Where(item => item.GetAttributes().Any()))
                Work.Write(output, type.Name);
        });
}

[Generator]
class Nodes : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(context.SyntaxProvider.ForAttributeWithMetadataName("MapAttribute", (_, _) => true, (match, _) => (ClassDeclarationSyntax)match.TargetNode),
            (output, node) => Work.Write(output, node.Identifier.Text));
}

[Generator]
class Models : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(context.SyntaxProvider.ForAttributeWithMetadataName("MapAttribute", (_, _) => true, (match, _) => match.TargetSymbol.Name), Work.Write);
}
```

```text
WholeProgram files written for 20 keystrokes: 6000
Nodes        files written for 20 keystrokes: 20
Models       files written for 20 keystrokes: 0
```

- **`WholeProgram`** is subscribed to the whole compilation. It always changes, so 300 files are written 20 times.
- **`Nodes`** passes a node. The nodes of 299 classes are the same, and the edited one has a new node: 20 superfluous files. If the edit were in a shared file, all types in it would suffer.
- **`Models`** passes a name. The name has not changed, so there is no work.

Every written file also has to be parsed and compiled, so the real price is higher than the number in the output.

## Why an array breaks a model

In the example from the overview two `record` values with the same lists are not equal. A `record` compares fields through their `Equals`, and that of `ImmutableArray<T>` answers the question "is it the same array in memory?".

Simple ways out:

- put the names into one string, as in [module 07](../07-source-generators/overview.en.md);
- take a wrapper that compares elements, it is in [the advanced theory](advanced.en.md).

## Measure a build

The setting in a project:

`Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <AnalysisLevel>latest-all</AnalysisLevel>
    <ReportAnalyzer>true</ReportAnalyzer>
  </PropertyGroup>
</Project>
```

`Order.cs`:

```csharp
public class Order { public int Id { get; set; } }
```

```bash
dotnet build -v:detailed
```

```text
Total analyzer execution time: N seconds.
Time (s)    %   Analyzer
N   62   Microsoft.CodeAnalysis.NetAnalyzers, Version=N.N, Culture=neutral, PublicKeyToken=31bf3856ad364e35
N   17      Microsoft.CodeQuality.Analyzers.ApiDesignGuidelines.TypeNamesShouldNotMatchNamespacesAnalyzer (CA1724)
N    3      Microsoft.NetCore.Analyzers.Runtime.SpecifyIFormatProviderAnalyzer (CA1305)
```

The time values are replaced with `N`: every machine has its own. The second column is the share in percent, separate rules are below. The same report has a section about generators. If your rule takes the top line, that is where to start.

In Visual Studio the same is shown by the "Running services" window and the message "an extension is slowing things down".

## When to use

**Fits:** an extension works for other people in an editor: a package, team rules, a generator in a big solution.

**Does not fit, better take something else:**

- code that is run once a month → clarity matters more;
- the build is slow for another reason → `dotnet build -bl` and viewing the log in MSBuild Structured Log Viewer.

| | `ReportAnalyzer` | A test of steps | A profiler | The `-bl` log |
|---|---|---|---|---|
| Shows | time by rules | repeated work | lines of code | all stages of a build |
| Suits CI | yes | yes | no | yes |
| Sees an editor | no | indirectly | yes | no |

## Try it yourself

<details>
<summary>Add a field to `Type0` instead of semicolons. How many files does `Models` write?</summary>

Zero: the model is only the class name.

</details>

<details>
<summary>Pass `(name, number of fields)` along the pipeline and add fields. How many now?</summary>

One file for every new field: the model has really changed. Put into a model only what gets into the text.

</details>

<details>
<summary>Replace `match.TargetSymbol.Name` with `match.TargetSymbol`. What happens to the number?</summary>

There will be many writes: after an edit the symbols of the new compilation do not equal the former ones.

</details>

## Common mistakes

- ❌ Optimising by eye → ✅ a report, then an edit, then a report again.
- ❌ "It is a `record`, it compares" → ✅ check the type of every field.
- ❌ `Collect()` right after selection → ✅ one file per type, a common file only from names.

## Summary

- In an editor an extension runs after every edit.
- The cache works if a model equals the former one by content.
- A node, a symbol or an array in a model means repeated work.
- `ReportAnalyzer` shows where to start.

**Next:** it is time to give a fast and tested rule to the team: [module 10](../10-packaging/overview.en.md).

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)
- [08 · Testing](../08-testing/overview.en.md)

## Sources

- [Incremental generators: caching](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.md#caching)
- [Incremental generators cookbook: pipeline model design](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md#pipeline-model-design)
- [Report Analyzer Format](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Report%20Analyzer%20Format.md)
