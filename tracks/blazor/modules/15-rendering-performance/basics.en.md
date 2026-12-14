---
title: "Blazor: performance — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: performance — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [component lifecycle](../05-lifecycle/basics.en.md).

## Why it matters

One extra render is invisible. A five-thousand-row table redrawn on every keystroke is noticed at once. To avoid that you need to know what causes a render.

## When a component renders

- when it first appears;
- when the parent has rendered and the parameters might have changed;
- after its own event handler;
- after `StateHasChanged`;
- when a cascading value it subscribes to changes.

## Which children are updated together with the parent

Blazor compares values only for simple immutable types (numbers, strings, `DateTime` and the like). It cannot know whether a mutable object changed inside, so such a child is always updated.

**Code:** [`Ex01_Badge.razor`](code/Examples/Ex01_Badge.razor), [`Ex01_User.cs`](code/Examples/Ex01_User.cs), [`Ex01_Parent.razor`](code/Examples/Ex01_Parent.razor)

```razor
<span class="badge">@Text @User?.Name (renders: @(++renders))</span>

@code {
    [Parameter] public string Text { get; set; } = "";
    [Parameter] public Ex01_User? User { get; set; }

    private int renders;
}
```

```csharp
namespace Examples;

public sealed class Ex01_User
{
    public string Name { get; set; } = "Ann";
}
```

```razor
<button @onclick="() => clicks++">render parent (@clicks)</button>

<div id="none"><Ex01_Badge /></div>
<div id="primitive"><Ex01_Badge Text="fixed" /></div>
<div id="reference"><Ex01_Badge User="user" /></div>

@code {
    private readonly Ex01_User user = new();
    private int clicks;
}
```

After two clicks:

| Child | Renders |
|---|---|
| without parameters | 1 |
| with an unchanged string | 1 |
| with the `user` object | 3 |

## How to measure

- count renders (a field in the component, as above) or use `RenderCount` in [bUnit](../14-testing-bunit/basics.en.md);
- look at a profile in the browser developer tools (for WebAssembly);
- use the `aspnetcore.components.render_diff.*` metrics ([error handling and logging](../13-error-handling-and-logging/expert.en.md)).

## Beginner mistakes

- Thinking that an unchanged object will not re-render the child.
- Computing something heavy right in the markup or in a property read from it.
- Printing thousands of rows with a plain `@foreach`.

## Related materials

- [Advanced](advanced.en.md)
- [C#: performance](../../../csharp/modules/19-performance/overview.en.md)

## Sources

- [Rendering](https://learn.microsoft.com/aspnet/core/blazor/components/rendering?view=aspnetcore-11.0)
- [Performance best practices](https://learn.microsoft.com/aspnet/core/blazor/performance/?view=aspnetcore-11.0)
