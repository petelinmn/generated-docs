---
title: "11 · Перехватчики и скрипты: базовая теория"
lang: ru
track: roslyn
kind: module
doc: basics
slug: 11-interceptors-and-scripting
part: 3
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# 11 · Перехватчики и скрипты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [компилятор как библиотека](../01-compiler-pipeline/overview.ru.md), [генераторы](../07-source-generators/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Скидки магазина меняются каждую неделю: «десятая часть, если сумма больше тысячи». Ради одной строки приходится собирать и выкладывать программу. Хочется хранить формулу в настройках и выполнять её. Вторая задача обратная: вызов `Price.Parse("300 rub")` разбирает постоянный текст при каждом запуске, хотя ответ известен уже при сборке.

После модуля читатель умеет:

- выполнить формулу из строки и сообщить об ошибке в ней;
- объяснить, почему скрипт компилируют один раз;
- заменить вызов перехватчиком.

## Модель: когда готовят блюдо

Обычный код — готовое блюдо: собрано заранее. Скрипт готовят при госте: можно изменить рецепт, но приходится ждать и держать на кухне повара — компилятор. Перехватчик — замена при подаче: в меню написано одно, а кухня заранее договорилась принести то же самое, но готовое.

```mermaid
flowchart LR
  subgraph B["сборка"]
    S["исходный код"] --> G["генератор + перехватчик"] --> D["сборка"]
  end
  subgraph R["работа"]
    D --> P["программа"]
    T["строка с формулой"] --> C["Roslyn внутри программы"] --> P
  end
```

## Формулы скидок

Поля заказа доступны формуле по именам: они берутся из объекта `Order`.

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

var options = ScriptOptions.Default.AddReferences(typeof(Order).Assembly).AddImports("System");
string[] rules = ["Total > 1000 ? Total * 0.1m : 0", "Math.Min(Items * 10, 50)", "Totl * 2", "Total / (Items - Items)"];

foreach (string rule in rules)
{
    Script<decimal> script = CSharpScript.Create<decimal>(rule, options, typeof(Order));
    Diagnostic? error = script.Compile().FirstOrDefault(item => item.Severity == DiagnosticSeverity.Error);
    if (error is not null) { Console.WriteLine($"{rule}  ->  {error}"); continue; }

    ScriptRunner<decimal> run = script.CreateDelegate(); // compile once, run many times
    try { Console.WriteLine($"{rule}  ->  {await run(new Order(1500, 3))}, {await run(new Order(400, 9))}"); }
    catch (DivideByZeroException exception) { Console.WriteLine($"{rule}  ->  {exception.GetType().Name}"); }
}

public record Order(decimal Total, int Items);
```

```text
Total > 1000 ? Total * 0.1m : 0  ->  150.0, 0
Math.Min(Items * 10, 50)  ->  30, 50
Totl * 2  ->  (1,1): error CS0103: The name 'Totl' does not exist in the current context
Total / (Items - Items)  ->  DivideByZeroException
```

- **`ScriptOptions`** — что видит скрипт: сборка с `Order` и пространство имён `System`.
- **`typeof(Order)`** — тип объекта с данными. Он должен быть `public`.
- **`Compile()`** возвращает ошибки, не выполняя. Опечатка `Totl` найдена с местом: формулу можно отклонить ещё при сохранении настроек.
- **`CreateDelegate()`** даёт готовую функцию. Компиляция занимает заметное время, а вызов — почти как обычный метод.
- Последняя формула верна для компилятора, но падает при выполнении: проверка типов не заменяет обработку исключений.

Строка `PublishAot=false` обязательна: при Native AOT код во время работы создавать нельзя.

## Замена вызова при сборке

Перехватчик (interceptor) — метод с атрибутом `InterceptsLocation`. В атрибуте записано место одного вызова, и компилятор направляет этот вызов в перехватчик. Создаёт такие методы [генератор](../07-source-generators/overview.ru.md).

`Shop.Generators/Shop.Generators.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="5.0.0" PrivateAssets="all" />
  </ItemGroup>
</Project>
```

`Shop.Generators/PriceInterceptor.cs`:

```csharp
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shop.Generators;

[Generator]
public sealed class PriceInterceptor : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var calls = context.SyntaxProvider.CreateSyntaxProvider(
            (node, _) => node is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Parse" }, ArgumentList.Arguments.Count: 1 },
            (match, token) =>
            {
                var call = (InvocationExpressionSyntax)match.Node;
                if (match.SemanticModel.GetSymbolInfo(call, token).Symbol?.ContainingType.ToDisplayString() != "Shop.Price") return null;
                if (match.SemanticModel.GetConstantValue(call.ArgumentList.Arguments[0].Expression, token).Value is not string text) return null;
                if (!int.TryParse(text.Split(' ')[0], out int value)) return null;
                return match.SemanticModel.GetInterceptableLocation(call, token) is { } location
                    ? new Call(value, $"{location.GetInterceptsLocationAttributeSyntax()} // {System.IO.Path.GetFileName(location.GetDisplayLocation())}")
                    : (Call?)null;
            }).Where(call => call is not null).Select((call, _) => call!.Value);

        context.RegisterSourceOutput(calls.Collect(), (output, all) =>
        {
            // One method for all calls with the same price.
            var methods = all.GroupBy(call => call.Value).Select(group => $$"""
                {{string.Join("\n", group.Select(call => call.Attribute))}}
                public static int Parse{{group.Key}}(string text) => {{group.Key}};
                """);
            output.AddSource("PriceInterceptors.g.cs", $$"""
                // <auto-generated/>
                #pragma warning disable CS9113 // the compiler reads the arguments
                namespace System.Runtime.CompilerServices
                {
                    [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
                    file sealed class InterceptsLocationAttribute(int version, string data) : System.Attribute { }
                }

                namespace Shop.Generated
                {
                    file static class PriceInterceptors
                    {
                {{string.Join("\n", methods)}}
                    }
                }
                """);
        });
    }

    private record struct Call(int Value, string Attribute);
}
```

- Отбираются вызовы `Shop.Price.Parse` с постоянной строкой: её значение даёт `GetConstantValue`.
- `GetInterceptableLocation` возвращает место вызова, а `GetInterceptsLocationAttributeSyntax` — готовый атрибут.
- Вызовы с одинаковой ценой получают один метод с несколькими атрибутами.
- Сам атрибут объявлен `file`: он не столкнётся с таким же у другого генератора.

`Shop/Shop.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <InterceptorsNamespaces>$(InterceptorsNamespaces);Shop.Generated</InterceptorsNamespaces>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Shop.Generators/Shop.Generators.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
  </ItemGroup>
</Project>
```

`InterceptorsNamespaces` — разрешение: перехватчики принимаются только из названных пространств имён.

`Shop/Program.cs`:

```csharp
using Shop;

string typed = "700 rub";
Console.WriteLine(Price.Parse("300 rub"));
Console.WriteLine(Price.Parse("300 rub") + Price.Parse("50 rub"));
Console.WriteLine(Price.Parse(typed));

namespace Shop
{
    public static class Price
    {
        public static int Parse(string text)
        {
            Console.WriteLine($"parsing '{text}' at run time");
            return int.Parse(text.Split(' ')[0]);
        }
    }
}
```

```bash
dotnet run --project Shop
```

```text
300
350
parsing '700 rub' at run time
700
```

Строка «parsing…» напечатана один раз — для значения из переменной. Вызовы с постоянной строкой в `Parse` не попали. Созданный файл:

```bash
sed -n '/namespace Shop.Generated/,$p' Shop/obj/Debug/net11.0/generated/Shop.Generators/Shop.Generators.PriceInterceptor/PriceInterceptors.g.cs
```

```text
namespace Shop.Generated
{
    file static class PriceInterceptors
    {
[global::System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "QaViKz11JhC/DHvzzHujNj8AAABQcm9ncmFtLmNz")] // Program.cs(4,25)
[global::System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "QaViKz11JhC/DHvzzHujNmoAAABQcm9ncmFtLmNz")] // Program.cs(5,25)
public static int Parse300(string text) => 300;
[global::System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "QaViKz11JhC/DHvzzHujNoMAAABQcm9ncmFtLmNz")] // Program.cs(5,50)
public static int Parse50(string text) => 50;
    }
}
```

Исходный `Program.cs` не изменился. В этом сила и опасность: по коду не видно, что вызван другой метод. Перехватчики предназначены для библиотек, которые делают **то же самое, но быстрее**. Так ASP.NET Core заменяет `MapGet` и привязку настроек ради Native AOT.

## Когда использовать

**Подходит:** формулы и правила, которые меняют доверенные люди; внутренние инструменты; перехватчик — оптимизация библиотеки.

**Не подходит, лучше взять другое:**

- правила от покупателей → вычислитель выражений без доступа к .NET;
- выбор из нескольких готовых вариантов → обычные настройки и `switch`;
- логирование всех вызовов → декоратор или middleware, они видны в коде.

| | Скрипт | `Emit` в память | Вычислитель выражений | Перехватчик |
|---|---|---|---|---|
| Когда | работа | работа | работа | сборка |
| Возможности | весь C# | весь C#, классы | только формулы | замена вызова |
| Безопасен для чужого ввода | нет | нет | да, если ограничен | — |
| Native AOT | нет | нет | зависит от библиотеки | да |
| Размер программы | +Roslyn | +Roslyn | мал | без изменений |

## Попробуйте сами

<details>
<summary>Напишите формулу `Total > 1000 ? "много" : 0`. Что ответит `Compile`?</summary>

Ошибку `CS0173`: у строки и числа нет общего типа, поэтому тип всего выражения не определить.

</details>

<details>
<summary>Уберите `Shop.Generated` из `InterceptorsNamespaces`. Что будет?</summary>

Ошибка компиляции: перехват из этого пространства имён не разрешён. Сообщение подскажет нужную строку для проекта.

</details>

<details>
<summary>Замените `typed` на `const string`. Сколько раз напечатается «parsing»?</summary>

Ни разу: значение константы известно при сборке.

</details>

## Частые ошибки

- ❌ `EvaluateAsync` на каждый заказ → ✅ `CreateDelegate` один раз и хранение.
- ❌ Выполнять формулу из поля ввода на сайте → ✅ ограниченный язык.
- ❌ Перехватчик с другим поведением → ✅ тот же результат, только быстрее.

## Итоги

- Скрипт — компиляция внутри программы: гибко, но дорого и с полными правами.
- Ошибки формулы видны до выполнения.
- Перехватчик заменяет один вызов и требует разрешения проекта.

**Дальше:** все инструменты работали с одним проектом. Изменить сразу всё решение — [модуль 12](../12-tooling/overview.ru.md).

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Scripting API samples](https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md)
- [Interceptors](https://github.com/dotnet/roslyn/blob/main/docs/features/interceptors.md)
