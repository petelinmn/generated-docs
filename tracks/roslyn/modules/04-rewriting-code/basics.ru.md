---
title: "04 · Изменение кода: базовая теория"
lang: ru
track: roslyn
kind: module
doc: basics
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 04 · Изменение кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [синтаксические деревья](../02-syntax-trees/overview.ru.md), [семантическая модель](../03-semantic-model/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В магазине двести мест с `DateTime.Now`. Находить их уже умеем ([модуль 03](../03-semantic-model/overview.ru.md)), осталось заменить на `TimeProvider`. Поиск с заменой по тексту затронет строки и комментарии, а ручная работа займёт день. Здесь правки вносятся в дерево.

После модуля читатель умеет:

- заменять узлы, сохраняя комментарии и отступы;
- писать правило замены для любого вложенного кода;
- добавлять в класс новый член.

## Модель: чертёж на кальке

Инженер не стирает линии на утверждённом чертеже. Он кладёт сверху кальку, перерисовывает одну деталь, а остальное просвечивает. Получаются два чертежа: прежний и новый. `ReplaceNode` работает так же: заменена деталь, все незатронутые части общие.

```mermaid
flowchart LR
  A["старый корень"] --> B["класс"]
  B --> M1["метод A"]
  B --> M2["метод B"]
  A2["новый корень"] --> B2["класс"]
  B2 --> M1
  B2 --> M2N["метод B, новый"]
```

Новые — только узлы на пути от изменения до корня.

## Замена многих мест

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Order
    {
        // when the order was created
        public DateTime Created { get; } = DateTime.Now;   // local
        public DateTime Paid { get; set; } = DateTime.Now;
    }
    """;
SyntaxNode root = CSharpSyntaxTree.ParseText(source).GetRoot();
var calls = root.DescendantNodes().OfType<MemberAccessExpressionSyntax>().Where(item => item.ToString() == "DateTime.Now").ToArray();

SyntaxNode changed = root.ReplaceNodes(calls, (original, _) =>
    SyntaxFactory.ParseExpression("clock.GetUtcNow().UtcDateTime").WithTriviaFrom(original));

Console.WriteLine(changed.ToFullString());
Console.WriteLine($"the source is intact: {root.ToFullString() == source}");
```

```text
class Order
{
    // when the order was created
    public DateTime Created { get; } = clock.GetUtcNow().UtcDateTime;   // local
    public DateTime Paid { get; set; } = clock.GetUtcNow().UtcDateTime;
}
the source is intact: True
```

- `ReplaceNodes` получает список узлов и функцию, которая создаёт замену. Все правки вносятся за один проход.
- `SyntaxFactory.ParseExpression` превращает текст в узел. Это самый понятный способ его получить.
- `WithTriviaFrom(original)` переносит пробелы и комментарии со старого узла.
- Комментарии `// when…` и `// local` остались: они принадлежат соседним токенам.
- Исходное дерево не изменилось.

Для краткости место найдено по тексту. В настоящем инструменте — по символу, как в прошлом модуле. Обратите внимание: вместо местного времени теперь UTC, это смена поведения, а не только записи.

## Правило для всего файла

Когда замена зависит от вида узла и может быть вложенной, пишут наследника `CSharpSyntaxRewriter`.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    void Show(Order? order, Order? other)
    {
        if (order == null) return;
        if (null != other) Print(other);
    }
    """;
SyntaxNode root = CSharpSyntaxTree.ParseText(source).GetRoot();
Console.WriteLine(new NullCheckRewriter().Visit(root).ToFullString());

class NullCheckRewriter : CSharpSyntaxRewriter
{
    public override SyntaxNode? VisitBinaryExpression(BinaryExpressionSyntax node)
    {
        node = (BinaryExpressionSyntax)base.VisitBinaryExpression(node)!;
        ExpressionSyntax? value =
            node.Right.IsKind(SyntaxKind.NullLiteralExpression) ? node.Left :
            node.Left.IsKind(SyntaxKind.NullLiteralExpression) ? node.Right : null;
        if (value is null) return node;
        string? check = node.Kind() switch
        {
            SyntaxKind.EqualsExpression => "is null",
            SyntaxKind.NotEqualsExpression => "is not null",
            _ => null,
        };
        return check is null ? node : SyntaxFactory.ParseExpression($"{value.WithoutTrivia()} {check}").WithTriviaFrom(node);
    }
}
```

```text
void Show(Order? order, Order? other)
{
    if (order is null) return;
    if (other is not null) Print(other);
}
```

- На каждый вид узла есть метод `Visit…`. Он возвращает узел: тот же — значит «не менять», другой — заменить.
- Сначала вызван `base.VisitBinaryExpression(node)`: он обработает вложенные выражения. Забыть его — значит пропустить `(a == null) == (b == null)`.
- Случай `null != other` учтён: `null` может стоять слева.
- `WithoutTrivia` и `WithTriviaFrom` не дают пробелам удвоиться.

Это обходчик из [модуля 02](../02-syntax-trees/overview.ru.md), который умеет возвращать новый узел.

## Новый член класса

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    public class Product
    {
        public string Name { get; }

        public decimal Price { get; }
    }
    """;
var root = CSharpSyntaxTree.ParseText(source).GetCompilationUnitRoot();
var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();

var properties = type.Members.OfType<PropertyDeclarationSyntax>().ToArray();
string parameters = string.Join(", ", properties.Select(item => $"{item.Type.WithoutTrivia()} {Camel(item.Identifier.Text)}"));
string body = string.Concat(properties.Select(item => $"        {item.Identifier.Text} = {Camel(item.Identifier.Text)};\n"));
var constructor = SyntaxFactory.ParseMemberDeclaration(
    $"\n    public {type.Identifier.Text}({parameters})\n    {{\n{body}    }}\n")!;

Console.WriteLine(root.ReplaceNode(type, type.AddMembers(constructor)).ToFullString());

static string Camel(string name) => char.ToLowerInvariant(name[0]) + name[1..];
```

```text
public class Product
{
    public string Name { get; }

    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}
```

- Свойства прочитаны из дерева, из них собран текст конструктора.
- `ParseMemberDeclaration` разобрал его в узел. Отступы и пустая строка записаны прямо в тексте.
- `AddMembers` вернул новый класс, `ReplaceNode` — новый файл.

## Когда использовать

**Подходит:** переход на новый API во многих файлах, исправление, которое предлагает анализатор, добавление однотипных членов.

**Не подходит, лучше взять другое:**

- создать файл целиком → обычная строка; дерево не нужно;
- код должен обновляться вместе с исходным → [генератор](../../overview.ru.md);
- разовое переименование → IDE.

| | Правка дерева | Замена по тексту | Генератор |
|---|---|---|---|
| Меняет существующий код | да | да | нет, только добавляет |
| Понимает структуру | да | нет | да |
| Сохраняет оформление | да, если заботиться | да | — |
| Когда выполняется | по команде | по команде | при каждой сборке |

## Попробуйте сами

<details>
<summary>Уберите `.WithTriviaFrom(original)` в первом примере. Что изменится?</summary>

Здесь — ничего: у выражения нет своих пробелов и комментариев. Напишите `/* local */ DateTime.Now`, и комментарий пропадёт.

</details>

<details>
<summary>Добавьте в `if` условие `order == null && other == null`. Справится ли правило?</summary>

Да: `base.Visit…` заходит внутрь `&&`, и заменены оба сравнения.

</details>

<details>
<summary>Не сохраняйте результат: `root.ReplaceNode(…);` отдельной строкой. Что будет в файле?</summary>

Прежний текст: метод вернул новое дерево, и его выбросили.

</details>

## Частые ошибки

- ❌ Выбросить результат `ReplaceNode` → ✅ `root = root.ReplaceNode(…)`.
- ❌ Заменять в цикле узлы, найденные до первой правки → ✅ `ReplaceNodes` одним вызовом.
- ❌ Забыть про комментарии → ✅ `WithTriviaFrom`.

## Итоги

- Правка создаёт новое дерево и переиспользует неизменённое.
- Одно место — `ReplaceNode`, много — `ReplaceNodes`, правило — `CSharpSyntaxRewriter`.
- Новый узел — из текста через `Parse…`.

**Дальше:** программа запускается вручную, а правило должно срабатывать, пока код пишут. Для этого его превращают в анализатор — [модуль 05](../05-analyzers/overview.ru.md).

## Связанные материалы

- [02 · Синтаксические деревья](../02-syntax-trees/overview.ru.md)
- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)

## Источники

- [Get started with syntax transformation](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/syntax-transformation)
- [CSharpSyntaxRewriter](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpsyntaxrewriter)
- [SyntaxNodeExtensions.ReplaceNodes](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxnodeextensions.replacenodes)
