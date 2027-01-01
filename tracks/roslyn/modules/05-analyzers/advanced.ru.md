---
title: "05 · Анализаторы: продвинутая теория"
lang: ru
track: roslyn
kind: module
doc: advanced
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 05 · Анализаторы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Опыты в одном файле

Создавать два проекта ради пробы долго. Правило можно запустить прямо из программы: `WithAnalyzers` добавляет его к компиляции. В примерах ниже это делает метод `Check`. Строка `#:property RunAnalyzers=false` отключает проверку самого примера: он намеренно нарушает правила для настоящих анализаторов.

## На что подписаться

| Метод | Вызывается | Для чего |
|---|---|---|
| `RegisterSyntaxNodeAction` | на каждый узел вида | форма: пустой `catch` |
| `RegisterSyntaxTreeAction` | на файл, без типов | длина строк, заголовок |
| `RegisterSymbolAction` | на тип, метод, свойство | имена, подписи |
| `RegisterOperationAction` | на операцию | вызовы, присваивания, преобразования |
| `RegisterOperationBlockAction` | на тело метода | правила о методе в целом |
| `RegisterSemanticModelAction` | на файл с типами | обход всего файла |
| `RegisterCompilationStartAction` | в начале | найти типы, завести состояние |
| `RegisterCompilationEndAction` | в конце | выводы по всей программе |

Чем уже подписка, тем дешевле правило: компилятор сам отберёт нужные места.

## Настройки правила

Предел для числа параметров у каждой команды свой. Его читают из `.editorconfig`.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

string source = "class Cart { void Add(int id, int count, string coupon) { } void Clear() { } }";
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SyntaxTree tree = CSharpSyntaxTree.ParseText(source, path: "/shop/Cart.cs");
var compilation = CSharpCompilation.Create("Shop", [tree], references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

foreach (string config in new[] { "", "shop.max_parameters = 2" })
{
    var file = AnalyzerConfig.Parse($"root = true\n[*.cs]\n{config}\n", "/shop/.editorconfig");
    var options = new AnalyzerOptions([], new ConfigProvider(AnalyzerConfigSet.Create(new[] { file })));
    var found = await compilation.WithAnalyzers([new ParameterCountAnalyzer()], options).GetAnalyzerDiagnosticsAsync();
    Console.WriteLine($"[{config}] {string.Join("; ", found.Select(item => item.GetMessage()))}");
}

[DiagnosticAnalyzer(LanguageNames.CSharp)]
class ParameterCountAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP003", "Too many parameters", "'{0}' has {1} parameters, the limit is {2}", "Design", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterSymbolAction(Check, SymbolKind.Method);
    }

    static void Check(SymbolAnalysisContext context)
    {
        var method = (IMethodSymbol)context.Symbol;
        SyntaxTree? tree = method.Locations[0].SourceTree;
        if (tree is null || method.MethodKind != MethodKind.Ordinary) return;
        AnalyzerConfigOptions options = context.Options.AnalyzerConfigOptionsProvider.GetOptions(tree);
        int limit = options.TryGetValue("shop.max_parameters", out string? text) && int.TryParse(text, out int value) ? value : 4;
        if (method.Parameters.Length > limit)
            context.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name, method.Parameters.Length, limit));
    }
}

// The compiler does this itself; only the experiment needs it.
class ConfigProvider(AnalyzerConfigSet set) : AnalyzerConfigOptionsProvider
{
    public override AnalyzerConfigOptions GlobalOptions => new Options(ImmutableDictionary<string, string>.Empty);
    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => new Options(set.GetOptionsForSourcePath(tree.FilePath).AnalyzerOptions);
    public override AnalyzerConfigOptions GetOptions(AdditionalText file) => GlobalOptions;
    class Options(ImmutableDictionary<string, string> values) : AnalyzerConfigOptions
    {
        public override bool TryGetValue(string key, out string value) => values.TryGetValue(key, out value!);
    }
}
```

```text
[]
[shop.max_parameters = 2] 'Add' has 3 parameters, the limit is 2
```

- `GetOptions(tree)` возвращает настройки для этого файла: в тестах предел можно поднять отдельным разделом.
- Неверное значение не должно ронять правило: есть значение по умолчанию.
- Ключ начинают с имени набора, чтобы не столкнуться с чужим.
- Класс `ConfigProvider` нужен только опыту; при сборке то же делает компилятор.

Параметры проекта читают из `GlobalOptions` ключом `build_property.ИмяСвойства`; свойство перечисляют в `CompilerVisibleProperty`.

## Вывод по всей программе

«От этого класса никто не наследуется» нельзя решить, видя один файл. Состояние собирают за время компиляции, а вывод делают в конце.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Concurrent;

await Check("""
    class Order { }
    class Gift : Order { }
    class Cart { }
    sealed class Clock { }
    """, new SealedAnalyzer());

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
class SealedAnalyzer : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("SHOP004", "Class can be sealed", "Nobody inherits '{0}'", "Design",
        DiagnosticSeverity.Info, true, customTags: WellKnownDiagnosticTags.CompilationEnd);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            var open = new ConcurrentBag<INamedTypeSymbol>();
            var bases = new ConcurrentDictionary<ISymbol, bool>(SymbolEqualityComparer.Default);
            start.RegisterSymbolAction(symbol =>
            {
                var type = (INamedTypeSymbol)symbol.Symbol;
                if (type is { TypeKind: TypeKind.Class, IsSealed: false, IsAbstract: false, IsStatic: false }) open.Add(type);
                if (type.BaseType is { } parent) bases[parent.OriginalDefinition] = true;
            }, SymbolKind.NamedType);
            start.RegisterCompilationEndAction(end =>
            {
                foreach (INamedTypeSymbol type in open)
                    if (!bases.ContainsKey(type))
                        end.ReportDiagnostic(Diagnostic.Create(Rule, type.Locations[0], type.Name));
            });
        });
    }
}
```

```text
Shop.cs(2,7): info SHOP004: Nobody inherits 'Gift'
Shop.cs(3,7): info SHOP004: Nobody inherits 'Cart'
```

- Хранилища созданы **внутри** `RegisterCompilationStartAction`: у каждой компиляции свои. Поле класса смешало бы соседние проекты.
- Правила вызываются параллельно, поэтому коллекции потокобезопасные.
- Пометка `CompilationEnd` сообщает редактору: это дорогая диагностика. Её показывают при полной проверке, а не во время набора.
- Класс может унаследовать другая сборка. Открытые классы библиотеки такое правило трогать не должно.

## Подавление

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

await Check("""
    class Order
    {
        void A() { try { } catch { } }
    #pragma warning disable SHOP001 // the cache is optional
        void B() { try { } catch { } }
    #pragma warning restore SHOP001
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "SHOP001", Justification = "best effort")]
        void C() { try { } catch { } }
    }
    """, new EmptyCatchAnalyzer());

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
Shop.cs(3,24): warning SHOP001: The error is swallowed
```

| Способ | Область |
|---|---|
| `#pragma warning disable` | участок файла |
| `[SuppressMessage]` с `Justification` | член или тип |
| `.editorconfig`: `severity = none` | файлы по маске |
| `<NoWarn>` | проект |
| `DiagnosticSuppressor` | программно: подавить чужое правило по условию |

Требуйте причину рядом с подавлением. Ненужные `#pragma` находит правило `IDE0079`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| состояние в поле | данные чужой компиляции, гонка | `RegisterCompilationStartAction` |
| подписка на файл и полный обход | тормозит редактор | узкая подписка |
| `GetTypeByMetadataName` на каждый узел | медленно | один раз в начале |
| чтение файлов, сеть | запрещено, непредсказуемо | `AdditionalFiles` |
| предупреждение на сгенерированный код | никто не исправит | `GeneratedCodeAnalysisFlags.None` |

## Связанные материалы

- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)
- [C#: современный C#](../../../csharp/modules/11-modern-csharp/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Analyzer actions semantics](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Analyzer%20Actions%20Semantics.md)
- [Suppress code analysis warnings](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/suppress-warnings)
- [AnalyzerConfigOptionsProvider](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnostics.analyzerconfigoptionsprovider)
