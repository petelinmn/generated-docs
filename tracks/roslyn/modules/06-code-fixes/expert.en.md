---
title: "06 · Code fixes: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 06-code-fixes
part: 2
tags: [roslyn, code-fix, refactoring, workspaces, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Workspaces 5.13"
status: draft
updated: 2027-01-01
---

# 06 · Code fixes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## An edit over the whole solution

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
using Microsoft.CodeAnalysis.Rename;

Document order = Open("""
    public class Order { public void Pay() { } public void Pay(int sum) { Pay(); } }
    """);
Document page = order.Project.AddDocument("Page.cs", """
    class Page { void Show(Order order) { order.Pay(); var name = nameof(Order.Pay); } void Pay() { } }
    """);
Compilation compilation = (await page.Project.GetCompilationAsync())!;
ISymbol pay = compilation.GetTypeByMetadataName("Order")!.GetMembers("Pay").First();

Solution changed = await Renamer.RenameSymbolAsync(page.Project.Solution, pay, new SymbolRenameOptions(RenameOverloads: true), "PayAsync");
foreach (Document document in changed.Projects.Single().Documents)
    Console.WriteLine(await document.GetTextAsync());

static Document Open(string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    return new AdhocWorkspace().AddProject("Shop", LanguageNames.CSharp)
        .WithMetadataReferences(references)
        .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
        .AddDocument("Shop.cs", source);
}
```

```text
public class Order { public void PayAsync() { } public void PayAsync(int sum) { PayAsync(); } }
class Page { void Show(Order order) { order.PayAsync(); var name = nameof(Order.PayAsync); } void Pay() { } }
```

`Renamer` found all mentions of the symbol in both files, including `nameof` and the overload (`RenameOverloads`). The private method `Page.Pay` is untouched: it is another symbol.

The action returns a `Solution`:

```csharp
CodeAction.Create("Rename", token => Renamer.RenameSymbolAsync(solution, symbol, new SymbolRenameOptions(), "PayAsync", token), "Rename")
```

| Option of `SymbolRenameOptions` | What else to rename |
|---|---|
| `RenameOverloads` | overloads |
| `RenameInStrings`, `RenameInComments` | matches in strings and comments |
| `RenameFile` | the file with the type |

`Renamer` resolves a conflict of names itself: it qualifies the name (`this.`, a full name) or marks the place.

## A refactoring without a diagnostic

Not every improvement is a violation. A `CodeRefactoringProvider` receives a selection or the cursor and offers an action.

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
using Microsoft.CodeAnalysis.CodeRefactorings;
using Microsoft.CodeAnalysis.Text;

Document document = Open("class Order { int Total(int price, int count) { return price * count; } }");
int cursor = (await document.GetTextAsync()).ToString().IndexOf("Total");
var actions = new List<CodeAction>();
await new ArrowBodyRefactoring().ComputeRefactoringsAsync(new CodeRefactoringContext(document, new TextSpan(cursor, 0), actions.Add, default));
var operation = (await actions.Single().GetOperationsAsync(default)).OfType<ApplyChangesOperation>().Single();
Console.WriteLine(await operation.ChangedSolution.GetDocument(document.Id)!.GetTextAsync());

static Document Open(string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    return new AdhocWorkspace().AddProject("Shop", LanguageNames.CSharp)
        .WithMetadataReferences(references)
        .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
        .AddDocument("Shop.cs", source);
}

[ExportCodeRefactoringProvider(LanguageNames.CSharp)]
class ArrowBodyRefactoring : CodeRefactoringProvider
{
    public override async Task ComputeRefactoringsAsync(CodeRefactoringContext context)
    {
        SyntaxNode root = (await context.Document.GetSyntaxRootAsync(context.CancellationToken))!;
        var method = root.FindToken(context.Span.Start).Parent?.FirstAncestorOrSelf<MethodDeclarationSyntax>();
        if (method is not { Body.Statements: [ReturnStatementSyntax { Expression: { } value }] }) return;
        MethodDeclarationSyntax changed = method.WithBody(null)
            .WithExpressionBody(SyntaxFactory.ArrowExpressionClause(value))
            .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken))
            .WithTriviaFrom(method).WithAdditionalAnnotations(Microsoft.CodeAnalysis.Formatting.Formatter.Annotation);
        context.RegisterRefactoring(CodeAction.Create("Use an arrow body",
            _ => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(method, changed)))));
    }
}
```

```text
class Order { int Total(int price, int count) => price * count; }
```

If there is nothing to offer, the method simply returns: it is called on every movement of the cursor, so the checks go from the cheap ones.

## Operations of an action

`GetOperationsAsync` returns a list of operations:

| Operation | What it does |
|---|---|
| `ApplyChangesOperation` | applies a new solution |
| `OpenDocumentOperation` | opens a document |
| `PreviewOperation` | a preview of your own |
| your own one | runs only in your application |

`CodeAction.Create` with nested actions (`nestedActions`) makes a submenu. `GetPreviewOperationsAsync` is used for showing the difference: the function of an action is called for a preview too, so it must have no side effects.

## Workspace

A `Workspace` keeps the current `Solution` and can accept a new one through `TryApplyChanges`.

| Workspace | Where |
|---|---|
| `AdhocWorkspace` | tests and experiments: everything in memory |
| `MSBuildWorkspace` | real `.csproj` files and solutions |
| an internal one | Visual Studio, the language server in VS Code |

`TryApplyChanges` returns `false` if the solution has changed since then: the edit has to be repeated on the new one.

## Gotchas

- **The wrong place:** `root.FindNode(span)` returns the outer node if several have the same bounds: an `ArgumentSyntax` instead of an expression. `getInnermostNodeForTie` helps.
- **A fix creates a new diagnostic** of the same rule: "fix all" makes the user go in circles. A test has to check that the rule is silent after the edit.
- **`using`** is added by `Simplifier.AddImportsAnnotation` together with `ImportAdder.AddImportsAsync`; in an editor it happens by itself.
- **Generated documents** (`SourceGeneratedDocument`) cannot be changed.
- **`CS8019`** and other hidden diagnostics can be fixed too: that is how the removal of unnecessary `using`s works.
- **Linked files:** one file in two projects or targets is two documents; the edit is applied to each in the same way.

## Interview questions

<details>
<summary>Why is the edit computed inside a `CodeAction` and not at registration?</summary>

Registration is called to show the light bulb and has to be instant, the action runs only after it is chosen.

</details>

<details>
<summary>What is `equivalenceKey` for?</summary>

It denotes the kind of an edit. "Fix all" applies the actions with the same key.

</details>

<details>
<summary>When does `BatchFixer` not fit?</summary>

The edits overlap, depend on each other or change several documents.

</details>

<details>
<summary>Why must the assembly of an analyzer not refer to Workspaces?</summary>

This library is absent in a command-line build, and the rule would not be loaded.

</details>

<details>
<summary>How does `SyntaxGenerator` differ from `SyntaxFactory`?</summary>

It does not depend on the language, accepts symbols and is shorter; on the other hand it cannot do everything.

</details>

<details>
<summary>How does a fix learn what to replace?</summary>

From `context.Span` of the diagnostic, the additional locations and `Properties`.

</details>

<details>
<summary>What does a fix return if there is nothing to change?</summary>

It does not register an action. Returning the former document is not worth it: the user presses, and nothing happens.

</details>

<details>
<summary>How to apply fixes in CI?</summary>

`dotnet format analyzers --verify-no-changes`: the command ends with an error if there is something to fix.

</details>

<details>
<summary>How does a refactoring differ from a fix?</summary>

It does not need a diagnostic: the code is right, another form is offered.

</details>

<details>
<summary>How to keep the comments of a removed node?</summary>

Choose `SyntaxRemoveOptions` or carry the trivia over to a neighbouring token.

</details>

## Code review checklist

- Registration does not compute the edit.
- There is an `equivalenceKey` and a decision about "fix all".
- After the edit the code compiles and the rule is silent.
- Comments and behaviour are kept.
- Only what is new is formatted.
- Type names are full, with `Simplifier.Annotation`.
- The `CancellationToken` is passed further.

## Related materials

- [04 · Rewriting code](../04-rewriting-code/overview.en.md)
- [05 · Analyzers](../05-analyzers/overview.en.md)

## Sources

- [FixAllProvider](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/FixAllProvider.md)
- [Renamer.RenameSymbolAsync](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.rename.renamer.renamesymbolasync)
- [CodeRefactoringProvider](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.coderefactorings.coderefactoringprovider)
- [CodeAction](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.codeactions.codeaction)
