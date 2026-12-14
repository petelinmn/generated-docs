---
title: "Blazor: the first app — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 01-first-app
part: 1
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: the first app — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/) · [6. Tests](code/Tests/)

## Under the hood

The Razor compiler turns a `.razor` file into an ordinary C# class derived from `ComponentBase`. The markup becomes the `BuildRenderTree` method, which describes the UI as a tree of frames (the render tree). The **renderer** compares the new tree with the previous one and builds a batch of changes.

```mermaid
flowchart LR
    R[".razor"] -->|Razor compiler| C["class : ComponentBase"]
    C -->|BuildRenderTree| T["render tree"]
    T -->|diff| B["render batch"]
    B -->|HtmlRenderer| H["HTML string"]
    B -->|SignalR| D1["DOM, Server"]
    B -->|JS interop| D2["DOM, WebAssembly"]
```

The components are the same, only the renderer and the way changes reach the DOM differ. That is why the render mode is a property of the place of use, not of the class.

## Reference

### `dotnet new blazor` options

| Option | Values, default | What it does |
|---|---|---|
| `-int`, `--interactivity` | `None`, `Server` (default), `WebAssembly`, `Auto` | which interactive modes to wire up |
| `-ai`, `--all-interactive` | `false` | apply the mode to the whole app instead of per page |
| `-e`, `--empty` | `false` | without sample pages and styling |
| `-au`, `--auth` | `None` (default), `Individual` | ready-made authentication |
| `-uld`, `--use-local-db` | `false` | LocalDB instead of SQLite (with `Individual`) |
| `-f`, `--framework` | `net11.0` | target framework (`net8.0`–`net11.0`) |

### Registering the modes

| Mode | In services | In the pipeline |
|---|---|---|
| Static SSR | `AddRazorComponents()` | `MapRazorComponents<App>()` |
| Server | `.AddInteractiveServerComponents()` | `.AddInteractiveServerRenderMode()` |
| WebAssembly | `.AddInteractiveWebAssemblyComponents()` | `.AddInteractiveWebAssemblyRenderMode()` |
| Auto | both lines above | both lines above |

### `RendererInfo` and `AssignedRenderMode`

| Where it runs | `RendererInfo.Name` | `IsInteractive` |
|---|---|---|
| Static SSR and prerendering | `Static` | `false` |
| Interactive Server | `Server` | `true` |
| Interactive WebAssembly | `WebAssembly` | `true` |

`AssignedRenderMode` is the mode assigned to the component (`null` on a static page). During prerendering it is already set although `IsInteractive` is still `false`.

## Gotchas

The results come from Edge with an application created from the template with `--interactivity Auto` on .NET 11.

### Gotcha: the build is run directly and nothing is clickable

```bash
dotnet bin/Debug/net11.0/app.dll      # Production environment
```

`GET /_framework/blazor.web.js` answers `500`, no component becomes interactive, while the pages look fine. The framework's static web assets of an unpublished build are wired up only in the Development environment. Use `dotnet run` (the `launchSettings.json` profile sets Development) or run the output of `dotnet publish`.

### Gotcha: OnInitialized runs twice

```text
OnInitialized Probe: Static, interactive=False
OnInitialized Probe: Server, interactive=True
```

Two lines for one visit — prerendering and the interactive start. These are two different component instances: the counter field equals 1 in both.

### Gotcha: a delegate does not cross a render mode boundary

```razor
@* a static page *@
<Box @rendermode="InteractiveServer" Factory="() => 1" />
```

```text
InvalidOperationException: Cannot pass the parameter 'Factory' to component 'Box' with rendermode
'InteractiveServerRenderMode'. This is because the parameter is of the delegate type 'System.Func`1[System.Int32]',
which is arbitrary code and cannot be serialized.
```

Parameters at the "static → interactive" boundary are serialized. Delegates cannot be serialized.

### Gotcha: ChildContent crosses the boundary but stays static

```razor
<Box @rendermode="InteractiveServer">
    <button @onclick="Hit">inner</button> <span>@hits</span>
</Box>
```

In .NET 11 this works without an error (before it was an `InvalidOperationException`): the fragment is rendered on the server and passed as ready markup. The button of `Box` itself works, while the `inner` button passed from outside does not: `hits` stays `0`, because its handler belongs to the static page.

### Gotcha: WebAssembly inside Server

The page is prerendered, but then the circuit fails:

```text
System.NotSupportedException: Cannot create a component of type 'Box' because its render mode
'Microsoft.AspNetCore.Components.Web.InteractiveWebAssemblyRenderMode' is not supported by interactive
server-side rendering.
```

The mode cannot be switched inside an interactive component: children inherit it.

## Trade-offs and alternatives

| Approach | When Blazor is better | When it is worse |
|---|---|---|
| Razor Pages / MVC | interactivity is needed without hand-written JavaScript | purely server-side forms and content |
| React, Angular | a C# team, code shared with the server | you need their ecosystem, a minimal bundle |
| Blazor Hybrid (MAUI) | a desktop or mobile app with the same components | it is not the web |

## Interview questions

**1. How does a Blazor Web App differ from Blazor WebAssembly Standalone?**

<details><summary>Answer</summary>

A Web App is an ASP.NET Core application: the server renders components and can choose a mode for each. Standalone is a set of static files, everything runs in the browser, there is no server of its own and no per-component render modes.

</details>

**2. Why does a button on a page not react to a click?**

<details><summary>Answer</summary>

There is no interactive render mode, or it is not registered, or the `blazor.web.js` script did not load. Check `@rendermode`, `Program.cs` and the Network tab.

</details>

**3. What is a circuit?**

<details><summary>Answer</summary>

The state of one connected user in Interactive Server: component instances and scoped services on the server plus the SignalR connection to the browser.

</details>

**4. How many times does `OnInitialized` run on an interactive page?**

<details><summary>Answer</summary>

Twice by default: during prerendering and at the interactive start, on two different instances. With `prerender: false` — once.

</details>

**5. Where does component code run in Auto mode?**

<details><summary>Answer</summary>

On the first visit on the server while the WebAssembly assemblies download; later in the browser. The code must work in both places.

</details>

**6. Can a component use a DbContext?**

<details><summary>Answer</summary>

In Static SSR and Server — yes (minding its lifetime in a circuit). In WebAssembly — no: the browser does not connect to the database, an API is needed.

</details>

**7. Can a WebAssembly component be nested in a Server component?**

<details><summary>Answer</summary>

No: the mode cannot change inside an interactive subtree. Both modes can sit side by side on a static page.

</details>

**8. What is the render tree and why is it needed?**

<details><summary>Answer</summary>

The description of the UI that a component builds. The renderer compares the new description with the previous one and sends only the changes to the DOM, so the whole page is not redrawn.

</details>

**9. What reaches the browser in Server mode?**

<details><summary>Answer</summary>

HTML and the `blazor.web.js` script; then events go to the server and batches of DOM changes come back. Application assemblies are not downloaded by the browser.

</details>

**10. How do you get HTML from a component for an e-mail?**

<details><summary>Answer</summary>

`HtmlRenderer`: `RenderComponentAsync<T>` inside `Dispatcher.InvokeAsync`, then `ToHtmlString()`. Event handlers do not get into the result.

</details>

## Cheat sheet

| Task | Command or code |
|---|---|
| New project | `dotnet new blazor -o app` |
| Choose modes | `--interactivity None\|Server\|WebAssembly\|Auto` |
| Interactive page | `@rendermode InteractiveServer` |
| Interactive component | `<X @rendermode="InteractiveServer" />` |
| Without prerendering | `new InteractiveServerRenderMode(prerender: false)` |
| Find out where it runs | `RendererInfo.Name`, `RendererInfo.IsInteractive` |
| HTML to a string | `HtmlRenderer` |

## Related materials

- Next: [02 · Components and Razor](../02-components-and-razor/expert.en.md)
- [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/expert.en.md) — the pipeline a Blazor Web App runs on

## Sources

- [Blazor render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
- [ASP.NET Core Blazor tooling and templates](https://learn.microsoft.com/aspnet/core/blazor/tooling?view=aspnetcore-11.0)
- [What's new in ASP.NET Core in .NET 11 Preview 5](https://github.com/dotnet/core/blob/main/release-notes/11.0/preview/preview5/aspnetcore.md) — passing a `RenderFragment` across a render mode boundary
