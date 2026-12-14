---
title: "Привязка и валидация: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 06-binding-and-validation
part: 1
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Привязка и валидация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Minimal API](../04-minimal-apis/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Данные приходят от кого угодно. Без проверки неверное значение доходит до базы и ломает её или логику.

## Валидация в Minimal API

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/users", (NewUser user) => $"ok {user.Name}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var user in new object[] { new { name = "Ann", age = 30 }, new { name = "", age = 200 } })
{
    var r = await http.PostAsJsonAsync("/users", user);
    Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
}
await app.StopAsync();

public record NewUser([Required] string Name, [Range(1, 150)] int Age);
```

```text
200 ok Ann
400 {"title":"One or more validation errors occurred.","status":400,"errors":{"Name":["The Name field is required."],"Age":["The field Age must be between 1 and 150."]}}
```

Обработчик для неверных данных не вызывается. Атрибуты действуют и на простые параметры: `([Range(1, 100)] int size)`.

## Основные атрибуты

| Атрибут | Проверяет |
|---|---|
| `[Required]` | значение есть и строка не пустая |
| `[Range(a, b)]` | диапазон |
| `[StringLength]`, `[MinLength]`, `[MaxLength]` | длина |
| `[EmailAddress]`, `[Url]` | формат |
| `[RegularExpression]` | шаблон |
| `[Compare]` | совпадение двух свойств |

## Ошибки новичка

- ❌ Атрибуты без `AddValidation()` в Minimal API → они игнорируются.
- ❌ Проверять только в браузере → ✅ всегда на сервере.
- ❌ Принимать сущность базы → ✅ отдельную модель запроса.

## Связанные материалы

- [Привязка параметров](../04-minimal-apis/basics.ru.md)

## Источники

- [ASP.NET Core: Validation in Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-11.0#validation-support-in-minimal-apis)
- [.NET: System.ComponentModel.DataAnnotations](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations?view=net-11.0)
