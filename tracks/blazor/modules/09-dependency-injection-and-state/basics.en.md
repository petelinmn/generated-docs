---
title: "Blazor: DI and state — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 09-dependency-injection-and-state
part: 2
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: DI and state — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

**Prerequisites:** [05 · Lifecycle](../05-lifecycle/basics.en.md) · **Time:** ~1.5 h

## Why it matters

A cart badge in the header and an "add" button on a page are many levels of the tree apart. Passing state through parameters is awkward.

## Injection

```razor
@inject CartState Cart
```

```csharp
builder.Services.AddScoped<CartState>();
```

## Lifetimes

| Registration | Static SSR | Interactive Server | WebAssembly |
|---|---|---|---|
| `Singleton` | one per server | one per server | one per tab |
| `Scoped` | per HTTP request | per circuit (tab) | one per tab |
| `Transient` | on every resolve | on every resolve | on every resolve |

## A state container

**Code:** [`CartState.cs`](code/Examples/CartState.cs), [`Ex01_CartBadge.razor`](code/Examples/Ex01_CartBadge.razor), [`Ex01_AddButton.razor`](code/Examples/Ex01_AddButton.razor)

```csharp
namespace Examples;

public sealed class CartState
{
    private readonly List<string> items = [];

    public IReadOnlyList<string> Items => items;

    public event Action? Changed;

    public void Add(string item)
    {
        items.Add(item);
        Changed?.Invoke();
    }
}
```

```razor
@implements IDisposable
@inject CartState Cart

<span class="badge">@Cart.Items.Count</span>

@code {
    protected override void OnInitialized() => Cart.Changed += Refresh;

    // The change may come from any thread, so go through the dispatcher.
    private void Refresh() => _ = InvokeAsync(StateHasChanged);

    public void Dispose() => Cart.Changed -= Refresh;
}
```

```razor
@inject CartState Cart

<button @onclick="() => Cart.Add(Item)">add @Item</button>

@code {
    [Parameter, EditorRequired] public string Item { get; set; } = "";
}
```

The service keeps data and announces changes. A subscriber re-renders and always unsubscribes in `Dispose`.

## Beginner mistakes

- ❌ `AddSingleton<CartState>()` on the server → ✅ the cart becomes shared by all visitors: `AddScoped`.
- ❌ Subscribing without unsubscribing → ✅ `IDisposable`.
- ❌ Changing a list and expecting other components to re-render → ✅ an event.

## Related materials

- Next: [advanced](advanced.en.md)
- [C#: DI](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [Dependency injection](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-11.0)
- [State management](https://learn.microsoft.com/aspnet/core/blazor/state-management/?view=aspnetcore-11.0)
