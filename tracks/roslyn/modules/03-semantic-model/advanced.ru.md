---
title: "03 · Семантическая модель: продвинутая теория"
lang: ru
track: roslyn
kind: module
doc: advanced
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 03 · Семантическая модель: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Тип и преобразованный тип

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Cart
    {
        void M(int count, decimal price, string? name)
        {
            decimal total = count;
            double ratio = count / 2;
            object box = count;
            System.Func<int, int> twice = x => x * 2;
        }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
foreach (var value in tree.GetRoot().DescendantNodes().OfType<EqualsValueClauseSyntax>().Select(item => item.Value))
{
    TypeInfo info = model.GetTypeInfo(value);
    Console.WriteLine($"{value}: {info.Type?.ToDisplayString() ?? "no type"} -> {info.ConvertedType} ({model.GetConversion(value)})");
}
```

```text
count: int -> decimal (ImplicitNumeric)
count / 2: int -> double (ImplicitNumeric)
count: int -> object (Boxing)
x => x * 2: no type -> System.Func<int, int> (AnonymousFunction)
```

`TypeInfo.Type` — собственный тип выражения, `ConvertedType` — тот, что требует место. Разница показывает скрытое преобразование:

- `count / 2` сначала вычислено как `int`, потом стало `double`: дробная часть потеряна. На этом строят правило «целочисленное деление присвоено дробному»;
- `object box = count` — упаковка (boxing), выделение памяти;
- у лямбды и у `null` своего типа нет, `Type` равен `null`.

## Потоки данных

Вопрос «можно ли вынести этот цикл в метод?» — это вопрос о переменных: что нужно передать и что вернуть.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Cart
    {
        int Total(int[] prices, int discount)
        {
            int sum = 0;
            int unused = 5;
            foreach (var price in prices) { sum += price; if (price < 0) return -1; }
            return sum - discount;
        }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
var loop = tree.GetRoot().DescendantNodes().OfType<ForEachStatementSyntax>().Single();

DataFlowAnalysis data = model.AnalyzeDataFlow(loop)!;
Console.WriteLine($"comes in: {Names(data.DataFlowsIn)}; goes out: {Names(data.DataFlowsOut)}; written: {Names(data.WrittenInside)}");
ControlFlowAnalysis control = model.AnalyzeControlFlow(loop)!;
Console.WriteLine($"returns inside: {control.ReturnStatements.Length}, end is reachable: {control.EndPointIsReachable}");

var body = tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().Single().Body!;
data = model.AnalyzeDataFlow(body)!;
Console.WriteLine($"declared, never read: {Names(data.VariablesDeclared.Except(data.ReadInside, SymbolEqualityComparer.Default).OfType<ISymbol>())}");

static string Names(IEnumerable<ISymbol> symbols) => string.Join(", ", symbols.Select(item => item.Name));
```

```text
comes in: prices, sum; goes out: sum; written: sum, price
returns inside: 1, end is reachable: True
declared, never read: unused
```

- `DataFlowsIn` — станет параметрами, `DataFlowsOut` — результатом.
- `ReturnStatements` внутри цикла мешает выделению: `return` вышел бы не из того метода.
- Объявлена, но не прочитана — лишняя переменная.

Анализ работает в пределах одного метода и не знает значений: условие `if (price < 0)` считается возможным в обе стороны.

## `IOperation`: смысл без формы

Запись `items.Count() == 0`, `0 == Enumerable.Count(items)` и `items is []` — разные деревья. Слой операций показывает код после привязки: вызов расширения уже развёрнут в обычный, имена заменены символами.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

string source = """
    using System.Collections.Generic;
    using System.Linq;
    class Cart
    {
        bool A(List<int> items) => items.Count() == 0;
        bool B(List<int> items) => 0 == Enumerable.Count(items);
        void C(int x) { x += 5; x++; }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
foreach (var node in tree.GetRoot().DescendantNodes().OfType<ArrowExpressionClauseSyntax>())
{
    var invocation = model.GetOperation(node)!.Descendants().OfType<IInvocationOperation>().Single();
    Console.WriteLine($"{invocation.Syntax}: {invocation.TargetMethod.ContainingType.Name}.{invocation.TargetMethod.Name}, arguments: {invocation.Arguments.Length}");
}
foreach (var node in tree.GetRoot().DescendantNodes().OfType<ExpressionStatementSyntax>())
    Console.WriteLine($"{node.Expression}: {model.GetOperation(node.Expression)!.Kind}");
```

```text
items.Count(): Enumerable.Count, arguments: 1
Enumerable.Count(items): Enumerable.Count, arguments: 1
x += 5: CompoundAssignment
x++: Increment
```

- Оба вызова `Count` — одна и та же операция `IInvocationOperation` с `TargetMethod` и одним аргументом. По дереву пришлось бы разбирать две формы.
- `x += 5` и `x++` остались разными операциями: упрощение не доходит до байт-кода.

| | Узлы | `IOperation` |
|---|---|---|
| Форма записи | важна | почти не важна |
| C# и Visual Basic | разные классы | общие |
| Аргументы по умолчанию и по имени | искать самому | в `Arguments`, с `ArgumentKind` |
| Цена | ниже | выше: нужна привязка |

Если правило о вызовах, присваиваниях и преобразованиях — берите операции. Если о форме — узлы.

## Проверка `null`

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    #nullable enable
    class Cart
    {
        void M(string? note)
        {
            _ = note;
            if (note is null) return;
            _ = note;
        }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);
foreach (var assignment in tree.GetRoot().DescendantNodes().OfType<AssignmentExpressionSyntax>())
    Console.WriteLine($"{assignment.Right}: {model.GetTypeInfo(assignment.Right).Nullability.FlowState}");

ITypeSymbol text = compilation.GetSpecialType(SpecialType.System_String);
ITypeSymbol nullable = text.WithNullableAnnotation(NullableAnnotation.Annotated);
Console.WriteLine($"{text.Equals(nullable, SymbolEqualityComparer.Default)} {text.Equals(nullable, SymbolEqualityComparer.IncludeNullability)}");
```

```text
note: MaybeNull
note: NotNull
True False
```

Одна переменная, но после `if` компилятор знает, что она не `null`. Это `Nullability.FlowState` у `GetTypeInfo`. Пометка самого типа — `NullableAnnotation` у символа. Сравнение по умолчанию её не учитывает: `string` и `string?` равны; если разница важна, есть `SymbolEqualityComparer.IncludeNullability`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `type.ToString() == "decimal"` | зависит от формата вывода | `SpecialType.System_Decimal` |
| вызывать модель для каждого узла | медленно | сначала отсеять по дереву: имя `Now` |
| `GetMembers()` и ждать унаследованное | свойства предков пропущены | пройти `BaseType` |
| читать `Type` у лямбды | `null` | `ConvertedType` |
| создавать компиляцию на каждый файл | долго, нет типов соседей | одна компиляция на проект |

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [02 · Синтаксические деревья](../02-syntax-trees/overview.ru.md)
- [C#: рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [Data flow and control flow: SemanticModel](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.semanticmodel)
- [IOperation](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.ioperation)
- [CSharpExtensions.GetConversion](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.csharp.csharpextensions.getconversion)
