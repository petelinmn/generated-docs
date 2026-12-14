---
title: "Blazor: WebAssembly — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 16-webassembly-in-depth
part: 3
tags: [blazor, webassembly, js-interop, lazy-loading, aot, trimming]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: WebAssembly — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [режимы рендеринга](../08-render-modes/basics.ru.md), [данные и HTTP](../10-data-and-http/basics.ru.md).

## Зачем это нужно

Interactive Server держит состояние на сервере и зависит от соединения. WebAssembly переносит выполнение в браузер: сервер только раздаёт файлы и отвечает API.

## Два вида приложений

| Вид | Шаблон | Что на сервере |
|---|---|---|
| Standalone | `dotnet new blazorwasm` | только статические файлы |
| Blazor Web App с режимом WebAssembly | `dotnet new blazor --interactivity WebAssembly` | ASP.NET Core, prerendering, проект `.Client` |

Пример модуля — standalone-приложение. Запуск из папки `code/`: `dotnet run --project Examples`.

## Точка входа

```csharp
using Examples;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Logging.SetMinimumLevel(LogLevel.Information);

await builder.Build().RunAsync();
```

`#app` — элемент в `wwwroot/index.html`, куда рисуется корневой компонент; его содержимое видно, пока приложение загружается.

## Где выполняется код

**Код:** [`Pages/Home.razor`](code/Examples/Pages/Home.razor)

```razor
@page "/"
@inject IWebAssemblyHostEnvironment Environment
@inject ILogger<Home> Logger

<h1>Ex01: environment</h1>
<p id="browser">IsBrowser: @OperatingSystem.IsBrowser()</p>
<p id="renderer">Renderer: @RendererInfo.Name, interactive: @RendererInfo.IsInteractive</p>
<p id="environment">Environment: @Environment.Environment</p>
<p id="threads">Processors: @System.Environment.ProcessorCount</p>
<button id="log" @onclick="Log">write to the browser console</button>

@code {
    private void Log() => Logger.LogInformation("Hello from {Runtime}", "WebAssembly");
}
```

В браузере страница показывает `IsBrowser: True`, `Renderer: WebAssembly` и один процессор. Сообщение `ILogger` появляется в консоли разработчика, а не в терминале.

## HTTP

**Код:** [`Pages/Data.razor`](code/Examples/Pages/Data.razor)

```razor
@page "/data"
@inject HttpClient Http

<h1>Ex02: data</h1>

@if (cities is null)
{
    <p>Loading…</p>
}
else
{
    <ul>
        @foreach (var city in cities)
        {
            <li>@city.Name: @city.Population</li>
        }
    </ul>
}

@code {
    private City[]? cities;

    protected override async Task OnInitializedAsync() =>
        cities = await Http.GetFromJsonAsync<City[]>("sample-data/cities.json");

    private sealed record City(string Name, int Population);
}
```

Запрос выполняет `fetch` браузера. Поэтому к API на другом домене нужны разрешения CORS на стороне API, а cookie отправляются по правилам браузера.

## Настройки

Файл `wwwroot/appsettings.json` доступен через `IConfiguration`. Это обычный статический файл: любой может открыть его по URL, поэтому ключей и паролей там быть не должно.

## Ошибки новичка

- Класть секрет в `appsettings.json` клиента.
- Ждать, что `File`, `Process` или сервер базы данных будут доступны из браузера.
- Считать проверки в браузере защитой.
- Забыть про CORS.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Аутентификация](../12-authentication/overview.ru.md)

## Источники

- [Tooling](https://learn.microsoft.com/aspnet/core/blazor/tooling?view=aspnetcore-11.0)
- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
- [Configuration](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/configuration?view=aspnetcore-11.0)
