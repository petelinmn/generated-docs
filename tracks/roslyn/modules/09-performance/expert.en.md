---
title: "09 · Performance: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 09 · Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## Memory: what a model holds

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Runtime.CompilerServices;

Console.WriteLine($"symbol in the model: old compilation is alive = {Alive(type => type)}");
Console.WriteLine($"string in the model: old compilation is alive = {Alive(type => type.Name)}");

static bool Alive(Func<INamedTypeSymbol, object> model)
{
    (object kept, WeakReference old) = Create(model);
    for (int i = 0; i < 3; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
    bool alive = old.IsAlive;
    GC.KeepAlive(kept);
    return alive;
}

[MethodImpl(MethodImplOptions.NoInlining)]
static (object, WeakReference) Create(Func<INamedTypeSymbol, object> model)
{
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("class Cart { }")]);
    return (model(compilation.GetTypeByMetadataName("Cart")!), new WeakReference(compilation));
}
```

```text
symbol in the model: old compilation is alive = True
string in the model: old compilation is alive = False
```

One symbol holds an assembly, it holds a compilation, and that one holds all trees and references. The cache of a generator keeps a model until the next run, which in an editor means constantly. The same is done by a `SyntaxNode` (it holds the tree of a file), a `Location`, a `SemanticModel` and a closure that captured any of them.

## How the cache works

In `Initialize` a generator does not work but builds a graph of steps. Every step has a table of past results with a status. At a new run:

1. The input step compares trees: unchanged files are the same objects.
2. A step all of whose inputs are `Cached` does not run.
3. Otherwise the function is called and the result is compared with the old one: if equal, it is `Unchanged`, and the descendants see "no changes".
4. The output of `AddSource` is kept as text; an unchanged file gives the same syntax tree and is not parsed again.

A driver (`GeneratorDriver`) is immutable: every run returns a new one with updated tables. Forgetting to assign the result means always working without a cache.

In a command-line build there is no cache between runs: the compiler starts from zero. The compilation server (`VBCSCompiler`) keeps assemblies and references loaded, but not the results of steps. So incrementality matters to an editor, and in a build the speed of one pass matters.

## The editor

- Visual Studio can run generators more rarely: on save or on a build (the `Balanced` mode) instead of every edit. The code is temporarily outdated then.
- `RegisterImplementationSourceOutput` says: this file does not affect suggestions, it can be postponed.
- Analyzers run in a separate process; a cancellation through `CancellationToken` happens for every key. A long loop without a check of the token keeps occupying a core.
- Actions for a method body are repeated only for the changed method; actions for a type symbol and for the compilation end are much wider.

## Reference: what to measure where

| Question | Means |
|---|---|
| which rule is slow in a build | `ReportAnalyzer` |
| does the cache work | `TrackedSteps`, `TrackedOutputSteps` |
| how long a generator took | `GetTimingInfo()` of `GeneratorDriver` |
| the time of a rule in a test | `AnalyzerTelemetryInfo.ExecutionTime` |
| what allocates memory | BenchmarkDotNet with `MemoryDiagnoser`, `dotnet-trace` |
| who holds a compilation | `dotnet-gcdump`, paths to the root |

A benchmark of a generator has to measure the **second** run with an edit and not the first: that is the one that happens in an editor.

## Turning off what is superfluous in a build

| Property | Effect |
|---|---|
| `RunAnalyzersDuringBuild=false` | rules only in an editor |
| `RunAnalyzers=false` | nowhere |
| `EnforceCodeStyleInBuild` | includes style rules in a build |
| `severity = none` for all rules of an assembly | the analyzer does not run at all |

The usual scheme: a local build without analyzers, in CI with all of them. ⚠️ These properties do not turn generators off.

## Gotchas

- **A `record struct` with an array field** is no better than a `record`.
- **A bad `GetHashCode`** does not break the cache but slows `Distinct` and dictionaries down.
- **The comparison is more expensive than the work:** a model of a megabyte of text is compared as a whole after every edit.
- **`Collect`** gives an `ImmutableArray`, but the driver compares it element by element itself: it breaks only when you turn it into a type of your own.
- **A static cache of symbols** is a leak for the whole life of an editor.

## Interview questions

<details>
<summary>Why does `ImmutableArray<T>` not suit a model?</summary>

`Equals` compares the reference to the inner array, and it is new every time.

</details>

<details>
<summary>What runs after an edit of an unrelated file?</summary>

`predicate` for this file, `transform` for all selected nodes, a comparison of models. Nothing further.

</details>

<details>
<summary>What is the danger of an `ISymbol` in a model besides comparison?</summary>

It holds the old compilation, that is hundreds of megabytes in a big solution.

</details>

<details>
<summary>How to speed up an analyzer without knowing anything about it?</summary>

Look at the subscription: narrow the kind, put the name check first, move the lookup of types to the compilation start.

</details>

<details>
<summary>Does incrementality help in CI?</summary>

No: every run of the compiler starts with an empty cache.

</details>

<details>
<summary>Why is it better to emit a diagnostic separately from code?</summary>

Its place changes with any shift of lines, and a common step would rewrite the file.

</details>

<details>
<summary>How to learn that the cache is broken if the text tests are green?</summary>

A test of two runs with an unrelated edit and the reasons of steps.

</details>

<details>
<summary>What does `WithComparer` do?</summary>

It sets the comparison of a step result without changing the type of the model.

</details>

<details>
<summary>Why is `GC.KeepAlive` in the experiment with memory?</summary>

So that the collector does not remove the model before the check: otherwise the experiment would show that nobody holds anything.

</details>

<details>
<summary>Can a `Compilation` be kept in a `ConditionalWeakTable`?</summary>

Yes, it is an acceptable way to attach data to a compilation: the entry disappears together with it.

</details>

## Code review checklist

- Every field of a model is compared by content.
- There is no `CompilationProvider` without `Select`.
- The selection is by an attribute; `predicate` checks only the form.
- Diagnostics and code are different outputs.
- There is no `ToDisplayString()` on a hot path of an analyzer.
- Long loops check the `CancellationToken`.
- The cache is fixed by a test.

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)
- [08 · Testing](../08-testing/overview.en.md)

## Sources

- [Incremental generators](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.md)
- [GeneratorDriver.GetTimingInfo](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.generatordriver.gettiminginfo)
- [Code analysis properties](https://learn.microsoft.com/dotnet/core/project-sdk/msbuild-props#code-analysis-properties)
