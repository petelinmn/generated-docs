---
title: "Exercises: 01 · The compiler as a library"
lang: en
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

# Exercises: 01 · The compiler as a library

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. A syntax check

**Task:** the function `IsValid(string text)` answers whether the text parses without errors.

<details>
<summary>Hint</summary>

A compilation is not needed, a tree is enough.

</details>

<details>
<summary>Solution</summary>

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

The unknown `price` and `count` do not get in the way: that is already a question of types.

</details>

## 2. A summary of errors

**Task:** for several files print the ids of errors, their number and the files, starting with the most frequent.

<details>
<summary>Hint</summary>

`GroupBy` by `Id`; the file name is in `Location.SourceTree.FilePath`.

</details>

<details>
<summary>Solution</summary>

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

## 3. A discount formula

**Task:** the administrator of the shop enters the formula `price > 100 ? price * 0.9m : price`. Compute it; report an error in the formula clearly. Why must it not be opened to customers?

<details>
<summary>Hint</summary>

Put the formula into a method of a class, build it and call it through reflection.

</details>

<details>
<summary>Solution</summary>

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

The formula is full C#: it can read files and reach the network with the rights of the server. For outsiders a small language of your own is needed, or a check of the tree against a list of allowed nodes.

</details>

## 4. From which language version the code works

**Task:** check that a `record` compiles in C# 9 and does not compile in C# 8.

<details>
<summary>Hint</summary>

The version is set at parsing.

</details>

<details>
<summary>Solution</summary>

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

Parsed by the rules of C# 8, the text `record Line(string Name)` looks like a method, so the error speaks of a modifier and not of records.

</details>
