---
title: "09 · Производительность: продвинутая теория"
lang: ru
track: roslyn
kind: module
doc: advanced
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 09 · Производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Массив, который сравнивается по элементам

```csharp
using System.Collections;
using System.Collections.Immutable;

var first = new Model("Cart", new(["Id", "Total"]));
var second = new Model("Cart", new(["Id", "Total"]));
Console.WriteLine(first == second);
Console.WriteLine(first.GetHashCode() == second.GetHashCode());
Console.WriteLine(first == new Model("Cart", new(["Id"])));
Console.WriteLine(default(EquatableArray<string>) == new EquatableArray<string>([]));

record Model(string Name, EquatableArray<string> Properties);

readonly record struct EquatableArray<T>(ImmutableArray<T> Items) : IEnumerable<T> where T : IEquatable<T>
{
    private ReadOnlySpan<T> Span => Items.IsDefault ? [] : Items.AsSpan();
    public bool Equals(EquatableArray<T> other) => Span.SequenceEqual(other.Span);
    public override int GetHashCode()
    {
        int hash = 17;
        foreach (T item in Span) hash = unchecked(hash * 31 + (item?.GetHashCode() ?? 0));
        return hash;
    }
    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)(Items.IsDefault ? [] : Items)).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
```

```text
True
True
False
True
```

- `Equals` сравнивает элементы, поэтому модель узнаётся.
- `GetHashCode` обязан быть согласован: равные значения — равные числа.
- `default` у `ImmutableArray<T>` не равен пустому и падает при обращении; свойство `Span` это скрывает.
- Элементы тоже должны сравниваться по содержимому: `EquatableArray<Property>`, где `Property` — `record`.

В проекте генератора для `netstandard2.0` часть API отсутствует: вместо `IEnumerable` со span пишут цикл по `Items`.

## Цена отбора

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var trees = Enumerable.Range(0, 200).Select(n => CSharpSyntaxTree.ParseText(n % 20 == 0 ? $"[Map] class Type{n} {{ }}" : $"class Type{n} {{ }}")).ToList();
trees.Add(CSharpSyntaxTree.ParseText("class MapAttribute : System.Attribute { }"));
var compilation = CSharpCompilation.Create("Shop", trees, [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)]);

Count("any class        ", node => node is ClassDeclarationSyntax, byAttribute: false);
Count("class with a list", node => node is ClassDeclarationSyntax { AttributeLists.Count: > 0 }, byAttribute: false);
Count("by the attribute ", node => true, byAttribute: true);

void Count(string title, Func<SyntaxNode, bool> filter, bool byAttribute)
{
    int checks = 0, transforms = 0;
    bool Predicate(SyntaxNode node) { checks++; return filter(node); }
    string Transform(SyntaxNode node) { transforms++; return ((ClassDeclarationSyntax)node).Identifier.Text; }

    var generator = new Selecting(context => byAttribute
        ? context.SyntaxProvider.ForAttributeWithMetadataName("MapAttribute", (node, _) => Predicate(node), (match, _) => Transform(match.TargetNode))
        : context.SyntaxProvider.CreateSyntaxProvider((node, _) => Predicate(node), (match, _) => Transform(match.Node)));
    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator).RunGenerators(compilation);
    string first = $"{checks,4} + {transforms,3}";
    checks = transforms = 0;
    driver.RunGenerators(compilation.ReplaceSyntaxTree(trees[1], CSharpSyntaxTree.ParseText("class Type1 { int id; }")));
    Console.WriteLine($"{title}  first run: {first}   after an edit: {checks,2} + {transforms,3}");
}

[Generator]
class Selecting(Func<IncrementalGeneratorInitializationContext, IncrementalValuesProvider<string>> select) : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(select(context), (output, name) => output.AddSource($"{name}.g.cs", "// text"));
}
```

```text
any class          first run:  437 + 201   after an edit:  6 + 201
class with a list  first run:  437 +  10   after an edit:  6 +  10
by the attribute   first run:   10 +  10   after an edit:  0 +  10
```

В строке — вызовы `predicate` и `transform`. Выводы:

- `predicate` повторяется только для изменённого файла. Он вызывается на **каждый** узел, поэтому в нём допустимы лишь проверки вида и формы.
- `transform` повторяется для **всех** отобранных узлов: смысл узла мог измениться из-за другого файла. Значит, отбор должен быть строгим.
- `ForAttributeWithMetadataName` просматривает файл сам и по короткому имени атрибута отбрасывает файлы без него; ваш код вызван только для помеченных типов.

## Быстрый анализатор

Оба правила находят `Math.Max`. Первое спрашивает о смысле каждого имени и строит строку, второе подписано на вызовы, сначала сверяет имя и затем символ.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
string body = string.Concat(Enumerable.Repeat("total += System.Math.Max(total, 1); ", 50));
var trees = Enumerable.Range(0, 300).Select(n => CSharpSyntaxTree.ParseText($"class Type{n} {{ int Run() {{ int total = 0; {body} return total; }} }}"));
var compilation = CSharpCompilation.Create("Shop", trees, references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

DiagnosticAnalyzer[] analyzers = [new SlowAnalyzer(), new FastAnalyzer()];
var options = new CompilationWithAnalyzersOptions(new AnalyzerOptions([]), onAnalyzerException: null, concurrentAnalysis: false, logAnalyzerExecutionTime: true);
AnalysisResult result = await compilation.WithAnalyzers([.. analyzers], options).GetAnalysisResultAsync(default);

var time = analyzers.ToDictionary(item => item, item => result.AnalyzerTelemetryInfo[item].ExecutionTime);
foreach (var analyzer in analyzers)
    Console.WriteLine($"{analyzer.GetType().Name}: {result.GetAllDiagnostics(analyzer).Length} diagnostics");
Console.WriteLine($"the slow one takes at least 3 times longer: {time[analyzers[0]] > 3 * time[analyzers[1]]}");

abstract class MaxAnalyzer(string id) : DiagnosticAnalyzer
{
    protected DiagnosticDescriptor Rule { get; } = new(id, "Max", "Math.Max is called", "Demo", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class SlowAnalyzer() : MaxAnalyzer("SHOP030")
{
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            ISymbol? symbol = node.SemanticModel.GetSymbolInfo(node.Node).Symbol;
            if (node.Node is InvocationExpressionSyntax && symbol is not null && symbol.ToDisplayString().StartsWith("System.Math.Max"))
                node.ReportDiagnostic(Diagnostic.Create(Rule, node.Node.GetLocation()));
        }, SyntaxKind.InvocationExpression, SyntaxKind.IdentifierName, SyntaxKind.SimpleMemberAccessExpression);
    }
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class FastAnalyzer() : MaxAnalyzer("SHOP031")
{
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            INamedTypeSymbol? math = start.Compilation.GetTypeByMetadataName("System.Math");
            start.RegisterOperationAction(operation =>
            {
                IMethodSymbol method = ((Microsoft.CodeAnalysis.Operations.IInvocationOperation)operation.Operation).TargetMethod;
                if (method.Name == "Max" && SymbolEqualityComparer.Default.Equals(method.ContainingType, math))
                    operation.ReportDiagnostic(Diagnostic.Create(Rule, operation.Operation.Syntax.GetLocation()));
            }, OperationKind.Invocation);
        });
    }
}
```

```text
SlowAnalyzer: 15000 diagnostics
FastAnalyzer: 15000 diagnostics
the slow one takes at least 3 times longer: True
```

Приёмы по убыванию пользы:

1. Узкая подписка: нужный вид операции или узла.
2. Дешёвое — первым: имя, число аргументов, затем символ.
3. Типы ищут один раз в `RegisterCompilationStartAction`; нет типа — не подписываться вовсе.
4. Символы сравнивают через `SymbolEqualityComparer`, без `ToDisplayString()`.
5. Без LINQ и лишних объектов на горячем пути.

`logAnalyzerExecutionTime` удобно использовать в тесте-сравнении, но сравнивать нужно отношение, а не миллисекунды.

## Порядок в конвейере

- `Select` с уменьшением данных ставят как можно раньше: после каждого шага сравнение может остановить работу.
- `Combine` с `CompilationProvider` отменяет кэш: пара новая всегда. Сначала извлеките нужное: `CompilationProvider.Select((c, _) => c.AssemblyName)`.
- Настройки: `AnalyzerConfigOptionsProvider.Select(...)` до одного значения и только затем `Combine`.
- Диагностики и код выпускайте двумя отдельными выводами: сдвиг строки меняет место диагностики, но не код.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `List<T>`, массив, `ImmutableArray<T>` в модели | кэш не работает | `EquatableArray<T>` |
| `Location` в модели | меняется от пустой строки выше | отдельный вывод для диагностик |
| `NormalizeWhitespace()` | медленно на больших файлах | готовый текст с отступами |
| семантика в `predicate` | недоступна, обходят замыканием | только форма |
| `Combine(CompilationProvider)` | всё заново | сначала `Select` |

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)
- [08 · Тестирование](../08-testing/overview.ru.md)

## Источники

- [Incremental generators cookbook](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md)
- [CompilationWithAnalyzersOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnostics.compilationwithanalyzersoptions)
- [AnalyzerTelemetryInfo](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnostics.telemetry.analyzertelemetryinfo)
