---
title: "02 · Синтаксические деревья: продвинутая теория"
lang: ru
track: roslyn
kind: module
doc: advanced
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 02 · Синтаксические деревья: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Обходчик

Когда узлов нескольких видов и нужно помнить, где находишься, удобнее класс-обходчик (walker). Пример считает сложность метода: единица плюс каждое ветвление.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("""
    class Cart
    {
        int Total(bool gold) { if (gold) { foreach (var x in y) { if (x > 0) return x; } } return 0; }
        int Count() => 1;
    }
    """).GetRoot();
var walker = new ComplexityWalker();
walker.Visit(root);
foreach (var (method, points) in walker.Result)
    Console.WriteLine($"{method}: {points}");

class ComplexityWalker : CSharpSyntaxWalker
{
    public Dictionary<string, int> Result { get; } = [];
    private string current = "";

    public override void VisitMethodDeclaration(MethodDeclarationSyntax node)
    {
        current = node.Identifier.Text;
        Result[current] = 1;
        base.VisitMethodDeclaration(node);
    }
    public override void VisitIfStatement(IfStatementSyntax node) { Result[current]++; base.VisitIfStatement(node); }
    public override void VisitForEachStatement(ForEachStatementSyntax node) { Result[current]++; base.VisitForEachStatement(node); }
}
```

```text
Total: 4
Count: 1
```

- На каждый вид узла есть метод `Visit…`. Переопределяются только нужные.
- `base.Visit…(node)` продолжает путь вглубь. Без него вложенный `if` внутри `foreach` не посчитался бы.
- Состояние хранится в полях, поэтому один обходчик нельзя использовать из нескольких потоков.

| | `DescendantNodes()` | `CSharpSyntaxWalker` |
|---|---|---|
| Один вид узлов | удобно | многословно |
| Несколько видов за один проход | несколько проходов или `switch` | удобно |
| Пропустить ветку | параметр `descendIntoChildren` | не вызвать `base` |
| Токены и trivia | отдельные методы | `SyntaxWalkerDepth.Token`, `Trivia` |

## Код с ошибками

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var root = CSharpSyntaxTree.ParseText("class Cart { int Total( { return 5 } }").GetRoot();
var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();
Console.WriteLine($"{method.Identifier}, body: {method.Body is not null}");
foreach (var token in root.DescendantTokens().Where(token => token.IsMissing))
    Console.WriteLine($"missing: {token.Kind()}");
```

```text
Total, body: True
missing: CloseParenToken
missing: SemicolonToken
```

Пользователь ещё печатает, скобок не хватает, но дерево построено: метод найден, его тело на месте. Недостающие токены созданы с пустым текстом и признаком `IsMissing`. Лишнее попадает в trivia вида `SkippedTokensTrivia`.

Анализатор работает и в таком коде, в редакторе — постоянно. Поэтому он не должен падать, если чего-то нет: проверяйте `IsMissing` и `null`.

## Образцы

Условие «слева вызов `Count`, справа ноль» цепочкой `if` занимает десять строк. Сопоставление с образцом записывает его той же формой, что у дерева.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    var now = DateTime.Now;
    var utc = DateTime.UtcNow;
    var full = System.DateTime.Now;
    if (items.Count() == 0) { }
    """;
var root = CSharpSyntaxTree.ParseText(source).GetRoot();
foreach (var node in root.DescendantNodes())
{
    if (node is MemberAccessExpressionSyntax { Name.Identifier.Text: "Now", Expression: var owner } && owner.ToString().EndsWith("DateTime"))
        Console.WriteLine($"local time: {node}");
    if (node is BinaryExpressionSyntax
        {
            RawKind: (int)SyntaxKind.EqualsExpression,
            Left: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Count" } list },
            Right: LiteralExpressionSyntax { Token.ValueText: "0" },
        })
        Console.WriteLine($"use !{list.Expression}.Any()");
}
```

```text
local time: DateTime.Now
local time: System.DateTime.Now
use !items.Any()
```

- `RawKind` сравнивают с числом вида, потому что в образце нужна константа; снаружи образца пишут `node.IsKind(SyntaxKind.EqualsExpression)`.
- `Token.ValueText` — значение без кавычек и экранирования.
- Запись `0 == items.Count()` не найдена: для дерева это другая форма. Один смысл — много записей; полный список форм собирают тестами.
- `System.DateTime.Now` найдено проверкой текста — ненадёжно: чужой класс `MyDateTime` тоже подойдёт. Здесь нужны типы.

## Как найти узел по месту

| Вызов | Результат |
|---|---|
| `root.FindToken(position)` | токен под курсором |
| `root.FindNode(span)` | самый маленький узел, покрывающий отрезок |
| `token.Parent` | узел, которому принадлежит токен |
| `node.FirstAncestorOrSelf<MethodDeclarationSyntax>()` | ближайший метод |
| `node.ChildNodes()` | непосредственные потомки |
| `text.Lines[5]` | строка файла и её границы |

Так начинается любое исправление кода: от места диагностики — к узлу.

## `Span` и `FullSpan`

`Span` — место узла без trivia по краям, `FullSpan` — с ней. Диагностику показывают по `Span`, иначе подчёркнутым окажется и комментарий выше. Для метода подчёркивают не весь узел, а `method.Identifier.GetLocation()`: полсотни строк волнистой линии мешают читать.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| нет вызова `base.Visit…` | вложенное не найдено | вызвать, если нужна глубина |
| забыт `RecordDeclarationSyntax` | записи не проверяются | `TypeDeclarationSyntax` для всех типов |
| `as` без проверки на коде с ошибками | падение в редакторе | образцы с `is` |
| подсветка целого класса | шум | `Identifier.GetLocation()` |
| `Token.Text` для имени `@class` | имя с `@` | `ValueText` |

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)

## Источники

- [CSharpSyntaxWalker](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpsyntaxwalker)
- [SyntaxNode](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxnode)
- [Patterns in C#](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)
