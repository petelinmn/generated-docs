---
title: "04 · Изменение кода: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 04-rewriting-code
part: 1
tags: [roslyn, syntax-rewriter, syntax-factory, refactoring, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 04 · Изменение кода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Устаревшая модель

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var tree = CSharpSyntaxTree.ParseText("class Cart { double price; }");
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
SemanticModel model = compilation.GetSemanticModel(tree);

var type = tree.GetRoot().DescendantNodes().OfType<PredefinedTypeSyntax>().Single();
var root = tree.GetRoot().ReplaceNode(type, SyntaxFactory.ParseTypeName("decimal").WithTriviaFrom(type));
var field = root.DescendantNodes().OfType<VariableDeclaratorSyntax>().Single();
try { model.GetDeclaredSymbol(field); }
catch (ArgumentException error) { Console.WriteLine(error.Message); }

SyntaxTree changed = tree.WithRootAndOptions(root, tree.Options);
SemanticModel fresh = compilation.ReplaceSyntaxTree(tree, changed).GetSemanticModel(changed);
field = changed.GetRoot().DescendantNodes().OfType<VariableDeclaratorSyntax>().Single();
Console.WriteLine(((IFieldSymbol)fresh.GetDeclaredSymbol(field)!).Type);
```

```text
Syntax node is not within syntax tree
decimal
```

После `ReplaceNode` корень висит сам по себе: он не входит ни в одну компиляцию. Чтобы снова задавать вопросы о типах, нужны три шага: дерево из нового корня, `ReplaceSyntaxTree`, новая модель. Каждый такой круг заново привязывает код, поэтому правки накапливают и проверяют разом.

`WithRootAndOptions` сохраняет путь к файлу и настройки. `SyntaxFactory.SyntaxTree(root)` их теряет: диагностики останутся без имени файла.

## Пометки

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var mark = new SyntaxAnnotation("generated", "constructor");
var root = CSharpSyntaxTree.ParseText("class Cart { }").GetRoot();
var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
root = root.ReplaceNode(type, type.AddMembers(SyntaxFactory.ParseMemberDeclaration("public Cart() { }")!.WithAdditionalAnnotations(mark)));
root = root.NormalizeWhitespace();
Console.WriteLine(root.GetAnnotatedNodes(mark).Single());
Console.WriteLine(CSharpSyntaxTree.ParseText(root.ToFullString()).GetRoot().GetAnnotatedNodes("generated").Count());
```

```text
public Cart()
    {
    }
0
```

`SyntaxAnnotation` — невидимая метка узла. Она переживает замены и форматирование, но не попадает в текст: после повторного разбора её нет. Ею отмечают места для следующего шага:

| Пометка | Кто её читает |
|---|---|
| `Formatter.Annotation` | выравнивает только этот узел |
| `Simplifier.Annotation` | сокращает `System.DateTime` до `DateTime` |
| `RenameAnnotation.Create()` | IDE предложит ввести имя |
| собственная | ваш следующий проход |

Форматирование и сокращение находятся в пакете Workspaces; их работа показана в [модуле 06](../06-code-fixes/overview.ru.md).

## Справочник методов

| Метод | Назначение |
|---|---|
| `ReplaceNode`, `ReplaceNodes` | заменить узел или много узлов |
| `ReplaceToken`, `ReplaceTokens`, `ReplaceTrivia` | то же для токенов и trivia |
| `InsertNodesBefore`, `InsertNodesAfter` | вставить в список рядом |
| `RemoveNode`, `RemoveNodes` | удалить |
| `With…` (`WithBody`, `WithModifiers`) | копия с другой частью |
| `AddMembers`, `AddModifiers`, `AddUsings` | добавить в список |
| `WithTriviaFrom`, `WithLeadingTrivia`, `WithoutTrivia` | оформление |
| `NormalizeWhitespace` | стандартные пробелы |
| `Parse…`: `Expression`, `Statement`, `MemberDeclaration`, `TypeName`, `CompilationUnit` | узел из текста |

`CSharpSyntaxRewriter` принимает `visitIntoStructuredTrivia`: без него не меняются директивы и `///`-документация.

## Правка текста вместо дерева

Если нужно вставить строку по известной позиции, хватает `SourceText.WithChanges(new TextChange(span, text))`. Это быстрее и не трогает остальное, но о скобках и пробелах вы заботитесь сами. Инструменты миграции часто находят место по дереву, а меняют текст: diff получается наименьшим. Правки применяют одним вызовом: позиции всех `TextChange` считаются по исходному тексту.

## Подвохи

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

var sum = ParseExpression("a + b");
var product = BinaryExpression(SyntaxKind.MultiplyExpression, sum, ParseExpression("c"));
Console.WriteLine($"{product}: {product.Kind()}; after parsing again: {ParseExpression(product.ToString()).Kind()}");
Console.WriteLine(ReturnStatement(ParseExpression("total")));
Console.WriteLine(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal("say \"hi\"")));
Console.WriteLine(ParseExpression("total +").ContainsDiagnostics);
Console.WriteLine(ParseExpression("total; Delete()", consumeFullText: false));
```

```text
a + b*c: MultiplyExpression; after parsing again: AddExpression
returntotal;
"say \"hi\""
True
total
```

1. Узел «умножить `a + b` на `c`» печатается как `a + b*c`, и смысл меняется: скобок никто не добавил. Оборачивайте вложенные выражения: `ParenthesizedExpression`.
2. `ReturnStatement(…)` без пробелов даёт `returntotal;`.
3. Строки создавайте через `Literal`: экранирование сделает он.
4. `ParseExpression` не бросает исключение для `total +`: ошибка внутри узла.
5. С `consumeFullText: false` хвост молча отброшен. По умолчанию он попадёт в узел как ошибка.

Ещё:

- **`SeparatedSyntaxList`** хранит запятые: удаляйте `RemoveAt`, а не пересобирайте список.
- **Концы строк:** вставленный `\n` в файле с `\r\n` даёт смешанные. Берите `SyntaxFactory.ElasticCarriageReturnLineFeed` или настройку файла.
- **BOM и кодировка** теряются при записи: используйте `SourceText.Encoding`.
- **Сгенерированные файлы** (`*.g.cs`, `// <auto-generated>`) править бесполезно.

## Вопросы с собеседований

<details>
<summary>Как изменить неизменяемое дерево?</summary>

Получить новое через `ReplaceNode` или `With…`. Незатронутые зелёные узлы общие, создаётся только путь до корня.

</details>

<details>
<summary>Почему вторая замена в цикле не сработала?</summary>

Узел взят из прежнего дерева, в новом его нет. Нужны `ReplaceNodes` или `TrackNodes`.

</details>

<details>
<summary>Чем `SyntaxFactory` хуже `Parse…`?</summary>

Многословнее и без пробелов. Лучше он там, где части — уже готовые узлы.

</details>

<details>
<summary>Что возвращает `Visit…`, чтобы удалить узел?</summary>

`null`, если узел — элемент списка или необязательная часть.

</details>

<details>
<summary>Когда в переписчике вызывать `base.Visit…`?</summary>

После вопросов к модели о старом узле и до построения замены, чтобы вложенный код тоже обработался.

</details>

<details>
<summary>Почему после правки модель бросает `Syntax node is not within syntax tree`?</summary>

Она принадлежит старому дереву. Нужна новая компиляция с `ReplaceSyntaxTree`.

</details>

<details>
<summary>Зачем нужны `SyntaxAnnotation`?</summary>

Найти узел после следующих правок и передать указания форматированию.

</details>

<details>
<summary>Как не испортить оформление?</summary>

Менять наименьший узел, переносить trivia, форматировать только новое.

</details>

<details>
<summary>Как проверить, что массовая замена безопасна?</summary>

Сравнить диагностики до и после, выбранные перегрузки, прогнать тесты; разбить на небольшие коммиты.

</details>

<details>
<summary>Когда лучше править текст?</summary>

Место известно точно, нужна минимальная разница, структура не нужна.

</details>

## Чек-лист code review

- Результаты методов используются.
- Нет цикла с заменой старых узлов.
- Модели заданы вопросы только о её дереве.
- Вложенные выражения взяты в скобки при необходимости.
- Комментарии не теряются, есть тест.
- `NormalizeWhitespace` — только для нового.
- Разобранный текст проверен на ошибки.

## Связанные материалы

- [02 · Синтаксические деревья](../02-syntax-trees/overview.ru.md)
- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)

## Источники

- [Get started with syntax transformation](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/syntax-transformation)
- [SyntaxAnnotation](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.syntaxannotation)
- [SourceText.WithChanges](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.text.sourcetext.withchanges)
- [SyntaxFactory.ParseExpression](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.syntaxfactory.parseexpression)
