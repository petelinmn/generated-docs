---
title: "08 · Тестирование: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 08-testing
part: 2
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Проверка кэша генератора

Генератор, который пересоздаёт всё на каждую правку, проходит любые тесты текста. Поймать это можно, только проверив шаги.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

Console.WriteLine($"syntax node in the model: {Second(new NodeGenerator())}");
Console.WriteLine($"record in the model:      {Second(new RecordGenerator())}");

// Runs the generator twice; a comment is added between the runs.
static string Second(IIncrementalGenerator generator)
{
    SyntaxTree tree = CSharpSyntaxTree.ParseText("class Cart { }");
    var compilation = CSharpCompilation.Create("Shop", [tree]);
    GeneratorDriver driver = CSharpGeneratorDriver.Create([generator.AsSourceGenerator()],
        driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
    driver = driver.RunGenerators(compilation);
    driver = driver.RunGenerators(compilation.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText("// a comment\nclass Cart { }")));
    var steps = driver.GetRunResult().Results.Single().TrackedSteps["Model"];
    return steps.Single().Outputs.Single().Reason.ToString();
}

[Generator]
class NodeGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var types = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => (ClassDeclarationSyntax)match.Node).WithTrackingName("Model");
        context.RegisterSourceOutput(types, (output, type) => output.AddSource($"{type.Identifier.Text}.g.cs", "// text"));
    }
}

[Generator]
class RecordGenerator : IIncrementalGenerator
{
    record Model(string Name);
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var types = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax, (match, _) => new Model(((ClassDeclarationSyntax)match.Node).Identifier.Text)).WithTrackingName("Model");
        context.RegisterSourceOutput(types, (output, model) => output.AddSource($"{model.Name}.g.cs", "// text"));
    }
}
```

```text
syntax node in the model: Modified
record in the model:      Unchanged
```

Между запусками добавлен комментарий. Узел — новый объект, и шаг помечен `Modified`; модель-`record` равна прежней — `Unchanged`, значит, файл не создаётся заново.

| Значение `IncrementalStepRunReason` | Смысл |
|---|---|
| `New` | первый раз |
| `Cached` | входные данные прежние, шаг не выполнялся |
| `Unchanged` | выполнялся, результат равен прежнему |
| `Modified` | результат другой |
| `Removed` | значения больше нет |

В тесте нужны `trackIncrementalGeneratorSteps: true` и имя шага через `WithTrackingName`. Правильное утверждение: после посторонней правки все шаги с вашими именами — `Cached` или `Unchanged`.

## Проверка, что созданный код собирается

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

foreach (string source in new[] { "enum State { New, Paid }", "enum State { New = 1, Created = 1 }" })
{
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source)], [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    CSharpGeneratorDriver.Create(new TextGenerator()).RunGeneratorsAndUpdateCompilation(compilation, out Compilation result, out var reported);
    var errors = reported.Concat(result.GetDiagnostics()).Where(item => item.Severity == DiagnosticSeverity.Error).Select(item => item.Id);
    Console.WriteLine($"{source}: {(errors.Any() ? string.Join(", ", errors) : "compiles")}");
}

[Generator]
class TextGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var models = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is EnumDeclarationSyntax, (match, _) =>
        {
            var type = (EnumDeclarationSyntax)match.Node;
            string name = type.Identifier.Text;
            return (name, arms: string.Concat(type.Members.Select(item => $"{name}.{item.Identifier.Text} => \"{item.Identifier.Text}\", ")));
        });
        context.RegisterSourceOutput(models, (output, model) => output.AddSource($"{model.name}.g.cs",
            $"static class {model.name}Text {{ static string Of({model.name} value) => value switch {{ {model.arms}_ => \"\" }}; }}"));
    }
}
```

```text
enum State { New, Paid }: compiles
enum State { New = 1, Created = 1 }: CS8510
```

Снимок второго случая выглядел бы правдоподобно. `RunGeneratorsAndUpdateCompilation` возвращает компиляцию вместе с созданными файлами; её ошибки и проверяют. Самая полная проверка — обычный проект тестов, к которому генератор подключён как анализатор: он проверяет и поведение.

## Справочник: свойства теста

| Свойство | Назначение |
|---|---|
| `TestCode`, `TestState` | исходные файлы |
| `FixedCode`, `FixedState` | ожидаемый результат |
| `BatchFixedCode` | результат «исправить всё», если он другой |
| `ExpectedDiagnostics` | подробные ожидания |
| `CodeActionIndex`, `CodeActionEquivalenceKey` | какой из вариантов исправления выбрать |
| `NumberOfIncrementalIterations`, `NumberOfFixAllIterations` | сколько проходов допустимо |
| `CodeFixTestBehaviors` | отключить отдельные проверки |
| `CompilerDiagnostics` | какие сообщения компилятора учитывать; по умолчанию ошибки |
| `ReferenceAssemblies` | версия .NET и пакеты: `AddPackages` |
| `DisabledDiagnostics` | не проверять эти коды |
| `TestBehaviors` | например, не проверять сгенерированный код |

Библиотека дополнительно запускает каждый пример как «сгенерированный» и убеждается, что правило с `GeneratedCodeAnalysisFlags.None` молчит, а также проверяет подавление через `#pragma`.

## Что проверять по видам расширений

| Расширение | Обязательно |
|---|---|
| анализатор | срабатывание, молчание, код с ошибками, настройки |
| исправление | комментарии, `using`, «исправить всё», повторный запуск ничего не меняет |
| генератор | текст, сборка, кэш, неверные данные → диагностика |

## Проверка на настоящем коде

Перед выпуском правило запускают на большом открытом проекте: собирают пакет, подключают через `Directory.Build.props` и читают новые предупреждения. Ищут `AD0001`, ложные срабатывания и время (`ReportAnalyzer`). Это единственный способ встретить код, который автор не придумал.

## Подвохи

- **Первый запуск требует сети:** `ReferenceAssemblies` — пакеты NuGet. В закрытом CI их кладут в кэш заранее.
- **Переводы строк:** тексты сравниваются точно. Задайте `*.cs text eol=lf` или одинаковый вид в `.gitattributes`.
- **Старый Workspaces** приходит зависимостью: без явной версии новый синтаксис в примере даёт ошибки разбора.
- **Тест с `{|#0:…|}` без `ExpectedDiagnostics`** ничего не ожидает: это только имя места.
- **Статические счётчики** в генераторах и параллельные тесты несовместимы.

## Вопросы с собеседований

<details>
<summary>Почему тест правила падает из-за неизвестного типа в примере?</summary>

Ошибка компиляции — диагностика, которой не ожидали. Пример должен быть законченным.

</details>

<details>
<summary>Чем `[|…|]` лучше `WithSpan(3, 15, 3, 27)`?</summary>

Не зависит от номеров строк и виден в самом коде.

</details>

<details>
<summary>Что проверяет `CSharpCodeFixTest`, кроме текста?</summary>

Диагностики до и после, правку по одной и «исправить всё», компиляцию результата.

</details>

<details>
<summary>Как убедиться, что генератор инкрементальный?</summary>

Два запуска с посторонней правкой между ними и проверка причин в `TrackedSteps`.

</details>

<details>
<summary>Чем `Cached` отличается от `Unchanged`?</summary>

Шаг не выполнялся вовсе или выполнился и дал равный результат. Дальше по конвейеру оба означают «работать не нужно».

</details>

<details>
<summary>Недостаток снимков?</summary>

Закрепляют любое поведение, в том числе ошибочное; их принимают не читая.

</details>

<details>
<summary>Как проверить отсутствие ложных срабатываний?</summary>

Примеры без разметки и запуск на большом проекте.

</details>

<details>
<summary>Нужен ли xUnit?</summary>

Нет: `DefaultVerifier` подходит к любому раннеру, ошибка — исключение.

</details>

<details>
<summary>Как протестировать два варианта исправления?</summary>

Два теста с разным `CodeActionEquivalenceKey`.

</details>

<details>
<summary>Как проверить правило для старой версии .NET?</summary>

Сменить `ReferenceAssemblies`, например на `NetStandard.NetStandard20`: типа может не быть, и правило обязано не упасть.

</details>

## Чек-лист code review

- Есть примеры, где правило молчит, в том числе «похожие».
- Одна мысль — один тест, имя описывает случай.
- Исправление проверено с комментариями и «исправить всё».
- Созданный код компилируется в тесте.
- Кэш генератора проверен по именованным шагам.
- Изменение снимка объяснено в PR.

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)

## Источники

- [Microsoft.CodeAnalysis.Testing](https://github.com/dotnet/roslyn/blob/main/src/RoslynSdk/Microsoft.CodeAnalysis.Testing/README.md)
- [IncrementalStepRunReason](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.incrementalsteprunreason)
- [GeneratorDriverOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.generatordriveroptions)
