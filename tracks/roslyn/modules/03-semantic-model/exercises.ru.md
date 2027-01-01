---
title: "Упражнения: 03 · Семантическая модель"
lang: ru
track: roslyn
kind: module
doc: exercises
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 03 · Семантическая модель

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Деньги только decimal

**Задача:** найдите свойства и поля типа `double` или `float`, в имени которых есть `price`.

<details>
<summary>Подсказка</summary>

`GetMembers()` и `SpecialType`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Product { public double Price { get; set; } public decimal Cost { get; set; } public float oldPrice; public double Weight { get; set; } }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
foreach (ISymbol member in compilation.GetTypeByMetadataName("Product")!.GetMembers().Where(item => !item.IsImplicitlyDeclared))
{
    ITypeSymbol? type = member switch { IPropertySymbol property => property.Type, IFieldSymbol field => field.Type, _ => null };
    if (type?.SpecialType is SpecialType.System_Double or SpecialType.System_Single
        && member.Name.Contains("price", StringComparison.OrdinalIgnoreCase))
        Console.WriteLine($"{member}: use decimal instead of {type}");
}
```

```text
Product.Price: use decimal instead of double
Product.oldPrice: use decimal instead of float
```

`Weight` — тоже `double`, но это не деньги. Без проверки имени правило мешало бы.

</details>

## 2. Все обработчики

**Задача:** перечислите классы, которые реализуют `IHandler` прямо или через предка, кроме абстрактных.

<details>
<summary>Подсказка</summary>

`AllInterfaces`, а не `Interfaces`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    interface IHandler { }
    abstract class Handler : IHandler { }
    class SaveOrder : Handler { }
    class PayOrder : IHandler { }
    class Cart { }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
INamedTypeSymbol handler = compilation.GetTypeByMetadataName("IHandler")!;
foreach (INamedTypeSymbol type in compilation.Assembly.GlobalNamespace.GetTypeMembers())
    if (type is { TypeKind: TypeKind.Class, IsAbstract: false } && type.AllInterfaces.Contains(handler, SymbolEqualityComparer.Default))
        Console.WriteLine(type);
```

```text
SaveOrder
PayOrder
```

Так генератор строит регистрацию в контейнере зависимостей без рефлексии.

</details>

## 3. Забытый await

**Задача:** найдите вызовы, которые вернули `Task`, но результат не использован. Присваивание `_ =` считается осознанным.

<details>
<summary>Подсказка</summary>

Оператор, состоящий из одного вызова; тип результата — `Task` или его потомок, как `Task<T>`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    using System.Threading.Tasks;
    class Order
    {
        Task SaveAsync() => Task.CompletedTask;
        void Log() { }
        async Task Run() { SaveAsync(); await SaveAsync(); Log(); _ = SaveAsync(); }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);
INamedTypeSymbol task = compilation.GetTypeByMetadataName("System.Threading.Tasks.Task")!;
foreach (var statement in tree.GetRoot().DescendantNodes().OfType<ExpressionStatementSyntax>())
    if (statement.Expression is InvocationExpressionSyntax call && IsTask(model.GetTypeInfo(call).Type))
        Console.WriteLine($"not awaited: {call}");

bool IsTask(ITypeSymbol? type)
{
    for (; type is not null; type = type.BaseType)
        if (SymbolEqualityComparer.Default.Equals(type, task)) return true;
    return false;
}
```

```text
not awaited: SaveAsync()
```

`ValueTask` — структура, для неё нужна отдельная проверка. Компилятор сам предупреждает о таком (`CS4014`), но только в методах с `async`.

</details>

## 4. Никем не вызванные методы

**Задача:** найдите методы, которых никто не упоминает. Какие из найденных нельзя удалять?

<details>
<summary>Подсказка</summary>

Множество объявленных минус множество использованных символов.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    class Cart { public void Clear() { } public int Count() => 0; void Old() { } }
    class Page { void Show(Cart cart) { cart.Count(); } }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
SemanticModel model = CSharpCompilation.Create("Shop", [tree], references).GetSemanticModel(tree);
var nodes = tree.GetRoot().DescendantNodes().ToArray();
var declared = nodes.OfType<MethodDeclarationSyntax>().Select(item => model.GetDeclaredSymbol(item)!);
var used = nodes.OfType<IdentifierNameSyntax>().Select(item => model.GetSymbolInfo(item).Symbol?.OriginalDefinition).OfType<IMethodSymbol>()
    .ToHashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
foreach (var method in declared.Where(item => !used.Contains(item)))
    Console.WriteLine($"{method.ToDisplayString()}: {method.DeclaredAccessibility}");
```

```text
Cart.Clear(): Public
Cart.Old(): Private
Page.Show(Cart): Private
```

Закрытый `Old` удалить можно. Открытый `Clear` могут вызывать другие сборки, рефлексия или сериализатор: одной компиляции для вывода мало.

</details>
