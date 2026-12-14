---
title: "Blazor: data binding and events — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: data binding and events — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/) · [6. Tests](code/Tests/)

**Prerequisites:** [02 · Components and Razor](../02-components-and-razor/basics.en.md) · **Time:** ~1.5 h

## Why it matters

A UI that does not react to the user is just HTML. Binding removes the code "read the field — store it in a variable — update the screen".

## `@bind`

**Code:** [`Ex01_BindBasics.razor`](code/Examples/Ex01_BindBasics.razor)

```razor
<input id="name" @bind="name" />
<input id="live" @bind="live" @bind:event="oninput" />
<input id="age" @bind="age" />
<input id="agree" type="checkbox" @bind="agree" />

<p id="out">name=@name; live=@live; age=@age; agree=@agree</p>
```

- A plain `@bind` stores the value on the `change` event: when the field loses focus or Enter is pressed.
- `@bind:event="oninput"` — after every change of the text.
- The value is converted to the type of the field. If you type `abc` into `age`, the field stays `18` and `18` returns to the element.
- A `checkbox` binds a `bool`, a `<select>` binds the value of the chosen option.

## Code after binding

**Code:** [`Ex02_BindAfter.razor`](code/Examples/Ex02_BindAfter.razor)

```razor
<input id="query" @bind="query" @bind:event="oninput" @bind:after="Search" />
```

```csharp
private void Search() =>
    found = [.. All.Where(x => x.Contains(query, StringComparison.OrdinalIgnoreCase))];
```

`@bind:after` is called when the field already holds the new value. The method may be asynchronous.

## Events

**Code:** [`Ex06_Events.razor`](code/Examples/Ex06_Events.razor)

```razor
<div id="outer" @onclick='() => log.Add("outer")'>
    <button id="bubble" @onclick='() => log.Add("inner")'>bubbles</button>
    <button id="stop" @onclick='() => log.Add("inner")' @onclick:stopPropagation>stops</button>
</div>

<button id="point" @onclick="Clicked">where</button>
<input id="key" @onkeydown="KeyDown" />
<a id="link" href="/elsewhere" @onclick='() => log.Add("link")' @onclick:preventDefault>link</a>
```

- A handler is a method or a lambda; the event argument is optional.
- `MouseEventArgs` carries coordinates and modifiers, `KeyboardEventArgs` the key (`Key`).
- Pressing the first button gives `inner`, then `outer`: the event bubbles. `stopPropagation` cancels that.
- `preventDefault` cancels the browser's default action — here following the link.
- A lambda with a string inside needs single quotes around the attribute.

## Beginner mistakes

- ❌ Expecting an update on every letter from a plain `@bind` → ✅ `@bind:event="oninput"`.
- ❌ `value="@name"` expecting the value to be written back → ✅ `@bind="name"`.
- ❌ Naming a field `code` and writing `@code` in markup → ✅ `@code` is a directive (error `RZ2005`), choose another name.

## Related materials

- Next: [advanced](advanced.en.md)
- [C#: delegates, events and lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)

## Sources

- [Data binding](https://learn.microsoft.com/aspnet/core/blazor/components/data-binding?view=aspnetcore-11.0)
- [Event handling](https://learn.microsoft.com/aspnet/core/blazor/components/event-handling?view=aspnetcore-11.0)
