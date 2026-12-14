---
title: "Контроллеры и MVC: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 05-controllers-and-mvc
part: 1
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Контроллеры и MVC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [маршрутизация](../03-routing/basics.ru.md), наследование и атрибуты C# · **Время:** ~1,5 ч

## Зачем это нужно

Когда конечных точек много, их группируют в классы: общие зависимости приходят в конструктор, общие правила задаются атрибутами.

## Первый контроллер

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers();
builder.Services.AddSingleton<TodoStore>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/todos"));
Console.WriteLine(await http.GetStringAsync("/todos/1"));
Console.WriteLine((int)(await http.GetAsync("/todos/9")).StatusCode);
await app.StopAsync();

public class TodoStore { public Dictionary<int, string> Items { get; } = new() { [1] = "learn" }; }

[ApiController]
[Route("[controller]")]
public class TodosController(TodoStore store) : ControllerBase
{
    [HttpGet]
    public IEnumerable<string> List() => store.Items.Values;

    [HttpGet("{id:int}")]
    public ActionResult<string> Get(int id) => store.Items.TryGetValue(id, out var title) ? title : NotFound();
}
```

```text
["learn"]
learn
404
```

`[controller]` заменяется именем класса без суффикса `Controller`. Класс должен быть публичным, иначе он не будет найден.

## Результаты

| Метод `ControllerBase` | Код |
|---|---|
| `Ok(value)` | 200 |
| `CreatedAtAction(...)` | 201 + `Location` |
| `NoContent()` | 204 |
| `BadRequest()` | 400 |
| `NotFound()` | 404 |

`ActionResult<T>` позволяет вернуть и значение, и код ошибки, а тип `T` виден в описании API.

## Ошибки новичка

- ❌ Забыть `MapControllers()` → все пути `404`.
- ❌ Хранить состояние в полях контроллера → ✅ сервис.
- ❌ Бизнес-логика в действии → ✅ отдельный класс.

## Связанные материалы

- [Внедрение зависимостей](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [ASP.NET Core: Create web APIs](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-11.0)
- [ASP.NET Core: Controller action return types](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types?view=aspnetcore-11.0)
