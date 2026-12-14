---
title: "Привязка и валидация: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 06-binding-and-validation
part: 1
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Привязка и валидация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Правила уровня объекта

`IValidatableObject` проверяет связи между полями:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/periods", (Period p) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var period in new[] { new { from = 1, to = 5 }, new { from = 5, to = 1 } })
{
    var r = await http.PostAsJsonAsync("/periods", period);
    Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
}
await app.StopAsync();

public record Period(int From, int To) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (From > To) yield return new ValidationResult("From must not exceed To", [nameof(From)]);
    }
}
```

```text
200 ok
400 {"title":"One or more validation errors occurred.","status":400,"errors":{"From":["From must not exceed To"]}}
```

## Асинхронные проверки (.NET 11)

Проверку, которой нужна база или другой сервис, описывают через `AsyncValidationAttribute` или `IAsyncValidatableObject`:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/names", (Signup s) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var name in new[] { "bob", "admin" })
{
    var r = await http.PostAsJsonAsync("/names", new { name });
    Console.WriteLine($"{(int)r.StatusCode} {await r.Content.ReadAsStringAsync()}");
}
await app.StopAsync();

public record Signup([UniqueName] string Name);

public class UniqueNameAttribute : AsyncValidationAttribute
{
    // The synchronous path is abstract in the base class and must be overridden too.
    protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
        throw new NotSupportedException("Use asynchronous validation");

    protected override async Task<ValidationResult?> IsValidAsync(object? value, ValidationContext context, CancellationToken cancellationToken)
    {
        await Task.Delay(10, cancellationToken); // stands for a database query
        return value is "admin" ? new ValidationResult("Name is taken", [context.MemberName!]) : ValidationResult.Success;
    }
}
```

```text
200 ok
400 {"title":"One or more validation errors occurred.","status":400,"errors":{"Name":["Name is taken"]}}
```

Синхронный `IsValid` у базового класса абстрактный, поэтому его тоже переопределяют. Такая проверка не заменяет уникальный индекс: между проверкой и вставкой другой запрос может занять имя.

## ProblemDetails

Это стандартный формат ошибки (RFC 9457): `type`, `title`, `status`, `detail`, `instance` и расширения. Вернуть его вручную: `TypedResults.ValidationProblem(errors)` или `TypedResults.Problem(...)`.

## Лучшие практики

- Единый формат ошибок во всём API.
- Ограничивай длину строк и размер коллекций.
- Отдельные модели для создания и изменения.

## Частые ошибки

- ❌ Проверка уникальности без ограничения в базе → ✅ обе.
- ❌ Текст внутреннего исключения в ответе → ✅ нейтральное сообщение.
- ❌ Привязывать `IsAdmin` из тела ([mass assignment](../../../application-security/overview.ru.md)) → ✅ не включать в модель.

## Связанные материалы

- [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)
- [08 · Обработка ошибок](../08-error-handling/overview.ru.md)

## Источники

- [ASP.NET Core: Handle errors in APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
