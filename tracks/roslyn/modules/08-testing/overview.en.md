---
title: "08 · Testing"
lang: en
track: roslyn
kind: module
doc: overview
slug: 08-testing
part: 2
levels: [1, 2, 3, 4]
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# 08 · Testing

🌐 [Русский](overview.ru.md) · **English**

> A test of a rule is a piece of code where the place of the mistake is marked with brackets. The library checks everything else itself.

## In brief

The module is about tests for analyzers, fixes and generators: marking places, checking the result of an edit, snapshots of the created code and checking the cache.

## Key ideas

- The `Microsoft.CodeAnalysis.*.Testing` packages compile a sample, run the rule and compare diagnostics.
- A place is marked in the text itself: `[|…|]` or `{|SHOP001:…|}`.
- A test fails on a missed diagnostic, on an extra one and on a compile error in the sample.
- A fix is checked by a pair of "before" and "after".
- A generator is checked by a snapshot, by compiling the result and by checking the cache.

## Minimal example

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Analyzer.Testing@1.1.4
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:package System.Security.Cryptography.Pkcs@11.*
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

await new CSharpAnalyzerTest<EmptyCatchAnalyzer, DefaultVerifier>
{
    TestCode = "class Order { void Save() { try { } {|SHOP001:catch|} { } } }",
}.RunAsync();
Console.WriteLine("passed");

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
passed
```

## When to use it and when not

| Situation | Solution |
|---|---|
| a rule or a fix | `CSharpAnalyzerTest`, `CSharpCodeFixTest` |
| the created text | a snapshot |
| the created code works | an ordinary test of a project that uses the generator |
| the cache of a generator | a check of steps through `TrackedSteps` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | tests of a rule and a fix with markup right in the code |
| [2. Advanced](advanced.en.md) | reading a failure report, options, generator tests, snapshots |
| [3. Expert](expert.en.md) | checking the cache, compiling the created code, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 08-testing level 5` |
| 6. Tests | not created yet — `/learn roslyn 08-testing level 6` |

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [06 · Code fixes](../06-code-fixes/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)
