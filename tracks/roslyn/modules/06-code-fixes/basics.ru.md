---
title: "06 · Исправления кода: базовая теория"
lang: ru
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

# 06 · Исправления кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [изменение кода](../04-rewriting-code/overview.ru.md), [анализаторы](../05-analyzers/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Правило `SHOP002`](../05-analyzers/overview.ru.md) находит местное время в двухстах местах. Если каждое править руками, правило отключат в первый же день. [Менять дерево](../04-rewriting-code/overview.ru.md) уже умеем; осталось дать эту правку редактору — действием на лампочке рядом с подчёркиванием.

После модуля читатель умеет:

- написать исправление для своей диагностики;
- сохранить комментарии и не зависеть от `using`;
- проверить его без запуска редактора.

## Модель: врач и рецепт

Анализатор — врач, который ставит диагноз. Исправление — рецепт для этого диагноза. Рецепт выписывают сразу, а лекарство принимают, только если пациент согласен. Поэтому работа разделена: показать название действия нужно мгновенно, а вычислять правку — лишь после нажатия.

```mermaid
sequenceDiagram
  participant E as Редактор
  participant F as CodeFixProvider
  E->>F: есть диагностика SHOP002, что предложишь?
  F-->>E: действие «Use TimeProvider»
  Note over E: пользователь нажал
  E->>F: выполни
  F-->>E: новый Document
  Note over E: показана разница, файл изменён
```

`Document` — файл в составе проекта, `Project` — проект, `Solution` — всё решение. Они из пакета `Microsoft.CodeAnalysis.CSharp.Workspaces` и тоже неизменяемы.

## Исправление для местного времени

В одном файле — правило, исправление и проверка. `Open` создаёт документ в памяти, `Fix` делает то же, что редактор: берёт диагностику, спрашивает действия и выполняет их.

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

Разберём `LocalTimeFix`:

- **`FixableDiagnosticIds`** — к каким кодам относится рецепт. Это может быть и код компилятора, как `CS0168` в обзоре.
- **`RegisterCodeFixesAsync`** находит узел по месту диагностики. `getInnermostNodeForTie` нужен, когда одно место занимают несколько узлов: берётся внутренний.
- **`CodeAction.Create`** — название для меню и функция, которая создаст документ. До нажатия она не вызывается.
- **`ReplaceAsync`** — знакомая замена узла из [модуля 04](../04-rewriting-code/overview.ru.md).
- Имя записано полностью, с `global::`, и помечено `Simplifier.Annotation`. После правки оно сократилось до `TimeProvider`, потому что `using System` есть. Не было бы его — осталось бы полное имя, и код всё равно собрался бы.
- Комментарии на месте.

В проекте класс исправления лежит рядом с правилом или в соседней библиотеке: ей нужен пакет Workspaces, а самому правилу на него ссылаться нельзя — в `dotnet build` этой библиотеки нет.

## Что увидит пользователь

В Visual Studio и VS Code на подчёркнутом месте появится лампочка, `Ctrl+.` откроет меню: «Use TimeProvider», рядом — «Исправить всё в: документе, проекте, решении».

Из командной строки то же делает `dotnet format`:

```bash
dotnet format analyzers --diagnostics SHOP002 --severity warn
```

## Когда использовать

**Подходит:** правка механическая и почти всегда верна: замена вызова, добавление `sealed`, удаление лишнего.

**Не подходит, лучше взять другое:**

- правильный ответ зависит от замысла → диагностика со ссылкой на объяснение;
- правка затрагивает сотни файлов разом и требует проверок → отдельный инструмент на [`MSBuildWorkspace`](../../overview.ru.md).

| | Исправление | Рефакторинг | Инструмент над решением |
|---|---|---|---|
| Повод | диагностика | выделение или курсор | команда |
| Где живёт | редактор, `dotnet format` | редактор | своя программа |
| Масштаб | место, файл, решение | место | решение |

## Попробуйте сами

<details>
<summary>Уберите `using System;` и напишите `System.DateTime.Now`. Что получится?</summary>

`System.TimeProvider.System.GetUtcNow().UtcDateTime`: сокращено только то, что можно сократить без потери смысла.

</details>

<details>
<summary>Уберите `WithTriviaFrom(access)` и поставьте комментарий `/* local */` перед `DateTime.Now`. Что с ним?</summary>

Он исчезнет: комментарий принадлежал заменённому узлу.

</details>

<details>
<summary>Верните в `RegisterCodeFixesAsync` действие для чужого кода, например `CS0103`. Что будет?</summary>

Ничего: провайдер вызывают только для кодов из `FixableDiagnosticIds`.

</details>

## Частые ошибки

- ❌ Вычислять правку в `RegisterCodeFixesAsync` → ✅ внутри функции действия: меню откроется быстро.
- ❌ Короткое имя типа → ✅ полное и `Simplifier.Annotation`.
- ❌ Исправление, после которого код не собирается → ✅ проверить компиляцию результата тестом.

## Итоги

- Исправление связано с кодом диагностики и возвращает новый документ.
- Регистрация — быстрая, работа — по нажатию.
- Комментарии переносит `WithTriviaFrom`, имена сокращает `Simplifier`.

**Дальше:** код, который пишут по шаблону десятки раз, можно не исправлять, а создавать при сборке. Это делает генератор — [модуль 07](../07-source-generators/overview.ru.md).

## Связанные материалы

- [04 · Изменение кода](../04-rewriting-code/overview.ru.md)
- [05 · Анализаторы](../05-analyzers/overview.ru.md)

## Источники

- [Tutorial: Write your first analyzer and code fix](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix)
- [CodeFixProvider](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.codefixes.codefixprovider)
- [Work with a workspace](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-workspace)
- [dotnet format](https://learn.microsoft.com/dotnet/core/tools/dotnet-format)
