---
title: "06 · Исправления кода: продвинутая теория"
lang: ru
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

# 06 · Исправления кода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Оформление нового кода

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

Первый вывод — узел как есть: отступы потеряны, тип записан целиком. Второй — после двух проходов:

- `Simplifier.ReduceAsync` сокращает помеченные имена и убирает лишние скобки;
- `Formatter.FormatAsync` расставляет отступы в помеченных узлах по `.editorconfig`.

В действии исправления редактор делает это сам: достаточно пометок. В своей программе оба прохода вызывают явно, как здесь. Без пометки `FormatAsync(document)` переформатирует весь файл — в исправлении так делать не стоит.

## Несколько правок в одном методе

`await` в обычном методе: ошибка компилятора `CS4033`. Нужны три изменения сразу: модификатор, тип и имя.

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

- `DocumentEditor` запоминает правки по исходным узлам и применяет разом: проблемы устаревших узлов нет.
- `editor.Generator` (`SyntaxGenerator`) создаёт узлы без `SyntaxFactory`: `TypeExpression(символ)` напишет тип с нужными именами.
- `GetFixAllProvider() => null`: «исправить всё» не предлагается. Переименование здесь не обновит места вызова — для этого нужен `Renamer`, он в [экспертной теории](expert.ru.md).

## Исправить всё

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

`BatchFixer` выполняет исправление для каждой диагностики отдельно и сливает результаты. Условия:

- у действий одинаковый `equivalenceKey`: по нему выбирают, какой вариант применять;
- правки не пересекаются. Два изменения одной строки потеряются: соединить их нельзя;
- каждое исправление меняет только документ.

Если правки пересекаются, пишут свой `FixAllProvider`: `FixAllProvider.Create(...)` получает документ и все его диагностики и вносит правки за один проход.

## Несколько вариантов

Провайдер может зарегистрировать несколько действий: «бросить дальше» и «записать в журнал» для пустого `catch`. У каждого — свой `equivalenceKey`, иначе «исправить всё» смешает их. Порядок регистрации — порядок в меню: первым ставьте самый частый.

Подробности для исправления правило передаёт через `Diagnostic.Properties`: например, имя подходящего метода. Иначе исправлению придётся вычислять его повторно.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| нет `equivalenceKey` | «исправить всё» не работает | уникальная строка на вариант |
| форматирование всего файла | лишняя разница в коммите | `Formatter.Annotation` |
| `BatchFixer` для пересекающихся правок | часть потеряна | свой `FixAllProvider` |
| пакет Workspaces в сборке с правилом | `CS8032`, правило не загрузится | отдельная сборка |
| побочный эффект удалён вместе с переменной | изменилось поведение | проверить правую часть |

## Связанные материалы

- [04 · Изменение кода](../04-rewriting-code/overview.ru.md)
- [05 · Анализаторы](../05-analyzers/overview.ru.md)

## Источники

- [FixAllProvider](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/FixAllProvider.md)
- [DocumentEditor](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.editing.documenteditor)
- [Simplifier](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.simplification.simplifier)
- [Formatter](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.formatting.formatter)
