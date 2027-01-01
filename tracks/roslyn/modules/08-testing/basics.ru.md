---
title: "08 · Тестирование: базовая теория"
lang: ru
track: roslyn
kind: module
doc: basics
slug: 08-testing
part: 2
tags: [roslyn, testing, analyzers, source-generators, snapshot-testing, xunit]
versions: ".NET 11, Microsoft.CodeAnalysis.Testing 1.1.4, xUnit v3 4.0"
status: draft
updated: 2027-01-01
---

# 08 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [анализаторы](../05-analyzers/overview.ru.md), [исправления кода](../06-code-fixes/overview.ru.md), [генераторы](../07-source-generators/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

[Правило `SHOP002`](../05-analyzers/overview.ru.md) ищет `DateTime.Now`, а [исправление](../06-code-fixes/overview.ru.md) меняет его на `TimeProvider`. Ошибка в них заметна сразу всей команде: ложное замечание останавливает чужую сборку, неверная правка портит чужой код. При этом проверять их удобно: на входе текст, на выходе список диагностик или новый текст. Ни базы, ни сети.

После модуля читатель умеет:

- написать тест, в котором место ошибки отмечено в коде;
- проверить исправление, в том числе «исправить всё»;
- подобрать примеры, на которых правило должно молчать.

## Модель: диктант с ключом

Учитель даёт диктант и держит ключ — тот же текст, где ошибки подчёркнуты. Проверяющий (правило) подчёркивает сам, затем листы сравнивают. Плохо и пропустить ошибку, и подчеркнуть верное слово. Разметка `[|…|]` в тесте — подчёркивания из ключа.

```mermaid
flowchart LR
  T["текст с разметкой"] -->|убрать скобки| C["код"]
  T -->|места скобок| E["ожидаемые диагностики"]
  C --> A["анализатор"] --> F["найденные диагностики"]
  E --> V{"совпали?"}
  F --> V
```

## Подготовка

Папка с тремя частями: настройка запуска, правило и тесты.

`global.json`:

```json
{ "test": { "runner": "Microsoft.Testing.Platform" } }
```

`Shop.Rules/Shop.Rules.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules>
    <NoWarn>$(NoWarn);RS2008;RS1038</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp.Workspaces" Version="5.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

Правило и исправление здесь в одной сборке, чтобы пример был короче; `RS1038` предупреждает именно об этом. Для поставки их разделяют — [модуль 10](../10-packaging/overview.ru.md).

`Shop.Rules/LocalTime.cs`:

```csharp
using System.Collections.Immutable;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Simplification;

namespace Shop.Rules;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LocalTimeAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new("SHOP002", "Local time", "Take the time from TimeProvider instead of '{0}'", "Reliability", DiagnosticSeverity.Warning, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.RegisterOperationAction(operation =>
        {
            IPropertySymbol property = ((IPropertyReferenceOperation)operation.Operation).Property;
            if (property.Name == "Now" && property.ContainingType.SpecialType == SpecialType.System_DateTime)
                operation.ReportDiagnostic(Diagnostic.Create(Rule, operation.Operation.Syntax.GetLocation(), property.ToDisplayString()));
        }, OperationKind.PropertyReference);
    }
}

[ExportCodeFixProvider(LanguageNames.CSharp)]
public sealed class LocalTimeFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => ImmutableArray.Create("SHOP002");
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode root = (await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false))!;
        SyntaxNode access = root.FindNode(context.Span, getInnermostNodeForTie: true);
        context.RegisterCodeFix(CodeAction.Create("Use TimeProvider", _ =>
        {
            SyntaxNode value = SyntaxFactory.ParseExpression("global::System.TimeProvider.System.GetUtcNow().UtcDateTime")
                .WithTriviaFrom(access).WithAdditionalAnnotations(Simplifier.Annotation);
            return Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(access, value)));
        }, equivalenceKey: "UseTimeProvider"), context.Diagnostics);
    }
}
```

Проект тестов:

`Shop.Rules.Tests/Shop.Rules.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="xunit.v3" Version="4.0.4" />
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp.CodeFix.Testing" Version="1.1.4" />
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp.Workspaces" Version="5.13.0" />
    <PackageReference Include="System.Security.Cryptography.Pkcs" Version="11.*" />
    <Using Include="Xunit" />
    <ProjectReference Include="../Shop.Rules/Shop.Rules.csproj" />
  </ItemGroup>
</Project>
```

- Это обычный проект `net11.0`; правило подключено простой ссылкой, без `OutputItemType`: тестам нужны его классы.
- `Microsoft.CodeAnalysis.CSharp.Workspaces` указан явно. Иначе библиотека тестирования берёт очень старую версию компилятора, которая не понимает новый синтаксис.
- `System.Security.Cryptography.Pkcs` указан, чтобы заменить устаревшую версию с известной уязвимостью, которую приносит библиотека тестирования.

## Тесты

`Shop.Rules.Tests/LocalTimeTests.cs`:

```csharp
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using Shop.Rules;

namespace Shop.Rules.Tests;

public class LocalTimeTests
{
    private static Task Check(string source, string? fixedSource = null)
    {
        var test = new CSharpCodeFixTest<LocalTimeAnalyzer, LocalTimeFix, DefaultVerifier>
        {
            TestCode = source,
            ReferenceAssemblies = ReferenceAssemblies.Net.Net90,
        };
        if (fixedSource is not null) test.FixedCode = fixedSource;
        return test.RunAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public Task Local_time_is_replaced() => Check(
        """
        using System;
        class Order { DateTime created = [|DateTime.Now|]; /* local */ }
        """,
        """
        using System;
        class Order { DateTime created = TimeProvider.System.GetUtcNow().UtcDateTime; /* local */ }
        """);

    [Theory]
    [InlineData("System.DateTime.UtcNow")]
    [InlineData("new Clock().Now")]
    public Task Other_time_is_allowed(string value) => Check(
        $$"""
        class Clock { public System.DateTime Now => default; }
        class Order { object created = {{value}}; }
        """);

    [Fact]
    public Task All_places_are_fixed() => Check(
        """
        using System;
        class Order { DateTime a = [|DateTime.Now|]; DateTime b = [|DateTime.Now|]; }
        """,
        """
        using System;
        class Order { DateTime a = TimeProvider.System.GetUtcNow().UtcDateTime; DateTime b = TimeProvider.System.GetUtcNow().UtcDateTime; }
        """);
}
```

Разберём:

- **`Check`** — общая часть. `ReferenceAssemblies` задаёт, с какой версией .NET компилируется пример. Здесь .NET 9: `TimeProvider` в ней уже есть. Библиотека скачивает сборки при первом запуске.
- **`Local_time_is_replaced`** проверяет сразу три вещи: диагностика на нужном месте, правка даёт нужный текст, и после правки правило молчит. Комментарий в примере проверяет, что он не потерялся.
- **`Other_time_is_allowed`** — примеры, где правило должно молчать. Второй из них важнее всего: свойство тоже называется `Now`, но принадлежит другому типу. Поиск по тексту ошибся бы.
- **`All_places_are_fixed`** — два нарушения. Библиотека применит исправление по одному и затем ещё раз через «исправить всё»; оба пути должны дать одинаковый результат.

```bash
dotnet test --project Shop.Rules.Tests
```

```text
Running tests from Shop.Rules.Tests\bin\Debug\net11.0\Shop.Rules.Tests.dll (net11.0|x64)
Shop.Rules.Tests\bin\Debug\net11.0\Shop.Rules.Tests.dll (net11.0|x64) passed [+4/x0/?0] (5s 678ms)
Test run summary: Passed!
  total: 4
  failed: 0
  succeeded: 4
  skipped: 0
  duration: 7s 938ms
```

Время включает загрузку сборок .NET 9 и запуск компилятора; следующие запуски быстрее.

## Что проверять у правила

| Группа | Пример для `SHOP002` |
|---|---|
| обычный случай | `DateTime.Now` |
| другая запись | псевдоним `using Clock = System.DateTime;` |
| похожее, но верное | `new Clock().Now`, `DateTime.UtcNow` |
| необычное место | лямбда, инициализатор поля, атрибут |
| код с ошибкой | недописанное `DateTime.` |

Больше всего тестов нужно третьей группе: ложные срабатывания раздражают сильнее пропусков.

## Когда использовать

**Подходит:** любое правило, исправление и генератор, которыми пользуется кто-то кроме автора.

**Не подходит, лучше взять другое:**

- правило для разового поиска → достаточно посмотреть вывод;
- проверить, как ведёт себя редактор → руками в экспериментальном экземпляре Visual Studio.

| | Библиотека тестирования | Свой запуск через `WithAnalyzers` | Проверка на большом проекте |
|---|---|---|---|
| Места ошибок | разметка в тексте | сравнивать самому | глазами |
| Исправления, «исправить всё» | да | писать самому | через `dotnet format` |
| Неожиданный код | нет | нет | да |
| Скорость | доли секунды на тест | так же | минуты |

Лучше сочетать первое и последнее: тесты — на каждый коммит, большой проект — перед выпуском.

## Попробуйте сами

<details>
<summary>Уберите скобки `[|` и `|]` в первом тесте. Что скажет отчёт?</summary>

Ожидалось 0 диагностик, получена 1. Отчёт покажет готовую строку с местом, которую можно вставить в тест.

</details>

<details>
<summary>Опечатайтесь в примере: `DateTme x;`. Тест пройдёт?</summary>

Нет: ошибка компиляции примера — тоже диагностика, и она не ожидалась.

</details>

<details>
<summary>Уберите `WithTriviaFrom(access)` из исправления. Упадёт ли первый тест?</summary>

Нет: комментарий стоит после точки с запятой и узлу не принадлежит. Чтобы поймать ошибку, нужен пример с комментарием прямо у выражения.

</details>

## Частые ошибки

- ❌ Только примеры с нарушением → ✅ не меньше примеров, где правило молчит.
- ❌ Огромный пример из рабочего кода → ✅ несколько строк на одну мысль.
- ❌ Не указать версию Workspaces → ✅ та же версия, что у компилятора команды.

## Итоги

- Разметка в тексте заменяет номера строк.
- Тест исправления проверяет диагностику, правку и отсутствие повторных замечаний.
- Примеры без нарушения важнее примеров с нарушением.

**Дальше:** тесты проходят, но редактор начал подтормаживать. Почему и как это измерить — [модуль 09](../09-performance/overview.ru.md).

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)

## Источники

- [Microsoft.CodeAnalysis.Testing](https://github.com/dotnet/roslyn/blob/main/src/RoslynSdk/Microsoft.CodeAnalysis.Testing/README.md)
- [Testing: basic use cases](https://github.com/dotnet/roslyn/blob/main/src/RoslynSdk/Microsoft.CodeAnalysis.Testing/README.md#basic-use-cases)
- [Tutorial: Write your first analyzer and code fix](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix)
