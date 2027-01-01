---
title: "05 · Analyzers: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 05 · Analyzers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~1 h

## When an analyzer fails

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

await Check("class Order { int Total() => 5; }", new LongMethodAnalyzer());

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
class LongMethodAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP005", "Long method", "Too long", "Design", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            if (((MethodDeclarationSyntax)node.Node).Body!.Statements.Count > 30)
                node.ReportDiagnostic(Diagnostic.Create(Rule, node.Node.GetLocation()));
        }, SyntaxKind.MethodDeclaration);
    }
}
```

```text
warning AD0001: Analyzer 'LongMethodAnalyzer' threw an exception of type 'System.NullReferenceException' with message 'Object reference not set to an instance of an object.'.
Exception occurred with following context:
Compilation: Shop
SyntaxTree: Shop.cs
SyntaxNode: int Total() => 5; [MethodDeclarationSyntax]@[14..31) (0,14)-(0,31)

System.NullReferenceException: Object reference not set to an instance of an object.
   at LongMethodAnalyzer.<>c.<Initialize>b__3_0(SyntaxNodeAnalysisContext node) in app.cs:line 33
   at Microsoft.CodeAnalysis.Diagnostics.AnalyzerExecutor.<>c__55`1.<ExecuteSyntaxNodeAction>b__55_0(ValueTuple`2 data)
   at Microsoft.CodeAnalysis.Diagnostics.AnalyzerExecutor.ExecuteAndCatchIfThrows_NoLock[TArg](DiagnosticAnalyzer analyzer, Action`1 analyze, TArg argument, Nullable`1 info, CancellationToken cancellationToken)
-----

Suppress the following diagnostics to disable this analyzer: SHOP005
```

An exception does not break the build: the compiler catches it, reports `AD0001` and no longer calls this rule in the compilation. The danger is in the silence: the `AD0001` warning is not read while the rule does not work. In CI it is made an error: `dotnet_diagnostic.AD0001.severity = error`.

The reason here is a method with an arrow: `Body` is `null`.

## Execution

- An analyzer is created once per compiler process and serves many compilations. That is why fields have to be immutable.
- The order of calls is not defined. One thing is guaranteed: the compilation end action comes after all others.
- `context.CancellationToken` fires constantly in an editor: the user went on typing. Pass it further.
- A partial check works in an editor: open files only. Rules with `CompilationEnd` wait for a full one.
- Files must not be read directly: the build loses reproducibility and its cache. The needed data is passed as `AdditionalFiles`.

## A review example

A PR adds the rule `SHOP006`: use `Any()` instead of comparing `Count()` with zero. Remarks on the class `BadAnyAnalyzer` below:

1. **Important.** `node.Node.ToString().Contains(…)`: text instead of meaning. The notation `0 == items.Count()` is missed, and our own method `Basket.Count()` is falsely accused.
2. **Important.** The field `model` is changed from several threads and holds the compilation in memory. Besides, it is not used.
3. **Important.** The subscription is to `==` only: the comparison `> 0` is not found.
4. **Minor.** The message "Use Any()" does not explain the reason.

The correction and the output of both variants:

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

const string Source = """
    using System.Collections.Generic;
    using System.Linq;
    class Cart
    {
        bool A(List<int> items) => items.Count() == 0;
        bool B(List<int> items) => 0 == items.Count();
        bool C(Basket basket) => basket.Count() == 0;
        bool D(IEnumerable<int> items) => items.Count() > 0;
    }
    class Basket { public int Count() => 0; }
    """;
Console.WriteLine("--- before");
await Check(Source, new BadAnyAnalyzer());
Console.WriteLine("--- after");
await Check(Source, new AnyAnalyzer());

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
class BadAnyAnalyzer : DiagnosticAnalyzer
{
    private SemanticModel? model;
    static readonly DiagnosticDescriptor Rule = new("SHOP006", "Use Any", "Use Any()", "Performance", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            model = node.SemanticModel;
            if (node.Node.ToString().Contains(".Count() == 0"))
                node.ReportDiagnostic(Diagnostic.Create(Rule, node.Node.GetLocation()));
        }, SyntaxKind.EqualsExpression);
    }
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class AnyAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP006", "Use Any", "Use Any() instead of comparing Count() with zero", "Performance", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            if (start.Compilation.GetTypeByMetadataName("System.Linq.Enumerable") is not { } enumerable) return;
            start.RegisterOperationAction(operation =>
            {
                var binary = (IBinaryOperation)operation.Operation;
                if (binary.OperatorKind is not (BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.GreaterThan)) return;
                if (IsCount(binary.LeftOperand) && IsZero(binary.RightOperand) || IsZero(binary.LeftOperand) && IsCount(binary.RightOperand))
                    operation.ReportDiagnostic(Diagnostic.Create(Rule, binary.Syntax.GetLocation()));
            }, OperationKind.Binary);

            bool IsCount(IOperation operand) =>
                operand is IInvocationOperation { TargetMethod: { Name: "Count" } method }
                && SymbolEqualityComparer.Default.Equals(method.ContainingType, enumerable);
            static bool IsZero(IOperation operand) => operand.ConstantValue is { HasValue: true, Value: 0 };
        });
    }
}
```

```text
--- before
Shop.cs(5,32): warning SHOP006: Use Any()
Shop.cs(7,30): warning SHOP006: Use Any()
--- after
Shop.cs(5,32): warning SHOP006: Use Any() instead of comparing Count() with zero
Shop.cs(6,32): warning SHOP006: Use Any() instead of comparing Count() with zero
Shop.cs(8,39): warning SHOP006: Use Any() instead of comparing Count() with zero
```

The corrected rule has three right places and no false one. For `List<int>` `items.Count == 0` without LINQ is even better: the built-in `CA1860` advises that.

## Reference: `DiagnosticDescriptor`

| Field | Purpose |
|---|---|
| `id` | the id: letters and digits with the prefix of the set |
| `title` | a short name for lists |
| `messageFormat` | a text with `{0}`; one sentence without a full stop at the end |
| `category` | a group: `Design`, `Performance`, `Reliability` |
| `defaultSeverity` | the severity without configuration |
| `isEnabledByDefault` | whether it is on at once |
| `description` | details |
| `helpLinkUri` | the page of the rule |
| `customTags` | `Unnecessary` is pale text, `CompilationEnd`, `NotConfigurable` |

`Diagnostic.Create` also has `additionalLocations` (related places) and `properties`, a dictionary for a code fix.

## How the severity is decided

In ascending priority: the value from the descriptor; `AnalysisLevel` and `AnalysisMode`; a global configuration file; `dotnet_analyzer_diagnostic.severity`; the same for a category; `dotnet_diagnostic.ID.severity`. Then `TreatWarningsAsErrors` turns warnings into errors, and suppression in code removes the rest. ⚠️ A section of an `.editorconfig` closer to the file beats a distant one.

## Gotchas

- **`DiagnosticSeverity.Hidden` and `Info`** are not visible in the output of `dotnet build`.
- **A double report:** a partial class calls a symbol action once, but there are several `Locations`.
- **`RegisterSymbolAction(…, SymbolKind.Method)`** does not receive local functions and lambdas.
- **Top-level code** is a method without a `MethodDeclarationSyntax` node.
- **Dependencies of an analyzer** do not come by themselves: a missing library next to the rule gives `CS8032` and "the rule is not loaded".
- **Code with errors:** operations contain `IInvalidOperation`; check for `null` and do not assume completeness.

## Interview questions

<details>
<summary>Why does an analyzer need `netstandard2.0`?</summary>

Different compilers load it: `dotnet` on modern .NET and Visual Studio on .NET Framework.

</details>

<details>
<summary>Why must state not be kept in fields?</summary>

One instance serves many compilations and is called in parallel. The state is created at the start of a compilation.

</details>

<details>
<summary>What happens on an exception in a rule?</summary>

The warning `AD0001`, the rule is turned off until the end of the compilation, the build goes on.

</details>

<details>
<summary>In what is `RegisterOperationAction` better than nodes?</summary>

One operation for different notations, with symbols at once; it works for Visual Basic too.

</details>

<details>
<summary>How to make a rule "for the whole program"?</summary>

Collect data with actions inside `RegisterCompilationStartAction`, report in `RegisterCompilationEndAction`.

</details>

<details>
<summary>Why is a rule invisible in the editor but present in the build?</summary>

It is a compilation end diagnostic, or the editor holds an old version of the assembly, or only open files are checked.

</details>

<details>
<summary>How to pass a file with data to a rule?</summary>

`<AdditionalFiles Include="…" />`, in code it is `context.Options.AdditionalFiles`.

</details>

<details>
<summary>How to introduce a rule into a project with a thousand violations?</summary>

A warning or a `suggestion`, a bulk fix, then `error`; or strictness only for new folders through `.editorconfig`.

</details>

<details>
<summary>In what is your own analyzer better than a regular expression in CI?</summary>

It understands types, is visible before a commit, offers a fix, does not confuse code with strings.

</details>

<details>
<summary>How to measure the price of a rule?</summary>

`dotnet build -p:ReportAnalyzer=true -v:detailed`: the output has the time of every analyzer.

</details>

## Code review checklist

- There are no mutable fields, the collections are thread-safe.
- The subscription is narrow, cheap checks come first.
- Symbols are compared and not text.
- Generated code is skipped.
- The message says what to do.
- There are tests for false positives and for code with errors.
- The id of the rule is unique, there is a page with an explanation.

## Related materials

- [03 · The semantic model](../03-semantic-model/overview.en.md)
- [C#: modern C#](../../../csharp/modules/11-modern-csharp/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Analyzer actions semantics](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Analyzer%20Actions%20Semantics.md)
- [DiagnosticDescriptor](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnosticdescriptor)
- [Configuration files for code analysis rules](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/configuration-files)
- [Consider the analyzer's performance: ReportAnalyzer](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Report%20Analyzer%20Format.md)
