---
title: "05 · Анализаторы: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 05 · Анализаторы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Когда анализатор падает

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

await Check("class Order { int Total() => 5; }", new LongMethodAnalyzer());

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
class LongMethodAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP005", "Long method", "Too long", "Design", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            if (((MethodDeclarationSyntax)node.Node).Body!.Statements.Count > 30)
                node.ReportDiagnostic(Diagnostic.Create(Rule, node.Node.GetLocation()));
        }, SyntaxKind.MethodDeclaration);
    }
}
```

```text
warning AD0001: Analyzer 'LongMethodAnalyzer' threw an exception of type 'System.NullReferenceException' with message 'Object reference not set to an instance of an object.'.
Exception occurred with following context:
Compilation: Shop
SyntaxTree: Shop.cs
SyntaxNode: int Total() => 5; [MethodDeclarationSyntax]@[14..31) (0,14)-(0,31)

System.NullReferenceException: Object reference not set to an instance of an object.
   at LongMethodAnalyzer.<>c.<Initialize>b__3_0(SyntaxNodeAnalysisContext node) in app.cs:line 33
   at Microsoft.CodeAnalysis.Diagnostics.AnalyzerExecutor.<>c__55`1.<ExecuteSyntaxNodeAction>b__55_0(ValueTuple`2 data)
   at Microsoft.CodeAnalysis.Diagnostics.AnalyzerExecutor.ExecuteAndCatchIfThrows_NoLock[TArg](DiagnosticAnalyzer analyzer, Action`1 analyze, TArg argument, Nullable`1 info, CancellationToken cancellationToken)
-----

Suppress the following diagnostics to disable this analyzer: SHOP005
```

Исключение не ломает сборку: компилятор ловит его, сообщает `AD0001` и больше не вызывает это правило в компиляции. Опасность в тишине: предупреждение `AD0001` не читают, а правило не работает. В CI его делают ошибкой: `dotnet_diagnostic.AD0001.severity = error`.

Здесь причина — метод со стрелкой: `Body` равно `null`.

## Выполнение

- Анализатор создаётся один раз на процесс компилятора и служит многим компиляциям. Поэтому поля должны быть неизменяемыми.
- Порядок вызовов не определён. Гарантировано одно: действие в конце компиляции — после всех остальных.
- `context.CancellationToken` в редакторе срабатывает постоянно: пользователь продолжил печатать. Передавайте его дальше.
- В редакторе работает частичная проверка: только открытые файлы. Правила с `CompilationEnd` ждут полной.
- Файлы нельзя читать напрямую: сборка теряет воспроизводимость и кэш. Нужные данные передают как `AdditionalFiles`.

## Пример ревью

В PR добавлено правило `SHOP006`: вместо сравнения `Count()` с нулём использовать `Any()`. Замечания к классу `BadAnyAnalyzer` ниже:

1. **Важно.** `node.Node.ToString().Contains(…)`: текст вместо смысла. Запись `0 == items.Count()` пропущена, а собственный метод `Basket.Count()` ложно обвинён.
2. **Важно.** Поле `model` изменяется из нескольких потоков и удерживает компиляцию в памяти. К тому же оно не используется.
3. **Важно.** Подписка только на `==`: сравнение `> 0` не найдено.
4. **Мелочь.** Сообщение «Use Any()» не объясняет причину.

Исправление и вывод обоих вариантов:

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

const string Source = """
    using System.Collections.Generic;
    using System.Linq;
    class Cart
    {
        bool A(List<int> items) => items.Count() == 0;
        bool B(List<int> items) => 0 == items.Count();
        bool C(Basket basket) => basket.Count() == 0;
        bool D(IEnumerable<int> items) => items.Count() > 0;
    }
    class Basket { public int Count() => 0; }
    """;
Console.WriteLine("--- before");
await Check(Source, new BadAnyAnalyzer());
Console.WriteLine("--- after");
await Check(Source, new AnyAnalyzer());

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
class BadAnyAnalyzer : DiagnosticAnalyzer
{
    private SemanticModel? model;
    static readonly DiagnosticDescriptor Rule = new("SHOP006", "Use Any", "Use Any()", "Performance", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            model = node.SemanticModel;
            if (node.Node.ToString().Contains(".Count() == 0"))
                node.ReportDiagnostic(Diagnostic.Create(Rule, node.Node.GetLocation()));
        }, SyntaxKind.EqualsExpression);
    }
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class AnyAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP006", "Use Any", "Use Any() instead of comparing Count() with zero", "Performance", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            if (start.Compilation.GetTypeByMetadataName("System.Linq.Enumerable") is not { } enumerable) return;
            start.RegisterOperationAction(operation =>
            {
                var binary = (IBinaryOperation)operation.Operation;
                if (binary.OperatorKind is not (BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.GreaterThan)) return;
                if (IsCount(binary.LeftOperand) && IsZero(binary.RightOperand) || IsZero(binary.LeftOperand) && IsCount(binary.RightOperand))
                    operation.ReportDiagnostic(Diagnostic.Create(Rule, binary.Syntax.GetLocation()));
            }, OperationKind.Binary);

            bool IsCount(IOperation operand) =>
                operand is IInvocationOperation { TargetMethod: { Name: "Count" } method }
                && SymbolEqualityComparer.Default.Equals(method.ContainingType, enumerable);
            static bool IsZero(IOperation operand) => operand.ConstantValue is { HasValue: true, Value: 0 };
        });
    }
}
```

```text
--- before
Shop.cs(5,32): warning SHOP006: Use Any()
Shop.cs(7,30): warning SHOP006: Use Any()
--- after
Shop.cs(5,32): warning SHOP006: Use Any() instead of comparing Count() with zero
Shop.cs(6,32): warning SHOP006: Use Any() instead of comparing Count() with zero
Shop.cs(8,39): warning SHOP006: Use Any() instead of comparing Count() with zero
```

У исправленного правила три верных места и ни одного ложного. Для `List<int>` ещё лучше `items.Count == 0`, без LINQ: так советует встроенное `CA1860`.

## Справочник: `DiagnosticDescriptor`

| Поле | Назначение |
|---|---|
| `id` | код: буквы и цифры, с приставкой набора |
| `title` | короткое название для списков |
| `messageFormat` | текст с `{0}`; одно предложение без точки в конце |
| `category` | группа: `Design`, `Performance`, `Reliability` |
| `defaultSeverity` | важность без настроек |
| `isEnabledByDefault` | включено ли сразу |
| `description` | подробности |
| `helpLinkUri` | страница правила |
| `customTags` | `Unnecessary` — бледный текст, `CompilationEnd`, `NotConfigurable` |

У `Diagnostic.Create` есть ещё `additionalLocations` (связанные места) и `properties` — словарь для исправления кода.

## Как решается важность

По возрастанию приоритета: значение из описания; `AnalysisLevel` и `AnalysisMode`; глобальный файл настроек; `dotnet_analyzer_diagnostic.severity`; то же для категории; `dotnet_diagnostic.ID.severity`. Затем `TreatWarningsAsErrors` превращает предупреждения в ошибки, а подавление в коде убирает остальное. ⚠️ Раздел `.editorconfig` ближе к файлу побеждает дальний.

## Подвохи

- **`DiagnosticSeverity.Hidden` и `Info`** не видны в выводе `dotnet build`.
- **Двойной отчёт:** частичный класс вызывает действие символа один раз, но `Locations` несколько.
- **`RegisterSymbolAction(…, SymbolKind.Method)`** не получает локальные функции и лямбды.
- **Верхнеуровневый код** — метод без узла `MethodDeclarationSyntax`.
- **Зависимости анализатора** не подтягиваются сами: лишняя библиотека рядом с правилом даёт `CS8032` и «правило не загружено».
- **Код с ошибками:** операции содержат `IInvalidOperation`; проверяйте `null` и не предполагайте полноту.

## Вопросы с собеседований

<details>
<summary>Зачем анализатору `netstandard2.0`?</summary>

Его загружают разные компиляторы: `dotnet` на современном .NET и Visual Studio на .NET Framework.

</details>

<details>
<summary>Почему нельзя хранить состояние в полях?</summary>

Один экземпляр обслуживает много компиляций и вызывается параллельно. Состояние создают в начале компиляции.

</details>

<details>
<summary>Что происходит при исключении в правиле?</summary>

Предупреждение `AD0001`, правило отключается до конца компиляции, сборка продолжается.

</details>

<details>
<summary>Чем `RegisterOperationAction` лучше узлов?</summary>

Одна операция для разных записей, сразу с символами; работает и для Visual Basic.

</details>

<details>
<summary>Как сделать правило «для всей программы»?</summary>

Собирать данные действиями внутри `RegisterCompilationStartAction`, сообщить в `RegisterCompilationEndAction`.

</details>

<details>
<summary>Почему правило не видно в редакторе, но есть в сборке?</summary>

Это диагностика конца компиляции, или редактор держит старую версию сборки, или включена проверка только открытых файлов.

</details>

<details>
<summary>Как передать правилу файл с данными?</summary>

`<AdditionalFiles Include="…" />`, в коде — `context.Options.AdditionalFiles`.

</details>

<details>
<summary>Как внедрить правило в проект с тысячей нарушений?</summary>

Предупреждение или `suggestion`, массовое исправление, затем `error`; либо строгость только для новых папок через `.editorconfig`.

</details>

<details>
<summary>Чем свой анализатор лучше регулярного выражения в CI?</summary>

Понимает типы, виден до коммита, предлагает исправление, не путает код со строками.

</details>

<details>
<summary>Как измерить цену правила?</summary>

`dotnet build -p:ReportAnalyzer=true -v:detailed`: в выводе время каждого анализатора.

</details>

## Чек-лист code review

- Нет изменяемых полей, коллекции потокобезопасны.
- Подписка узкая, дешёвые проверки — первыми.
- Сравниваются символы, а не текст.
- Сгенерированный код пропускается.
- Сообщение говорит, что сделать.
- Есть тесты на ложные срабатывания и код с ошибками.
- Код правила уникален, есть страница с объяснением.

## Связанные материалы

- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)
- [C#: современный C#](../../../csharp/modules/11-modern-csharp/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Analyzer actions semantics](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Analyzer%20Actions%20Semantics.md)
- [DiagnosticDescriptor](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnosticdescriptor)
- [Configuration files for code analysis rules](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/configuration-files)
- [Consider the analyzer's performance: ReportAnalyzer](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Report%20Analyzer%20Format.md)
