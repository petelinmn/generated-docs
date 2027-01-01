---
title: "06 · Исправления кода: экспертная теория"
lang: ru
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

# 06 · Исправления кода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Правка во всём решении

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

`Renamer` нашёл все упоминания символа в обоих файлах, включая `nameof` и перегрузку (`RenameOverloads`). Закрытый метод `Page.Pay` не тронут: это другой символ.

Действие возвращает `Solution`:

```csharp
CodeAction.Create("Rename", token => Renamer.RenameSymbolAsync(solution, symbol, new SymbolRenameOptions(), "PayAsync", token), "Rename")
```

| Параметр `SymbolRenameOptions` | Что ещё переименовать |
|---|---|
| `RenameOverloads` | перегрузки |
| `RenameInStrings`, `RenameInComments` | совпадения в строках и комментариях |
| `RenameFile` | файл с типом |

Конфликт имён `Renamer` решает сам: уточняет имя (`this.`, полное имя) или помечает место.

## Рефакторинг без диагностики

Не каждое улучшение — нарушение. `CodeRefactoringProvider` получает выделение или курсор и предлагает действие.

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

Если предложить нечего, метод просто возвращается: он вызывается на каждое движение курсора, поэтому проверки упорядочены от дешёвых.

## Операции действия

`GetOperationsAsync` возвращает список операций:

| Операция | Что делает |
|---|---|
| `ApplyChangesOperation` | применяет новое решение |
| `OpenDocumentOperation` | открывает документ |
| `PreviewOperation` | свой предварительный просмотр |
| собственная | выполнится только в вашем приложении |

`CodeAction.Create` с вложенными действиями (`nestedActions`) делает подменю. `GetPreviewOperationsAsync` используется для показа разницы: функция действия вызывается и для просмотра, поэтому побочных эффектов в ней быть не должно.

## Workspace

`Workspace` хранит текущее `Solution` и умеет принять новое через `TryApplyChanges`.

| Workspace | Где |
|---|---|
| `AdhocWorkspace` | тесты и опыты: всё в памяти |
| `MSBuildWorkspace` | настоящие `.csproj` и решения |
| внутренний | Visual Studio, сервер языка в VS Code |

`TryApplyChanges` вернёт `false`, если решение с тех пор изменилось: правку нужно повторить на новом.

## Подвохи

- **Вызванное не то место:** `root.FindNode(span)` возвращает внешний узел, если у нескольких одинаковые границы: аргумент `ArgumentSyntax` вместо выражения. Помогает `getInnermostNodeForTie`.
- **Исправление создаёт новую диагностику** того же правила: «исправить всё» зациклит пользователя. Тест должен проверять, что после правки правило молчит.
- **`using`** добавляет `Simplifier.AddImportsAnnotation` вместе с `ImportAdder.AddImportsAsync`; в редакторе это происходит само.
- **Сгенерированные документы** (`SourceGeneratedDocument`) менять нельзя.
- **`CS8019`** и другие скрытые диагностики тоже можно исправлять: так работает удаление лишних `using`.
- **Связанные файлы:** один файл в двух проектах или целях — два документа; правку применяют к каждому одинаково.

## Вопросы с собеседований

<details>
<summary>Почему правка вычисляется внутри `CodeAction`, а не при регистрации?</summary>

Регистрация вызывается для показа лампочки и должна быть мгновенной, а действие — только после выбора.

</details>

<details>
<summary>Зачем `equivalenceKey`?</summary>

Он обозначает вид правки. «Исправить всё» применяет действия с тем же ключом.

</details>

<details>
<summary>Когда `BatchFixer` не подходит?</summary>

Правки пересекаются, зависят друг от друга или меняют несколько документов.

</details>

<details>
<summary>Почему нельзя ссылаться на Workspaces из сборки анализатора?</summary>

При сборке из командной строки этой библиотеки нет, и правило не загрузится.

</details>

<details>
<summary>Чем `SyntaxGenerator` отличается от `SyntaxFactory`?</summary>

Не зависит от языка, принимает символы, короче; зато не всё умеет.

</details>

<details>
<summary>Как исправление узнаёт, что заменять?</summary>

По `context.Span` диагностики, дополнительным местам и `Properties`.

</details>

<details>
<summary>Что вернёт исправление, если менять нечего?</summary>

Не регистрирует действие. Возвращать прежний документ не стоит: пользователь нажмёт, и ничего не произойдёт.

</details>

<details>
<summary>Как применить исправления в CI?</summary>

`dotnet format analyzers --verify-no-changes`: команда завершится ошибкой, если есть что править.

</details>

<details>
<summary>Чем рефакторинг отличается от исправления?</summary>

Ему не нужна диагностика: код верен, предлагается другая форма.

</details>

<details>
<summary>Как сохранить комментарии удаляемого узла?</summary>

Выбрать `SyntaxRemoveOptions` или перенести trivia на соседний токен.

</details>

## Чек-лист code review

- Регистрация не вычисляет правку.
- Есть `equivalenceKey` и решение о «исправить всё».
- После правки код собирается, правило молчит.
- Комментарии и поведение сохранены.
- Форматируется только новое.
- Имена типов полные, с `Simplifier.Annotation`.
- `CancellationToken` передаётся дальше.

## Связанные материалы

- [04 · Изменение кода](../04-rewriting-code/overview.ru.md)
- [05 · Анализаторы](../05-analyzers/overview.ru.md)

## Источники

- [FixAllProvider](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/FixAllProvider.md)
- [Renamer.RenameSymbolAsync](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.rename.renamer.renamesymbolasync)
- [CodeRefactoringProvider](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.coderefactorings.coderefactoringprovider)
- [CodeAction](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.codeactions.codeaction)
