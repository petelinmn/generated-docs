---
title: "07 · Инкрементальные генераторы: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 07-source-generators
part: 2
tags: [roslyn, source-generators, incremental-generators, code-generation, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 07 · Инкрементальные генераторы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Когда генератор падает

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

Run(new BrokenGenerator(), "class Cart { } class Order { }");
Run(new SameNameGenerator(), "class Cart { } class Order { }");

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
class BrokenGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(context.CompilationProvider, (output, compilation) =>
            output.AddSource("Total.g.cs", $"// {compilation.GetTypeByMetadataName("Missing")!.Name}"));
}

[Generator]
class SameNameGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var names = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => ((ClassDeclarationSyntax)match.Node).Identifier.Text);
        context.RegisterSourceOutput(names, (output, name) => output.AddSource("Text.g.cs", $"// {name}"));
    }
}
```

```text
warning CS8785: Generator 'BrokenGenerator' failed to generate source. It will not contribute to the output and compilation errors may occur as a result. Exception was of type 'NullReferenceException' with message 'Object reference not set to an instance of an object.'.
System.NullReferenceException: Object reference not set to an instance of an object.
   at BrokenGenerator.<>c.<Initialize>b__0_0(SourceProductionContext output, Compilation compilation) in app.cs:line 30
   at Microsoft.CodeAnalysis.UserFunctionExtensions.<>c__DisplayClass3_0`2.<WrapUserAction>b__0(TInput1 input1, TInput2 input2, CancellationToken token)
-----

warning CS8785: Generator 'SameNameGenerator' failed to generate source. It will not contribute to the output and compilation errors may occur as a result. Exception was of type 'ArgumentException' with message 'The hintName 'Text.g.cs' of the added source file must be unique within a generator. (Parameter 'hintName')'.
System.ArgumentException: The hintName 'Text.g.cs' of the added source file must be unique within a generator. (Parameter 'hintName')
   at Microsoft.CodeAnalysis.AdditionalSourcesCollection.Add(String hintName, SourceText source)
   at Microsoft.CodeAnalysis.AbstractSourceOutputNode`1.AppendOutputs(IncrementalExecutionContext context, CancellationToken cancellationToken)
-----
```

Исключение превращается в предупреждение `CS8785`, и генератор не добавляет **ничего**, даже файлы, созданные до ошибки. Затем появляются десятки ошибок «тип не найден», а причина теряется среди них. Ищите `CS8785` первым; в проекте сделайте его ошибкой: `<WarningsAsErrors>CS8785</WarningsAsErrors>`.

Второй случай — одинаковое имя файла для двух типов. В имя включают пространство имён.

## Крайние случаи

Генератор `EnumText` из базовой теории написан для простого перечисления. Что его сломает:

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("""
    enum State { New = 1, Created = 1 }
    class Outer { enum Inner { One } }
    static class Text { static string Of(State value) => value switch { State.New => "New", State.Created => "Created", _ => "" }; }
    """)], ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path)),
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
foreach (Diagnostic diagnostic in compilation.GetDiagnostics()) Console.WriteLine(diagnostic);
INamedTypeSymbol inner = compilation.GetTypeByMetadataName("Outer+Inner")!;
Console.WriteLine($"{inner.ContainingNamespace.ToDisplayString()} | {inner.ContainingType} | {inner.Name}");
```

```text
(3,89): error CS8510: The pattern is unreachable. It has already been handled by a previous arm of the switch expression or it is impossible to match.
<global namespace> | Outer | Inner
```

- **Два имени у одного значения.** Вторая ветка `switch` недостижима, созданный код не компилируется. Повторяющиеся значения отбрасывают по `ConstantValue`.
- **Тип без пространства имён.** `ToDisplayString()` возвращает `<global namespace>`: проверяйте `IsGlobalNamespace`.
- **Вложенный тип.** Без `ContainingType` имя неверно: `Inner` вместо `Outer.Inner`. Закрытый вложенный тип из соседнего класса вообще недоступен.
- **Имена-ключевые слова.** Поле `@class` в тексте нужно писать с `@`: `SyntaxFacts.GetKeywordKind` поможет распознать.
- **Обобщённые типы.** Нужны параметры и ограничения.

## Пример ревью

В PR генератор создаёт метод `Print` для каждого класса. Замечания к `BadPrinter`:

1. **Важно.** Имя файла и класса — короткое имя типа, а `DistinctBy` прячет столкновение: для второго `Order` ничего не создано, и никто об этом не узнает.
2. **Важно.** Созданный класс лежит вне пространства имён, поэтому `Order` не найден: проект не собирается.
3. **Важно.** По конвейеру идут узлы `ClassDeclarationSyntax`, а `Collect` собирает все вместе: правка любого файла пересоздаёт всё.
4. **Мелочь.** Тип свойства взят из текста: `DateTime` без пространства имён.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

const string Source = """
    using System;
    namespace Shop.Domain { public class Order { public DateTime Paid { get; set; } } }
    namespace Shop.Api { public class Order { public int Id { get; set; } } }
    """;
Console.WriteLine("=== before");
Run(new BadPrinter(), Source);
Console.WriteLine("=== after");
Run(new GoodPrinter(), Source);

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
class BadPrinter : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var types = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => (ClassDeclarationSyntax)match.Node);
        context.RegisterSourceOutput(types.Collect(), (output, all) =>
        {
            foreach (var type in all.DistinctBy(item => item.Identifier.Text))
                output.AddSource(type.Identifier.Text + ".g.cs", $$"""
                    static class {{type.Identifier.Text}}Printer
                    {
                        public static string Print({{type.Identifier.Text}} value) => "{{string.Join(", ", type.Members.OfType<PropertyDeclarationSyntax>().Select(item => $"{item.Type} {item.Identifier.Text}"))}}";
                    }
                    """);
        });
    }
}

[Generator]
class GoodPrinter : IIncrementalGenerator
{
    record Model(string Namespace, string Name, string Properties);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var models = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, token) =>
        {
            var type = (INamedTypeSymbol)match.SemanticModel.GetDeclaredSymbol(match.Node, token)!;
            return new Model(type.ContainingNamespace.ToDisplayString(), type.Name,
                string.Join(", ", type.GetMembers().OfType<IPropertySymbol>().Select(item => $"{item.Type} {item.Name}")));
        });
        context.RegisterSourceOutput(models, (output, model) => output.AddSource($"{model.Namespace}.{model.Name}Printer.g.cs", $$"""
            // <auto-generated/>
            namespace {{model.Namespace}}
            {
                internal static class {{model.Name}}Printer
                {
                    public static string Print({{model.Name}} value) => "{{model.Properties}}";
                }
            }
            """));
    }
}
```

```text
=== before
// Order.g.cs
static class OrderPrinter
{
    public static string Print(Order value) => "DateTime Paid";
}
app\BadPrinter\Order.g.cs(3,32): error CS0246: The type or namespace name 'Order' could not be found (are you missing a using directive or an assembly reference?)
=== after
// Shop.Domain.OrderPrinter.g.cs
// <auto-generated/>
namespace Shop.Domain
{
    internal static class OrderPrinter
    {
        public static string Print(Order value) => "System.DateTime Paid";
    }
}
// Shop.Api.OrderPrinter.g.cs
// <auto-generated/>
namespace Shop.Api
{
    internal static class OrderPrinter
    {
        public static string Print(Order value) => "int Id";
    }
}
```

Исправленный вариант собирается и создаёт файл для каждого `Order`. Следующий шаг — отбор по атрибуту вместо всех классов проекта.

## Справочник: что регистрировать

| Метод | Когда выполняется | Что может |
|---|---|---|
| `RegisterPostInitializationOutput` | один раз, до анализа | неизменный код; он виден остальным шагам |
| `RegisterSourceOutput` | при изменении данных | файлы и диагностики |
| `RegisterImplementationSourceOutput` | то же, но редактор вправе пропустить | код, не влияющий на подписи |

`ForAttributeWithMetadataName` принимает имя в виде метаданных: вложенный тип через `+`, обобщённый с числом параметров — `` Shop.MapAttribute`1 ``. В `GeneratorAttributeSyntaxContext` есть `TargetNode`, `TargetSymbol`, `SemanticModel` и `Attributes`.

## Как работает кэш

Каждый шаг хранит прошлые значения. Новое значение сравнивается со старым через `Equals`; если они равны, следующие шаги не выполняются. Поэтому:

- `predicate` повторяется только для изменённых файлов, а `transform` — для всех отобранных узлов: смысл узла мог измениться из-за правки в другом файле. Выигрыш начинается после него;
- модель — `record` из строк, чисел и других таких же моделей;
- `ImmutableArray<T>` сравнивает ссылки на массив, а не элементы.

Измерение и цена — в [модуле 09](../09-performance/overview.ru.md), проверка тестом — в [модуле 08](../08-testing/overview.ru.md).

## Подвохи

- **Цепочки генераторов нет.** Если ваш код ставит `[JsonSerializable]`, генератор `System.Text.Json` его не увидит.
- **Атрибут, созданный генератором, в двух проектах** с `InternalsVisibleTo` даёт предупреждение `CS0436`. Помогает `AddEmbeddedAttributeDefinition` (Roslyn 4.14) или отдельная сборка с атрибутами.
- **Visual Studio держит сборку генератора** загруженной: после правки перезапускают редактор или проверяют из командной строки.
- **Файлы из `EmitCompilerGeneratedFiles`** внутри папки проекта, но вне `obj`, компилируются второй раз: исключите их через `<Compile Remove="…" />`.
- **Зависимости** генератора упаковывают рядом с ним: сами они не подтягиваются.

## Вопросы с собеседований

<details>
<summary>Может ли генератор изменить существующий метод?</summary>

Нет, только добавить файл. Дополняют через `partial`, а вызов подменяют перехватчики.

</details>

<details>
<summary>Чем `IIncrementalGenerator` лучше `ISourceGenerator`?</summary>

Конвейер с кэшем: выполняется только изменившаяся часть. Старый интерфейс запускался целиком на каждую правку.

</details>

<details>
<summary>Почему нельзя хранить `ISymbol` в модели?</summary>

Символы принадлежат компиляции: после правки они другие, сравнение не сработает, а старая компиляция останется в памяти.

</details>

<details>
<summary>Зачем `predicate`, если есть `transform`?</summary>

Он вызывается без семантической модели и дёшево отсеивает неподходящие узлы.

</details>

<details>
<summary>Видят ли генераторы код друг друга?</summary>

Нет. Исключение — код из `RegisterPostInitializationOutput`.

</details>

<details>
<summary>Генератор упал. Что увидит разработчик?</summary>

Предупреждение `CS8785` и ошибки об отсутствующих типах.

</details>

<details>
<summary>Чем генератор лучше отражения?</summary>

Нет цены при запуске, ошибки видны при сборке, работает обрезка и Native AOT.

</details>

<details>
<summary>Как передать в генератор JSON-схему?</summary>

`AdditionalFiles` и `AdditionalTextsProvider`.

</details>

<details>
<summary>Почему в созданном коде пишут `global::`?</summary>

Имя не столкнётся с типами и пространствами пользователя.

</details>

<details>
<summary>Как отлаживать генератор?</summary>

Тестом с `CSharpGeneratorDriver`: обычная точка останова. Либо `Debugger.Launch()` в `Initialize`.

</details>

## Чек-лист code review

- В модели нет узлов, символов, `Location` и обычных коллекций.
- Отбор по атрибуту, `predicate` без лишней работы.
- Имя файла уникально и включает пространство имён.
- Имена типов с `global::`, строки экранированы.
- Учтены вложенные, обобщённые типы и глобальное пространство имён.
- Неверные данные дают диагностику, а не исключение.
- Результат одинаков при одинаковом входе.

## Связанные материалы

- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)
- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [C#: отражение и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [Incremental generators](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.md)
- [Incremental generators cookbook](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md)
- [SyntaxValueProvider.ForAttributeWithMetadataName](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxvalueprovider.forattributewithmetadataname)
