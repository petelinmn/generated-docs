---
title: "01 · Компилятор как библиотека: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 01-compiler-pipeline
part: 1
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 01 · Компилятор как библиотека: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Понижение кода

Между привязкой и выпуском есть этап, которого нет в открытом API, — понижение (lowering): сложные конструкции переписываются через простые. Увидеть его можно по результату.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Reflection;

string source = """
    using System.Collections.Generic;
    public class Cart
    {
        public IEnumerable<int> Prices() { yield return 5; yield return 12; }
        public string Text(int total) => $"total: {total}";
        public record Line(string Name);
    }
    """;
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source)], references,
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
using var stream = new MemoryStream();
compilation.Emit(stream);

Assembly assembly = Assembly.Load(stream.ToArray());
foreach (Type type in assembly.GetTypes().Where(type => type.FullName!.StartsWith("Cart")))
    Console.WriteLine(type.FullName);
Console.WriteLine(assembly.GetType("Cart+Line")!.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Length);
```

```text
Cart
Cart+Line
Cart+<Prices>d__0
8
```

- `yield return` превратился в класс `<Prices>d__0` — конечный автомат. Имя с угловыми скобками нельзя написать на C#, поэтому оно не столкнётся с вашим.
- Одна строка `record Line(string Name)` дала восемь открытых методов: сравнение, `ToString`, `Deconstruct`, доступ к свойству.
- Строка с `$` нового типа не создала: она стала вызовом метода.

Отсюда следствие: анализатор видит код, как он написан, а не как он выполняется. Чтобы увидеть понижение целиком, код открывают в ILSpy или на sharplab.io.

## Воспроизводимая сборка

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Security.Cryptography;

var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
string Hash(bool deterministic)
{
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("public class Cart { }")], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, deterministic: deterministic));
    using var stream = new MemoryStream();
    compilation.Emit(stream);
    return Convert.ToHexString(SHA256.HashData(stream.ToArray()));
}
Console.WriteLine($"deterministic: {Hash(true) == Hash(true)}");
Console.WriteLine($"default:       {Hash(false) == Hash(false)}");
```

```text
deterministic: True
default:       False
```

По умолчанию в сборку записываются уникальный идентификатор модуля и время, и два одинаковых исходника дают разные файлы. С `deterministic: true` они выводятся из содержимого. В проектах SDK параметр `Deterministic` включён, а в `CSharpCompilationOptions` его нужно задать самому. На воспроизводимость влияют ещё пути к файлам: их заменяет `PathMap`.

## Ленивость и порядок

`Create` не проверяет ничего. Дальше каждый запрос вычисляет, что ему нужно, и запоминает:

| Запрос | Что выполнится |
|---|---|
| `tree.GetRoot()` | разбор одного файла |
| `compilation.GlobalNamespace` | список объявлений без тел методов |
| `GetTypeByMetadataName("Shop.Cart")` | поиск одного типа |
| `GetSemanticModel(tree)` | почти ничего; привязка — по вопросу к модели |
| `GetDeclarationDiagnostics()` | ошибки объявлений |
| `GetDiagnostics()` | всё, кроме выпуска |
| `Emit()` | всё |

Часть ошибок существует только при выпуске, например слишком длинное имя в метаданных. Поэтому «`GetDiagnostics` пуст» ещё не гарантирует успех `Emit`.

## Пакеты

| Пакет | Содержит |
|---|---|
| `Microsoft.CodeAnalysis.Common` | общие типы: `Compilation`, `Diagnostic`, `ISymbol` |
| `Microsoft.CodeAnalysis.CSharp` | разбор и компиляция C# |
| `Microsoft.CodeAnalysis.CSharp.Workspaces` | решения, исправления, форматирование |
| `Microsoft.CodeAnalysis.Workspaces.MSBuild` | чтение `.csproj` и решений |
| `Microsoft.CodeAnalysis.CSharp.Scripting` | выполнение скриптов |
| `Microsoft.CodeAnalysis.Analyzers` | правила для авторов анализаторов |
| `Microsoft.Net.Compilers.Toolset` | сам компилятор для сборки проекта |

Версия пакета связана с версией SDK и Visual Studio. Для анализаторов это важно: сборка старым SDK не загрузит анализатор, собранный с новым пакетом ([модуль 10](../10-packaging/overview.ru.md)).

## `EmitOptions` и параметры `Emit`

| Параметр | Назначение |
|---|---|
| `pdbStream` | отладочная информация отдельно |
| `DebugInformationFormat.Embedded` | отладочная информация внутри `.dll` |
| `xmlDocumentationStream` | файл документации |
| `metadataOnly: true` | только описания, без тел: быстрая проверка или ссылочная сборка |
| `manifestResources` | встроенные ресурсы |
| `embeddedTexts` | исходники внутри PDB: отладка кода из памяти |

## Подвохи

- **Нет ссылок:**

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("class Cart { int count; }")]);
foreach (Diagnostic diagnostic in compilation.GetDiagnostics().Where(item => item.Severity == DiagnosticSeverity.Error).DistinctBy(item => item.Id))
    Console.WriteLine($"{diagnostic.Id}: {diagnostic.GetMessage()}");
```

```text
CS0518: Predefined type 'System.Object' is not defined or imported
CS5001: Program does not contain a static 'Main' method suitable for an entry point
CS1729: 'object' does not contain a constructor that takes 0 arguments
```

Дело не в классе `Cart`, а в пустом списке сборок. Заодно видно `CS5001`: вид результата по умолчанию — программа с `Main`.

- **`LanguageVersion.Latest` и `Default`** зависят от версии пакета: после обновления тот же код может разбираться иначе. В тестах версию задают явно.
- **Ошибки в повреждённом коде** размножаются: одна забытая скобка даёт несколько диагностик. Показывайте сначала синтаксические.
- **Загрузка в `AssemblyLoadContext.Default`** навсегда: каждая компиляция правила добавляет сборку до конца процесса. Берите выгружаемый контекст.
- **`Location.None`** у диагностик без места в коде: `GetLineSpan()` вернёт пустой путь.

## Вопросы с собеседований

<details>
<summary>Чем `SyntaxTree` отличается от `Compilation`?</summary>

Первое — разобранный текст одного файла, без сведений о типах. Второе — все файлы, ссылки и настройки; оно отвечает на вопросы о типах.

</details>

<details>
<summary>Найдёт ли `tree.GetDiagnostics()` обращение к несуществующей переменной?</summary>

Нет. Это ошибка привязки, её даёт `compilation.GetDiagnostics()` или `SemanticModel.GetDiagnostics()`.

</details>

<details>
<summary>Зачем объекты Roslyn неизменяемы?</summary>

Один снимок безопасно читать из многих потоков, а новая версия переиспользует неизменённые части.

</details>

<details>
<summary>Что делает этап понижения?</summary>

Переписывает `yield`, `async`, `foreach`, лямбды и записи через простые конструкции. В открытом API его нет.

</details>

<details>
<summary>Почему одинаковый код даёт разные `.dll`?</summary>

Без `deterministic` в файл попадают случайный идентификатор модуля и время.

</details>

<details>
<summary>Почему компиляция не знает `int`?</summary>

Не переданы ссылки: базовые типы описаны в сборке `System.Runtime` и ядре.

</details>

<details>
<summary>Чем `Info` отличается от `Hidden`?</summary>

`Info` видно в редакторе как подсказку, `Hidden` не видно, но для него может существовать исправление.

</details>

<details>
<summary>Безопасно ли выполнять формулу пользователя через `Emit`?</summary>

Нет: код получает все права процесса, песочницы в .NET нет. Нужен отдельный процесс с ограничениями или разбор дерева с разрешённым набором узлов.

</details>

<details>
<summary>Как ускорить проверку тысячи небольших текстов?</summary>

Один раз создать ссылки и базовую компиляцию, затем `ReplaceSyntaxTree` или `AddSyntaxTrees` для каждого текста; проверять параллельно.

</details>

<details>
<summary>Можно ли компилировать ссылку на ещё не собранный проект?</summary>

Да: `otherCompilation.ToMetadataReference()` даёт ссылку на компиляцию без файла на диске.

</details>

## Чек-лист code review

- Результаты `With…` и `Add…` используются.
- `EmitResult.Success` проверен до загрузки.
- Ссылки создаются один раз.
- Версия языка и настройки взяты из проекта или заданы явно.
- Сравниваются `Id`, а не тексты.
- Чужой код не выполняется в процессе.
- Загрузка идёт в выгружаемый контекст.

## Связанные материалы

- [C#: рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [C#: платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)

## Источники

- [Compiler API model: compilation](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/compiler-api-model)
- [C# compiler options: code generation (Deterministic)](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-options/code-generation)
- [Compilation.Emit](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.compilation.emit)
- [Roslyn NuGet packages](https://github.com/dotnet/roslyn/blob/main/docs/wiki/NuGet-packages.md)
