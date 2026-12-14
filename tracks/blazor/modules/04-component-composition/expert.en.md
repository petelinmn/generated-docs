---
title: "Blazor: component composition — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 04-component-composition
part: 1
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: component composition — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

`CascadingValue` is an ordinary component that registers as a supplier. When created, a descendant searches up the tree for the nearest supplier of a matching type (and name) and, if it is not fixed, subscribes to it. `RenderFragment<T>` is a `Func<T, RenderFragment>`: the call `@Row(item)` returns a delegate that appends nodes to a `RenderTreeBuilder`.

## Root-level cascading values

A value can be declared in DI instead of markup, then the whole application sees it. To announce changes, register a `CascadingValueSource<T>`.

**Code:** [`TickState.cs`](code/Examples/TickState.cs), [`Ex07_Clock.razor`](code/Examples/Ex07_Clock.razor)

```csharp
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed class TickState
{
    public int Ticks { get; set; }
}

public sealed class Ticker
{
    public Ticker() => Source = new CascadingValueSource<TickState>(State, isFixed: false);

    public TickState State { get; } = new();

    public CascadingValueSource<TickState> Source { get; }

    public Task TickAsync()
    {
        State.Ticks++;
        // Without this call subscribers keep showing the old number.
        return Source.NotifyChangedAsync();
    }
}

public static class TickRegistration
{
    public static IServiceCollection AddTicker(this IServiceCollection services) =>
        services
            .AddScoped<Ticker>()
            .AddCascadingValue(sp => sp.GetRequiredService<Ticker>().Source);
}
```

```razor
<span id="clock">@State?.Ticks</span>

@code {
    [CascadingParameter] public TickState? State { get; set; }
}
```

```csharp
builder.Services.AddTicker();
```

A change of `State.Ticks` does not reach the screen by itself: the consumer sees it at the next render caused by something else, or after `NotifyChangedAsync`.

## Reference

| Tool | Purpose | Notes |
|---|---|---|
| `RenderFragment`, `RenderFragment<T>` | templates | the argument name is `Context` |
| `@typeparam T` | a type parameter | allows `where T : …` |
| `CascadingValue Value Name IsFixed` | a value for a subtree | the nearest supplier wins |
| `[CascadingParameter(Name = "…")]` | receive a value | the property may have any visibility |
| `AddCascadingValue` | a root value from DI | `CascadingValueSource<T>` for notifications |
| `@ref` | a reference to a component or element | only after rendering |
| `DynamicComponent Type Parameters` | a component by type | `Instance` is the created component |
| `SectionOutlet`, `SectionContent` | layout regions | by `SectionName` or `SectionId` |

## Gotchas

### Gotcha: a cascade does not cross a render mode boundary

If a static layout provides a `CascadingValue`, an interactive component inside the page does not receive it: parameters are serialized across the boundary, cascading values are not. For shared values use `AddCascadingValue` or a DI service.

### Gotcha: a fixed cascade is not updated

See the table in [advanced](advanced.en.md): with `IsFixed="true"` a change of an object's property stays invisible.

### Gotcha: `@ref` on list items

References collected in a collection inside a loop go stale when items are removed. Store them by the record key and remove them together with the record.

### Gotcha: a forgotten `StateHasChanged` in a public method

Without it `toast.Show("…")` changes the field, but nothing appears until the component re-renders for another reason.

## Trade-offs and alternatives

- **A cascade or a service.** A DI service is more explicit and tested separately; a cascade is convenient when the value depends on the place in the tree.
- **`@ref` or parameters.** Parameters are declarative and survive re-renders; `@ref` is for actions (show, focus, ask).
- **`DynamicComponent` or a `switch` in markup.** A `switch` is checked by the compiler; the dynamic variant is for extensible sets.

## Interview questions

**1. How does `RenderFragment<T>` differ from `RenderFragment`?**

<details><summary>Answer</summary>

It is a function from `T` to a fragment: the template receives data from the component.

</details>

**2. How is a `[CascadingParameter]` matched?**

<details><summary>Answer</summary>

By type and, if set, by name; the nearest supplier up the tree is taken.

</details>

**3. What does `IsFixed` give?**

<details><summary>Answer</summary>

No subscription to changes: less work, but consumers are not updated because of the supplier.

</details>

**4. When is an `@ref` reference available?**

<details><summary>Answer</summary>

After the first render, in `OnAfterRender` and event handlers.

</details>

**5. How do you pass data across a render mode boundary?**

<details><summary>Answer</summary>

With serializable parameters or services; cascading values and delegates do not pass.

</details>

**6. How do you update subscribers of a root-level cascading value?**

<details><summary>Answer</summary>

Call `NotifyChangedAsync` on the `CascadingValueSource<T>`.

</details>

**7. How do you make a generic component?**

<details><summary>Answer</summary>

`@typeparam TItem`; the type is inferred from parameters or set with `TItem="…"`.

</details>

**8. Why does a container cascade `this`?**

<details><summary>Answer</summary>

So that children can register and read the shared state of the container.

</details>

**9. What do sections do?**

<details><summary>Answer</summary>

They let a page fill a region declared in a layout or another component.

</details>

**10. What is dangerous about `DynamicComponent` with a type from the request?**

<details><summary>Answer</summary>

The user could render any component of the assembly, including ones not meant for them. An allow list is needed.

</details>

## Related materials

- Next: [05 · Lifecycle](../05-lifecycle/expert.en.md)
- [C#: DI](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [Cascading values and parameters](https://learn.microsoft.com/aspnet/core/blazor/components/cascading-values-and-parameters?view=aspnetcore-11.0)
- [Render modes: cascading parameters](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
