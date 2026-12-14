---
title: "Контроллеры и MVC: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 05-controllers-and-mvc
part: 1
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Контроллеры и MVC: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Что делает [ApiController]

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/users", new { name = "" });
Console.WriteLine($"{(int)r.StatusCode} {r.Content.Headers.ContentType?.MediaType}");
var problem = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
Console.WriteLine(problem.GetProperty("errors"));
await app.StopAsync();

public record NewUser([System.ComponentModel.DataAnnotations.Required] string? Name);

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    [HttpPost]
    public IActionResult Create(NewUser user) => Ok(user);
}
```

```text
400 application/problem+json
{"Name":["The Name field is required."]}
```

Без единой проверки в коде клиент получил `400` с [ProblemDetails](../06-binding-and-validation/overview.ru.md). Также `[ApiController]` требует атрибутных маршрутов и сам выводит `[FromBody]` для сложных типов.

## Фильтры действий

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers(options => options.Filters.Add<TraceFilter>());
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/hello"));
await app.StopAsync();

public class TraceFilter : Microsoft.AspNetCore.Mvc.Filters.IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context, Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate next)
    {
        Console.WriteLine($"before {context.ActionDescriptor.RouteValues["action"]}");
        await next();
        Console.WriteLine("after");
    }
}

[ApiController]
public class HelloController : ControllerBase
{
    [HttpGet("/hello")]
    public string Get() { Console.WriteLine("action"); return "hello"; }
}
```

```text
before Get
action
after
hello
```

Фильтр подключают глобально, на контроллер или на действие.

## Представления

Для HTML регистрируют `AddControllersWithViews()`, а действие возвращает `View(model)`. Шаблон лежит в `Views/<Контроллер>/<Действие>.cshtml`:

```cshtml
@model IReadOnlyList<string>
<ul>
@foreach (var title in Model)
{
    <li>@title</li>
}
</ul>
```

Razor кодирует вывод `@title`, что защищает от [XSS](../../../application-security/modules/03-xss/overview.ru.md). Формы с тегом `<form method="post">` получают антифоржери-токен; проверяй его атрибутом `[AutoValidateAntiforgeryToken]`.

## Лучшие практики

- Тонкие контроллеры.
- Модели запроса и ответа отдельно от сущностей: это защищает от [mass assignment](../../../application-security/overview.ru.md).
- `CancellationToken` параметром действия.

## Частые ошибки

- ❌ Тяжёлый контроллер с десятком зависимостей → ✅ разделить по функциям.
- ❌ `async void` → ✅ `async Task<IActionResult>`.
- ❌ Возвращать сущность базы → ✅ DTO.

## Связанные материалы

- [08 · Обработка ошибок](../08-error-handling/overview.ru.md)

## Источники

- [ASP.NET Core: Filters](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters?view=aspnetcore-11.0)
- [ASP.NET Core: Views overview](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/overview?view=aspnetcore-11.0)
