---
title: "02 · Синтаксические деревья: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 02-syntax-trees
part: 1
tags: [roslyn, syntax-tree, ast, csharp, trivia]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 02 · Синтаксические деревья: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Красные и зелёные узлы

У узла есть родитель и место в файле. Но если дерево неизменяемо, то добавленный в начало пробел сдвигает все позиции — неужели создавать всё заново? Roslyn держит два дерева.

- **Зелёное** — внутреннее: вид, ширина текста и потомки. Позиции и родителя нет, поэтому поддерево можно переиспользовать в другом файле и в другом месте.
- **Красное** — то, с чем работает программа: обёртки с `Parent` и `Span`. Они создаются по мере обхода и вычисляют позицию из ширин.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

SyntaxTree tree = CSharpSyntaxTree.ParseText("class Cart { int count; }");
SyntaxNode root = tree.GetRoot();
Console.WriteLine(ReferenceEquals(root, tree.GetRoot()));

var field = root.DescendantNodes().OfType<FieldDeclarationSyntax>().Single();
SyntaxNode changed = root.RemoveNode(field, SyntaxRemoveOptions.KeepNoTrivia)!;
Console.WriteLine($"{root} -> {changed}");
Console.WriteLine($"{field.Span} {field.Parent!.Kind()}");

var oldName = ((CompilationUnitSyntax)root).Members[0].GetFirstToken();
var newName = ((CompilationUnitSyntax)changed).Members[0].GetFirstToken();
Console.WriteLine($"{oldName == newName} {oldName.IsEquivalentTo(newName)}");
```

```text
True
class Cart { int count; } -> class Cart { }
[13..23) ClassDeclaration
False True
```

- Повторный `GetRoot()` возвращает тот же объект.
- После `RemoveNode` старое дерево цело, `field` по-прежнему принадлежит ему. Использовать старый узел для поиска в новом дереве нельзя — это другие объекты.
- Токен `class` до и после: `==` ложно (разные деревья), `IsEquivalentTo` истинно (одинаковое содержание).

## Повторный разбор

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

string method(int i) => $"    int M{i}() => {i};\n";
string source = "class Cart\n{\n" + string.Concat(Enumerable.Range(0, 2000).Select(method)) + "}\n";
SyntaxTree before = CSharpSyntaxTree.ParseText(source);
before.GetRoot();

int position = source.IndexOf("=> 7;") + 3;
SourceText text = before.GetText().WithChanges(new TextChange(new TextSpan(position, 1), "70"));
SyntaxTree after = before.WithChangedText(text);

Console.WriteLine(string.Join("; ", after.GetChanges(before)));
Console.WriteLine($"changed spans: {after.GetChangedSpans(before).Count}");
Console.WriteLine($"equivalent without the bodies: {SyntaxFactory.AreEquivalent(before, after, topLevel: true)}");
Console.WriteLine($"equivalent: {SyntaxFactory.AreEquivalent(before, after, topLevel: false)}");
```

```text
TextChange: { [163..163), "0" }
changed spans: 1
equivalent without the bodies: True
equivalent: False
```

`WithChangedText` сравнивает тексты и разбирает заново только задетый участок, остальные зелёные узлы берёт из старого дерева. В файле с двумя тысячами методов изменён один символ.

`AreEquivalent(…, topLevel: true)` отвечает на вопрос «изменились ли объявления?». Здесь поправлено только тело метода, поэтому другие файлы перепроверять не нужно. Так IDE экономит работу при каждом нажатии клавиши.

## Справочник: виды trivia

| `SyntaxKind` | Что |
|---|---|
| `WhitespaceTrivia`, `EndOfLineTrivia` | пробелы, конец строки |
| `SingleLineCommentTrivia`, `MultiLineCommentTrivia` | `//`, `/* */` |
| `SingleLineDocumentationCommentTrivia` | `///`; внутри — собственное дерево XML |
| `IfDirectiveTrivia`, `RegionDirectiveTrivia`, `PragmaWarningDirectiveTrivia` | директивы |
| `DisabledTextTrivia` | код, исключённый через `#if` |
| `SkippedTokensTrivia` | не понятое разбором |

У директив и документации `HasStructure` истинно, дерево внутри — `GetStructure()`. Чтобы обход зашёл внутрь, нужен `descendIntoTrivia: true`.

## Справочник: узлы и виды

| Общий класс | Конкретные |
|---|---|
| `ExpressionSyntax` | вызов, обращение, литерал, лямбда |
| `StatementSyntax` | `if`, `return`, объявление переменной, блок |
| `MemberDeclarationSyntax` | метод, свойство, поле, тип |
| `BaseTypeDeclarationSyntax` | класс, структура, запись, интерфейс, `enum` |
| `BaseMethodDeclarationSyntax` | метод, конструктор, оператор |
| `LambdaExpressionSyntax` | с одним параметром и со скобками |
| `BaseNamespaceDeclarationSyntax` | `namespace X { }` и `namespace X;` |

Один класс может служить нескольким видам: `BinaryExpressionSyntax` — это и `AddExpression`, и `LogicalAndExpression`. Поэтому проверяют и класс, и `Kind()`.

## Подвохи

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

ExpressionSyntax One(string text) => SyntaxFactory.ParseExpression(text);
Console.WriteLine(One("a+b").ToString() == One("a + b").ToString());
Console.WriteLine(SyntaxFactory.AreEquivalent(One("a+b"), One("a + b")));
Console.WriteLine(One("a < b").Kind());
Console.WriteLine(One("nameof(x)").Kind());
Console.WriteLine(((LiteralExpressionSyntax)One("1_000")).Token.Value);
Console.WriteLine(One("@class").GetFirstToken().ValueText);
Console.WriteLine(One("-5").Kind());
```

```text
False
True
LessThanExpression
InvocationExpression
1000
class
UnaryMinusExpression
```

1. `ToString()` сохраняет внутренние пробелы: тексты одинаковых выражений не равны. Сравнивайте `SyntaxFactory.AreEquivalent` или `IsEquivalentTo`.
2. `nameof(x)` для дерева — обычный вызов: `nameof` не ключевое слово. Отличает его только семантика.
3. Значение литерала — в `Token.Value`, уже как число.
4. `-5` — не литерал, а минус и литерал `5`. Поиск отрицательных чисел по `LiteralExpressionSyntax` ничего не найдёт.

Ещё:

- **`var` — не ключевое слово:** это `IdentifierNameSyntax` с именем `var`; признак — `type.IsVar`.
- **Исключённый код** под `#if` в дерево не попадает: правило его не проверит.
- **Хранить узел** — значит держать в памяти всё дерево и текст. В кэшах хранят строки и позиции ([модуль 09](../09-performance/overview.ru.md)).
- **Глубокая рекурсия:** выражение из десятков тысяч `+` может переполнить стек обходчика.

## Вопросы с собеседований

<details>
<summary>Чем синтаксическое дерево Roslyn отличается от обычного AST?</summary>

Оно полное: содержит скобки, пробелы и комментарии и восстанавливает исходный текст точно.

</details>

<details>
<summary>Чем узел отличается от токена?</summary>

Узел — конструкция и имеет потомков; токен — лист: слово, знак, литерал.

</details>

<details>
<summary>К чему прикреплён комментарий в конце строки?</summary>

К предыдущему токену как хвостовая trivia. Комментарий на отдельной строке — к следующему токену.

</details>

<details>
<summary>Зачем нужны красные и зелёные узлы?</summary>

Зелёные не знают позиции и родителя, поэтому переиспользуются между версиями; красные добавляют позицию и родителя по требованию.

</details>

<details>
<summary>Что будет с деревом, если в коде нет закрывающей скобки?</summary>

Дерево построится, скобка появится как токен с `IsMissing`, ошибка попадёт в диагностики.

</details>

<details>
<summary>Когда `Walker` лучше `DescendantNodes`?</summary>

Несколько видов узлов за проход, нужно состояние или пропуск веток.

</details>

<details>
<summary>Почему `method.Body` бывает `null`?</summary>

Метод со стрелкой, абстрактный, `partial` или из интерфейса.

</details>

<details>
<summary>Можно ли по дереву понять, что `Now` — свойство `System.DateTime`?</summary>

Нет, только предположить по тексту. Нужна семантическая модель.

</details>

<details>
<summary>Как сравнить два фрагмента без учёта пробелов?</summary>

`SyntaxFactory.AreEquivalent(a, b)`.

</details>

<details>
<summary>Почему опасно хранить `SyntaxNode` в кэше?</summary>

Он удерживает всё дерево, а после правки файла относится к старой версии.

</details>

## Чек-лист code review

- Условие построено на узлах, а не на `ToString()`.
- Обработаны оба вида тела, записи и оба вида `namespace`.
- Код не падает на незаконченном тексте.
- Подсвечивается короткий участок.
- Для имён берётся `ValueText`.
- Проверено и `Kind()`, если класс общий.
- Узлы не хранятся дольше обработки.

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)

## Источники

- [Work with syntax](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-syntax)
- [Persistence, façades and Roslyn's red-green trees](https://learn.microsoft.com/archive/blogs/ericlippert/persistence-facades-and-roslyns-red-green-trees)
- [SyntaxKind](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.syntaxkind)
- [SyntaxTree.WithChangedText](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxtree.withchangedtext)
