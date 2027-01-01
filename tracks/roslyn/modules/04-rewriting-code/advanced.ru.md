---
title: "04 · Изменение кода: продвинутая теория"
lang: ru
track: roslyn
kind: module
doc: advanced
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 04 · Изменение кода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Собрать или разобрать

Один и тот же узел двумя способами:

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

var byHand = PropertyDeclaration(PredefinedType(Token(SyntaxKind.DecimalKeyword)), Identifier("Price"))
    .AddModifiers(Token(SyntaxKind.PublicKeyword))
    .AddAccessorListAccessors(
        AccessorDeclaration(SyntaxKind.GetAccessorDeclaration).WithSemicolonToken(Token(SyntaxKind.SemicolonToken)));
var parsed = ParseMemberDeclaration("public decimal Price { get; }")!;

Console.WriteLine(byHand.ToFullString());
Console.WriteLine(byHand.NormalizeWhitespace().ToFullString());
Console.WriteLine(AreEquivalent(byHand, parsed));
```

```text
publicdecimalPrice{get;}
public decimal Price { get; }
True
```

- `SyntaxFactory` собирает узел по частям. Пробелов между токенами нет: `publicdecimalPrice{get;}` — так файл не разберётся.
- `NormalizeWhitespace()` расставляет стандартные пробелы.
- `ParseMemberDeclaration` короче, пробелы — как в тексте. По структуре узлы равны.

| | `SyntaxFactory` | `Parse…` |
|---|---|---|
| Читается | тяжело | как код |
| Части — готовые узлы | подставляются напрямую | через текст |
| Опечатка | не скомпилируется | узел с ошибкой: проверяйте `ContainsDiagnostics` |
| Скорость | выше | ниже |

Код сборки не пишут по памяти: сайт RoslynQuoter показывает вызовы `SyntaxFactory` для любого фрагмента.

`NormalizeWhitespace()` применяют только к новым узлам. Вызванный для всего файла, он перепишет чужое оформление.

## Несколько правок подряд

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

SyntaxNode root = CSharpSyntaxTree.ParseText("class A { } class B { } class C { }").GetRoot();
var types = root.DescendantNodes().OfType<ClassDeclarationSyntax>().ToArray();

SyntaxNode wrong = root;
foreach (var type in types)
    wrong = wrong.ReplaceNode(type, type.WithIdentifier(SyntaxFactory.Identifier($"Shop{type.Identifier.Text} ")));
Console.WriteLine($"old nodes:  {wrong}");

SyntaxNode tracked = root.TrackNodes(types);
foreach (var type in types)
{
    var current = tracked.GetCurrentNode(type)!;
    tracked = tracked.ReplaceNode(current, current.WithIdentifier(SyntaxFactory.Identifier($"Shop{type.Identifier.Text} ")));
}
Console.WriteLine($"TrackNodes: {tracked}");
```

```text
old nodes:  class ShopA { } class B { } class C { }
TrackNodes: class ShopA { } class ShopB { } class ShopC { }
```

В первом варианте изменён только класс `A`: после первой правки `B` и `C` старого дерева в новом не найдены. `ReplaceNode` не сообщает об этом — просто ничего не делает.

Решения по порядку простоты:

1. `ReplaceNodes` — если все правки одного рода.
2. Правки с конца файла к началу — только для работы с текстом и позициями.
3. `TrackNodes` и `GetCurrentNode` — если правки зависят друг от друга.
4. `SyntaxEditor` из пакета Workspaces — записывает правки и применяет их разом.

## Удаление

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Cart
    {
        int count;

        // old discount
        int discount;
    }
    """;
SyntaxNode root = CSharpSyntaxTree.ParseText(source).GetRoot();
var field = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Last();
foreach (var options in new[] { SyntaxRemoveOptions.KeepNoTrivia, SyntaxRemoveOptions.KeepExteriorTrivia })
    Console.WriteLine($"--- {options}\n{root.RemoveNode(field, options)}");
```

```text
--- KeepNoTrivia
class Cart
{
    int count;
}
--- KeepExteriorTrivia
class Cart
{
    int count;

    // old discount

}
```

- `KeepNoTrivia` удаляет член вместе с комментарием над ним — обычно это и нужно.
- `KeepExteriorTrivia` оставляет комментарии и пустые строки.
- `KeepUnbalancedDirectives` не даёт разорвать пару `#if` и `#endif`.

В `CSharpSyntaxRewriter` удаление — это `return null`. Там, где узел обязателен (условие `if`), так делать нельзя: дерево станет неверным.

## Правка зависит от типов

Переписчик получает модель через конструктор и спрашивает о **старых** узлах, до вызова `base.Visit…`:

```csharp
public override SyntaxNode? VisitInvocationExpression(InvocationExpressionSyntax node)
{
    ISymbol? target = model.GetSymbolInfo(node).Symbol;              // the original node
    var visited = (InvocationExpressionSyntax)base.VisitInvocationExpression(node)!;
    return SymbolEqualityComparer.Default.Equals(target, oldMethod) ? Replace(visited) : visited;
}
```

Поменяйте первые две строки местами, и модель откажется отвечать: изменённого узла в её дереве нет.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| правки по старым узлам в цикле | выполняется только первая | `ReplaceNodes`, `TrackNodes` |
| `NormalizeWhitespace` на весь файл | огромный diff | только новые узлы |
| вопрос модели после `base.Visit…` | исключение | спросить раньше |
| `Parse…` без проверки | ошибочный код в файле | `ContainsDiagnostics` |
| короткое имя типа | нет `using` | полное имя и `Simplifier` |

## Связанные материалы

- [02 · Синтаксические деревья](../02-syntax-trees/overview.ru.md)
- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)

## Источники

- [SyntaxFactory](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.syntaxfactory)
- [SyntaxRemoveOptions](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxremoveoptions)
- [SyntaxNodeExtensions.TrackNodes](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxnodeextensions.tracknodes)
- [RoslynQuoter](https://github.com/KirillOsenkov/RoslynQuoter)
