---
title: "03 · Семантическая модель: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 03-semantic-model
part: 1
tags: [roslyn, semantic-model, symbols, csharp, data-flow]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 03 · Семантическая модель: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Когда символа нет

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string source = """
    using System.Collections.Generic;
    class Cart
    {
        List<int> ids = new();
        void Add(int a) { }
        void M() { Add("x"); Missing(); ids.Add(1); }
    }
    """;
SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
    .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
var compilation = CSharpCompilation.Create("Shop", [tree], references);
SemanticModel model = compilation.GetSemanticModel(tree);
var calls = tree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>().ToArray();

foreach (var call in calls.Take(2))
{
    SymbolInfo info = model.GetSymbolInfo(call);
    Console.WriteLine($"{call}: symbol {info.Symbol?.ToString() ?? "null"}, {info.CandidateReason}, candidates {info.CandidateSymbols.Length}");
}
var add = (IMethodSymbol)model.GetSymbolInfo(calls[2]).Symbol!;
ISymbol declared = compilation.GetTypeByMetadataName("System.Collections.Generic.List`1")!.GetMembers("Add").Single();
Console.WriteLine($"{add} = {declared}: {SymbolEqualityComparer.Default.Equals(add, declared)}");
Console.WriteLine($"through OriginalDefinition: {SymbolEqualityComparer.Default.Equals(add.OriginalDefinition, declared)}");
Console.WriteLine(compilation.GetTypeByMetadataName("List<int>") is null);
```

```text
Add("x"): symbol null, OverloadResolutionFailure, candidates 1
Missing(): symbol null, None, candidates 0
System.Collections.Generic.List<int>.Add(int) = System.Collections.Generic.List<T>.Add(T): False
through OriginalDefinition: True
True
```

- `Add("x")`: метод есть, аргумент не подходит. `Symbol` — `null`, причина — `OverloadResolutionFailure`, кандидат один.
- `Missing()`: имени нет вовсе, кандидатов тоже.
- `List<int>.Add` и `List<T>.Add` — разные символы: первый — с подставленным типом. Исходное объявление — `OriginalDefinition`; сравнивайте через него, если правило касается любого `List<T>`.
- `GetTypeByMetadataName` ждёт имя из метаданных: `` List`1 ``, а вложенный тип — через `+`: `Shop.Cart+Line`.

## Как устроена модель

`GetSemanticModel` почти ничего не стоит. Привязка выполняется при вопросе и запоминается на уровне оператора или тела метода. Отсюда:

- десять вопросов об одном методе дешевле, чем по одному вопросу о десяти;
- две модели одного дерева не делят память: в анализаторе берут `context.SemanticModel`, а не создают новую;
- символы объявлений общие для всей компиляции, а локальные переменные принадлежат модели;
- модель удерживает компиляцию целиком, поэтому в кэше ей не место.

Для воображаемого кода есть `GetSpeculativeSymbolInfo` и `TryGetSpeculativeSemanticModel`: «что бы означало это выражение здесь?». Так исправление проверяет, что замена не изменит выбранную перегрузку.

## Справочник символов

| Интерфейс | Что | Полезное |
|---|---|---|
| `INamedTypeSymbol` | класс, структура, интерфейс, `enum`, делегат | `TypeArguments`, `Constructors`, `AllInterfaces`, `IsRecord` |
| `IMethodSymbol` | метод, конструктор, оператор, аксессор | `MethodKind`, `Parameters`, `ReturnType`, `IsExtensionMethod`, `ReducedFrom` |
| `IPropertySymbol`, `IFieldSymbol`, `IEventSymbol` | члены | `Type`, `IsReadOnly`, `SetMethod` |
| `ILocalSymbol`, `IParameterSymbol` | переменные, параметры | `Type`, `RefKind`, `HasExplicitDefaultValue` |
| `IArrayTypeSymbol`, `ITypeParameterSymbol` | `T[]`, `T` | `ElementType`; ограничения |
| `INamespaceSymbol`, `IAssemblySymbol` | контейнеры | `GetMembers()`, `GetTypeByMetadataName` |

Общее у всех: `Name`, `ContainingType`, `ContainingNamespace`, `DeclaredAccessibility`, `GetAttributes()`, `Locations`, `DeclaringSyntaxReferences`, `IsImplicitlyDeclared`.

## Имя для вывода

| Вызов | `List<int>` |
|---|---|
| `Name` | `List` |
| `MetadataName` | `` List`1 `` |
| `ToDisplayString()` | `System.Collections.Generic.List<int>` |
| `ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)` | `List<int>` |
| `ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)` | `global::System.Collections.Generic.List<int>` |
| `GetDocumentationCommentId()` | `T:System.Collections.Generic.List{System.Int32}` или похожая запись для документации |

Генераторы пишут типы в полном виде с `global::`: тогда код не зависит от `using` и чужих имён.

## Подвохи

- **Псевдоним:** для `Clock` в `Clock.Now` модель вернёт сам тип; объект псевдонима даёт `GetAliasInfo`.
- **Метод расширения** в записи `items.Count()` — «сокращённый» символ: параметра `this` в нём нет. Исходный — `ReducedFrom`.
- **Частичные классы:** у символа несколько `DeclaringSyntaxReferences`; узел из другого файла требует своей модели.
- **Тип из двух сборок:** `GetTypeByMetadataName` возвращает `null`, если имя неоднозначно; все варианты даёт `GetTypesByMetadataName`.
- **Код с ошибкой:** неизвестный тип — не `null`, а `IErrorTypeSymbol` с `TypeKind.Error`.
- **Неявные члены:** конструктор по умолчанию и методы записи есть в `GetMembers()`; отсеивает `IsImplicitlyDeclared`.

## Вопросы с собеседований

<details>
<summary>Чем символ отличается от узла?</summary>

Узел — место в тексте одного файла. Символ — сущность: один на все упоминания и существует даже без исходного кода.

</details>

<details>
<summary>Чем `GetSymbolInfo` отличается от `GetDeclaredSymbol`?</summary>

Первый — для использования имени, второй — для места объявления.

</details>

<details>
<summary>Почему нельзя сравнивать символы через `==`?</summary>

Это сравнение ссылок. Равные по смыслу символы могут быть разными объектами, например сконструированные обобщённые типы.

</details>

<details>
<summary>Что такое `OriginalDefinition`?</summary>

Объявление без подстановки типов: `List<T>.Add` для `List<int>.Add`.

</details>

<details>
<summary>Чем `Type` отличается от `ConvertedType`?</summary>

Собственный тип выражения и тип после неявного преобразования к требуемому.

</details>

<details>
<summary>Когда `Symbol` равен `null`, а код почти верен?</summary>

Не выбрана перегрузка, нет доступа, имя неоднозначно. Причина — в `CandidateReason`.

</details>

<details>
<summary>Зачем нужен `IOperation`?</summary>

Анализировать смысл независимо от записи и языка: вызовы, присваивания, преобразования.

</details>

<details>
<summary>Найдёт ли анализ потоков `null` из другого метода?</summary>

Нет, он внутри одного метода. О другом известны только его подпись и атрибуты вроде `NotNullWhen`.

</details>

<details>
<summary>Как проверить, что метод — переопределение `ToString`?</summary>

`method.OverriddenMethod` и подъём по цепочке до метода `System.Object`.

</details>

<details>
<summary>Как ускорить правило на семантике?</summary>

Сначала дешёвый отбор по дереву, известные типы найти один раз на компиляцию, модель брать готовую.

</details>

## Чек-лист code review

- Символы сравнивает `SymbolEqualityComparer`.
- Известные типы берутся через `GetTypeByMetadataName`, результат проверен на `null`.
- Учтены `OriginalDefinition` и `ReducedFrom`.
- Перед вопросом к модели есть отбор по дереву.
- `Symbol == null` не роняет код.
- Не хранятся модели и символы между компиляциями.
- Для смысла выбраны операции, для формы — узлы.

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [02 · Синтаксические деревья](../02-syntax-trees/overview.ru.md)
- [C#: рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [Work with semantics](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/work-with-semantics)
- [CandidateReason](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.candidatereason)
- [SymbolDisplayFormat](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.symboldisplayformat)
- [Compilation.GetTypeByMetadataName](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.compilation.gettypebymetadataname)
