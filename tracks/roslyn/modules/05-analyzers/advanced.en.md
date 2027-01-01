---
title: "05 · Analyzers: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 05 · Analyzers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~1 h

## Experiments in one file

Creating two projects for a trial is long. A rule can be run right from a program: `WithAnalyzers` adds it to a compilation. In the examples below the `Check` method does that. The line `#:property RunAnalyzers=false` turns off the check of the example itself: it deliberately breaks the rules for real analyzers.

## What to subscribe to

| Method | It is called | What for |
|---|---|---|
| `RegisterSyntaxNodeAction` | for every node of a kind | form: an empty `catch` |
| `RegisterSyntaxTreeAction` | for a file, without types | line length, a header |
| `RegisterSymbolAction` | for a type, a method, a property | names, signatures |
| `RegisterOperationAction` | for an operation | calls, assignments, conversions |
| `RegisterOperationBlockAction` | for a method body | rules about a method as a whole |
| `RegisterSemanticModelAction` | for a file with types | a traversal of the whole file |
| `RegisterCompilationStartAction` | at the start | find types, set up the state |
| `RegisterCompilationEndAction` | at the end | conclusions over the whole program |

The narrower the subscription, the cheaper the rule: the compiler itself selects the needed places.

## Options of a rule

Every team has its own limit for the number of parameters. It is read from `.editorconfig`.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

string source = "class Cart { void Add(int id, int count, string coupon) { } void Clear() { } }";
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SyntaxTree tree = CSharpSyntaxTree.ParseText(source, path: "/shop/Cart.cs");
var compilation = CSharpCompilation.Create("Shop", [tree], references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

foreach (string config in new[] { "", "shop.max_parameters = 2" })
{
    var file = AnalyzerConfig.Parse($"root = true\n[*.cs]\n{config}\n", "/shop/.editorconfig");
    var options = new AnalyzerOptions([], new ConfigProvider(AnalyzerConfigSet.Create(new[] { file })));
    var found = await compilation.WithAnalyzers([new ParameterCountAnalyzer()], options).GetAnalyzerDiagnosticsAsync();
    Console.WriteLine($"[{config}] {string.Join("; ", found.Select(item => item.GetMessage()))}");
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class ParameterCountAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP003", "Too many parameters", "'{0}' has {1} parameters, the limit is {2}", "Design", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(Check, SymbolKind.Method);
    }

    static void Check(SymbolAnalysisContext context)
    {
        var method = (IMethodSymbol)context.Symbol;
        SyntaxTree? tree = method.Locations[0].SourceTree;
        if (tree is null || method.MethodKind != MethodKind.Ordinary) return;
        AnalyzerConfigOptions options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(tree);
        int limit = options.TryGetValue("shop.max_parameters", out string? text) && int.TryParse(text, out int value) ? value : 4;
        if (method.Parameters.Length > limit)
            context.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name, method.Parameters.Length, limit));
    }
}

// The compiler does this itself; only the experiment needs it.
class ConfigProvider(AnalyzerConfigSet set) : AnalyzerConfigOptionsProvider
{
    public override AnalyzerConfigOptions GlobalOptions => new Options(ImmutableDictionary<string, string>.Empty);
    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => new Options(set.GetOptionsForSourcePath(tree.FilePath).AnalyzerOptions);
    public override AnalyzerConfigOptions GetOptions(AdditionalText file) => GlobalOptions;
    class Options(ImmutableDictionary<string, string> values) : AnalyzerConfigOptions
    {
        public override bool TryGetValue(string key, out string value) => values.TryGetValue(key, out value!);
    }
}
```

```text
[]
[shop.max_parameters = 2] 'Add' has 3 parameters, the limit is 2
```

- `GetOptions(tree)` returns the options for this file: in tests the limit can be raised with a separate section.
- A wrong value must not bring the rule down: there is a default.
- The key starts with the name of the set so as not to clash with another.
- The `ConfigProvider` class is needed only by the experiment; in a build the compiler does the same.

Options of a project are read from `GlobalOptions` with the key `build_property.PropertyName`; the property is listed in `CompilerVisibleProperty`.

## A conclusion over the whole program

"Nobody inherits from this class" cannot be decided by seeing one file. The state is collected during the compilation, and the conclusion is drawn at the end.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Concurrent;

await Check("""
    class Order { }
    class Gift : Order { }
    class Cart { }
    sealed class Clock { }
    """, new SealedAnalyzer());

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
class SealedAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP004", "Class can be sealed", "Nobody inherits '{0}'", "Design",
        DiagnosticSeverity.Info, true, customTags: WellKnownDiagnosticTags.CompilationEnd);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            var open = new ConcurrentBag<INamedTypeSymbol>();
            var bases = new ConcurrentDictionary<ISymbol, bool>(SymbolEqualityComparer.Default);
            start.RegisterSymbolAction(symbol =>
            {
                var type = (INamedTypeSymbol)symbol.Symbol;
                if (type is { TypeKind: TypeKind.Class, IsSealed: false, IsAbstract: false, IsStatic: false }) open.Add(type);
                if (type.BaseType is { } parent) bases[parent.OriginalDefinition] = true;
            }, SymbolKind.NamedType);
            start.RegisterCompilationEndAction(end =>
            {
                foreach (INamedTypeSymbol type in open)
                    if (!bases.ContainsKey(type))
                        end.ReportDiagnostic(Diagnostic.Create(Rule, type.Locations[0], type.Name));
            });
        });
    }
}
```

```text
Shop.cs(2,7): info SHOP004: Nobody inherits 'Gift'
Shop.cs(3,7): info SHOP004: Nobody inherits 'Cart'
```

- The storages are created **inside** `RegisterCompilationStartAction`: every compilation has its own. A field of the class would mix neighbouring projects.
- Rules are called in parallel, so the collections are thread-safe.
- The `CompilationEnd` tag tells the editor that the diagnostic is expensive. It is shown in a full check and not during typing.
- A class may be inherited by another assembly. Such a rule must not touch the public classes of a library.

## Suppression

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

await Check("""
    class Order
    {
        void A() { try { } catch { } }
    #pragma warning disable SHOP001 // the cache is optional
        void B() { try { } catch { } }
    #pragma warning restore SHOP001
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "SHOP001", Justification = "best effort")]
        void C() { try { } catch { } }
    }
    """, new EmptyCatchAnalyzer());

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
class EmptyCatchAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP001", "Empty catch", "The error is swallowed", "Reliability", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            if (node.Node is CatchClauseSyntax { Block.Statements.Count: 0 } clause)
                node.ReportDiagnostic(Diagnostic.Create(Rule, clause.CatchKeyword.GetLocation()));
        }, SyntaxKind.CatchClause);
    }
}
```

```text
Shop.cs(3,24): warning SHOP001: The error is swallowed
```

| Way | Scope |
|---|---|
| `#pragma warning disable` | a section of a file |
| `[SuppressMessage]` with `Justification` | a member or a type |
| `.editorconfig`: `severity = none` | files by a mask |
| `<NoWarn>` | a project |
| `DiagnosticSuppressor` | in code: suppress someone else's rule by a condition |

Demand a reason next to a suppression. Needless `#pragma`s are found by the rule `IDE0079`.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| state in a field | data of another compilation, a race | `RegisterCompilationStartAction` |
| a subscription to a file and a full traversal | slows the editor down | a narrow subscription |
| `GetTypeByMetadataName` for every node | slow | once at the start |
| reading files, the network | forbidden, unpredictable | `AdditionalFiles` |
| a warning for generated code | nobody will fix it | `GeneratedCodeAnalysisFlags.None` |

## Related materials

- [03 · The semantic model](../03-semantic-model/overview.en.md)
- [C#: modern C#](../../../csharp/modules/11-modern-csharp/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Analyzer actions semantics](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Analyzer%20Actions%20Semantics.md)
- [Suppress code analysis warnings](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/suppress-warnings)
- [AnalyzerConfigOptionsProvider](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnostics.analyzerconfigoptionsprovider)
