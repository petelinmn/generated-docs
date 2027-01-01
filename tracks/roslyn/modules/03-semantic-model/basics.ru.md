---
title: "03 · Семантическая модель: базовая теория"
lang: ru
track: roslyn
kind: module
doc: basics
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 03 · Семантическая модель: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [синтаксические деревья](../02-syntax-trees/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Магазин продаёт в разных странах, и `DateTime.Now` в заказах привёл к путанице с поясами. Правило: брать время только через `TimeProvider`. [Дерево](../02-syntax-trees/overview.ru.md) находит текст `DateTime.Now`, но пропускает псевдоним `Clock.Now` и ругает чужой класс с тем же именем. Нужен смысл, а не запись.

После модуля читатель умеет:

- узнавать, какой именно метод вызван и какого типа выражение;
- изучать типы: предков, интерфейсы, свойства;
- писать правило, которое не обманет совпадение имён.

## Модель: имена и люди

В тексте договора написано «Иванов». Таких много, и только картотека скажет, о ком речь. Дерево — это текст договора, символ — карточка человека. «Иванов», «директор» и «он» в разных строках могут указывать на одну карточку, а два «Иванова» — на разные.

```mermaid
flowchart LR
  N1["узел: Clock.Now"] -->|GetSymbolInfo| S["символ: свойство<br>System.DateTime.Now"]
  N2["узел: System.DateTime.Now"] -->|GetSymbolInfo| S
  N3["узел: Shop.DateTime.Now"] -->|GetSymbolInfo| X["другой символ:<br>Shop.DateTime.Now"]
```

Картотеку строит компиляция: ей нужны все файлы и [ссылки на сборки](../01-compiler-pipeline/overview.ru.md). Поэтому модель берут у неё: `compilation.GetSemanticModel(tree)`.

## Три вопроса к модели

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    using System;
    using System.Collections.Generic;
    class DateTime { public static string Now => "fake"; }
    class Order
    {
        List<decimal> prices = [];
        void Save(int id) { }
        void Save(string name) { }
        void Run()
        {
            Save("tea");
            prices.Add(5);
            var first = DateTime.Now;
            var second = System.DateTime.Now;
        }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);

foreach (var call in tree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>())
    Console.WriteLine($"{call}  ->  {model.GetSymbolInfo(call).Symbol}");
foreach (var variable in tree.GetRoot().DescendantNodes().OfType<VariableDeclaratorSyntax>().Where(item => item.Parent!.Parent is LocalDeclarationStatementSyntax))
    Console.WriteLine($"{variable}  ->  {((ILocalSymbol)model.GetDeclaredSymbol(variable)!).Type}");
```

```text
Save("tea")  ->  Order.Save(string)
prices.Add(5)  ->  System.Collections.Generic.List<decimal>.Add(decimal)
first = DateTime.Now  ->  string
second = System.DateTime.Now  ->  System.DateTime
```

- `GetSymbolInfo(call)` нашёл нужную перегрузку: для `"tea"` — `Save(string)`, а не `Save(int)`.
- `prices.Add` — метод `List<decimal>`, он описан в сборке, исходника нет. Символ всё равно есть.
- Одинаковый текст `DateTime.Now` дал `string`: ближайший класс `DateTime` — собственный. Полное имя ведёт к системному.
- `GetDeclaredSymbol` применяют к объявлению: здесь — к переменной. Так узнают тип за `var`.

| Вопрос | Метод | К какому узлу |
|---|---|---|
| что обозначает это имя или вызов? | `GetSymbolInfo` | использование |
| что здесь объявлено? | `GetDeclaredSymbol` | объявление |
| какого типа выражение? | `GetTypeInfo` | выражение |

## Правило, которое не обмануть

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    using Clock = System.DateTime;
    class Order
    {
        object created = Clock.Now;
        object fake = Shop.DateTime.Now;
        object utc = System.DateTime.UtcNow;
    }
    namespace Shop { class DateTime { public static int Now => 0; } }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);

ISymbol now = compilation.GetTypeByMetadataName("System.DateTime")!.GetMembers("Now").Single();
foreach (var access in tree.GetRoot().DescendantNodes().OfType<MemberAccessExpressionSyntax>())
    if (SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(access).Symbol, now))
        Console.WriteLine($"local time: {access}");
```

```text
local time: Clock.Now
```

- Нужный символ берут из компиляции: `GetTypeByMetadataName("System.DateTime")`, затем `GetMembers("Now")`.
- Каждое обращение через точку превращают в символ и сравнивают.
- Псевдоним `Clock` распознан, собственный `Shop.DateTime` не задет, `UtcNow` — другое свойство.

`SymbolEqualityComparer.Default` сравнивает символы по существу. Оператор `==` сравнивает ссылки на объекты и порой даёт ложное «не равны».

## Что знает символ

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

string source = """
    namespace Shop;
    public interface IPriced { decimal Price { get; } }
    public record Product(string Name, decimal Price) : IPriced;
    public class Gift : Product { public Gift() : base("gift", 0) { } public string? Note { get; init; } }
    """;
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText(source)], references);
INamedTypeSymbol gift = compilation.GetTypeByMetadataName("Shop.Gift")!;

Console.WriteLine($"{gift.Name}, {gift.TypeKind}, {gift.DeclaredAccessibility}, namespace {gift.ContainingNamespace}");
Console.WriteLine($"base: {gift.BaseType}");
Console.WriteLine($"interfaces: {string.Join(", ", gift.AllInterfaces.Select(item => item.Name))}");
for (INamedTypeSymbol? type = gift; type is { SpecialType: not SpecialType.System_Object }; type = type.BaseType)
    foreach (IPropertySymbol property in type.GetMembers().OfType<IPropertySymbol>().Where(item => item.DeclaredAccessibility == Accessibility.Public))
        Console.WriteLine($"  {property.Type} {property.Name} from {type.Name}");
```

```text
Gift, Class, Public, namespace Shop
base: Shop.Product
interfaces: IPriced, IEquatable
  string? Note from Gift
  string Name from Product
  decimal Price from Product
```

- `BaseType` и `AllInterfaces` показывают наследование, в том числе непрямое. `IEquatable` добавил компилятор: так устроены записи.
- `GetMembers()` возвращает только то, что объявлено в самом типе. Унаследованное собирают, поднимаясь по `BaseType`.
- `SpecialType` — быстрый способ узнать `object`, `string`, `decimal` без поиска по имени.

На таком обходе стоят генераторы: они читают свойства типа и пишут код преобразования.

## Когда использовать

**Подходит:** запрет конкретного метода, проверка типов параметров, поиск реализаций интерфейса, неиспользуемые методы.

**Не подходит, лучше взять другое:**

- стиль, вложенность, комментарии → [дерево](../02-syntax-trees/overview.ru.md): быстрее и не нужны ссылки;
- значение во время работы → отладчик, тесты.

| | `SemanticModel` | Дерево | Рефлексия |
|---|---|---|---|
| Видит типы | да | нет | да |
| Видит тела методов | да | да | нет |
| Работает, пока код не собран | да | да | нет |
| Читает `internal` и `private` | да | да | с особыми флагами |
| Нужен запуск кода | нет | нет | да |

## Попробуйте сами

<details>
<summary>Добавьте в исходный текст правила `using static System.DateTime;` и обращение `Now`. Найдёт ли его программа?</summary>

Нет: это `IdentifierNameSyntax`, а перебираются только обращения через точку. Надёжнее перебирать `IdentifierNameSyntax`: имя `Now` есть в обеих записях.

</details>

<details>
<summary>В первом примере замените `Save("tea")` на `Save(5m)`. Что выведется?</summary>

Пустое место: подходящей перегрузки нет, `Symbol` равен `null`. Варианты лежат в `CandidateSymbols`.

</details>

<details>
<summary>Уберите `references`. Что станет с `prices.Add(5)`?</summary>

Символ будет `null`: компиляция не знает `List<T>`.

</details>

## Частые ошибки

- ❌ `symbol.Name == "Now"` → ✅ сравнить символ целиком через `SymbolEqualityComparer`.
- ❌ `GetSymbolInfo` для объявления → ✅ `GetDeclaredSymbol`.
- ❌ Брать модель одного дерева для узла из другого → ✅ `compilation.GetSemanticModel(node.SyntaxTree)`.

## Итоги

- Символ — сущность, узел — запись.
- Три вопроса: использование, объявление, тип.
- Известный тип берут через `GetTypeByMetadataName`.
- `null` вместо символа — обычный ответ для кода с ошибкой.

**Дальше:** места найдены, пора менять код. Как поправить неизменяемое дерево, — в [модуле 04](../04-rewriting-code/overview.ru.md).

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [02 · Синтаксические деревья](../02-syntax-trees/overview.ru.md)
- [C#: рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [Work with semantics](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-semantics)
- [Get started with semantic analysis](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/semantic-analysis)
- [SymbolEqualityComparer](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.symbolequalitycomparer)
