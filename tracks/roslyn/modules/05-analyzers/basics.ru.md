---
title: "05 · Анализаторы: базовая теория"
lang: ru
track: roslyn
kind: module
doc: basics
slug: 05-analyzers
part: 2
tags: [roslyn, analyzers, diagnostics, editorconfig, static-analysis]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 05 · Анализаторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [синтаксические деревья](../02-syntax-trees/overview.ru.md), [семантическая модель](../03-semantic-model/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Правило «время — только из `TimeProvider`» уже есть в виде программы ([модуль 03](../03-semantic-model/overview.ru.md)). Но её нужно не забыть запустить, а ошибка к тому времени давно написана. Лучше, чтобы о ней говорил сам компилятор: волнистая линия в редакторе и строка в выводе сборки.

После модуля читатель умеет:

- создать библиотеку с правилом и подключить её к проекту;
- выбрать, на что подписаться;
- сделать предупреждение ошибкой сборки.

## Модель: датчики на конвейере

Компилятор ведёт код по конвейеру: разбор, привязка, выпуск. Анализатор — набор датчиков, которые вы прикрепляете к нужным местам: «сообщи, когда мимо пройдёт обращение к свойству». Конвейер один, датчиков сколько угодно. Датчик ничего не меняет, он только подаёт сигнал.

```mermaid
flowchart LR
  C["компилятор"] -->|узел, символ, операция| A["анализатор"]
  A -->|Diagnostic| O["вывод сборки"]
  A -->|Diagnostic| I["редактор"]
  E[".editorconfig"] -->|важность, параметры| A
```

Загружает анализатор тот, кто компилирует: `dotnet build`, Visual Studio, VS Code.

## Проект с правилом

Анализатор — отдельная библиотека. Visual Studio может загружать его в .NET Framework, поэтому цель — `netstandard2.0`, а не `net11.0`.

`Shop.Rules/Shop.Rules.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules>
    <NoWarn>$(NoWarn);RS2008</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="5.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

- Версия пакета задаёт самую старую версию компилятора, с которой правило работает. `5.0.0` подходит для SDK .NET 10 и новее.
- `PrivateAssets="all"`: пакет нужен только при сборке правила.
- `EnforceExtendedAnalyzerRules` включает проверку самих анализаторов: например, запрет читать файлы.
- `RS2008` просит вести список выпусков правил; это нужно для публикации, о ней — [модуль 10](../10-packaging/overview.ru.md).

Само правило:

`Shop.Rules/LocalTimeAnalyzer.cs`:

```csharp
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Shop.Rules;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LocalTimeAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: "SHOP002",
        title: "Local time in the shop code",
        messageFormat: "Take the time from TimeProvider instead of '{0}'",
        category: "Reliability",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Orders come from different time zones; local time depends on the server.",
        helpLinkUri: "https://wiki.shop.example/rules/SHOP002");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterCompilationStartAction(start =>
        {
            INamedTypeSymbol? dateTime = start.Compilation.GetTypeByMetadataName("System.DateTime");
            if (dateTime is null) return;
            start.RegisterOperationAction(operation => Check(operation, dateTime), OperationKind.PropertyReference);
        });
    }

    private static void Check(OperationAnalysisContext context, INamedTypeSymbol dateTime)
    {
        IPropertySymbol property = ((IPropertyReferenceOperation)context.Operation).Property;
        if (property.Name is "Now" or "Today" && SymbolEqualityComparer.Default.Equals(property.ContainingType, dateTime))
            context.ReportDiagnostic(Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), property.ToDisplayString()));
    }
}
```

Разберём по частям:

- **`DiagnosticDescriptor`** — паспорт правила. Код `SHOP002` уникален: по нему правило настраивают и отключают. В `messageFormat` на место `{0}` встанет имя свойства.
- **`SupportedDiagnostics`** перечисляет всё, о чём анализатор может сообщить. Сообщить о другом нельзя.
- **`Initialize`** вызывается один раз и только подписывается. `EnableConcurrentExecution` разрешает вызывать правило из нескольких потоков, `GeneratedCodeAnalysisFlags.None` — пропускать сгенерированный код.
- **`RegisterCompilationStartAction`** выполняется в начале компиляции: здесь один раз находят тип `DateTime`. Нет такого типа — нет и работы.
- **`RegisterOperationAction`** — датчик на обращения к свойствам. Сначала дешёвая проверка имени, затем сравнение символов.

## Подключение

`Shop/Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Shop.Rules/Shop.Rules.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
  </ItemGroup>
</Project>
```

`OutputItemType="Analyzer"` говорит: эту сборку передать компилятору, а не программе. `ReferenceOutputAssembly="false"` — не ссылаться на неё из кода магазина.

`Shop/Order.cs`:

```csharp
using Clock = System.DateTime;

namespace Shop;

public class Order
{
    public DateTime Created { get; } = Clock.Now;
    public DateTime Paid { get; set; } = DateTime.UtcNow;
    public DateTime Day => DateTime.Today;
}
```

```bash
dotnet build Shop
```

```text
Order.cs(7,40): warning SHOP002: Take the time from TimeProvider instead of 'System.DateTime.Now' (https://wiki.shop.example/rules/SHOP002)
Order.cs(9,28): warning SHOP002: Take the time from TimeProvider instead of 'System.DateTime.Today' (https://wiki.shop.example/rules/SHOP002)
```

- Найдены `Now` через псевдоним `Clock` и `Today`. `UtcNow` разрешён.
- Указаны файл, строка, столбец и страница с объяснением.
- В редакторе те же места подчёркнуты. После изменения правила редактор иногда нужно перезапустить: он держит прежнюю сборку.

## Из предупреждения в ошибку

Предупреждения копятся, и их перестают читать. Когда старые места исправлены, правило делают строгим — файлом `.editorconfig`:

`Shop/sample.editorconfig`:

```ini
root = true

[*.cs]
dotnet_diagnostic.SHOP002.severity = error
```

Здесь файл назван `sample.editorconfig`, чтобы показать сборку до и после; в проекте он сразу `.editorconfig`.

```bash
cp Shop/sample.editorconfig Shop/.editorconfig
dotnet build Shop
```

```text
Order.cs(7,40): error SHOP002: Take the time from TimeProvider instead of 'System.DateTime.Now' (https://wiki.shop.example/rules/SHOP002)
Order.cs(9,28): error SHOP002: Take the time from TimeProvider instead of 'System.DateTime.Today' (https://wiki.shop.example/rules/SHOP002)
```

| Значение `severity` | Что будет |
|---|---|
| `error` | сборка не пройдёт |
| `warning` | строка в выводе |
| `suggestion` | только в редакторе |
| `silent` | не видно, но исправление доступно |
| `none` | правило выключено |

## Когда использовать

**Подходит:** правило однозначно, нарушают его регулярно, а цена ошибки заметна.

**Не подходит, лучше взять другое:**

- правило уже есть: пул `CAxxxx` от .NET, StyleCop, Roslynator → включите его;
- «метод плохо назван» → ревью: машина не судит о смысле;
- запретить несколько методов → `Microsoft.CodeAnalysis.BannedApiAnalyzers`: список в текстовом файле без кода.

| | Свой анализатор | Готовые правила | Ревью | Тест на архитектуру |
|---|---|---|---|---|
| Когда видно | сразу | сразу | через часы | при запуске тестов |
| Понимает типы | да | да | да | да |
| Труд | дни | минуты | каждый раз | часы |
| Знает ваш домен | да | нет | да | да |

## Попробуйте сами

<details>
<summary>Добавьте в `Order` строку `string title = "DateTime.Now";`. Сработает ли правило?</summary>

Нет: это строковый литерал, обращения к свойству нет.

</details>

<details>
<summary>Уберите `OutputItemType="Analyzer"`. Что изменится?</summary>

Предупреждений не будет: проект соберётся, но компилятор о правиле не узнает.

</details>

<details>
<summary>Напишите `System.Func<DateTime> now = () => DateTime.Now;`. Найдёт?</summary>

Да: операция находится и внутри лямбды.

</details>

## Частые ошибки

- ❌ `TargetFramework` `net11.0` → ✅ `netstandard2.0`: иначе Visual Studio может не загрузить правило.
- ❌ Сразу `error` на большом проекте → ✅ предупреждение, исправление старого, затем ошибка.
- ❌ Сообщение «плохое время» → ✅ что не так и чем заменить.

## Итоги

- Анализатор подписывается на события компилятора и возвращает `Diagnostic`.
- Библиотека — `netstandard2.0`, подключение — `OutputItemType="Analyzer"`.
- Важность управляется `.editorconfig`.

**Дальше:** правило указывает на ошибку, а исправлять её приходится руками. Кнопку «Исправить» добавляет [модуль 06](../06-code-fixes/overview.ru.md).

## Связанные материалы

- [03 · Семантическая модель](../03-semantic-model/overview.ru.md)
- [C#: современный C#](../../../csharp/modules/11-modern-csharp/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Tutorial: Write your first analyzer and code fix](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix)
- [DiagnosticAnalyzer](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.diagnostics.diagnosticanalyzer)
- [Configure code analysis rules](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/configuration-options)
