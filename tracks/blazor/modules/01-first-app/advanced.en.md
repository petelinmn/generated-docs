---
title: "Blazor: the first app — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 01-first-app
part: 1
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: the first app — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/) · [6. Tests](code/Tests/)

## What the server sends to the browser

The example host serves two pages with the same component: `/static` without a render mode and `/server` with `InteractiveServer`.

**Code:** [`Ex04_RenderModeHost.cs`](code/Examples/Ex04_RenderModeHost.cs), [`Ex03_RenderInfo.razor`](code/Examples/Ex03_RenderInfo.razor)

```razor
<p id="info">renderer=@RendererInfo.Name interactive=@RendererInfo.IsInteractive</p>

<button disabled="@(!RendererInfo.IsInteractive)" @onclick="() => count++">+</button>
<span id="count">@count</span>

@code {
    private int count;
}
```

The body of the `/static` response:

```html
<body><p id="info">renderer=Static interactive=False</p>

<button disabled>&#x2B;</button>
<span id="count">0</span>
    <script src="_framework/blazor.web.js"></script></body>
```

The `/server` response has the same markup, but the component is wrapped in HTML comments `<!--Blazor:{"type":"server",...}-->`. From them the `blazor.web.js` script knows that it must open a circuit — a SignalR connection that carries events and DOM changes.

## Prerendering

By default an interactive component is rendered twice:

1. **Prerendering** — statically on the server: the user sees HTML at once. `RendererInfo.IsInteractive` is `false`, events do not work.
2. **Interactive start** — a **new** instance of the component is created in the circuit or in WebAssembly.

That is why `OnInitialized` runs twice, and the state collected during prerendering is not carried over by itself. How to keep it (`[PersistentState]`) belongs to the module about the lifecycle and data.

Until the component becomes interactive, disable controls or show a placeholder:

```razor
<button disabled="@(!RendererInfo.IsInteractive)" @onclick="Save">Save</button>
```

Prerendering can be turned off: `@rendermode="new InteractiveServerRenderMode(prerender: false)"`.

## Choosing a mode

| Criterion | Static SSR | Server | WebAssembly | Auto |
|---|---|---|---|---|
| First load | fast | fast | heavy (runtime) | fast, then cached |
| Event latency | a full page load | the network on every event | local | that of the active mode |
| Server resources | per request | memory for every user | only the API | both |
| Database access from a component | yes | yes | no, only through an API | a shared interface is needed |
| Secrets in component code | safe | safe | visible to the user | visible to the user |

In Auto mode, on the first visit the component runs as Server while the WebAssembly assemblies download in the background; on later visits it starts in the browser. So the component code must work in both places.

For the WebAssembly and Auto modes the template adds a second project, `*.Client`: components that run in the browser must live in it.

## HTML from a component without a web server

`HtmlRenderer` renders a component to a string — for e-mails, reports, tests.

**Code:** [`Ex02_HtmlRendering.cs`](code/Examples/Ex02_HtmlRendering.cs)

```csharp
await using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

var html = await renderer.Dispatcher.InvokeAsync(async () =>
{
    var output = await renderer.RenderComponentAsync<Ex01_Greeting>(ParameterView.Empty);
    return output.ToHtmlString();
});
```

```html
<h1>Hello, Blazor!</h1>
<p>Clicked 0 times</p>
<button>Click me</button>
```

There is no `onclick` attribute in the result: it is pure markup.

## Best practices

- Start with Static SSR and make interactive only the components that need it.
- Allow for double initialization: do not do non-idempotent work (sending e-mails, writing to a database) in `OnInitialized`.
- Decide the mode at the level of a page or a large block, not of every button.
- For Auto and WebAssembly hide data access behind an interface: a repository implements it on the server, an HTTP client in the browser.

## Common mistakes

- ❌ Thinking that `InteractiveServer` "runs in the browser" → ✅ all C# is on the server, the browser only has the DOM and a thin script.
- ❌ Putting a connection string into a component of the `*.Client` project → ✅ everything in that project is downloaded by the user.
- ❌ Detecting interactivity by "the first render" → ✅ use `RendererInfo.IsInteractive`.

## Comparison with other tracks

| | Blazor | React / Angular |
|---|---|---|
| Language | C# | TypeScript |
| Server rendering | built in (Static SSR, prerender) | through a framework or separate setup |
| Where UI logic runs | server or browser (WebAssembly) | browser (plus the server with SSR) |

## Related materials

- [Expert](expert.en.md)
- [SignalR: real-time notifications](../../../csharp/recipes/signalr-realtime/overview.en.md) — the transport that Interactive Server runs on
- [React: server rendering](../../../react/overview.en.md)

## Sources

- [Blazor render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
- [Prerender Razor components](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0)
- [Render Razor components outside of ASP.NET Core](https://learn.microsoft.com/aspnet/core/blazor/components/render-components-outside-of-aspnetcore?view=aspnetcore-11.0)
