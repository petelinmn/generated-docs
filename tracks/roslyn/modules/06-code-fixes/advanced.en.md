---
title: "06 · Code fixes: advanced"
lang: en
track: roslyn
kind: module
doc: advanced
slug: 06-code-fixes
part: 2
tags: [roslyn, code-fix, refactoring, workspaces, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Workspaces 5.13"
status: draft
updated: 2027-01-01
---

# 06 · Code fixes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~1 h

## Layout of new code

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
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Simplification;

Document document = Open("""
    using System;
    class Order
    {
        void Save()
        {
        }
    }
    """);
SyntaxNode root = (await document.GetSyntaxRootAsync())!;
var body = root.DescendantNodes().OfType<BlockSyntax>().Single();
StatementSyntax statement = SyntaxFactory.ParseStatement("if(ready){global::System.Console.WriteLine(1);}");

Document raw = document.WithSyntaxRoot(root.ReplaceNode(body, body.AddStatements(statement)));
Console.WriteLine(await raw.GetTextAsync());

statement = statement.WithAdditionalAnnotations(Formatter.Annotation, Simplifier.Annotation);
Document marked = document.WithSyntaxRoot(root.ReplaceNode(body, body.AddStatements(statement)));
marked = await Simplifier.ReduceAsync(marked, Simplifier.Annotation);
marked = await Formatter.FormatAsync(marked, Formatter.Annotation);
Console.WriteLine(await marked.GetTextAsync());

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
using System;
class Order
{
    void Save()
    {
if(ready){global::System.Console.WriteLine(1);}    }
}
using System;
class Order
{
    void Save()
    {
        if (ready) { Console.WriteLine(1); }
    }
}
```

The first output is the node as it is: the indents are lost, the type is written in full. The second one is after two passes:

- `Simplifier.ReduceAsync` shortens the marked names and removes superfluous parentheses;
- `Formatter.FormatAsync` puts indents in the marked nodes according to `.editorconfig`.

In the action of a fix the editor does this itself: annotations are enough. In your own program both passes are called explicitly, as here. Without an annotation `FormatAsync(document)` reformats the whole file, which is not worth doing in a fix.

## Several edits in one method

`await` in an ordinary method is the compiler error `CS4033`. Three changes are needed at once: the modifier, the type and the name.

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
using Microsoft.CodeAnalysis.Editing;
using Microsoft.CodeAnalysis.Simplification;

await Fix(Open("""
    using System.Threading.Tasks;
    class Order
    {
        public void Save() { await Task.Delay(1); }
    }
    """), new MakeAsyncFix());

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
class MakeAsyncFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => ["CS4033"];
    public override FixAllProvider? GetFixAllProvider() => null;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode root = (await context.Document.GetSyntaxRootAsync(context.CancellationToken))!;
        if (root.FindNode(context.Span).FirstAncestorOrSelf<MethodDeclarationSyntax>() is { } method)
            context.RegisterCodeFix(CodeAction.Create("Make the method async", token => ChangeAsync(context.Document, method, token), "MakeAsync"), context.Diagnostics);
    }

    static async Task<Document> ChangeAsync(Document document, MethodDeclarationSyntax method, CancellationToken token)
    {
        DocumentEditor editor = await DocumentEditor.CreateAsync(document, token);
        INamedTypeSymbol task = editor.SemanticModel.Compilation.GetTypeByMetadataName("System.Threading.Tasks.Task")!;
        editor.SetModifiers(method, editor.Generator.GetModifiers(method).WithAsync(true));
        editor.SetType(method, editor.Generator.TypeExpression(task).WithAdditionalAnnotations(Simplifier.Annotation));
        editor.SetName(method, method.Identifier.ValueText + "Async");
        return editor.GetChangedDocument();
    }
}
```

```text
[Make the method async]
using System.Threading.Tasks;
class Order
{
    public async Task SaveAsync() { await Task.Delay(1); }
}
```

- `DocumentEditor` remembers edits by the original nodes and applies them at once: there is no problem of stale nodes.
- `editor.Generator` (`SyntaxGenerator`) creates nodes without `SyntaxFactory`: `TypeExpression(symbol)` writes the type with the right names.
- `GetFixAllProvider() => null`: "fix all" is not offered. The renaming here does not update the places of calls: `Renamer` is needed for that, it is in [the expert theory](expert.en.md).

## Fix all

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

Document document = Open("""
    class Order
    {
        void Save() { int a; int b; }
        void Load() { string c; }
    }
    """);
var provider = new UnusedVariableFix();
var context = new FixAllContext(document, provider, FixAllScope.Document, "RemoveVariable", provider.FixableDiagnosticIds, new CompilerDiagnostics(), default);
CodeAction action = (await provider.GetFixAllProvider().GetFixAsync(context))!;
var operation = (await action.GetOperationsAsync(default)).OfType<ApplyChangesOperation>().Single();
Console.WriteLine(action.Title);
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

// An IDE passes its own diagnostics here.
class CompilerDiagnostics : FixAllContext.DiagnosticProvider
{
    public override async Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken token) =>
        (await document.GetSemanticModelAsync(token))!.GetDiagnostics(cancellationToken: token).Where(item => item.Id == "CS0168");
    public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken token) => Task.FromResult(Enumerable.Empty<Diagnostic>());
    public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken token) => Task.FromResult(Enumerable.Empty<Diagnostic>());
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
Fix all 'CS0168' in 'Shop.cs'
class Order
{
    void Save() { }
    void Load() { }
}
```

`BatchFixer` performs the fix for every diagnostic separately and merges the results. Conditions:

- the actions have the same `equivalenceKey`: it selects which option to apply;
- the edits do not overlap. Two changes of one line get lost: they cannot be merged;
- every fix changes only a document.

If edits overlap, your own `FixAllProvider` is written: `FixAllProvider.Create(...)` receives a document and all its diagnostics and makes the edits in one pass.

## Several options

A provider may register several actions: "rethrow" and "write to the log" for an empty `catch`. Each has its own `equivalenceKey`, otherwise "fix all" mixes them up. The order of registration is the order in the menu: put the most frequent first.

Details for a fix are passed by the rule through `Diagnostic.Properties`: for example the name of a suitable method. Otherwise the fix has to compute it again.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| no `equivalenceKey` | "fix all" does not work | a unique string per option |
| formatting the whole file | a superfluous difference in the commit | `Formatter.Annotation` |
| `BatchFixer` for overlapping edits | a part is lost | your own `FixAllProvider` |
| the Workspaces package in the assembly with the rule | `CS8032`, the rule is not loaded | a separate assembly |
| a side effect removed together with a variable | the behaviour changed | check the right side |

## Related materials

- [04 · Rewriting code](../04-rewriting-code/overview.en.md)
- [05 · Analyzers](../05-analyzers/overview.en.md)

## Sources

- [FixAllProvider](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/FixAllProvider.md)
- [DocumentEditor](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.editing.documenteditor)
- [Simplifier](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.simplification.simplifier)
- [Formatter](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.formatting.formatter)
