---
title: "Blazor: render modes — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 08-render-modes
part: 2
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: render modes — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

**Prerequisites:** [01 · The first app](../01-first-app/basics.en.md) · **Time:** ~1.5 h

## Why it matters

A page of text needs neither a connection nor WebAssembly, an editor does. The mode is chosen for the task.

## Four modes

| Mode | Where it runs | Handlers | What it needs |
|---|---|---|---|
| Static SSR | server, once per request | no | nothing |
| `InteractiveServer` | server, over SignalR | yes | a persistent connection |
| `InteractiveWebAssembly` | browser | yes | downloading the runtime and assemblies, a client project |
| `InteractiveAuto` | server first, then browser | yes | both |

## Where a mode is set

```razor
@rendermode InteractiveServer                        @* in the component definition *@

<Ex02_Counter @rendermode="InteractiveServer" />     @* on an instance *@

<Routes @rendermode="InteractiveServer" />           @* for the whole application *@
```

The server has to enable the mode: `AddInteractiveServerComponents()` and `AddInteractiveServerRenderMode()`.

## What a component knows about itself

**Code:** [`Ex01_Info.razor`](code/Examples/Ex01_Info.razor), [`Ex02_Counter.razor`](code/Examples/Ex02_Counter.razor)

```razor
<p class="info">@RendererInfo.Name interactive=@RendererInfo.IsInteractive assigned=@(AssignedRenderMode?.GetType().Name ?? "none")</p>
```

```razor
<button disabled="@(!RendererInfo.IsInteractive)" @onclick="() => count++">count: @count</button>

@code {
    [Parameter] public int Start { get; set; }

    private int count;

    protected override void OnInitialized() => count = Start;
}
```

During prerendering `RendererInfo.IsInteractive` is `false`: the button is disabled until the handler works. Without this the user's click is simply lost.

## Beginner mistakes

- ❌ Adding `@onclick` to a static page → ✅ set an interactive mode.
- ❌ Expecting a prerendered button to work already → ✅ disable it until interactive.
- ❌ Setting a mode without enabling it in `Program.cs` → ✅ both registrations.

## Related materials

- Next: [advanced](advanced.en.md)
- [C#: SignalR](../../../csharp/recipes/signalr-realtime/overview.en.md)

## Sources

- [Render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
- [Prerendering](https://learn.microsoft.com/aspnet/core/blazor/components/prerender?view=aspnetcore-11.0)
