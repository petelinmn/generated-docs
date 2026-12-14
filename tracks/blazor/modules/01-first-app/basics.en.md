---
title: "Blazor: the first app — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 01-first-app
part: 1
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: the first app — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/) · [6. Tests](code/Tests/)

**Prerequisites:** C# (classes, properties, lambdas), basic [ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/basics.en.md), HTML · **Time:** ~1.5 h

## Why it matters

A typical web application is two worlds: a C# server and a JavaScript UI with a contract between them that is maintained twice. Blazor lets you write the UI in C#: the same types, the same validation rules, the same debugger.

## Create and run

```bash
dotnet new blazor -o app    # Blazor Web App, interactivity: Server
cd app
dotnet run                  # the URL is printed in the console
```

The `blazor` template creates a **Blazor Web App** — an ASP.NET Core application that serves components. There is also a separate `blazorwasm` template — an application that runs entirely in the browser without its own server.

| File | What is in it |
|---|---|
| `Program.cs` | service registration and the request pipeline |
| `Components/App.razor` | the root component: `<html>`, `<head>`, the `blazor.web.js` script |
| `Components/Routes.razor` | the `<Router>` |
| `Components/Layout/` | layouts, the menu |
| `Components/Pages/` | pages — components with the `@page` directive |
| `Components/_Imports.razor` | shared `@using` directives for components |
| `wwwroot/` | static files |

## Program.cs

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();      // services for circuits

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorComponents<App>()               // endpoints for every @page
    .AddInteractiveServerRenderMode();      // allow @rendermode InteractiveServer

app.Run();
```

This is the template's `Program.cs` shortened: without error handling and HTTPS redirection.

## The first component

**Code:** [`Ex01_Greeting.razor`](code/Examples/Ex01_Greeting.razor)

```razor
<h1>Hello, @Name!</h1>
<p>Clicked @count times</p>
<button @onclick="Increment">Click me</button>

@code {
    [Parameter]
    public string Name { get; set; } = "Blazor";

    private int count;

    private void Increment() => count++;
}
```

- `@Name` and `@count` put C# values into markup; the text is HTML-encoded automatically.
- `@onclick` is a C# event handler.
- `[Parameter]` is a value set by the parent: `<Ex01_Greeting Name="Ann" />`.
- The file name becomes the class name, and the component tag is the class name. A component name starts with a capital letter.

## Render modes

A component does not know in advance where it will run. That is set where it is used (`<Counter @rendermode="InteractiveServer" />`) or in the page itself (`@rendermode InteractiveServer`).

| Mode | Where C# runs | Reacts to events | What it needs |
|---|---|---|---|
| none (Static SSR) | on the server, once per request | no | nothing extra |
| `InteractiveServer` | on the server | yes, over SignalR (WebSocket) | a permanent connection |
| `InteractiveWebAssembly` | in the browser | yes | downloading the .NET runtime and assemblies |
| `InteractiveAuto` | the server first, then the browser | yes | both |

```razor
@page "/counter"
@rendermode InteractiveServer

<button @onclick="() => count++">Clicked @count times</button>

@code {
    private int count;
}
```

Remove `@rendermode` and the button still appears, but clicking it does nothing. This is the most common surprise at the start.

## A test without a browser

bUnit renders a component in memory and lets you click buttons:

```csharp
public sealed class ExamplesTests : BunitContext
{
    [Fact]
    public void Greeting_shows_the_parameter_and_counts_clicks()
    {
        var cut = Render<Ex01_Greeting>(p => p.Add(x => x.Name, "Ann"));

        cut.Find("button").Click();
        cut.Find("button").Click();

        Assert.Equal("Hello, Ann!", cut.Find("h1").TextContent);
        Assert.Equal("Clicked 2 times", cut.Find("p").TextContent);
    }
}
```

To run all the examples of the module: `dotnet test` in the `code/` folder.

## Beginner mistakes

- ❌ The button "does not work" because no render mode is set → ✅ add `@rendermode` and check that it is enabled in `Program.cs`.
- ❌ A component with a lowercase name (`counter.razor`) → ✅ component names start with a capital letter.
- ❌ `@onclick="Increment()"` — the method is called during rendering, not on click → ✅ `@onclick="Increment"` or a lambda `@onclick="() => Add(5)"`.

## Related materials

- Next: [advanced](advanced.en.md), [02 · Components and Razor](../02-components-and-razor/basics.en.md)
- The same idea in other tracks: components and state in [React](../../../react/overview.en.md) and [Angular](../../../angular/overview.en.md)

## Sources

- [ASP.NET Core Blazor](https://learn.microsoft.com/aspnet/core/blazor/?view=aspnetcore-11.0)
- [Blazor project structure](https://learn.microsoft.com/aspnet/core/blazor/project-structure?view=aspnetcore-11.0)
- [Blazor render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
