---
title: "Blazor: data binding and events"
lang: en
track: blazor
kind: module
doc: overview
slug: 03-data-binding-and-events
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: data binding and events

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Binding connects a component field with an input element in both directions, and `@on{event}` handlers call C# methods in response to DOM events. After a handler Blazor re-renders the component itself.

## Key ideas

- `@bind` is the value and the change handler in one; it fires on `change` by default.
- `@bind:event="oninput"` updates on every input, `@bind:after` runs code after the value is stored.
- Parent ↔ child: a `Value` parameter and `EventCallback<T> ValueChanged`, written as `@bind-Value` in markup.
- `EventCallback` re-renders the receiver of the event, a plain `Action` delegate does not.
- An async handler renders at the first incomplete `await` and at the end.
- From another thread the UI is updated through `InvokeAsync(StateHasChanged)`.

## Minimal example

```razor
<input @bind="name" @bind:event="oninput" />
<button @onclick="() => name = string.Empty">clear</button>
<p>Hello, @name</p>

@code {
    private string name = "";
}
```

## When to use and when not

- ✅ `@bind` for ordinary input fields.
- ✅ `@bind:get`/`@bind:set` when the value must be transformed or comes from the parent.
- ❌ `oninput` without a need in Interactive Server: every keystroke goes over the network.
- ❌ `async void` in handlers.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `@bind`, events and their arguments |
| [2. Advanced](advanced.en.md) | `get`/`set`, `@bind-Value`, culture, rendering around `await` |
| [3. Expert](expert.en.md) | `EventCallback`, the dispatcher, reference, gotchas, interview questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 4 tasks |
| [5. Runnable examples](code/Examples/) | components and [exercise solutions](code/Solutions/) |
| [6. Tests](code/Tests/) | `dotnet test` in the `code/` folder |

## Related materials

- Prerequisites: [02 · Components and Razor](../02-components-and-razor/overview.en.md)
- Next: [04 · Component composition](../04-component-composition/overview.en.md)
- [C#: delegates, events and lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)
