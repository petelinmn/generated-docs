---
title: "Exercises: 08 · Testing"
lang: en
track: roslyn
kind: module
doc: exercises
slug: 08-testing
part: 2
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. Tests for async void

**Task:** write four samples for the rule "`async void` is forbidden": a violation, `async Task`, an ordinary `void` and an event handler, which is allowed. Improve the rule so that all of them pass.

<details>
<summary>Hint</summary>

An event handler is recognised by two parameters: `object` and `EventArgs`.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Analyzer.Testing@1.1.4
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:package System.Security.Cryptography.Pkcs@11.*
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

string[] sources =
[
    "using System.Threading.Tasks; class Order { async void [|Save|]() { await Task.Delay(1); } }",
    "using System.Threading.Tasks; class Order { async Task Save() { await Task.Delay(1); } }",
    "class Order { void Save() { } }",
    "using System; using System.Threading.Tasks; class Page { async void Click(object sender, EventArgs e) { await Task.Delay(1); } }",
];
foreach (string source in sources)
    await new CSharpAnalyzerTest<AsyncVoidAnalyzer, DefaultVerifier> { TestCode = source }.RunAsync();
Console.WriteLine($"passed: {sources.Length}");

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class AsyncVoidAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP010", "async void", "'{0}' must return Task", "Reliability", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(symbol =>
        {
            if (symbol.Symbol is IMethodSymbol { IsAsync: true, ReturnsVoid: true } method && !IsEventHandler(method))
                symbol.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name));
        }, SymbolKind.Method);
    }
    static bool IsEventHandler(IMethodSymbol method) =>
        method.Parameters is [{ Type.SpecialType: SpecialType.System_Object }, { Type.Name: "EventArgs" }];
}
```

```text
passed: 4
```

The type is checked by the name `EventArgs`; descendants such as `MouseEventArgs` do not pass this way. The next sample for a test is exactly such a one.

</details>

## 2. Incrementality

**Task:** check a generator with three edits: in an unrelated file, inside the marked class and with a renaming of the class. For each print the reasons of the model step and of the file output.

<details>
<summary>Hint</summary>

Besides `TrackedSteps` there is `TrackedOutputSteps`.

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

SyntaxTree cart = CSharpSyntaxTree.ParseText("[Named] class Cart { }"), order = CSharpSyntaxTree.ParseText("class Order { int id; }");
var compilation = CSharpCompilation.Create("Shop", [cart, order, CSharpSyntaxTree.ParseText("class NamedAttribute : System.Attribute { }")],
    [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)]);

GeneratorDriver driver = CSharpGeneratorDriver.Create([new NamedGenerator().AsSourceGenerator()],
    driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true)).RunGenerators(compilation);
Report("another file", compilation.ReplaceSyntaxTree(order, CSharpSyntaxTree.ParseText("class Order { int id, count; }")));
Report("new method  ", compilation.ReplaceSyntaxTree(cart, CSharpSyntaxTree.ParseText("[Named] class Cart { void Add() { } }")));
Report("new name    ", compilation.ReplaceSyntaxTree(cart, CSharpSyntaxTree.ParseText("[Named] class Basket { }")));

void Report(string edit, Compilation changed)
{
    GeneratorRunResult result = driver.RunGenerators(changed).GetRunResult().Results.Single();
    var model = result.TrackedSteps["Model"].SelectMany(step => step.Outputs).Select(output => output.Reason);
    var file = result.TrackedOutputSteps.SelectMany(pair => pair.Value).SelectMany(step => step.Outputs).Select(output => output.Reason);
    Console.WriteLine($"{edit}  model: {string.Join(", ", model)}  file: {string.Join(", ", file)}");
}

[Generator]
class NamedGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var names = context.SyntaxProvider.ForAttributeWithMetadataName("NamedAttribute", (_, _) => true, (match, _) => match.TargetSymbol.Name).WithTrackingName("Model");
        context.RegisterSourceOutput(names, (output, name) => output.AddSource($"{name}.g.cs", $"// {name}"));
    }
}
```

```text
another file  model: Unchanged  file: Cached
new method    model: Unchanged  file: Cached
new name      model: Modified  file: Modified
```

The first two edits do not create the file again, the third does. These are the assertions of the test.

</details>

## 3. A plan of checks

**Task:** a colleague brings a generator of type mapping with three snapshots. Which tests should be asked for?

<details>
<summary>Hint</summary>

Compilation, behaviour, cache, bad data, unusual types.

</details>

<details>
<summary>Solution</summary>

- a compilation of the result for every snapshot;
- a project where the mapping is called and the values are checked;
- an unrelated edit: the steps are `Cached` or `Unchanged`;
- no such property → a diagnostic at the right place;
- a nested and a generic type, the global namespace, the name `@class`;
- two types with the same name in different namespaces;
- a nullable type.

</details>
