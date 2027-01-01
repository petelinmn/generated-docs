---
title: "08 · Testing: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 08-testing
part: 2
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# 08 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## Checking the cache of a generator

A generator that recreates everything on every edit passes any tests of the text. It can be caught only by checking the steps.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

Console.WriteLine($"syntax node in the model: {Second(new NodeGenerator())}");
Console.WriteLine($"record in the model:      {Second(new RecordGenerator())}");

// Runs the generator twice; a comment is added between the runs.
static string Second(IIncrementalGenerator generator)
{
    SyntaxTree tree = CSharpSyntaxTree.ParseText("class Cart { }");
    var compilation = CSharpCompilation.Create("Shop", [tree]);
    GeneratorDriver driver = CSharpGeneratorDriver.Create([generator.AsSourceGenerator()],
        driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
    driver = driver.RunGenerators(compilation);
    driver = driver.RunGenerators(compilation.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText("// a comment\nclass Cart { }")));
    var steps = driver.GetRunResult().Results.Single().TrackedSteps["Model"];
    return steps.Single().Outputs.Single().Reason.ToString();
}

[Generator]
class NodeGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var types = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => (ClassDeclarationSyntax)match.Node).WithTrackingName("Model");
        context.RegisterSourceOutput(types, (output, type) => output.AddSource($"{type.Identifier.Text}.g.cs", "// text"));
    }
}

[Generator]
class RecordGenerator : IIncrementalGenerator
{
    record Model(string Name);
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var types = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => new Model(((ClassDeclarationSyntax)match.Node).Identifier.Text)).WithTrackingName("Model");
        context.RegisterSourceOutput(types, (output, model) => output.AddSource($"{model.Name}.g.cs", "// text"));
    }
}
```

```text
syntax node in the model: Modified
record in the model:      Unchanged
```

A comment is added between the runs. A node is a new object, and the step is marked `Modified`; the `record` model equals the former one, `Unchanged`, so the file is not created again.

| Value of `IncrementalStepRunReason` | Meaning |
|---|---|
| `New` | the first time |
| `Cached` | the input is the same, the step did not run |
| `Unchanged` | it ran, the result equals the former one |
| `Modified` | the result is different |
| `Removed` | the value no longer exists |

A test needs `trackIncrementalGeneratorSteps: true` and a step name through `WithTrackingName`. The right assertion: after an unrelated edit all steps with your names are `Cached` or `Unchanged`.

## Checking that the created code compiles

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

foreach (string source in new[] { "enum State { New, Paid }", "enum State { New = 1, Created = 1 }" })
{
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source)], [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    CSharpGeneratorDriver.Create(new TextGenerator()).RunGeneratorsAndUpdateCompilation(compilation, out Compilation result, out var reported);
    var errors = reported.Concat(result.GetDiagnostics()).Where(item => item.Severity == DiagnosticSeverity.Error).Select(item => item.Id);
    Console.WriteLine($"{source}: {(errors.Any() ? string.Join(", ", errors) : "compiles")}");
}

[Generator]
class TextGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var models = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is EnumDeclarationSyntax, (match, _) =>
        {
            var type = (EnumDeclarationSyntax)match.Node;
            string name = type.Identifier.Text;
            return (name, arms: string.Concat(type.Members.Select(item => $"{name}.{item.Identifier.Text} => \"{item.Identifier.Text}\", ")));
        });
        context.RegisterSourceOutput(models, (output, model) => output.AddSource($"{model.name}.g.cs",
            $"static class {model.name}Text {{ static string Of({model.name} value) => value switch {{ {model.arms}_ => \"\" }}; }}"));
    }
}
```

```text
enum State { New, Paid }: compiles
enum State { New = 1, Created = 1 }: CS8510
```

A snapshot of the second case would look plausible. `RunGeneratorsAndUpdateCompilation` returns a compilation together with the created files; its errors are what is checked. The fullest check is an ordinary test project to which the generator is connected as an analyzer: it checks the behaviour too.

## Reference: properties of a test

| Property | Purpose |
|---|---|
| `TestCode`, `TestState` | the source files |
| `FixedCode`, `FixedState` | the expected result |
| `BatchFixedCode` | the result of "fix all" if it differs |
| `ExpectedDiagnostics` | detailed expectations |
| `CodeActionIndex`, `CodeActionEquivalenceKey` | which option of the fix to choose |
| `NumberOfIncrementalIterations`, `NumberOfFixAllIterations` | how many passes are allowed |
| `CodeFixTestBehaviors` | turn off separate checks |
| `CompilerDiagnostics` | which compiler messages to take into account; errors by default |
| `ReferenceAssemblies` | the .NET version and packages: `AddPackages` |
| `DisabledDiagnostics` | do not check these ids |
| `TestBehaviors` | for example not to check generated code |

The library additionally runs every sample as "generated" and makes sure that a rule with `GeneratedCodeAnalysisFlags.None` is silent, and also checks suppression through `#pragma`.

## What to check by kinds of extensions

| Extension | Obligatory |
|---|---|
| an analyzer | firing, silence, code with errors, options |
| a fix | comments, `using`, "fix all", a second run changes nothing |
| a generator | text, compilation, cache, wrong data → a diagnostic |

## A check on real code

Before a release a rule is run on a big open project: the package is built, connected through `Directory.Build.props`, and the new warnings are read. We look for `AD0001`, false positives and the time (`ReportAnalyzer`). It is the only way to meet code the author did not think of.

## Gotchas

- **The first run requires the network:** `ReferenceAssemblies` are NuGet packages. In a closed CI they are put into the cache beforehand.
- **Line endings:** texts are compared exactly. Set `*.cs text eol=lf` or one common form in `.gitattributes`.
- **An old Workspaces** comes as a dependency: without an explicit version new syntax in a sample gives parse errors.
- **A test with `{|#0:…|}` without `ExpectedDiagnostics`** expects nothing: it is only the name of a place.
- **Static counters** in generators and parallel tests are incompatible.

## Interview questions

<details>
<summary>Why does a test of a rule fail because of an unknown type in the sample?</summary>

A compile error is a diagnostic that was not expected. A sample has to be complete.

</details>

<details>
<summary>In what is `[|…|]` better than `WithSpan(3, 15, 3, 27)`?</summary>

It does not depend on line numbers and is visible in the code itself.

</details>

<details>
<summary>What does `CSharpCodeFixTest` check besides the text?</summary>

The diagnostics before and after, the edit one by one and "fix all", the compilation of the result.

</details>

<details>
<summary>How to make sure a generator is incremental?</summary>

Two runs with an unrelated edit between them and a check of the reasons in `TrackedSteps`.

</details>

<details>
<summary>How does `Cached` differ from `Unchanged`?</summary>

The step did not run at all, or it ran and gave an equal result. Further along the pipeline both mean "no work is needed".

</details>

<details>
<summary>What is the drawback of snapshots?</summary>

They fix any behaviour, a wrong one too; they are accepted without reading.

</details>

<details>
<summary>How to check the absence of false positives?</summary>

Samples without markup and a run on a big project.

</details>

<details>
<summary>Is xUnit needed?</summary>

No: `DefaultVerifier` suits any runner, a failure is an exception.

</details>

<details>
<summary>How to test two options of a fix?</summary>

Two tests with a different `CodeActionEquivalenceKey`.

</details>

<details>
<summary>How to check a rule for an old .NET version?</summary>

Change `ReferenceAssemblies`, for example to `NetStandard.NetStandard20`: a type may be missing, and the rule must not fail.

</details>

## Code review checklist

- There are samples where the rule is silent, "similar" ones included.
- One idea, one test; the name describes the case.
- The fix is checked with comments and "fix all".
- The created code compiles in a test.
- The cache of the generator is checked by named steps.
- A change of a snapshot is explained in the PR.

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)

## Sources

- [Microsoft.CodeAnalysis.Testing](https://github.com/dotnet/roslyn/blob/main/src/RoslynSdk/Microsoft.CodeAnalysis.Testing/README.md)
- [IncrementalStepRunReason](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.incrementalsteprunreason)
- [GeneratorDriverOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.generatordriveroptions)
