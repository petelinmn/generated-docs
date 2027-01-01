---
title: "Упражнения: 04 · Изменение кода"
lang: ru
track: roslyn
kind: module
doc: exercises
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · Изменение кода

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. sealed по умолчанию

**Задача:** добавьте `sealed` классам без `sealed`, `abstract` и `static`. Почему на настоящем проекте этого мало?

<details>
<summary>Подсказка</summary>

Новый токен становится первым: он забирает пробелы, стоявшие перед классом.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class OrderService { }
    class Cart { }
    sealed class Clock { }
    abstract class Handler { }
    """).GetRoot();
var types = root.DescendantNodes().OfType<ClassDeclarationSyntax>()
    .Where(item => !item.Modifiers.Any(token => token.Kind() is SyntaxKind.SealedKeyword or SyntaxKind.AbstractKeyword or SyntaxKind.StaticKeyword));
Console.WriteLine(root.ReplaceNodes(types, (_, type) =>
{
    var sealedToken = SyntaxFactory.Token(type.GetLeadingTrivia(), SyntaxKind.SealedKeyword, SyntaxFactory.TriviaList(SyntaxFactory.Space));
    return type.WithoutLeadingTrivia().WithModifiers(type.Modifiers.Insert(0, sealedToken));
}).ToFullString());
```

```text
sealed class OrderService { }
sealed class Cart { }
sealed class Clock { }
abstract class Handler { }
```

Если от класса кто-то наследуется, код перестанет собираться. Сначала соберите по компиляции все `BaseType` и исключите их. У класса с другими модификаторами ведущая trivia лежит на первом из них — `WithoutLeadingTrivia` нужно применить и к нему.

</details>

## 2. Убрать region

**Задача:** удалите `#region` и `#endregion`, сохранив код и обычные комментарии.

<details>
<summary>Подсказка</summary>

Директивы — это trivia перед токенами; вместе с ними уходит и отступ.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class Cart
    {
        #region fields
        int count; // items
        #endregion
        /* never used */
        int total;
    }
    """).GetRoot();
bool IsRegion(SyntaxTrivia trivia) => trivia.Kind() is SyntaxKind.RegionDirectiveTrivia or SyntaxKind.EndRegionDirectiveTrivia;

var tokens = root.DescendantTokens().Where(token => token.LeadingTrivia.Any(IsRegion));
Console.WriteLine(root.ReplaceTokens(tokens, (_, token) =>
{
    var kept = new List<SyntaxTrivia>();
    foreach (SyntaxTrivia trivia in token.LeadingTrivia)
    {
        if (!IsRegion(trivia)) kept.Add(trivia);
        else if (kept is [.., var last] && last.IsKind(SyntaxKind.WhitespaceTrivia)) kept.RemoveAt(kept.Count - 1);
    }
    return token.WithLeadingTrivia(kept);
}).ToFullString());
```

```text
class Cart
{
    int count; // items
    /* never used */
    int total;
}
```

</details>

## 3. Переименовать один метод

**Задача:** переименуйте `Order.Log` в `Write`, не тронув `Logger.Log`.

<details>
<summary>Подсказка</summary>

Отберите токены по символу, затем `ReplaceTokens`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Order
    {
        void Log(string text) { }
        void Save() { Log("save"); other.Log("x"); }
        Logger other = new();
    }
    class Logger { public void Log(string text) { } }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);
ISymbol target = compilation.GetTypeByMetadataName("Order")!.GetMembers("Log").Single();

var root = tree.GetRoot();
var tokens = root.DescendantNodes().OfType<IdentifierNameSyntax>()
    .Where(item => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(item).Symbol, target))
    .Select(item => item.Identifier)
    .Concat(root.DescendantNodes().OfType<MethodDeclarationSyntax>()
        .Where(item => SymbolEqualityComparer.Default.Equals(model.GetDeclaredSymbol(item), target))
        .Select(item => item.Identifier))
    .ToArray();
Console.WriteLine(root.ReplaceTokens(tokens, (old, _) => SyntaxFactory.Identifier("Write").WithTriviaFrom(old)).ToFullString());
```

```text
class Order
{
    void Write(string text) { }
    void Save() { Write("save"); other.Log("x"); }
    Logger other = new();
}
class Logger { public void Log(string text) { } }
```

Полное переименование сложнее: другие файлы, переопределения, `nameof`, конфликт имён. Это делает `Renamer` из [модуля 12](../12-tooling/overview.ru.md).

</details>

## 4. Метод для enum

**Задача:** по `enum` создайте класс с быстрым `ToText` без рефлексии.

<details>
<summary>Подсказка</summary>

Соберите текст и разберите его `ParseCompilationUnit`: так видны ошибки и можно расставить пробелы.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    enum OrderStatus { New, Paid, Sent }
    """;
var type = CSharpSyntaxTree.ParseText(source).GetRoot().DescendantNodes().OfType<EnumDeclarationSyntax>().Single();
string name = type.Identifier.Text;
string arms = string.Concat(type.Members.Select(item => $"{name}.{item.Identifier.Text} => \"{item.Identifier.Text}\", "));
var extension = SyntaxFactory.ParseCompilationUnit($$"""
    static class {{name}}Text { public static string ToText(this {{name}} value) => value switch { {{arms}} _ => value.ToString() }; }
    """);
Console.WriteLine(extension.ContainsDiagnostics);
Console.WriteLine(extension.NormalizeWhitespace().ToFullString());
```

```text
False
static class OrderStatusText
{
    public static string ToText(this OrderStatus value) => value switch
    {
        OrderStatus.New => "New",
        OrderStatus.Paid => "Paid",
        OrderStatus.Sent => "Sent",
        _ => value.ToString()};
}
```

Такой код хочется обновлять при каждом изменении `enum` — это задача для генератора.

</details>
