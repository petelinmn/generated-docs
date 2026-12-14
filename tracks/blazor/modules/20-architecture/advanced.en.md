---
title: "Blazor: architecture — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 20-architecture
part: 3
tags: [blazor, architecture, mvvm, state-management, modularity, clean-architecture]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: architecture — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## A view model

A view model keeps the state of a screen and its calculations in a plain class:

**Code:** [`Ex02_OrdersViewModel.cs`](code/Examples/Ex02_OrdersViewModel.cs), [`Ex02_OrdersScreen.razor`](code/Examples/Ex02_OrdersScreen.razor)

```csharp
namespace Examples;

public sealed class Ex02_OrdersViewModel(IOrderSource source)
{
    private IReadOnlyList<Order> all = [];

    public decimal Minimum { get; set; }
    public IEnumerable<Order> Visible => all.Where(o => o.Total >= Minimum);
    public decimal VisibleTotal => Visible.Sum(o => o.Total);

    public async Task LoadAsync(CancellationToken cancellationToken = default) =>
        all = await source.GetAsync(cancellationToken);
}
```

```razor
@inject Ex02_OrdersViewModel Model

<input id="minimum" type="number" @bind="Model.Minimum" />
<p id="total">Total: @Model.VisibleTotal</p>
<ul>
    @foreach (var order in Model.Visible)
    {
        <li @key="order.Id">@order.Customer</li>
    }
</ul>

@code {
    protected override Task OnInitializedAsync() => Model.LoadAsync();
}
```

It is checked by an ordinary unit test without a renderer. Register it as transient: a scoped instance would live as long as the circuit and show old filters.

## One-way flow

When one state is changed from many places, it helps to reduce the changes to actions:

**Code:** [`Ex03_Store.cs`](code/Examples/Ex03_Store.cs), [`Ex03_Cart.razor`](code/Examples/Ex03_Cart.razor)

```csharp
namespace Examples;

public sealed record CartState(IReadOnlyList<string> Items)
{
    public static readonly CartState Empty = new([]);
}

public abstract record CartAction;
public sealed record Add(string Item) : CartAction;
public sealed record Clear : CartAction;

public sealed class CartStore
{
    public CartState State { get; private set; } = CartState.Empty;
    public event Action? Changed;

    public void Dispatch(CartAction action)
    {
        var next = Reduce(State, action);
        if (!ReferenceEquals(next, State))
        {
            State = next;
            Changed?.Invoke();
        }
    }

    // A pure function: the same state and action always give the same result.
    public static CartState Reduce(CartState state, CartAction action) => action switch
    {
        Add add => new([.. state.Items, add.Item]),
        Clear when state.Items.Count > 0 => CartState.Empty,
        _ => state
    };
}
```

```razor
@implements IDisposable
@inject CartStore Store

<button id="add" @onclick='() => Store.Dispatch(new Add("tea"))'>add tea</button>
<button id="clear" @onclick="() => Store.Dispatch(new Clear())">clear</button>
<p id="count">items: @Store.State.Items.Count</p>

@code {
    protected override void OnInitialized() => Store.Changed += StateHasChanged;

    public void Dispose() => Store.Changed -= StateHasChanged;
}
```

- the state is immutable, so a change is seen by a new reference;
- `Reduce` is a pure function, easy to check;
- a component subscribes to `Changed` and unsubscribes in `Dispose`.

Here `Changed` is raised on the thread of whoever sent the action. If an action comes from a background task, the subscriber must switch with `InvokeAsync`.

## What to choose

| Approach | When |
|---|---|
| Component fields | the state of one screen |
| A state container with an event | several components, few operations |
| Actions and a reducer | many sources of change, history needed |
| A ready library (Fluxor and others) | a big project with team conventions |

## Best practices

- Point dependencies inwards: the UI knows about services, services do not know about the UI.
- Check permissions in the service ([security](../18-security/advanced.en.md)).
- For a `DbContext` on the server use a factory.

## Common mistakes

- A view model that references a component.
- Mutable state in a store: components do not notice changes.
- Static fields for user state.

## Related materials

- [Expert](expert.en.md)
- [State](../09-dependency-injection-and-state/advanced.en.md)

## Sources

- [State management](https://learn.microsoft.com/aspnet/core/blazor/state-management/?view=aspnetcore-11.0)
- [Dependency injection](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-11.0)
