---
title: "07 · Инкрементальные генераторы"
lang: ru
track: roslyn
kind: module
doc: overview
slug: 07-source-generators
part: 2
levels: [1, 2, 3, 4]
tags: [roslyn, source-generators, incremental-generators, code-generation, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 07 · Инкрементальные генераторы

🌐 **Русский** · [English](overview.en.md)

> Генератор читает код во время сборки и дописывает к нему новые файлы. Однообразный код пишет компилятор, а не человек.

## Коротко

Модуль о `IIncrementalGenerator`: как найти помеченные типы, составить по ним модель и выпустить исходный код, который компилируется вместе с проектом.

## Ключевые идеи

- Генератор только добавляет файлы; изменить существующий код он не может.
- Работа описывается конвейером: что выбрать, во что превратить, что выпустить.
- Типы находят по атрибуту через `ForAttributeWithMetadataName`.
- По конвейеру передают простые данные, а не узлы и символы.
- Генератор подключают к проекту так же, как анализатор.

## Минимальный пример

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

Run(new VersionGenerator(), "class Program { public string Text => ShopInfo.Name; }");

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
class VersionGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterPostInitializationOutput(output =>
            output.AddSource("ShopInfo.g.cs", "static class ShopInfo { public const string Name = \"Tea shop\"; }"));
}
```

```text
// ShopInfo.g.cs
static class ShopInfo { public const string Name = "Tea shop"; }
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| однообразный код по типам проекта | генератор |
| замена отражения при запуске, Native AOT | генератор |
| изменить существующий метод | исправление кода или перехватчик |
| код по внешней схеме, который редко меняется | отдельная утилита, файл в репозитории |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | первый генератор: атрибут, модель, новый файл при сборке |
| [2. Продвинутая теория](advanced.ru.md) | источники данных, свои диагностики, файлы проекта, сбор по программе |
| [3. Экспертная теория](expert.ru.md) | сбои, крайние случаи, пример ревью, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn roslyn 07-source-generators level 5` |
| 6. Тесты | пока не создан — `/learn roslyn 07-source-generators level 6` |

## Связанные материалы

- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)
- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [C#: отражение и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [.NET изнутри: Native AOT и обрезка](../../../dotnet-internals/modules/11-native-aot-and-trimming/overview.ru.md)
