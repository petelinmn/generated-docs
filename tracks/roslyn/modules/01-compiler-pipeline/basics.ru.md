---
title: "01 · Компилятор как библиотека: базовая теория"
lang: ru
track: roslyn
kind: module
doc: basics
slug: 01-compiler-pipeline
part: 1
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 01 · Компилятор как библиотека: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md), [рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В коде интернет-магазина договорились: деньги — только `decimal`, пустых `catch` нет, время берётся из `TimeProvider`. Договорённости забывают, а на ревью их ловят не всегда. Проверить такое может программа, которая понимает C#. Писать свой разбор языка не нужно: он уже есть в компиляторе.

После модуля читатель умеет:

- назвать этапы компиляции и то, что доступно на каждом;
- получить ошибки программы из своего кода;
- собрать сборку в памяти и вызвать из неё метод.

## Модель: компилятор с прозрачными стенками

Старый компилятор был чёрным ящиком: файлы на входе, `.dll` на выходе. Roslyn — тот же конвейер с прозрачными стенками: после каждого участка деталь можно взять, осмотреть и задать о ней вопрос.

```mermaid
flowchart LR
  T["текст .cs"] --> P["разбор<br>SyntaxTree"]
  P --> D["объявления<br>символы"]
  D --> B["привязка<br>SemanticModel"]
  B --> E["выпуск<br>.dll и .pdb"]
  R["ссылки на сборки<br>и настройки"] --> D
```

- **Разбор** (parsing) превращает текст в дерево: класс, метод, выражение. Знание о других файлах не нужно.
- **Объявления:** компилятор собирает все типы и члены. Каждому соответствует символ (symbol).
- **Привязка** (binding) связывает имена с символами: какой именно `Save` вызван, какой тип у выражения.
- **Выпуск** (emit) создаёт байт-код IL.

## Подготовка

Примеры трека — один файл `app.cs`, который запускается командой `dotnet run app.cs`. Строка `#:package` в начале подключает пакет, проект не нужен. Тексты ошибок выводятся на языке системы; здесь они на английском.

## Первые ошибки

Дан файл с тремя строками, в двух — ошибки.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

string source = """
    using System;

    int total = 5 + 12;
    int count = "two";
    Console.WriteLine(totl);
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source, path: "Order.cs");
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);

Console.WriteLine($"syntax errors: {tree.GetDiagnostics().Count()}");
foreach (Diagnostic diagnostic in compilation.GetDiagnostics().Where(item => item.Severity == DiagnosticSeverity.Error))
    Console.WriteLine($"{diagnostic.Id} line {diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1}: {diagnostic.GetMessage()}");
```

```text
syntax errors: 0
CS0029 line 4: Cannot implicitly convert type 'string' to 'int'
CS0103 line 5: The name 'totl' does not exist in the current context
```

Разберём по строкам:

- `ParseText` разобрал файл. Синтаксических ошибок нет: скобки и точки с запятой на месте. Присвоить строку числу грамматика не запрещает.
- `references` — сборки, на которые ссылается программа. Без них компилятор не знает даже `int`. Здесь взяты все сборки, с которыми запущен сам пример.
- `CSharpCompilation.Create` объединил дерево и ссылки. На этом месте ничего не вычислено: работа начнётся по запросу.
- `GetDiagnostics()` заставил компилятор привязать имена и проверить типы. Так появились `CS0029` и `CS0103`.

У диагностики есть `Id`, важность (`Severity`), место (`Location`) и текст. Строки в `Location` считаются с нуля, поэтому прибавлена единица.

## Сборка в памяти

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using System.Runtime.Loader;

string source = """
    public static class Price
    {
        public static decimal WithDiscount(decimal price) => price * 0.9m;
    }
    """;
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create(
    "Discounts",
    [CSharpSyntaxTree.ParseText(source)],
    references,
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

using var stream = new MemoryStream();
EmitResult result = compilation.Emit(stream);
Console.WriteLine($"success: {result.Success}, more than a kilobyte: {stream.Length > 1024}");

stream.Position = 0;
var context = new AssemblyLoadContext("discounts", isCollectible: true);
var type = context.LoadFromStream(stream).GetType("Price")!;
Console.WriteLine(type.GetMethod("WithDiscount")!.Invoke(null, [200m]));
context.Unload();
```

```text
success: True, more than a kilobyte: True
180.0
```

- `OutputKind.DynamicallyLinkedLibrary` говорит, что собирается библиотека. По умолчанию — консольная программа, и без `Main` будет ошибка.
- `Emit` пишет `.dll` в любой поток. Результат сообщает об успехе и несёт диагностики.
- `AssemblyLoadContext` загрузил сборку, дальше работает обычная рефлексия. `isCollectible` разрешает выгрузку.
- `#:property PublishAot=false` убирает предупреждения о рефлексии: однофайловые программы по умолчанию рассчитаны на Native AOT.

⚠️ Собранный код выполняется с правами вашей программы. Текст от посторонних так запускать нельзя.

## Где это уже работает

| Кто | Что берёт от Roslyn |
|---|---|
| `dotnet build` | весь конвейер |
| Visual Studio, VS Code с C# Dev Kit | подсветка, подсказки, переименование |
| анализаторы | деревья и символы, добавляют свои диагностики |
| генераторы | деревья и символы, добавляют новые файлы |
| `dotnet format` | правка деревьев |

## Когда использовать

**Подходит:**

- правило, которое зависит от типов: «`double` в свойстве с ценой»;
- код, который следует из другого кода: преобразование заказа в DTO;
- массовая замена устаревшего вызова с учётом перегрузок.

**Не подходит, лучше взять другое:**

- найти текст → поиск;
- узнать о типе во время работы → [рефлексия](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md);
- правило уже есть среди готовых → включите его в `.editorconfig`.

| | Roslyn | Регулярное выражение | Рефлексия |
|---|---|---|---|
| Работает с | исходным кодом | текстом | готовой сборкой |
| Понимает типы | да | нет | да |
| Видит комментарии и тела методов | да | как текст | нет |
| Когда | при сборке и в редакторе | когда угодно | во время работы |
| Сложность | выше | низкая | средняя |

## Попробуйте сами

<details>
<summary>Уберите `references` из первого примера. Что случится?</summary>

Появится `CS0518`: тип `System.Object` не определён. Даже `int` описан в сборке, а не в компиляторе.

</details>

<details>
<summary>Добавьте в исходный текст `int x = ;`. Изменится ли `syntax errors`?</summary>

Да, станет 1: выражение пропущено, и это видно без знания типов.

</details>

<details>
<summary>В примере с `Emit` замените `0.9m` на `0.9`. Что вернёт `Success`?</summary>

`false`: `decimal` нельзя умножить на `double`, ошибка `CS0019`. Поток останется пустым, и `LoadFromStream` упадёт. Поэтому `Success` проверяют до загрузки.

</details>

## Частые ошибки

- ❌ Загружать сборку, не проверив `result.Success` → ✅ сначала вывести `result.Diagnostics`.
- ❌ Считать, что `tree.GetDiagnostics()` находит все ошибки → ✅ он видит только синтаксис; типы проверяет `compilation.GetDiagnostics()`.
- ❌ Передать один файл из проекта и удивляться `CS0246` → ✅ в `Compilation` входят все файлы и все ссылки.

## Итоги

- Компиляция — это разбор, объявления, привязка и выпуск.
- `SyntaxTree` — один файл, `Compilation` — программа целиком.
- Ошибки — объекты с кодом и местом.
- `Emit` пишет сборку в поток, её можно загрузить и вызвать.

**Дальше:** дерево пока оставалось непрозрачным. Что в нём лежит и как искать нужное место, — в [модуле 02](../02-syntax-trees/overview.ru.md).

## Связанные материалы

- [C#: рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [C#: платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)

## Источники

- [Understand the .NET Compiler Platform SDK model](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/compiler-api-model)
- [CSharpCompilation](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpcompilation)
- [File-based apps](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps)
