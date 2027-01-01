---
title: "Упражнения: 01 · Компилятор как библиотека"
lang: ru
track: roslyn
kind: module
doc: exercises
slug: 01-compiler-pipeline
part: 1
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 01 · Компилятор как библиотека

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Проверка синтаксиса

**Задача:** функция `IsValid(string text)` отвечает, разбирается ли текст без ошибок.

<details>
<summary>Подсказка</summary>

Компиляция не нужна, хватит дерева.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

bool IsValid(string text) => !CSharpSyntaxTree.ParseText(text).GetDiagnostics().Any(item => item.Severity == DiagnosticSeverity.Error);

Console.WriteLine(IsValid("var total = price * count;"));
Console.WriteLine(IsValid("var total = price * ;"));
```

```text
True
False
```

Неизвестные `price` и `count` не мешают: это уже вопрос типов.

</details>

## 2. Сводка ошибок

**Задача:** по нескольким файлам выведите коды ошибок, их количество и файлы, начиная с самых частых.

<details>
<summary>Подсказка</summary>

`GroupBy` по `Id`; имя файла — в `Location.SourceTree.FilePath`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

string[] files = ["class A { int x = \"1\"; }", "class B : Missing { Missing m; }", "class C { }"];
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", files.Select((text, i) => CSharpSyntaxTree.ParseText(text, path: $"{i}.cs")), references,
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
foreach (var group in compilation.GetDiagnostics().Where(item => item.Severity == DiagnosticSeverity.Error).GroupBy(item => item.Id).OrderByDescending(group => group.Count()))
    Console.WriteLine($"{group.Key} × {group.Count()} in {string.Join(", ", group.Select(item => item.Location.SourceTree!.FilePath).Distinct())}");
```

```text
CS0246 ? 2 in 1.cs
CS0029 ? 1 in 0.cs
```

</details>

## 3. Формула скидки

**Задача:** администратор магазина вводит формулу `price > 100 ? price * 0.9m : price`. Вычислите её; об ошибке в формуле сообщите понятно. Почему это нельзя открыть покупателям?

<details>
<summary>Подсказка</summary>

Подставьте формулу в метод класса, соберите и вызовите через рефлексию.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Runtime.Loader;

decimal Calculate(string formula, decimal price)
{
    string source = $"public static class Rule {{ public static decimal Run(decimal price) => {formula}; }}";
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Rule", [CSharpSyntaxTree.ParseText(source)], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    using var stream = new MemoryStream();
    var result = compilation.Emit(stream);
    if (!result.Success)
        throw new FormatException(result.Diagnostics.First(item => item.Severity == DiagnosticSeverity.Error).GetMessage());
    stream.Position = 0;
    var context = new AssemblyLoadContext(null, isCollectible: true);
    try { return (decimal)context.LoadFromStream(stream).GetType("Rule")!.GetMethod("Run")!.Invoke(null, [price])!; }
    finally { context.Unload(); }
}

Console.WriteLine(Calculate("price > 100 ? price * 0.9m : price", 200));
try { Calculate("prise * 2", 200); } catch (FormatException error) { Console.WriteLine(error.Message); }
```

```text
180.0
The name 'prise' does not exist in the current context
```

Формула — полноценный C#: она может читать файлы и обращаться к сети с правами сервера. Для посторонних нужен свой маленький язык или проверка дерева по списку разрешённых узлов.

</details>

## 4. С какой версии языка работает код

**Задача:** проверьте, что `record` компилируется в C# 9 и не компилируется в C# 8.

<details>
<summary>Подсказка</summary>

Версия задаётся при разборе.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
string Errors(LanguageVersion version)
{
    var tree = CSharpSyntaxTree.ParseText("public record Line(string Name);", new CSharpParseOptions(version));
    var compilation = CSharpCompilation.Create("Shop", [tree], references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    var error = compilation.GetDiagnostics().FirstOrDefault(item => item.Severity == DiagnosticSeverity.Error);
    return error is null ? "ok" : $"{error.Id} {error.GetMessage()}";
}
foreach (var version in new[] { LanguageVersion.CSharp8, LanguageVersion.CSharp9 })
    Console.WriteLine($"{version.ToDisplayString()}: {Errors(version)}");
```

```text
8.0: CS0106 The modifier 'public' is not valid for this item
9.0: ok
```

Разобранный по правилам C# 8 текст `record Line(string Name)` похож на метод, поэтому ошибка говорит о модификаторе, а не о записях.

</details>
