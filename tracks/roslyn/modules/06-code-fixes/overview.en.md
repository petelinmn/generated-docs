---
title: "06 · Code fixes"
lang: en
track: roslyn
kind: module
doc: overview
slug: 06-code-fixes
part: 2
levels: [1, 2, 3, 4]
tags: [roslyn, code-fix, refactoring, workspaces, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Workspaces 5.13"
status: draft
updated: 2027-01-01
---

# 06 · Code fixes

🌐 [Русский](overview.ru.md) · **English**

> A rule without a fix only scolds. A fix turns a remark into one press, or into one command for the whole project.

## In brief

The module is about `CodeFixProvider`: how to offer a ready edit for a diagnostic, keep the layout and apply it to all places at once.

## Key ideas

- A fix is connected to a diagnostic by its id.
- It returns a new `Document` or a new `Solution` and does not change a file.
- It registers quickly and works only when pressed.
- The `Formatter` and `Simplifier` annotations put new code in order.
- `equivalenceKey` and `FixAllProvider` turn on "Fix all".

## Minimal example

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Workspaces@5.13.0
#:property RunAnalyzers=false
#:property PublishAot=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

await Fix(Open("class Order { void Save() { int unused; } }"), new UnusedVariableFix());

static Document Open(string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    return new AdhocWorkspace().AddProject("Shop", LanguageNames.CSharp)
        .WithMetadataReferences(references)
        .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
        .AddDocument("Shop.cs", source);
}
static async Task Fix(Document document, CodeFixProvider provider, DiagnosticAnalyzer? analyzer = null)
{
    Compilation compilation = (await document.Project.GetCompilationAsync())!;
    var all = analyzer is null
        ? compilation.GetDiagnostics()
        : await compilation.WithAnalyzers([analyzer]).GetAnalyzerDiagnosticsAsync();
    Diagnostic diagnostic = all.First(item => provider.FixableDiagnosticIds.Contains(item.Id));

    var actions = new List<CodeAction>();
    await provider.RegisterCodeFixesAsync(new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), default));
    foreach (CodeAction action in actions)
    {
        var operations = await action.GetOperationsAsync(default);
        Solution changed = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution;
        Console.WriteLine($"[{action.Title}]\n{await changed.GetDocument(document.Id)!.GetTextAsync()}");
    }
}

[ExportCodeFixProvider(LanguageNames.CSharp)]
class UnusedVariableFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => ["CS0168"];
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode root = (await context.Document.GetSyntaxRootAsync(context.CancellationToken))!;
        var statement = root.FindNode(context.Span).FirstAncestorOrSelf<LocalDeclarationStatementSyntax>();
        if (statement is { Declaration.Variables.Count: 1 })
            context.RegisterCodeFix(CodeAction.Create("Remove the variable",
                _ => Task.FromResult(context.Document.WithSyntaxRoot(root.RemoveNode(statement, SyntaxRemoveOptions.KeepNoTrivia)!)),
                equivalenceKey: "RemoveVariable"), context.Diagnostics);
    }
}
```

```text
[Remove the variable]
class Order { void Save() { } }
```

## When to use it and when not

| Situation | Solution |
|---|---|
| the replacement is unambiguous | a fix |
| there are two or three options | several actions to choose from |
| a human decision is needed | only a diagnostic with a clear text |
| an improvement without a violation | a refactoring (`CodeRefactoringProvider`) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `CodeFixProvider`, a "Fix" action for your own rule |
| [2. Advanced](advanced.en.md) | formatting, `DocumentEditor`, fix all, several options |
| [3. Expert](expert.en.md) | renaming over a solution, refactorings, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 06-code-fixes level 5` |
| 6. Tests | not created yet — `/learn roslyn 06-code-fixes level 6` |

## Related materials

- [04 · Rewriting code](../04-rewriting-code/overview.en.md)
- [05 · Analyzers](../05-analyzers/overview.en.md)
