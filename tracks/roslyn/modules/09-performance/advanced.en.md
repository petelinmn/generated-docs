---
title: "09 · Performance: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 09 · Performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~45 min

## An array compared by elements

```csharp
using System.Collections;
using System.Collections.Immutable;

var first = new Model("Cart", new(["Id", "Total"]));
var second = new Model("Cart", new(["Id", "Total"]));
Console.WriteLine(first == second);
Console.WriteLine(first.GetHashCode() == second.GetHashCode());
Console.WriteLine(first == new Model("Cart", new(["Id"])));
Console.WriteLine(default(EquatableArray<string>) == new EquatableArray<string>([]));

record Model(string Name, EquatableArray<string> Properties);

readonly record struct EquatableArray<T>(ImmutableArray<T> Items) : IEnumerable<T> where T : IEquatable<T>
{
    private ReadOnlySpan<T> Span => Items.IsDefault ? [] : Items.AsSpan();
    public bool Equals(EquatableArray<T> other) => Span.SequenceEqual(other.Span);
    public override int GetHashCode()
    {
        int hash = 17;
        foreach (T item in Span) hash = unchecked(hash * 31 + (item?.GetHashCode() ?? 0));
        return hash;
    }
    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)(Items.IsDefault ? [] : Items)).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
```

```text
True
True
False
True
```

- `Equals` compares elements, so a model is recognised.
- `GetHashCode` has to agree: equal values give equal numbers.
- The `default` of `ImmutableArray<T>` does not equal an empty one and fails on access; the `Span` property hides that.
- Elements have to be compared by content too: `EquatableArray<Property>` where `Property` is a `record`.

In a generator project for `netstandard2.0` a part of the API is missing: a loop over `Items` is written instead of spans.

## The price of selection

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var trees = Enumerable.Range(0, 200).Select(n => CSharpSyntaxTree.ParseText(n % 20 == 0 ? $"[Map] class Type{n} {{ }}" : $"class Type{n} {{ }}")).ToList();
trees.Add(CSharpSyntaxTree.ParseText("class MapAttribute : System.Attribute { }"));
var compilation = CSharpCompilation.Create("Shop", trees, [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)]);

Count("any class        ", node => node is ClassDeclarationSyntax, byAttribute: false);
Count("class with a list", node => node is ClassDeclarationSyntax { AttributeLists.Count: > 0 }, byAttribute: false);
Count("by the attribute ", node => true, byAttribute: true);

void Count(string title, Func<SyntaxNode, bool> filter, bool byAttribute)
{
    int checks = 0, transforms = 0;
    bool Predicate(SyntaxNode node) { checks++; return filter(node); }
    string Transform(SyntaxNode node) { transforms++; return ((ClassDeclarationSyntax)node).Identifier.Text; }

    var generator = new Selecting(context => byAttribute
        ? context.SyntaxProvider.ForAttributeWithMetadataName("MapAttribute", (node, _) => Predicate(node), (match, _) => Transform(match.TargetNode))
        : context.SyntaxProvider.CreateSyntaxProvider((node, _) => Predicate(node), (match, _) => Transform(match.Node)));
    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator).RunGenerators(compilation);
    string first = $"{checks,4} + {transforms,3}";
    checks = transforms = 0;
    driver.RunGenerators(compilation.ReplaceSyntaxTree(trees[1], CSharpSyntaxTree.ParseText("class Type1 { int id; }")));
    Console.WriteLine($"{title}  first run: {first}   after an edit: {checks,2} + {transforms,3}");
}

[Generator]
class Selecting(Func<IncrementalGeneratorInitializationContext, IncrementalValuesProvider<string>> select) : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(select(context), (output, name) => output.AddSource($"{name}.g.cs", "// text"));
}
```

```text
any class          first run:  437 + 201   after an edit:  6 + 201
class with a list  first run:  437 +  10   after an edit:  6 +  10
by the attribute   first run:   10 +  10   after an edit:  0 +  10
```

A line shows the calls of `predicate` and `transform`. Conclusions:

- `predicate` is repeated only for the changed file. It is called for **every** node, so only checks of kind and form are acceptable in it.
- `transform` is repeated for **all** selected nodes: the meaning of a node might have changed because of another file. So the selection has to be strict.
- `ForAttributeWithMetadataName` looks through a file itself and drops files without the attribute by its short name; your code is called only for the marked types.

## A fast analyzer

Both rules find `Math.Max`. The first asks about the meaning of every name and builds a string, the second is subscribed to calls, compares the name first and then the symbol.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
string body = string.Concat(Enumerable.Repeat("total += System.Math.Max(total, 1); ", 50));
var trees = Enumerable.Range(0, 300).Select(n => CSharpSyntaxTree.ParseText($"class Type{n} {{ int Run() {{ int total = 0; {body} return total; }} }}"));
var compilation = CSharpCompilation.Create("Shop", trees, references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

DiagnosticAnalyzer[] analyzers = [new SlowAnalyzer(), new FastAnalyzer()];
var options = new CompilationWithAnalyzersOptions(new AnalyzerOptions([]), onAnalyzerException: null, concurrentAnalysis: false, logAnalyzerExecutionTime: true);
AnalysisResult result = await compilation.WithAnalyzers([.. analyzers], options).GetAnalysisResultAsync(default);

var time = analyzers.ToDictionary(item => item, item => result.AnalyzerTelemetryInfo[item].ExecutionTime);
foreach (var analyzer in analyzers)
    Console.WriteLine($"{analyzer.GetType().Name}: {result.GetAllDiagnostics(analyzer).Length} diagnostics");
Console.WriteLine($"the slow one takes at least 3 times longer: {time[analyzers[0]] > 3 * time[analyzers[1]]}");

abstract class MaxAnalyzer(string id) : DiagnosticAnalyzer
{
    protected DiagnosticDescriptor Rule { get; } = new(id, "Max", "Math.Max is called", "Demo", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class SlowAnalyzer() : MaxAnalyzer("SHOP030")
{
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            ISymbol? symbol = node.SemanticModel.GetSymbolInfo(node.Node).Symbol;
            if (node.Node is InvocationExpressionSyntax && symbol is not null && symbol.ToDisplayString().StartsWith("System.Math.Max"))
                node.ReportDiagnostic(Diagnostic.Create(Rule, node.Node.GetLocation()));
        }, SyntaxKind.InvocationExpression, SyntaxKind.IdentifierName, SyntaxKind.SimpleMemberAccessExpression);
    }
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class FastAnalyzer() : MaxAnalyzer("SHOP031")
{
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            INamedTypeSymbol? math = start.Compilation.GetTypeByMetadataName("System.Math");
            start.RegisterOperationAction(operation =>
            {
                IMethodSymbol method = ((Microsoft.CodeAnalysis.Operations.IInvocationOperation)operation.Operation).TargetMethod;
                if (method.Name == "Max" && SymbolEqualityComparer.Default.Equals(method.ContainingType, math))
                    operation.ReportDiagnostic(Diagnostic.Create(Rule, operation.Operation.Syntax.GetLocation()));
            }, OperationKind.Invocation);
        });
    }
}
```

```text
SlowAnalyzer: 15000 diagnostics
FastAnalyzer: 15000 diagnostics
the slow one takes at least 3 times longer: True
```

Techniques in descending order of benefit:

1. A narrow subscription: the needed kind of an operation or a node.
2. Cheap things first: the name, the number of arguments, then the symbol.
3. Types are looked up once in `RegisterCompilationStartAction`; no type means no subscription at all.
4. Symbols are compared through `SymbolEqualityComparer`, without `ToDisplayString()`.
5. No LINQ and no superfluous objects on a hot path.

`logAnalyzerExecutionTime` is convenient in a comparing test, but a ratio has to be compared and not milliseconds.

## Order in a pipeline

- A `Select` that reduces data is placed as early as possible: a comparison after every step can stop the work.
- `Combine` with `CompilationProvider` cancels the cache: the pair is always new. Extract what is needed first: `CompilationProvider.Select((c, _) => c.AssemblyName)`.
- Options: `AnalyzerConfigOptionsProvider.Select(...)` down to one value and only then `Combine`.
- Emit diagnostics and code as two separate outputs: a shifted line changes the place of a diagnostic but not the code.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a `List<T>`, an array, an `ImmutableArray<T>` in a model | the cache does not work | `EquatableArray<T>` |
| a `Location` in a model | changes because of an empty line above | a separate output for diagnostics |
| `NormalizeWhitespace()` | slow on big files | ready text with indents |
| semantics in `predicate` | unavailable, people work around it with a closure | form only |
| `Combine(CompilationProvider)` | everything again | `Select` first |

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)
- [08 · Testing](../08-testing/overview.en.md)

## Sources

- [Incremental generators cookbook](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md)
- [CompilationWithAnalyzersOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnostics.compilationwithanalyzersoptions)
- [AnalyzerTelemetryInfo](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnostics.telemetry.analyzertelemetryinfo)
