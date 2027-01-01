---
title: "09 · Производительность: базовая теория"
lang: ru
track: roslyn
kind: module
doc: basics
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 09 · Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [генераторы](../07-source-generators/overview.ru.md), [тестирование](../08-testing/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

[Генератор](../07-source-generators/overview.ru.md) магазина правильный, [тесты](../08-testing/overview.ru.md) зелёные. В проекте триста типов с атрибутом, и при наборе кода редактор подвисает. Ничего не сломано: просто одна и та же работа делается заново на каждую клавишу. Модуль показывает, как это увидеть и исправить.

После модуля читатель умеет:

- измерить, сколько времени занимает каждое расширение;
- объяснить, почему генератор повторяет работу;
- составить модель, которую кэш узнаёт.

## Модель: касса и чек

Покупатель подаёт корзину. Кассир сверяет её с прошлым чеком: если товары те же, чек уже есть и пробивать заново не нужно. Но если сравнивать не товары, а саму корзину — «это другая корзина?» — ответ всегда «другая», и чек печатают снова. Генератор-кассир сравнивает модели. Узлы, символы и массивы — это «корзины»: при каждой правке новые, хотя содержимое прежнее.

```mermaid
flowchart LR
  K["нажата клавиша"] --> P["predicate: изменённый файл"]
  P --> T["transform: все отобранные типы"]
  T --> E{"модель равна прежней?"}
  E -->|да| S["стоп, файл прежний"]
  E -->|нет| O["писать файл, компилировать"]
```

## Сколько работы на двадцать клавиш

Три генератора делают одно и то же: для 300 помеченных классов пишут по файлу. Отличается только то, что передаётся по конвейеру. Затем в одном методе «нажимают» двадцать клавиш.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

foreach (IIncrementalGenerator generator in new IIncrementalGenerator[] { new WholeProgram(), new Nodes(), new Models() })
{
    var trees = Enumerable.Range(0, 300).Select(n => CSharpSyntaxTree.ParseText($"[Map] partial class Type{n} {{ int id; }}")).ToList();
    trees.Add(CSharpSyntaxTree.ParseText("class MapAttribute : System.Attribute { }"));
    var compilation = CSharpCompilation.Create("Shop", trees, [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)]);
    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator).RunGenerators(compilation);

    Work.Files = 0;
    SyntaxTree edited = trees[0];
    for (int key = 0; key < 20; key++) // twenty keystrokes inside one method
    {
        SyntaxTree next = CSharpSyntaxTree.ParseText($"[Map] partial class Type0 {{ int id; void Add() {{ {new string(';', key)} }} }}");
        compilation = compilation.ReplaceSyntaxTree(edited, next);
        edited = next;
        driver = driver.RunGenerators(compilation);
    }
    Console.WriteLine($"{generator.GetType().Name,-12} files written for 20 keystrokes: {Work.Files}");
}

static class Work
{
    public static int Files;
    public static void Write(SourceProductionContext output, string name)
    {
        Files++;
        output.AddSource($"{name}.g.cs", $"partial class {name} {{ public const string TypeName = \"{name}\"; }}");
    }
}

[Generator]
class WholeProgram : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(context.CompilationProvider, (output, compilation) =>
        {
            foreach (var type in compilation.Assembly.GlobalNamespace.GetTypeMembers().Where(item => item.GetAttributes().Any()))
                Work.Write(output, type.Name);
        });
}

[Generator]
class Nodes : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(context.SyntaxProvider.ForAttributeWithMetadataName("MapAttribute", (_, _) => true, (match, _) => (ClassDeclarationSyntax)match.TargetNode),
            (output, node) => Work.Write(output, node.Identifier.Text));
}

[Generator]
class Models : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(context.SyntaxProvider.ForAttributeWithMetadataName("MapAttribute", (_, _) => true, (match, _) => match.TargetSymbol.Name), Work.Write);
}
```

```text
WholeProgram files written for 20 keystrokes: 6000
Nodes        files written for 20 keystrokes: 20
Models       files written for 20 keystrokes: 0
```

- **`WholeProgram`** подписан на всю компиляцию. Она меняется всегда, поэтому 300 файлов пишутся 20 раз.
- **`Nodes`** передаёт узел. У 299 классов узлы прежние, а у редактируемого — новый: 20 лишних файлов. Если бы правка была в общем файле, пострадали бы все типы в нём.
- **`Models`** передаёт имя. Имя не изменилось — работы нет.

Каждый записанный файл нужно ещё разобрать и скомпилировать, так что настоящая цена выше, чем число в таблице.

## Почему массив ломает модель

В примере из обзора две записи `record` с одинаковыми списками не равны. `record` сравнивает поля через их `Equals`, а у `ImmutableArray<T>` он отвечает на вопрос «это тот же массив в памяти?».

Простые выходы:

- сложить имена в одну строку, как в [модуле 07](../07-source-generators/overview.ru.md);
- взять обёртку со сравнением элементов — она в [продвинутой теории](advanced.ru.md).

## Измерить сборку

Настройка в проекте:

`Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <AnalysisLevel>latest-all</AnalysisLevel>
    <ReportAnalyzer>true</ReportAnalyzer>
  </PropertyGroup>
</Project>
```

`Order.cs`:

```csharp
public class Order { public int Id { get; set; } }
```

```bash
dotnet build -v:detailed
```

```text
Total analyzer execution time: N seconds.
Time (s)    %   Analyzer
N   62   Microsoft.CodeAnalysis.NetAnalyzers, Version=N.N, Culture=neutral, PublicKeyToken=31bf3856ad364e35
N   17      Microsoft.CodeQuality.Analyzers.ApiDesignGuidelines.TypeNamesShouldNotMatchNamespacesAnalyzer (CA1724)
N    3      Microsoft.NetCore.Analyzers.Runtime.SpecifyIFormatProviderAnalyzer (CA1305)
```

Числа времени заменены на `N`: они свои на каждой машине. Второй столбец — доля в процентах, внизу — отдельные правила. В том же отчёте есть раздел о генераторах. Если ваше правило занимает верхнюю строку, начинать нужно с него.

В Visual Studio то же показывает окно «Запущенные службы» и сообщение «расширение замедляет работу».

## Когда использовать

**Подходит:** расширение работает у других людей в редакторе: пакет, правила команды, генератор в большом решении.

**Не подходит, лучше взять другое:**

- код, который запускают раз в месяц → ясность важнее;
- сборка медленная по другой причине → `dotnet build -bl` и просмотр журнала в MSBuild Structured Log Viewer.

| | `ReportAnalyzer` | Тест шагов | Профилировщик | Журнал `-bl` |
|---|---|---|---|---|
| Показывает | время по правилам | повторную работу | строки кода | все этапы сборки |
| Годится для CI | да | да | нет | да |
| Видит редактор | нет | косвенно | да | нет |

## Попробуйте сами

<details>
<summary>Добавьте в `Type0` поле вместо точек с запятой. Сколько файлов запишет `Models`?</summary>

Ноль: модель — только имя класса.

</details>

<details>
<summary>Передавайте по конвейеру `(имя, число полей)` и добавляйте поля. Сколько теперь?</summary>

По одному файлу на каждое новое поле: модель действительно изменилась. Кладите в модель только то, что попадает в текст.

</details>

<details>
<summary>Замените `match.TargetSymbol.Name` на `match.TargetSymbol`. Что станет с числом?</summary>

Записей будет много: после правки символы новой компиляции не равны прежним.

</details>

## Частые ошибки

- ❌ Оптимизировать на глаз → ✅ отчёт, затем правка, затем снова отчёт.
- ❌ «Это же `record`, он сравнивается» → ✅ проверить тип каждого поля.
- ❌ `Collect()` сразу после отбора → ✅ один файл на тип, общий файл — только из имён.

## Итоги

- В редакторе расширение запускается на каждую правку.
- Кэш работает, если модель равна прежней по содержимому.
- Узел, символ и массив в модели — повторная работа.
- `ReportAnalyzer` показывает, с чего начинать.

**Дальше:** быстрое и проверенное правило пора отдать команде — [модуль 10](../10-packaging/overview.ru.md).

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)
- [08 · Тестирование](../08-testing/overview.ru.md)

## Источники

- [Incremental generators: caching](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.md#caching)
- [Incremental generators cookbook: pipeline model design](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md#pipeline-model-design)
- [Report Analyzer Format](https://github.com/dotnet/roslyn/blob/main/docs/analyzers/Report%20Analyzer%20Format.md)
