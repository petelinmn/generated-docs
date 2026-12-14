---
title: "Blazor: application architecture"
lang: en
track: blazor
kind: module
doc: overview
slug: 20-architecture
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, architecture, mvvm, state-management, modularity, clean-architecture]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: application architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The architecture of a Blazor application is the decisions about where logic lives, how components get data and how to split growing code. The main idea: a component draws and passes actions on, and everything else is in plain classes behind interfaces.

## Key ideas

- A component depends on a contract, not on a database or HTTP.
- Screen logic can be moved into a view model.
- State shared by several screens is kept in one store.
- Code is split by features, shared components go into Razor libraries.
- Complexity is added when needed, not in advance.

## Minimal example

```csharp
public interface IOrderSource
{
    Task<IReadOnlyList<Order>> GetAsync(CancellationToken cancellationToken = default);
}
```

The server implements it with a database, a WebAssembly client with an API.

## When to use it, and when not

- ✅ A data access contract if the application works in several modes.
- ✅ A view model for screens with non-trivial logic.
- ❌ A store with actions for a two-field form.
- ❌ Layers that only pass calls through.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | separation of concerns and structure |
| [2. Advanced](advanced.en.md) | view model, state store |
| [3. Expert](expert.en.md) | modularity, modes, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components, classes and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 20 level 6` |

## Related materials

- Prerequisites: [09 · DI and state](../09-dependency-injection-and-state/overview.en.md), [14 · Testing](../14-testing-bunit/overview.en.md)
- [C#: architecture](../../../csharp/modules/21-architecture/overview.en.md)
- [Project: a task board](../../projects/task-board/overview.en.md)
