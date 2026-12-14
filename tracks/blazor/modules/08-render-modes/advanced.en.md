---
title: "Blazor: render modes — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 08-render-modes
part: 2
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: render modes — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Islands on a static page

**Code:** [`Ex03_IslandPage.razor`](code/Examples/Ex03_IslandPage.razor)

```razor
@page "/island"

<h1>Static page</h1>
<Ex01_Info />
<Ex02_Counter Start="5" @rendermode="InteractiveServer" />
<Ex01_Info @rendermode="InteractiveServer" />
```

The HTML of such a page:

```text
<p class="info">Static interactive=False assigned=none</p>
<!--Blazor:{"type":"server",…}--><button disabled>count: 5</button><!--Blazor:{…}-->
<!--Blazor:{"type":"server",…}--><p class="info">Static interactive=False assigned=InteractiveServerRenderMode</p><!--Blazor:{…}-->
```

The `<!--Blazor:…-->` comments are markers by which the script starts interactive components. `AssignedRenderMode` is already known during prerendering, while `IsInteractive` is still `false`.

## Without prerendering

**Code:** [`Ex03_NoPrerender.razor`](code/Examples/Ex03_NoPrerender.razor)

```razor
@page "/no-prerender"
@rendermode @(new InteractiveServerRenderMode(prerender: false))

<h1>Rendered only when the circuit is ready</h1>
<Ex01_Info />
```

The server returns only the marker: no heading, no text until the connection. It removes the double initialization but worsens first paint and indexing.

## The server for the examples

**Code:** [`Ex06_App.razor`](code/Examples/Ex06_App.razor), [`Ex06_Host.cs`](code/Examples/Ex06_Host.cs)

```razor
<!DOCTYPE html>
<html lang="en">
<body>
    <Router AppAssembly="typeof(Ex06_App).Assembly">
        <Found Context="routeData">
            <RouteView RouteData="routeData" />
        </Found>
    </Router>
    <script src="_framework/blazor.web.js"></script>
</body>
</html>
```

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Examples;

public static class Ex06_Host
{
    public static async Task<(WebApplication App, Uri Address)> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        var app = builder.Build();
        app.MapRazorComponents<Ex06_App>()
            .AddInteractiveServerRenderMode();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses.First();
        return (app, new Uri(address));
    }
}
```

## Choosing a mode

| Task | Mode |
|---|---|
| Content, submit forms | Static SSR |
| Internal tools, fast start, access to the server | Interactive Server |
| Offline, little server load, no permanent connection | WebAssembly |
| A fast first visit and work in the browser later | Auto |

## Best practices

- Start static and add interactivity as islands.
- Make interactive components leaves of the tree.
- Account for double initialization during prerendering (module 09).
- For Auto and WebAssembly keep components in the client project and do not use server services from them directly.

## Common mistakes

- ❌ Global interactivity for one button → ✅ an island.
- ❌ `HttpContext` in an interactive component → ✅ it is available only during static rendering.
- ❌ Switching prerendering off to "fix" a double request → ✅ persist state.

## Related materials

- [Expert](expert.en.md)
- [C#: Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [Render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
- [Prerendering](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0)
