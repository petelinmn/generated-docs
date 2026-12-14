---
title: "Blazor: WebAssembly — basics"
lang: en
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

# Blazor: WebAssembly — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [render modes](../08-render-modes/basics.en.md), [data and HTTP](../10-data-and-http/basics.en.md).

## Why it matters

Interactive Server keeps state on the server and depends on a connection. WebAssembly moves execution into the browser: the server only serves files and answers the API.

## Two kinds of applications

| Kind | Template | What is on the server |
|---|---|---|
| Standalone | `dotnet new blazorwasm` | static files only |
| Blazor Web App with WebAssembly mode | `dotnet new blazor --interactivity WebAssembly` | ASP.NET Core, prerendering, a `.Client` project |

The example of this module is a standalone application. Run it from the `code/` folder: `dotnet run --project Examples`.

## The entry point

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

`#app` is the element in `wwwroot/index.html` into which the root component is drawn; its content is visible while the application loads.

## Where the code runs

**Code:** [`Pages/Home.razor`](code/Examples/Pages/Home.razor)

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

In the browser the page shows `IsBrowser: True`, `Renderer: WebAssembly` and one processor. The `ILogger` message appears in the developer console, not in the terminal.

## HTTP

**Code:** [`Pages/Data.razor`](code/Examples/Pages/Data.razor)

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

The request is made by the browser's `fetch`. So an API on another domain needs CORS permissions on the API side, and cookies are sent by the browser's rules.

## Settings

The `wwwroot/appsettings.json` file is available through `IConfiguration`. It is an ordinary static file: anyone can open it by URL, so there must be no keys or passwords in it.

## Beginner mistakes

- Putting a secret into the client's `appsettings.json`.
- Expecting `File`, `Process` or a database server to be reachable from the browser.
- Treating checks in the browser as protection.
- Forgetting about CORS.

## Related materials

- [Advanced](advanced.en.md)
- [Authentication](../12-authentication/overview.en.md)

## Sources

- [Tooling](https://learn.microsoft.com/aspnet/core/blazor/tooling?view=aspnetcore-11.0)
- [Call a web API](https://learn.microsoft.com/aspnet/core/blazor/call-web-api?view=aspnetcore-11.0)
- [Configuration](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/configuration?view=aspnetcore-11.0)
