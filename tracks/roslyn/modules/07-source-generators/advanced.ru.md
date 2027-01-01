---
title: "07 · Инкрементальные генераторы: продвинутая теория"
lang: ru
track: roslyn
kind: module
doc: advanced
slug: 07-source-generators
part: 2
tags: [roslyn, source-generators, incremental-generators, code-generation, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 07 · Инкрементальные генераторы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Опыты в одном файле

Как и правила, генератор можно запустить из программы: `CSharpGeneratorDriver` выполняет его над компиляцией. Метод `Run` ниже печатает созданные файлы и диагностики.

## Связанные материалы

- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)
- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [C#: отражение и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники данных

| Источник | Что даёт |
|---|---|
| `SyntaxProvider.ForAttributeWithMetadataName` | объявления с атрибутом; самый быстрый путь |
| `SyntaxProvider.CreateSyntaxProvider` | любые узлы по условию |
| `CompilationProvider` | вся компиляция; меняется при каждой правке |
| `AdditionalTextsProvider` | файлы из `AdditionalFiles` |
| `AnalyzerConfigOptionsProvider` | `.editorconfig` и свойства проекта |
| `ParseOptionsProvider` | версия языка, символы `#if` |
| `MetadataReferencesProvider` | подключённые сборки |

Источники преобразуют операциями, похожими на LINQ:

| Операция | Смысл |
|---|---|
| `Select`, `Where`, `SelectMany` | преобразовать, отобрать, развернуть |
| `Collect` | много значений → один массив |
| `Combine` | добавить второе значение: `(модель, настройки)` |
| `WithComparer` | своё сравнение |
| `WithTrackingName` | имя шага для тестов |

## Преобразование типов со своей диагностикой

Ответ API — часть полей заказа. Копирование пишет генератор, а опечатку в имени поля показывает как ошибку сборки.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

Run(new DtoGenerator(), """
    #nullable enable
    namespace Shop;
    public class Order { public int Id { get; set; } public decimal Total { get; set; } public string? Note { get; set; } }

    [Dto(typeof(Order))]
    public partial record OrderDto(int Id, decimal Total);

    [Dto(typeof(Order))]
    public partial record BadDto(int Id, string Customer);
    """);

static void Run(IIncrementalGenerator generator, string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source, path: "Shop.cs")], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator)
        .RunGeneratorsAndUpdateCompilation(compilation, out Compilation result, out ImmutableArray<Diagnostic> reported);
    foreach (SyntaxTree tree in driver.GetRunResult().GeneratedTrees)
        Console.WriteLine($"// {Path.GetFileName(tree.FilePath)}\n{tree}");
    foreach (Diagnostic diagnostic in reported.Concat(result.GetDiagnostics()).Where(item => item.Severity >= DiagnosticSeverity.Warning))
        Console.WriteLine(diagnostic);
}

[Generator]
class DtoGenerator : IIncrementalGenerator
{
    static readonly DiagnosticDescriptor Missing = new("SHOPGEN01", "No such property", "'{0}' has no property '{1}'", "Mapping", DiagnosticSeverity.Error, true);

    record Model(string Namespace, string Target, string Source, string Arguments, string? Missing);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(output => output.AddSource("DtoAttribute.g.cs",
            "[System.AttributeUsage(System.AttributeTargets.Class)] internal sealed class DtoAttribute(System.Type source) : System.Attribute { public System.Type Source => source; }"));

        var models = context.SyntaxProvider.ForAttributeWithMetadataName("DtoAttribute",
            (node, _) => node is RecordDeclarationSyntax,
            (match, _) => Read((INamedTypeSymbol)match.TargetSymbol, (INamedTypeSymbol)match.Attributes[0].ConstructorArguments[0].Value!));

        context.RegisterSourceOutput(models, (output, model) =>
        {
            if (model.Missing is not null)
            {
                output.ReportDiagnostic(Diagnostic.Create(Missing, Location.None, model.Source, model.Missing));
                return;
            }
            output.AddSource($"{model.Target}.g.cs", $$"""
                // <auto-generated/>
                namespace {{model.Namespace}};
                partial record {{model.Target}}
                {
                    public static {{model.Target}} From({{model.Source}} source) => new({{model.Arguments}});
                }
                """);
        });
    }

    static Model Read(INamedTypeSymbol target, INamedTypeSymbol source)
    {
        var known = source.GetMembers().OfType<IPropertySymbol>().Select(item => item.Name).ToHashSet();
        var wanted = target.InstanceConstructors.First(item => item.Parameters.Length > 1).Parameters.Select(item => item.Name).ToArray();
        return new(target.ContainingNamespace.ToDisplayString(), target.Name,
            source.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            string.Join(", ", wanted.Select(name => $"source.{name}")),
            wanted.FirstOrDefault(name => !known.Contains(name)));
    }
}
```

```text
// DtoAttribute.g.cs
[System.AttributeUsage(System.AttributeTargets.Class)] internal sealed class DtoAttribute(System.Type source) : System.Attribute { public System.Type Source => source; }
// OrderDto.g.cs
// <auto-generated/>
namespace Shop;
partial record OrderDto
{
    public static OrderDto From(global::Shop.Order source) => new(source.Id, source.Total);
}
error SHOPGEN01: 'global::Shop.Order' has no property 'Customer'
```

- Аргумент атрибута доступен как символ: `ConstructorArguments[0].Value`.
- `OrderDto` объявлен `partial`, поэтому генератор дополнил его методом `From`.
- Имя источника записано полностью, с `global::`: оно не зависит от `using` и соседних имён.
- Для `BadDto` файла нет, зато есть понятная ошибка. Без неё компилятор указал бы на строку созданного файла.
- `Location.None` упрощает пример. В настоящем генераторе в модель кладут путь и границы текста (`FilePath`, `TextSpan`, `LinePositionSpan`) и собирают `Location.Create` при выводе: сам `Location` удерживает дерево в памяти.

Часто диагностику выносят в отдельный анализатор, а генератор на неверных данных молчит: анализатор проще и не влияет на кэш.

## Файлы проекта

Тексты магазина лежат в `texts.txt`. Генератор превращает их в константы: опечатка в ключе станет ошибкой компиляции.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

var compilation = CSharpCompilation.Create("Shop");
GeneratorDriver driver = CSharpGeneratorDriver.Create(new TextsGenerator())
    .AddAdditionalTexts([new MemoryText("texts.txt", "Cart=Your cart\nPay=Pay now"), new MemoryText("readme.md", "# Shop")]);
Console.WriteLine(driver.RunGenerators(compilation).GetRunResult().GeneratedTrees.Single());

[Generator]
class TextsGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<string> texts = context.AdditionalTextsProvider
            .Where(file => Path.GetFileName(file.Path) == "texts.txt")
            .Select((file, token) => file.GetText(token)?.ToString() ?? "");

        context.RegisterSourceOutput(texts.Collect(), (output, all) =>
        {
            var lines = all.SelectMany(text => text.Split('\n')).Where(line => line.Contains('='));
            var fields = lines.Select(line => line.Split('=', 2)).Select(pair => $"    public const string {pair[0]} = {SymbolDisplay.FormatLiteral(pair[1].Trim(), quote: true)};");
            output.AddSource("Texts.g.cs", $"static class Texts\n{{\n{string.Join("\n", fields)}\n}}");
        });
    }
}

// Stands for <AdditionalFiles Include="texts.txt" />.
class MemoryText(string path, string text) : AdditionalText
{
    public override string Path => path;
    public override SourceText GetText(CancellationToken token = default) => SourceText.From(text);
}
```

```text
static class Texts
{
    public const string Cart = "Your cart";
    public const string Pay = "Pay now";
}
```

- В проекте файл подключают строкой `<AdditionalFiles Include="texts.txt" />`.
- `SymbolDisplay.FormatLiteral` экранирует кавычки и переводы строк. Вставлять чужой текст в код без этого нельзя.
- `Collect` нужен, потому что файл результата один. Чужой `readme.md` отброшен.

## Свойства проекта

Чтобы генератор узнал свойство из `.csproj`, его открывают:

```xml
<PropertyGroup>
  <ShopTextPrefix>Shop</ShopTextPrefix>
</PropertyGroup>
<ItemGroup>
  <CompilerVisibleProperty Include="ShopTextPrefix" />
</ItemGroup>
```

В коде: `options.GlobalOptions.TryGetValue("build_property.ShopTextPrefix", out string? value)`.

## Какой код выпускать

- Полные имена с `global::`.
- `#nullable enable` в начале, если есть допускающие `null` типы: в созданном коде проектная настройка не действует.
- `internal`, если тип не нужен снаружи.
- Строка-шаблон `$$"""…"""` удобнее деревьев и `NormalizeWhitespace`: быстрее и читается как результат.
- Одинаковый вход — одинаковый текст: без дат, случайных чисел и порядка из словаря.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| символ или узел в модели | повтор работы, память | строки и числа |
| массив или `List<T>` в модели | сравнение по ссылке, кэш не работает | обёртка с поэлементным сравнением |
| `CompilationProvider` ради одного типа | запуск при каждой правке | `ForAttributeWithMetadataName` |
| `ISourceGenerator` | устарел, нет кэша | `IIncrementalGenerator` |
| время в заголовке файла | лишние изменения | ничего изменчивого |

## Источники

- [Incremental generators](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.md)
- [Incremental generators cookbook](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md)
- [IncrementalGeneratorInitializationContext](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.incrementalgeneratorinitializationcontext)
