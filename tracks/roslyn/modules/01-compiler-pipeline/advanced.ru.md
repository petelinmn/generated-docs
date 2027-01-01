---
title: "01 · Компилятор как библиотека: продвинутая теория"
lang: ru
track: roslyn
kind: module
doc: advanced
slug: 01-compiler-pipeline
part: 1
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 01 · Компилятор как библиотека: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Неизменяемость и повторное использование

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var first = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("class Cart { Product p; }")], references);
var second = first.AddSyntaxTrees(CSharpSyntaxTree.ParseText("class Product { }"));

Console.WriteLine(first.GetDiagnostics().Count(item => item.Severity == DiagnosticSeverity.Error));
Console.WriteLine(second.GetDiagnostics().Count(item => item.Severity == DiagnosticSeverity.Error));
Console.WriteLine(ReferenceEquals(first.SyntaxTrees[0], second.SyntaxTrees[0]));
```

```text
2
1
True
```

`AddSyntaxTrees` не изменил `first`: там тип `Product` по-прежнему неизвестен. `second` — новый объект, который делит с первым разобранное дерево и загруженные ссылки. Поэтому IDE может создавать новую компиляцию на каждое нажатие клавиши, а несколько потоков — читать одну компиляцию без блокировок.

Отсюда правило: результат методов `With…`, `Add…`, `Replace…` нужно сохранить, иначе вызов ничего не даёт.

| Метод | Что меняет |
|---|---|
| `AddSyntaxTrees`, `RemoveSyntaxTrees` | файлы |
| `ReplaceSyntaxTree` | один файл; остальные переиспользуются |
| `AddReferences`, `WithReferences` | сборки |
| `WithOptions` | настройки |
| `WithAssemblyName` | имя |

## Настройки: разбора и компиляции

Одни настройки нужны уже при чтении текста, другие — при проверке. Поэтому их два объекта.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

string source = """
    #if DEBUG
    #warning debug build
    #endif
    class Cart
    {
        string? note;
        int Length() => note.Length;
    }
    """;
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
Show("default", new CSharpParseOptions(), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
Show("project", new CSharpParseOptions(preprocessorSymbols: ["DEBUG"]),
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable)
        .WithSpecificDiagnosticOptions([new("CS8602", ReportDiagnostic.Error)]));
Show("old language", new CSharpParseOptions(LanguageVersion.CSharp7), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

void Show(string name, CSharpParseOptions parse, CSharpCompilationOptions options)
{
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source, parse)], references, options);
    Console.WriteLine($"{name}: {string.Join(", ", compilation.GetDiagnostics().Select(item => $"{item.Id} {item.Severity}").Order())}");
}
```

```text
default: CS0649 Warning, CS8632 Warning
project: CS0649 Warning, CS1030 Warning, CS8602 Error
old language: CS0649 Warning, CS8107 Error
```

- `CSharpParseOptions`: версия языка и символы `#if`. Без `DEBUG` строки с `#warning` для разбора не существуют.
- `CSharpCompilationOptions`: вид результата, проверка `null`, `unsafe`, важность диагностик.
- Без `nullableContextOptions` запись `string?` вызывает предупреждение `CS8632`, а настоящая опасность — `note.Length` — не замечена.
- Во второй строке `CS8602` стал ошибкой: так работает `<WarningsAsErrors>` в проекте.

Если инструмент проверяет чужой проект, эти настройки нужно взять из проекта, иначе ошибки будут не те, что у `dotnet build`. Это делает `MSBuildWorkspace`, о нём — [модуль 12](../12-tooling/overview.ru.md).

## Ссылки на сборки

| Способ | Когда |
|---|---|
| `TRUSTED_PLATFORM_ASSEMBLIES` | опыты и скрипты: те же сборки, что у процесса |
| пакет `Basic.Reference.Assemblies` | тесты: набор для нужной версии .NET внутри пакета |
| папка `packs/Microsoft.NETCore.App.Ref` SDK | инструмент на машине разработчика |
| `MSBuildWorkspace` | настоящий проект со всеми пакетами |
| `compilation.ToMetadataReference()` | компиляция ссылается на другую компиляцию |

`MetadataReference.CreateFromFile` читает описание типов, а не код, и результат стоит хранить: сотни файлов для каждой компиляции — лишние мегабайты.

## Важность диагностик

| `Severity` | Где видно | Останавливает сборку |
|---|---|---|
| `Error` | везде | да |
| `Warning` | вывод сборки и редактор | нет, если не `TreatWarningsAsErrors` |
| `Info` | редактор | нет |
| `Hidden` | нигде; даёт место для исправления | нет |

`DefaultSeverity` — то, что назначил автор, `Severity` — с учётом настроек. `GetDiagnostics()` возвращает и подавленные через `#pragma`, если включить `ReportSuppressedDiagnostics`; у них `IsSuppressed` равно `true`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| не сохранить результат `AddSyntaxTrees` | файл не участвует | `compilation = compilation.Add…` |
| нет `OutputKind` для библиотеки | `CS5001` про `Main` | `DynamicallyLinkedLibrary` |
| своя версия языка по умолчанию | ошибки, которых нет у проекта | `LanguageVersion` из проекта |
| сравнивать текст ошибок | ломается на другом языке системы | сравнивать `Id` |
| создавать ссылки в цикле | память | один общий массив |

## Связанные материалы

- [C#: рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [C#: платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)

## Источники

- [CSharpParseOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpparseoptions)
- [CSharpCompilationOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpcompilationoptions)
- [C# compiler options: errors and warnings](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-options/errors-warnings)
