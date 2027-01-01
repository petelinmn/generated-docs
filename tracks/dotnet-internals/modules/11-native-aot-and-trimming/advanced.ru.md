---
title: "11 · Native AOT и обрезка: продвинутая теория"
lang: ru
track: dotnet-internals
kind: module
doc: advanced
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 11 · Native AOT и обрезка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Обещание вместо предупреждения

`app.cs`:

```csharp
using System.Diagnostics.CodeAnalysis;

Console.WriteLine(Table.Header(typeof(Order)));

static class Table
{
    public static string Header([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type) =>
        string.Join(", ", type.GetProperties().Select(property => property.Name));
}
record Order(int Number, decimal Total);
```

```bash
dotnet build app.cs -c Release -o out | grep -c "warning IL"
dotnet out/app.dll
```

```text
0
Number, Total
```

Атрибут `[DynamicallyAccessedMembers]` говорит: «у переданного типа мне нужны открытые свойства». Упаковщик видит вызов `Header(typeof(Order))` и сохраняет их. Обещание передаётся по цепочке: кто вызывает `Header` с неизвестным `Type`, получит своё предупреждение.

| Атрибут | Кому говорит | Когда |
|---|---|---|
| `[DynamicallyAccessedMembers]` | упаковщику: сохрани | тип известен вызывающему |
| `[RequiresUnreferencedCode]` | вызывающему: после обрезки не обещаю | исправить нельзя |
| `[RequiresDynamicCode]` | вызывающему: нужен JIT | создаётся код |
| `[DynamicDependency]` | упаковщику: сохрани вот это | редкий случай |
| `[UnconditionalSuppressMessage]` | анализатору: проверил сам | с доказательством в комментарии |

## JSON без рефлексии

`app.cs`:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;

var order = new Order(1001, 900);
#pragma warning disable IL2026, IL3050            // what the analyzer warns about
try { Console.WriteLine(JsonSerializer.Serialize<object>(order, new JsonSerializerOptions())); }
catch (InvalidOperationException error) { Console.WriteLine(error.Message[..71]); }
#pragma warning restore IL2026, IL3050
Console.WriteLine(JsonSerializer.Serialize(order, ShopJson.Default.Order));

record Order(int Number, decimal Total);

[JsonSerializable(typeof(Order))]
partial class ShopJson : JsonSerializerContext;
```

```text
Reflection-based serialization has been disabled for this application.
{"Number":1001,"Total":900}
```

Обычный `JsonSerializer` читает свойства через рефлексию; в программах для AOT она выключена, отсюда ошибка в первой строке. [Генератор](../../../roslyn/modules/07-source-generators/overview.ru.md) пишет код чтения и записи при сборке: быстрее запуск и нечего обрезать.

В ASP.NET Core контекст подключают в `ConfigureHttpJsonOptions`. Каждый тип запроса и ответа должен быть в `[JsonSerializable]`.

## Чем заменить рефлексию

| Было | Стало |
|---|---|
| `JsonSerializer` с рефлексией | `JsonSerializerContext` |
| `new Regex(text)` | `[GeneratedRegex]` |
| `configuration.Get<T>()` | генератор привязки: `EnableConfigurationBindingGenerator` |
| `DllImport` | [`LibraryImport`](../../../csharp/overview.ru.md) |
| поиск обработчиков по сборке | явная регистрация |
| `Type.GetType(text)` | словарь фабрик |
| `Enum.GetValues(typeof(T))` | `Enum.GetValues<T>()` |

## Включить проверку заранее

Предупреждения видны и без публикации. Свойство `IsAotCompatible` (для библиотек) или `PublishAot` (для программ) включает анализаторы в обычной сборке. Файловые программы `dotnet run app.cs` собираются с `PublishAot=true` по умолчанию — поэтому предупреждения выше появились сразу.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| подавить IL2026 | сбой у покупателя | генератор или явный список |
| обрезать и не запускать тесты на результате | сбой найдут не вы | прогон опубликованной программы |
| библиотека без поддержки AOT | десятки предупреждений внутри неё | проверить до выбора |
| сериализовать `object` | тип неизвестен при сборке | конкретный тип |
| AOT ради размера образа | медленнее сборка, меньше диагностики | сравнить с обрезкой и chiseled-образом |

## Связанные материалы

- [JIT-компиляция](../04-jit/overview.ru.md)
- [Сборки и загрузка](../02-assembly-loading/overview.ru.md)
- [Генераторы кода](../../../roslyn/modules/07-source-generators/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)

## Источники

- [Prepare libraries for trimming](https://learn.microsoft.com/dotnet/core/deploying/trimming/prepare-libraries-for-trimming)
- [Source generation in System.Text.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation)
- [Introduction to AOT warnings](https://learn.microsoft.com/dotnet/core/deploying/native-aot/fixing-warnings)
