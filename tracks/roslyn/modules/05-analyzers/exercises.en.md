---
title: "Exercises: 05 · Analyzers"
lang: en
track: roslyn
kind: module
doc: exercises
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Exercises: 05 · Analyzers

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. async void

**Task:** forbid `async void` in methods and local functions.

<details>
<summary>Hint</summary>

Two subscriptions: to the symbol of a method and to the operation of a local function. `IMethodSymbol` has `IsAsync` and `ReturnsVoid`.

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
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

await Check("""
    using System.Threading.Tasks;
    class Order { async void Save() { await Task.Delay(1); } async Task Load() { await Task.Delay(1); } void Run() { async void Local() => await Task.Delay(1); Local(); } }
    """, new AsyncVoidAnalyzer());

static async Task Check(string source, DiagnosticAnalyzer analyzer)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source, path: "Shop.cs")], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    var diagnostics = await compilation.WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync();
    foreach (Diagnostic diagnostic in diagnostics.OrderBy(item => item.Location.SourceSpan.Start))
        Console.WriteLine(diagnostic);
}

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
            if (symbol.Symbol is IMethodSymbol { IsAsync: true, ReturnsVoid: true } method)
                symbol.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name));
        }, SymbolKind.Method);
        context.RegisterOperationAction(operation =>
        {
            var method = ((ILocalFunctionOperation)operation.Operation).Symbol;
            if (method is { IsAsync: true, ReturnsVoid: true })
                operation.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name));
        }, OperationKind.LocalFunction);
    }
}
```

```text
Shop.cs(2,26): warning SHOP010: 'Save' must return Task
Shop.cs(2,125): warning SHOP010: 'Local' must return Task
```

In applications with windows event handlers are legitimately `async void`: skip methods with the parameters `(object, EventArgs)`.

</details>

## 2. Money is decimal

**Task:** warn about properties `…Price` and `…Cost` of type `double` or `float`, including nullable ones.

<details>
<summary>Hint</summary>

`double?` is `Nullable<double>`: the type lies in `TypeArguments[0]`.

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
using Microsoft.CodeAnalysis.Diagnostics;

await Check("""
    class Product { public double Price { get; set; } public decimal Cost { get; set; } public double? OldPrice { get; set; } public double Weight { get; set; } }
    """, new MoneyAnalyzer());

static async Task Check(string source, DiagnosticAnalyzer analyzer)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source, path: "Shop.cs")], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    var diagnostics = await compilation.WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync();
    foreach (Diagnostic diagnostic in diagnostics.OrderBy(item => item.Location.SourceSpan.Start))
        Console.WriteLine(diagnostic);
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class MoneyAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP011", "Money is decimal", "'{0}' looks like money, use decimal", "Design", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(symbol =>
        {
            var property = (IPropertySymbol)symbol.Symbol;
            ITypeSymbol type = property.Type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
                ? nullable.TypeArguments[0] : property.Type;
            if (type.SpecialType is SpecialType.System_Double or SpecialType.System_Single
                && (property.Name.EndsWith("Price") || property.Name.EndsWith("Cost")))
                symbol.ReportDiagnostic(Diagnostic.Create(Rule, property.Locations[0], property.Name));
        }, SymbolKind.Property);
    }
}
```

```text
Shop.cs(1,31): warning SHOP011: 'Price' looks like money, use decimal
Shop.cs(1,100): warning SHOP011: 'OldPrice' looks like money, use decimal
```

</details>

## 3. Introducing a rule

**Task:** an old project has 800 violations of `SHOP002`. Make a plan in which new violations do not appear and the build does not stop.

<details>
<summary>Hint</summary>

`.editorconfig` works for folders; strictness can be raised in parts.

</details>

<details>
<summary>Solution</summary>

1. Turn the rule on as a `suggestion`: the team sees it in the editor.
2. For new folders `error` at once in a separate section of `.editorconfig`.
3. Write a fix and apply it project by project, each in a separate commit checked by tests.
4. Raise to `error` in the cleaned folders.
5. In the end one section for all code; exceptions come with a `Justification`.

</details>

## 4. Layers of the application

**Task:** code in `Shop.Domain` must not mention types from `Shop.Database`. Make it an error.

<details>
<summary>Hint</summary>

Check names (`IdentifierName`): `ContainingSymbol` tells where they stand, the model tells what they point to.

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
using Microsoft.CodeAnalysis.Diagnostics;

await Check("""
    namespace Shop.Domain { class Order { Shop.Database.Connection connection; } class Cart { int count; } }
    namespace Shop.Database { class Connection { Shop.Domain.Cart cart; } }
    """, new LayerAnalyzer());

static async Task Check(string source, DiagnosticAnalyzer analyzer)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source, path: "Shop.cs")], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    var diagnostics = await compilation.WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync();
    foreach (Diagnostic diagnostic in diagnostics.OrderBy(item => item.Location.SourceSpan.Start))
        Console.WriteLine(diagnostic);
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class LayerAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP012", "Layers", "The domain must not use '{0}'", "Architecture", DiagnosticSeverity.Error, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            if (node.ContainingSymbol?.ContainingNamespace.ToDisplayString().StartsWith("Shop.Domain") != true) return;
            if (node.SemanticModel.GetSymbolInfo(node.Node, node.CancellationToken).Symbol is INamedTypeSymbol type
                && type.ContainingNamespace.ToDisplayString().StartsWith("Shop.Database"))
                node.ReportDiagnostic(Diagnostic.Create(Rule, node.Node.GetLocation(), type.ToDisplayString()));
        }, SyntaxKind.IdentifierName);
    }
}
```

```text
Shop.cs(1,53): error SHOP012: The domain must not use 'Shop.Database.Connection'
```

The opposite direction is allowed. The names of the namespaces are worth moving to `.editorconfig`. If the layers are different projects, it is simpler not to add a reference between them.

</details>
