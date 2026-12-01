---
title: "System.Text.Json: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 12c-system-text-json
part: 2
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# System.Text.Json: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [записи](../05-interfaces-structs-records/basics.ru.md), [коллекции](../06-collections-and-generics/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

`System.Text.Json` — встроенная библиотека для JSON: превращает объекты в текст (сериализация) и обратно (десериализация). Её использует ASP.NET Core.

```csharp
public sealed record Order(int Id, string Customer, OrderStatus Status);

public enum OrderStatus { New, Paid }

public static class Json
{
    // Options cache type metadata: create once and reuse.
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string Write(Order order) => JsonSerializer.Serialize(order, Options);

    public static Order? Read(string json) => JsonSerializer.Deserialize<Order>(json, Options);
}
```

[Ex01_Basics.cs](code/Examples/Ex01_Basics.cs)

## Значения по умолчанию

| Поведение | `JsonSerializer` без настроек | `JsonSerializerDefaults.Web` |
|---|---|---|
| имена свойств | как в C# | camelCase |
| регистр при чтении | учитывается | не учитывается |
| числа из строк | нет | да |

И в обоих случаях:

- перечисления пишутся **числами** (строками — с `JsonStringEnumConverter`);
- поля (fields) пропускаются без `IncludeFields`;
- неизвестные свойства молча игнорируются;
- отсутствующее свойство получает значение по умолчанию, даже `null` в ненулевой `string`;
- не-ASCII символы экранируются: `я` → `я`.

В ASP.NET Core уже действуют веб-настройки, поэтому консольный код и API могут вести себя по-разному.

## Ошибки новичка

- ❌ `new JsonSerializerOptions` на каждый вызов: метаданные строятся заново. ✅ Один статический экземпляр.
- ❌ Менять настройки после первого использования — `InvalidOperationException`.
- ❌ Не проверять результат на `null`: из текста `null` получается `null`.

## Связанные материалы

- [Minimal API](../14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [How to serialize and deserialize JSON](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/how-to)
- [Instantiate JsonSerializerOptions](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/configure-options)
