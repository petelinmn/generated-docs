---
title: "06 · Исправления кода"
lang: ru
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

# 06 · Исправления кода

🌐 **Русский** · [English](overview.en.md)

> Правило без исправления только ругает. Исправление превращает замечание в одно нажатие — или в одну команду на весь проект.

## Коротко

Модуль о `CodeFixProvider`: как предложить готовую правку для диагностики, сохранить оформление и применить её ко всем местам сразу.

## Ключевые идеи

- Исправление связано с диагностикой по её коду.
- Оно возвращает новый `Document` или новое `Solution`, а не меняет файл.
- Быстро регистрируется, а работает только при нажатии.
- Пометки `Formatter` и `Simplifier` приводят новый код в порядок.
- `equivalenceKey` и `FixAllProvider` включают «Исправить всё».

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| замена однозначна | исправление |
| вариантов два-три | несколько действий на выбор |
| нужно решение человека | только диагностика с понятным текстом |
| улучшение без нарушения | рефакторинг (`CodeRefactoringProvider`) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `CodeFixProvider`, действие «Исправить» для своего правила |
| [2. Продвинутая теория](advanced.ru.md) | форматирование, `DocumentEditor`, исправить всё, несколько вариантов |
| [3. Экспертная теория](expert.ru.md) | переименование по решению, рефакторинги, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 06-code-fixes level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 06-code-fixes level 6` |

## Связанные материалы

- [04 · Изменение кода](../04-rewriting-code/overview.ru.md)
- [05 · Анализаторы](../05-analyzers/overview.ru.md)
