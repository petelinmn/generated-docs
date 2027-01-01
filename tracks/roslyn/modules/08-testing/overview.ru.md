---
title: "08 · Тестирование"
lang: ru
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

# 08 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Тест правила — это кусок кода, где место ошибки отмечено скобками. Всё остальное библиотека проверит сама.

## Коротко

Модуль о тестах для анализаторов, исправлений и генераторов: разметка мест, проверка результата правки, снимки созданного кода и проверка кэша.

## Ключевые идеи

- Пакеты `Microsoft.CodeAnalysis.*.Testing` компилируют пример, запускают правило и сравнивают диагностики.
- Место отмечают в самом тексте: `[|…|]` или `{|SHOP001:…|}`.
- Тест падает и на пропущенной, и на лишней диагностике, и на ошибке компиляции примера.
- Исправление проверяют парой «до» и «после».
- Генератор проверяют снимком, сборкой результата и проверкой кэша.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| правило или исправление | `CSharpAnalyzerTest`, `CSharpCodeFixTest` |
| созданный текст | снимок |
| созданный код работает | обычный тест проекта, который использует генератор |
| кэш генератора | проверка шагов через `TrackedSteps` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | тесты правила и исправления с разметкой прямо в коде |
| [2. Продвинутая теория](advanced.ru.md) | чтение отчёта об ошибке, настройки, тесты генератора, снимки |
| [3. Экспертная теория](expert.ru.md) | проверка кэша, сборка созданного кода, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 08-testing level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 08-testing level 6` |

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)
