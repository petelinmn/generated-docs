---
title: "Exercises: 09 · Performance"
lang: en
track: roslyn
kind: module
doc: exercises
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Exercises: 09 · Performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. Fix the cache without changing the model

**Task:** the model of a generator is an `ImmutableArray<string>`. Make a comment in the file not cause a repeated output, and show the reason of the step before and after.

<details>
<summary>Hint</summary>

`WithComparer` takes an `IEqualityComparer<T>`.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

SyntaxTree tree = CSharpSyntaxTree.ParseText("class Cart { int id; int total; }");
var compilation = CSharpCompilation.Create("Shop", [tree]);
Compilation edited = compilation.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText("class Cart { int id; int total; } // a comment"));

foreach (bool comparer in new[] { false, true })
{
    GeneratorDriver driver = CSharpGeneratorDriver.Create([new FieldsGenerator(comparer).AsSourceGenerator()],
        driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
    var steps = driver.RunGenerators(compilation).RunGenerators(edited).GetRunResult().Results.Single().TrackedSteps["Model"];
    Console.WriteLine($"comparer: {comparer,-5} -> {steps.Single().Outputs.Single().Reason}");
}

[Generator]
class FieldsGenerator(bool comparer) : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var fields = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax,
            (match, _) => ((ClassDeclarationSyntax)match.Node).Members.OfType<FieldDeclarationSyntax>().Select(field => field.Declaration.Variables[0].Identifier.Text).ToImmutableArray());
        if (comparer) fields = fields.WithComparer(new ItemsComparer());
        context.RegisterSourceOutput(fields.WithTrackingName("Model"), (output, names) => output.AddSource("Fields.g.cs", $"// {string.Join(", ", names)}"));
    }
}

class ItemsComparer : IEqualityComparer<ImmutableArray<string>>
{
    public bool Equals(ImmutableArray<string> left, ImmutableArray<string> right) => left.SequenceEqual(right);
    public int GetHashCode(ImmutableArray<string> items) => items.Aggregate(17, (hash, item) => unchecked(hash * 31 + item.GetHashCode()));
}
```

```text
comparer: False -> Modified
comparer: True  -> Unchanged
```

If a model has several fields, `EquatableArray<T>` is more convenient: nobody forgets to give the comparison at the next step.

</details>

## 2. Find the reason

**Task:** in a big solution the processor is busy for two seconds after every key. Make an order of search.

<details>
<summary>Hint</summary>

An analyzer or a generator? Your own or someone else's? The cache or a slow pass?

</details>

<details>
<summary>Solution</summary>

1. `ReportAnalyzer` in a build: is there a rule or a generator with a big share.
2. Turn the suspect off (`severity = none` or remove the package) and repeat the typing.
3. A generator: a test of two runs and the reasons of steps; `Modified` after an unrelated edit means fixing the model.
4. The cache is fine but it takes long: look at `predicate`, the number of selected nodes, `NormalizeWhitespace`.
5. An analyzer: the subscription, the order of checks, compilation end actions.
6. Fix the correction with a test.

</details>

## 3. Assess a model

**Task:** which fields to keep: `Name`, `Location`, `ITypeSymbol Type`, `List<string> Properties`, `bool IsPublic`, `SyntaxNode Node`?

<details>
<summary>Hint</summary>

What gets into the created text and how is it compared?

</details>

<details>
<summary>Solution</summary>

- `Name`, `IsPublic`: keep;
- `ITypeSymbol` → a string with the full type name;
- `List<string>` → `EquatableArray<string>`;
- `Location` → into a separate model for diagnostics, as numbers;
- `SyntaxNode`: remove, extract everything needed in `transform`.

</details>
