---
title: "02 · Синтаксические деревья: базовая теория"
lang: ru
track: roslyn
kind: module
doc: basics
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 02 · Синтаксические деревья: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [компилятор как библиотека](../01-compiler-pipeline/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В магазине исчезали заказы: метод сохранения проглатывал ошибку пустым `catch`. Нужно найти все такие места. Поиск по тексту ненадёжен: `catch` бывает в строке и в комментарии, скобки стоят на разных строках. [Компилятор](../01-compiler-pipeline/overview.ru.md) уже разобрал файл в дерево — искать будем в нём.

После модуля читатель умеет:

- отличать узел, токен и trivia;
- находить конструкции и сообщать номер строки;
- узнавать, как называется нужный узел.

## Модель: разбор предложения

На уроке языка предложение делят на части: подлежащее, сказуемое, дополнение. Каждая часть состоит из слов, между словами — пробелы. У кода так же:

- **узел** — часть предложения: присваивание, умножение, метод. Узлы вложены друг в друга;
- **токен** — слово или знак: `total`, `=`, `2`. Это листья, глубже ничего нет;
- **trivia** — то, что не влияет на смысл: пробелы, переводы строк, комментарии. Она прикреплена к токенам.

Вот строка `total = price * 2;`:

```mermaid
flowchart TD
  S["ExpressionStatement"] --> A["SimpleAssignmentExpression"]
  S --> SC[";"]
  A --> N1["IdentifierName"]
  A --> EQ["="]
  A --> M["MultiplyExpression"]
  N1 --> T1["total"]
  M --> N2["IdentifierName"]
  M --> ST["*"]
  M --> L["NumericLiteralExpression"]
  N2 --> T2["price"]
  L --> T3["2"]
```

## Дерево своими глазами

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var root = CSharpSyntaxTree.ParseText("total = price * 2; // sum").GetRoot();
Print(root, 0);

static void Print(SyntaxNodeOrToken item, int depth)
{
    string text = item.IsToken ? $" \"{item.AsToken().Text}\"" : "";
    Console.WriteLine($"{new string(' ', depth * 2)}{item.Kind()}{text}");
    foreach (var child in item.ChildNodesAndTokens())
        Print(child, depth + 1);
}
```

```text
CompilationUnit
  GlobalStatement
    ExpressionStatement
      SimpleAssignmentExpression
        IdentifierName
          IdentifierToken "total"
        EqualsToken "="
        MultiplyExpression
          IdentifierName
            IdentifierToken "price"
          AsteriskToken "*"
          NumericLiteralExpression
            NumericLiteralToken "2"
      SemicolonToken ";"
  EndOfFileToken ""
```

- Отступ показывает вложенность. В кавычках — текст токенов.
- Умножение лежит внутри присваивания: приоритет операций уже учтён.
- Комментарий не показан: он — trivia при токене `;`.
- Имя вида (`Kind`) — то, что понадобится для поиска.

Писать такую печать каждый раз не нужно. В Visual Studio есть окно **Syntax Visualizer**, на sharplab.io — режим **Syntax Tree**: щёлкните по коду и узнаете, как называется узел.

## Поиск пустых `catch`

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class OrderService
    {
        public void Save() { try { Write(); } catch { } }
        public void Load() { try { Read(); } catch (IOException e) { Log(e); } }
        void Write() { Thread.Sleep(100); }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source, path: "OrderService.cs");
SyntaxNode root = tree.GetRoot();

foreach (var clause in root.DescendantNodes().OfType<CatchClauseSyntax>().Where(item => item.Block.Statements.Count == 0))
{
    int line = clause.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
    string method = clause.Ancestors().OfType<MethodDeclarationSyntax>().First().Identifier.Text;
    Console.WriteLine($"line {line}, {method}: empty catch");
}
foreach (var call in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
    Console.WriteLine(call);
```

```text
line 3, Save: empty catch
Write()
Read()
Log(e)
Thread.Sleep(100)
```

- `DescendantNodes()` перечисляет все узлы ниже данного, `OfType<CatchClauseSyntax>()` оставляет нужные. Класс узла заканчивается на `Syntax`, его свойства — части конструкции: у `catch` есть `Declaration`, `Filter`, `Block`.
- `Block.Statements.Count == 0` — условие «пустой». Расстановка скобок и пробелов не важна.
- `GetLocation().GetLineSpan()` даёт строку и столбец, считая с нуля.
- `Ancestors()` идёт вверх: так найден метод, в котором ошибка.
- `InvocationExpressionSyntax` — любой вызов. Найдены и `Write()`, и `Thread.Sleep(100)`.

## Пробелы и комментарии

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    // the price without tax
    decimal  price = 5m;   // euro
    """;
var root = CSharpSyntaxTree.ParseText(source).GetRoot();
SyntaxToken first = root.GetFirstToken();
foreach (SyntaxTrivia trivia in first.LeadingTrivia.Concat(root.DescendantTokens().Single(token => token.IsKind(SyntaxKind.SemicolonToken)).TrailingTrivia))
    Console.WriteLine($"{trivia.Kind()}: {trivia.ToString().Trim()}");

var statement = root.DescendantNodes().OfType<LocalDeclarationStatementSyntax>().Single();
Console.WriteLine($"[{statement}]");
Console.WriteLine(root.ToFullString() == source);
```

```text
SingleLineCommentTrivia: // the price without tax
EndOfLineTrivia:
WhitespaceTrivia:
SingleLineCommentTrivia: // euro
[decimal  price = 5m;]
True
```

- Комментарий перед `decimal` — ведущая trivia (leading) этого токена, комментарий после `;` — хвостовая (trailing). Правило: до конца строки — хвост предыдущего токена, дальше — начало следующего.
- `ToString()` узла не включает trivia по краям, но сохраняет внутри: два пробела остались.
- `ToFullString()` возвращает текст до последнего символа. Поэтому инструмент может поправить одно место и не тронуть оформление остального.

## Часто нужные узлы

| Узел | Код | Полезные свойства |
|---|---|---|
| `ClassDeclarationSyntax` | `class Cart { }` | `Identifier`, `Members`, `BaseList` |
| `MethodDeclarationSyntax` | `int Total() { }` | `ReturnType`, `ParameterList`, `Body`, `ExpressionBody` |
| `PropertyDeclarationSyntax` | `int Count { get; }` | `Type`, `AccessorList` |
| `LocalDeclarationStatementSyntax` | `var a = 1;` | `Declaration.Variables` |
| `InvocationExpressionSyntax` | `Save(order)` | `Expression`, `ArgumentList` |
| `MemberAccessExpressionSyntax` | `cart.Total` | `Expression`, `Name` |
| `ObjectCreationExpressionSyntax` | `new Cart()` | `Type`, `ArgumentList` |
| `AttributeSyntax` | `[Obsolete]` | `Name`, `ArgumentList` |

## Когда использовать

**Подходит:** вопрос о форме кода — длина метода, вложенность, пустой блок, стиль, комментарии.

**Не подходит, лучше взять другое:**

- вопрос о смысле: «это вызов `List.Add` или моего `Add`?» → [семантическая модель](../../overview.ru.md);
- нужен просто текст → поиск.

| | Дерево | Семантическая модель | Регулярное выражение |
|---|---|---|---|
| Нужны ссылки на сборки | нет | да | нет |
| Скорость | высокая | ниже | высокая |
| Путает строку и код | нет | нет | да |
| Различает одноимённые типы | нет | да | нет |

## Попробуйте сами

<details>
<summary>Добавьте в `OrderService` строку `var text = "catch { }";`. Найдётся ли она?</summary>

Нет: для дерева это один токен-строка.

</details>

<details>
<summary>Сделайте `catch { /* ignore */ }`. Сообщит ли программа о нём?</summary>

Да: комментарий — trivia, операторов в блоке нет. Если договориться, что комментарий объясняет причину, проверьте trivia у закрывающей скобки.

</details>

<details>
<summary>Добавьте `int Twice(int x) => x * 2;` и обратитесь к `method.Body!.Statements`. Что будет?</summary>

`NullReferenceException`: у метода со стрелкой тело — в `ExpressionBody`, а `Body` равно `null`. Это частая ошибка в анализаторах.

</details>

## Частые ошибки

- ❌ `node.ToString().Contains("DateTime.Now")` → ✅ узел `MemberAccessExpressionSyntax` и его свойства.
- ❌ Забыть про `ExpressionBody` → ✅ обработать оба вида тела.
- ❌ Показывать строку из `GetLineSpan()` как есть → ✅ прибавить 1.

## Итоги

- Узлы — конструкции, токены — слова, trivia — оформление.
- Поиск: вниз `DescendantNodes`, вверх `Ancestors`.
- Название узла подсказывает Syntax Visualizer.
- Дерево хранит текст полностью.

**Дальше:** дерево видит запись `Save(order)`, но не знает, чей это `Save`. На вопросы о смысле отвечает [модуль 03](../03-semantic-model/overview.ru.md).

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)

## Источники

- [Work with syntax](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-syntax)
- [Get started with syntax analysis](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/syntax-analysis)
- [Explore code with the Roslyn syntax visualizer](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/syntax-visualizer)
