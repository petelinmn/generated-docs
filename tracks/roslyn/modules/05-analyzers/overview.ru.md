---
title: "05 · Анализаторы"
lang: ru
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

# 05 · Анализаторы

🌐 **Русский** · [English](overview.en.md)

> Анализатор — правило команды, которое проверяет сам компилятор: замечание видно, пока строка ещё пишется.

## Коротко

Модуль о том, как превратить проверку кода в `DiagnosticAnalyzer`, подключить её к проекту и настраивать через `.editorconfig`.

## Ключевые идеи

- Анализатор — класс в библиотеке `netstandard2.0`; компилятор загружает её и вызывает.
- Правило описывает `DiagnosticDescriptor`: код, текст, важность.
- Анализатор подписывается на нужные места: узлы, символы, операции.
- Важность меняют в `.editorconfig`, не трогая код правила.
- Состояние хранят только внутри одной компиляции, а не в полях.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| договорённость команды, зависящая от типов | свой анализатор |
| стиль и обычные ошибки .NET | встроенные правила `CAxxxx`, `IDExxxx` |
| архитектура: кто на кого ссылается | анализатор или тест на архитектуру |
| разовый поиск | скрипт на Roslyn |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | своё правило в проекте, предупреждение при сборке и в редакторе |
| [2. Продвинутая теория](advanced.ru.md) | виды действий, настройки из `.editorconfig`, сбор по всей программе, подавление |
| [3. Экспертная теория](expert.ru.md) | сбои анализатора, параллельность, пример ревью, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 05-analyzers level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 05-analyzers level 6` |

## Связанные материалы

- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)
- [C#: современный C#](../../../csharp/modules/11-modern-csharp/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
