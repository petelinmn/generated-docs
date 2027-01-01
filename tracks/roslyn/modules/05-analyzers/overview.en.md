---
title: "05 · Analyzers"
lang: en
track: roslyn
kind: module
doc: overview
slug: 05-analyzers
part: 2
levels: [1, 2, 3, 4]
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 05 · Analyzers

🌐 [Русский](overview.ru.md) · **English**

> An analyzer is a team rule checked by the compiler itself: the remark is visible while the line is still being written.

## In brief

The module is about turning a check of code into a `DiagnosticAnalyzer`, connecting it to a project and configuring it through `.editorconfig`.

## Key ideas

- An analyzer is a class in a `netstandard2.0` library; the compiler loads and calls it.
- A rule is described by a `DiagnosticDescriptor`: an id, a text, a severity.
- An analyzer subscribes to the needed places: nodes, symbols, operations.
- The severity is changed in `.editorconfig` without touching the code of the rule.
- State is kept only within one compilation and not in fields.

## Minimal example

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

await Check("class Order { void Save() { try { } catch { } } }", new EmptyCatchAnalyzer());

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
    static readonly DiagnosticDescriptor Rule = new("SHOP001", "Empty catch", "The error is swallowed", "Reliability", DiagnosticSeverity.Warning, isEnabledByDefault: true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            var clause = (CatchClauseSyntax)node.Node;
            if (clause.Block.Statements.Count == 0)
                node.ReportDiagnostic(Diagnostic.Create(Rule, clause.CatchKeyword.GetLocation()));
        }, SyntaxKind.CatchClause);
    }
}
```

```text
Shop.cs(1,37): warning SHOP001: The error is swallowed
```

## When to use it and when not

| Situation | Solution |
|---|---|
| a team agreement that depends on types | your own analyzer |
| style and usual .NET mistakes | the built-in rules `CAxxxx`, `IDExxxx` |
| architecture: who refers to whom | an analyzer or an architecture test |
| a one-off search | a script on Roslyn |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | your own rule in a project, a warning at build time and in the editor |
| [2. Advanced](advanced.en.md) | kinds of actions, options from `.editorconfig`, collecting over the program, suppression |
| [3. Expert](expert.en.md) | analyzer failures, concurrency, a review example, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 05-analyzers level 5` |
| 6. Tests | not created yet — `/learn roslyn 05-analyzers level 6` |

## Related materials

- [03 · The semantic model](../03-semantic-model/overview.en.md)
- [C#: modern C#](../../../csharp/modules/11-modern-csharp/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
