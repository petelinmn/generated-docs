---
title: "06 · Code fixes: basics"
lang: en
track: roslyn
kind: module
doc: basics
slug: 06-code-fixes
part: 2
tags: [roslyn, code-fix, refactoring, workspaces, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Workspaces 5.13"
status: draft
updated: 2027-01-01
---

# 06 · Code fixes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [rewriting code](../04-rewriting-code/overview.en.md), [analyzers](../05-analyzers/overview.en.md) · **Time:** ~1 h

## What this module is about

[The rule `SHOP002`](../05-analyzers/overview.en.md) finds local time in two hundred places. If each has to be corrected by hand, the rule will be turned off on the very first day. We can already [change a tree](../04-rewriting-code/overview.en.md); what remains is to give this edit to the editor as an action on the light bulb next to the underlined place.

After the module the reader can:

- write a fix for their own diagnostic;
- keep the comments and not depend on `using`;
- check it without starting an editor.

## Model: a doctor and a prescription

An analyzer is a doctor who makes a diagnosis. A fix is a prescription for this diagnosis. The prescription is written at once, and the medicine is taken only if the patient agrees. That is why the work is divided: the name of an action has to be shown instantly, and the edit is computed only after it is pressed.

```mermaid
sequenceDiagram
  participant E as Editor
  participant F as CodeFixProvider
  E->>F: there is a diagnostic SHOP002, what do you offer?
  F-->>E: the action "Use TimeProvider"
  Note over E: the user pressed it
  E->>F: do it
  F-->>E: a new Document
  Note over E: the difference is shown, the file is changed
```

A `Document` is a file within a project, a `Project` is a project, a `Solution` is the whole solution. They come from the `Microsoft.CodeAnalysis.CSharp.Workspaces` package and are immutable too.

## A fix for local time

One file holds the rule, the fix and the check. `Open` creates a document in memory, `Fix` does the same as an editor: it takes a diagnostic, asks for actions and performs them.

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
using Microsoft.CodeAnalysis.Simplification;

await Fix(Open("""
    using System;
    class Order
    {
        // when the order was created
        public DateTime Created { get; } = DateTime.Now; // local
    }
    """), new LocalTimeFix(), new LocalTimeAnalyzer());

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

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class LocalTimeAnalyzer : DiagnosticAnalyzer
{
    public static readonly DiagnosticDescriptor Rule = new("SHOP002", "Local time", "Take the time from TimeProvider", "Reliability", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            var access = (MemberAccessExpressionSyntax)node.Node;
            if (access.Name.Identifier.ValueText == "Now"
                && node.SemanticModel.GetSymbolInfo(access).Symbol?.ContainingType.SpecialType == SpecialType.System_DateTime)
                node.ReportDiagnostic(Diagnostic.Create(Rule, access.GetLocation()));
        }, SyntaxKind.SimpleMemberAccessExpression);
    }
}

[ExportCodeFixProvider(LanguageNames.CSharp)]
class LocalTimeFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => [LocalTimeAnalyzer.Rule.Id];
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode root = (await context.Document.GetSyntaxRootAsync(context.CancellationToken))!;
        SyntaxNode access = root.FindNode(context.Span, getInnermostNodeForTie: true);
        context.RegisterCodeFix(
            CodeAction.Create("Use TimeProvider", token => ReplaceAsync(context.Document, access, token), equivalenceKey: "UseTimeProvider"),
            context.Diagnostics);
    }

    static async Task<Document> ReplaceAsync(Document document, SyntaxNode access, CancellationToken token)
    {
        SyntaxNode root = (await document.GetSyntaxRootAsync(token))!;
        ExpressionSyntax value = SyntaxFactory.ParseExpression("global::System.TimeProvider.System.GetUtcNow().UtcDateTime")
            .WithTriviaFrom(access).WithAdditionalAnnotations(Simplifier.Annotation);
        return document.WithSyntaxRoot(root.ReplaceNode(access, value));
    }
}
```

```text
[Use TimeProvider]
using System;
class Order
{
    // when the order was created
    public DateTime Created { get; } = TimeProvider.System.GetUtcNow().UtcDateTime; // local
}
```

Let us look at `LocalTimeFix`:

- **`FixableDiagnosticIds`** says which ids the prescription is for. It may also be an id of the compiler, like `CS0168` in the overview.
- **`RegisterCodeFixesAsync`** finds the node by the place of the diagnostic. `getInnermostNodeForTie` is needed when several nodes occupy one place: the inner one is taken.
- **`CodeAction.Create`** is a name for the menu and a function that will create the document. It is not called before the press.
- **`ReplaceAsync`** is the familiar replacement of a node from [module 04](../04-rewriting-code/overview.en.md).
- The name is written in full, with `global::`, and marked with `Simplifier.Annotation`. After the edit it got shortened to `TimeProvider` because `using System` is there. Without it the full name would stay, and the code would compile all the same.
- The comments are in place.

In a project the class of the fix lies next to the rule or in a neighbouring library: it needs the Workspaces package, while the rule itself must not refer to it, because `dotnet build` does not have that library.

## What the user sees

In Visual Studio and VS Code a light bulb appears at the underlined place, `Ctrl+.` opens the menu: "Use TimeProvider", and next to it "Fix all in: document, project, solution".

From the command line `dotnet format` does the same:

```bash
dotnet format analyzers --diagnostics SHOP002 --severity warn
```

## When to use

**Fits:** the edit is mechanical and almost always right: replacing a call, adding `sealed`, removing what is superfluous.

**Does not fit, better take something else:**

- the right answer depends on the intention → a diagnostic with a link to an explanation;
- the edit touches hundreds of files at once and requires checks → a separate tool on [`MSBuildWorkspace`](../../overview.en.md).

| | Fix | Refactoring | A tool over a solution |
|---|---|---|---|
| Occasion | a diagnostic | a selection or the cursor | a command |
| Where it lives | the editor, `dotnet format` | the editor | your own program |
| Scale | a place, a file, a solution | a place | a solution |

## Try it yourself

<details>
<summary>Remove `using System;` and write `System.DateTime.Now`. What comes out?</summary>

`System.TimeProvider.System.GetUtcNow().UtcDateTime`: only what can be shortened without losing the meaning is shortened.

</details>

<details>
<summary>Remove `WithTriviaFrom(access)` and put the comment `/* local */` before `DateTime.Now`. What about it?</summary>

It disappears: the comment belonged to the replaced node.

</details>

<details>
<summary>Return from `RegisterCodeFixesAsync` an action for another id, for example `CS0103`. What happens?</summary>

Nothing: a provider is called only for the ids from `FixableDiagnosticIds`.

</details>

## Common mistakes

- ❌ Computing the edit in `RegisterCodeFixesAsync` → ✅ inside the function of the action: the menu opens quickly.
- ❌ A short type name → ✅ a full one and `Simplifier.Annotation`.
- ❌ A fix after which the code does not compile → ✅ check the compilation of the result with a test.

## Summary

- A fix is connected to the id of a diagnostic and returns a new document.
- Registration is quick, the work happens on a press.
- Comments are carried by `WithTriviaFrom`, names are shortened by `Simplifier`.

**Next:** code that is written by a pattern dozens of times can be created at build time instead of being fixed. A generator does that: [module 07](../07-source-generators/overview.en.md).

## Related materials

- [04 · Rewriting code](../04-rewriting-code/overview.en.md)
- [05 · Analyzers](../05-analyzers/overview.en.md)

## Sources

- [Tutorial: Write your first analyzer and code fix](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix)
- [CodeFixProvider](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.codefixes.codefixprovider)
- [Work with a workspace](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-workspace)
- [dotnet format](https://learn.microsoft.com/dotnet/core/tools/dotnet-format)
