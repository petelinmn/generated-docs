---
title: "Blazor: DI and state"
lang: en
track: blazor
kind: module
doc: overview
slug: 09-dependency-injection-and-state
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: DI and state

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Services come into components from DI, but lifetimes in Blazor behave differently from a web API. Shared state is kept in a service with an event, and it is persisted between prerendering and interactivity.

## Key ideas

- `@inject` and `[Inject]` get a service.
- In Interactive Server `Scoped` lives as long as the circuit, not one request.
- `Singleton` is shared by all users.
- A state container is data plus a `Changed` event.
- `[PersistentState]` carries data over from prerendering.
- `OwningComponentBase` gives a component its own scope.

## Minimal example

```razor
@inject CartState Cart

<span>@Cart.Items.Count</span>
```

## When to use and when not

- ✅ A scoped service for per-user state.
- ✅ The page address for what is shared as a link.
- ❌ User data in a singleton or a static field.
- ❌ A global store for what one component needs.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `@inject`, lifetimes, a state container |
| [2. Advanced](advanced.en.md) | persisting state, `OwningComponentBase` |
| [3. Expert](expert.en.md) | keyed services, ways to store, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components, services and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 09 level 6` |

## Related materials

- Prerequisites: [08 · Render modes](../08-render-modes/overview.en.md)
- Next: [10 · Data and HTTP](../10-data-and-http/overview.en.md)
- [C#: DI and configuration](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Angular: DI](../../../angular/overview.en.md)
