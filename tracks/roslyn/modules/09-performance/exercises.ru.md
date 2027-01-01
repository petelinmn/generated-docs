---
title: "Упражнения: 09 · Производительность"
lang: ru
track: roslyn
kind: module
doc: exercises
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Упражнения: 09 · Производительность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Починить кэш, не меняя модель

**Задача:** модель генератора — `ImmutableArray<string>`. Сделайте так, чтобы комментарий в файле не вызывал повторный выпуск, и покажите причину шага до и после.

<details>
<summary>Подсказка</summary>

`WithComparer` принимает `IEqualityComparer<T>`.

</details>

<details>
<summary>Решение</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

SyntaxTree tree = CSharpSyntaxTree.ParseText("class Cart { int id; int total; }");
var compilation = CSharpCompilation.Create("Shop", [tree]);
Compilation edited = compilation.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText("class Cart { int id; int total; } // a comment"));

foreach (bool comparer in new[] { false, true })
{
    GeneratorDriver driver = CSharpGeneratorDriver.Create([new FieldsGenerator(comparer).AsSourceGenerator()],
        driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
    var steps = driver.RunGenerators(compilation).RunGenerators(edited).GetRunResult().Results.Single().TrackedSteps["Model"];
    Console.WriteLine($"comparer: {comparer,-5} -> {steps.Single().Outputs.Single().Reason}");
}

[Generator]
class FieldsGenerator(bool comparer) : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var fields = context.SyntaxProvider.CreateSyntaxProvider((node, _) => node is ClassDeclarationSyntax,
            (match, _) => ((ClassDeclarationSyntax)match.Node).Members.OfType<FieldDeclarationSyntax>().Select(field => field.Declaration.Variables[0].Identifier.Text).ToImmutableArray());
        if (comparer) fields = fields.WithComparer(new ItemsComparer());
        context.RegisterSourceOutput(fields.WithTrackingName("Model"), (output, names) => output.AddSource("Fields.g.cs", $"// {string.Join(", ", names)}"));
    }
}

class ItemsComparer : IEqualityComparer<ImmutableArray<string>>
{
    public bool Equals(ImmutableArray<string> left, ImmutableArray<string> right) => left.SequenceEqual(right);
    public int GetHashCode(ImmutableArray<string> items) => items.Aggregate(17, (hash, item) => unchecked(hash * 31 + item.GetHashCode()));
}
```

```text
comparer: False -> Modified
comparer: True  -> Unchanged
```

Если модель состоит из нескольких полей, удобнее `EquatableArray<T>`: сравнение не забудут указать на следующем шаге.

</details>

## 2. Найти причину

**Задача:** в большом решении после каждой клавиши процессор занят две секунды. Составьте порядок поиска.

<details>
<summary>Подсказка</summary>

Анализатор или генератор? Свой или чужой? Кэш или медленный проход?

</details>

<details>
<summary>Решение</summary>

1. `ReportAnalyzer` в сборке: есть ли правило или генератор с большой долей.
2. Отключить подозреваемого (`severity = none` или убрать пакет) и повторить набор.
3. Генератор: тест двух запусков и причины шагов; `Modified` после посторонней правки — чинить модель.
4. Кэш в порядке, но долго: смотреть `predicate`, число отобранных узлов, `NormalizeWhitespace`.
5. Анализатор: подписка, порядок проверок, действия на конец компиляции.
6. Закрепить исправление тестом.

</details>

## 3. Оценить модель

**Задача:** какие поля оставить: `Name`, `Location`, `ITypeSymbol Type`, `List<string> Properties`, `bool IsPublic`, `SyntaxNode Node`?

<details>
<summary>Подсказка</summary>

Что попадёт в созданный текст и как это сравнивается?

</details>

<details>
<summary>Решение</summary>

- `Name`, `IsPublic` — оставить;
- `ITypeSymbol` → строка с полным именем типа;
- `List<string>` → `EquatableArray<string>`;
- `Location` → в отдельную модель для диагностик, числами;
- `SyntaxNode` — убрать: всё нужное извлечь в `transform`.

</details>
