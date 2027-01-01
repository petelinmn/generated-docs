---
title: "Упражнения: 05 · Анализаторы"
lang: ru
track: roslyn
kind: module
doc: exercises
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Анализаторы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. async void

**Задача:** запретите `async void` у методов и локальных функций.

<details>
<summary>Подсказка</summary>

Две подписки: на символ метода и на операцию локальной функции. У `IMethodSymbol` есть `IsAsync` и `ReturnsVoid`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

await Check("""
    using System.Threading.Tasks;
    class Order { async void Save() { await Task.Delay(1); } async Task Load() { await Task.Delay(1); } void Run() { async void Local() => await Task.Delay(1); Local(); } }
    """, new AsyncVoidAnalyzer());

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
class AsyncVoidAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP010", "async void", "'{0}' must return Task", "Reliability", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(symbol =>
        {
            if (symbol.Symbol is IMethodSymbol { IsAsync: true, ReturnsVoid: true } method)
                symbol.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name));
        }, SymbolKind.Method);
        context.RegisterOperationAction(operation =>
        {
            var method = ((ILocalFunctionOperation)operation.Operation).Symbol;
            if (method is { IsAsync: true, ReturnsVoid: true })
                operation.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name));
        }, OperationKind.LocalFunction);
    }
}
```

```text
Shop.cs(2,26): warning SHOP010: 'Save' must return Task
Shop.cs(2,125): warning SHOP010: 'Local' must return Task
```

В приложениях с окнами обработчики событий бывают `async void` законно: пропускайте методы с параметрами `(object, EventArgs)`.

</details>

## 2. Деньги — decimal

**Задача:** предупредите о свойствах `…Price` и `…Cost` типа `double` или `float`, в том числе допускающих `null`.

<details>
<summary>Подсказка</summary>

`double?` — это `Nullable<double>`: тип лежит в `TypeArguments[0]`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

await Check("""
    class Product { public double Price { get; set; } public decimal Cost { get; set; } public double? OldPrice { get; set; } public double Weight { get; set; } }
    """, new MoneyAnalyzer());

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
class MoneyAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP011", "Money is decimal", "'{0}' looks like money, use decimal", "Design", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(symbol =>
        {
            var property = (IPropertySymbol)symbol.Symbol;
            ITypeSymbol type = property.Type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
                ? nullable.TypeArguments[0] : property.Type;
            if (type.SpecialType is SpecialType.System_Double or SpecialType.System_Single
                && (property.Name.EndsWith("Price") || property.Name.EndsWith("Cost")))
                symbol.ReportDiagnostic(Diagnostic.Create(Rule, property.Locations[0], property.Name));
        }, SymbolKind.Property);
    }
}
```

```text
Shop.cs(1,31): warning SHOP011: 'Price' looks like money, use decimal
Shop.cs(1,100): warning SHOP011: 'OldPrice' looks like money, use decimal
```

</details>

## 3. Внедрение правила

**Задача:** в старом проекте 800 нарушений `SHOP002`. Составьте план, при котором новые нарушения не появляются, а сборка не останавливается.

<details>
<summary>Подсказка</summary>

`.editorconfig` действует на папки; строгость можно повышать частями.

</details>

<details>
<summary>Решение</summary>

1. Включить правило как `suggestion`: команда видит его в редакторе.
2. Для новых папок сразу `error` отдельным разделом `.editorconfig`.
3. Написать исправление и применить его по проектам, каждый — отдельным коммитом с проверкой тестами.
4. В очищенных папках поднимать до `error`.
5. В конце один раздел для всего кода; исключения — с `Justification`.

</details>

## 4. Слои приложения

**Задача:** код из `Shop.Domain` не должен упоминать типы из `Shop.Database`. Сделайте это ошибкой.

<details>
<summary>Подсказка</summary>

Проверяйте имена (`IdentifierName`): где они стоят, скажет `ContainingSymbol`, на что указывают — модель.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

await Check("""
    namespace Shop.Domain { class Order { Shop.Database.Connection connection; } class Cart { int count; } }
    namespace Shop.Database { class Connection { Shop.Domain.Cart cart; } }
    """, new LayerAnalyzer());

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
class LayerAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP012", "Layers", "The domain must not use '{0}'", "Architecture", DiagnosticSeverity.Error, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSyntaxNodeAction(node =>
        {
            if (node.ContainingSymbol?.ContainingNamespace.ToDisplayString().StartsWith("Shop.Domain") != true) return;
            if (node.SemanticModel.GetSymbolInfo(node.Node, node.CancellationToken).Symbol is INamedTypeSymbol type
                && type.ContainingNamespace.ToDisplayString().StartsWith("Shop.Database"))
                node.ReportDiagnostic(Diagnostic.Create(Rule, node.Node.GetLocation(), type.ToDisplayString()));
        }, SyntaxKind.IdentifierName);
    }
}
```

```text
Shop.cs(1,53): error SHOP012: The domain must not use 'Shop.Database.Connection'
```

Обратное направление разрешено. Имена пространств стоит вынести в `.editorconfig`. Если слои — разные проекты, проще не добавлять ссылку между ними.

</details>
