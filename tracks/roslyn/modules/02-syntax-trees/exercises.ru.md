---
title: "Упражнения: 02 · Синтаксические деревья"
lang: ru
track: roslyn
kind: module
doc: exercises
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 02 · Синтаксические деревья

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Список TODO

**Задача:** выведите комментарии с `TODO` и номера строк, не путая их с текстом в строках.

<details>
<summary>Подсказка</summary>

`DescendantTrivia()` и два вида комментариев.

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
        // TODO: coupons
        int count; // enough
        /* TODO: remove */
        int old;
    }
    """).GetRoot();
foreach (var trivia in root.DescendantTrivia())
    if ((trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)) && trivia.ToString().Contains("TODO"))
        Console.WriteLine($"{trivia.GetLocation().GetLineSpan().StartLinePosition.Line + 1}: {trivia}");
```

```text
3: // TODO: coupons
5: /* TODO: remove */
```

</details>

## 2. Слишком много параметров

**Задача:** найдите методы и записи, у которых больше четырёх параметров.

<details>
<summary>Подсказка</summary>

У всех один узел — `ParameterListSyntax`; кому он принадлежит, скажет `Parent`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class Cart { void Add(int id, int count, string coupon, bool gift, string note) { } void Clear() { } }
    record Order(int A, int B, int C, int D, int E);
    """).GetRoot();
foreach (var list in root.DescendantNodes().OfType<ParameterListSyntax>().Where(item => item.Parameters.Count > 4))
    Console.WriteLine(list.Parent switch
    {
        MethodDeclarationSyntax method => $"method {method.Identifier}: {list.Parameters.Count}",
        TypeDeclarationSyntax type => $"{type.Keyword} {type.Identifier}: {list.Parameters.Count}",
        _ => list.ToString(),
    });
```

```text
method Add: 5
record Order: 5
```

Конструкторы, делегаты и локальные функции попадут в последнюю ветку `switch`: добавьте для них отдельные.

</details>

## 3. Глубина вложенности

**Задача:** для каждого метода выведите наибольшую глубину вложенных блоков.

<details>
<summary>Подсказка</summary>

Для каждого блока посчитайте блоки над ним до метода.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class A { void M() { { { { } } } } void N() { } }
    """).GetRoot();
foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
{
    int depth = method.DescendantNodes().OfType<BlockSyntax>()
        .Select(block => block.AncestorsAndSelf().TakeWhile(node => node != method).OfType<BlockSyntax>().Count()).DefaultIfEmpty().Max();
    Console.WriteLine($"{method.Identifier}: {depth}");
}
```

```text
M: 4
N: 1
```

Единица — тело самого метода. Для больших файлов быстрее обходчик со счётчиком: один проход вместо подъёма от каждого блока.

</details>

## 4. Открытые типы библиотеки

**Задача:** выведите полные имена открытых типов файла, включая вложенные.

<details>
<summary>Подсказка</summary>

`AncestorsAndSelf()`, пространство имён и внешние типы.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    namespace Shop;
    public class Cart { public class Line { } }
    internal interface IStore { }
    public enum Kind { New }
    """).GetRoot();
foreach (var type in root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().Where(type => type.Modifiers.Any(SyntaxKind.PublicKeyword)))
    Console.WriteLine(string.Join(".", type.AncestorsAndSelf().Reverse().Select(node => node switch
    {
        BaseNamespaceDeclarationSyntax space => space.Name.ToString(),
        BaseTypeDeclarationSyntax outer => outer.Identifier.Text,
        _ => null,
    }).OfType<string>()));
```

```text
Shop.Cart
Shop.Cart.Line
Shop.Kind
```

Открытый тип внутри закрытого сюда тоже попадёт, хотя снаружи он недоступен. Точный ответ даёт символ и его `DeclaredAccessibility` — это уже семантическая модель.

</details>
