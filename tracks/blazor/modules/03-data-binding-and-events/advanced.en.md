---
title: "Blazor: data binding and events — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: data binding and events — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/) · [6. Tests](code/Tests/)

## `@bind:get` and `@bind:set`

When a value has to be transformed on the way back, reading and writing are set separately.

**Code:** [`Ex03_BindGetSet.razor`](code/Examples/Ex03_BindGetSet.razor)

```razor
<input id="coupon" @bind:get="coupon" @bind:set="SetCoupon" @bind:event="oninput" />
```

```csharp
private void SetCoupon(string? value) =>
    coupon = new string([.. (value ?? "").Where(char.IsLetterOrDigit)]).ToUpperInvariant();
```

The input `ab-1 2` becomes `AB12`, and that value returns to the element. A hand-written pair of `value` plus `@oninput` does not keep the element in sync with the field this way.

## Binding to a component: `@bind-Value`

**Code:** [`Ex04_NumberPicker.razor`](code/Examples/Ex04_NumberPicker.razor), [`Ex04_Parent.razor`](code/Examples/Ex04_Parent.razor)

```razor
@code {
    [Parameter] public int Value { get; set; }
    [Parameter] public EventCallback<int> ValueChanged { get; set; }

    // The child does not assign Value: it asks the parent to change it.
    private Task Set(int next) => ValueChanged.InvokeAsync(next);
}
```

```razor
<Ex04_NumberPicker @bind-Value="quantity" />
<p id="total">total: @(quantity * 5)</p>
```

`@bind-Value="quantity"` is `Value="quantity"` plus a `ValueChanged` that writes to `quantity`. The event is named `<parameter name>Changed`. `@bind-Value:after`, `:get` and `:set` work too.

## Culture and format

**Code:** [`Ex05_Culture.razor`](code/Examples/Ex05_Culture.razor)

```razor
<input id="german" @bind="price" @bind:culture="German" />
<input id="number" type="number" @bind="price" />
<input id="date" type="date" @bind="date" />
<input id="text-date" @bind="date" @bind:format="dd.MM.yyyy" />
```

With the current culture `de-DE`, `price = 1.5m` and `date` of 31 December 2026:

| Field | `value` in HTML |
|---|---|
| `german` | `1,5` |
| `number` | `1.5` |
| `date` | `2026-12-31` |
| `text-date` | `31.12.2026` |

Fields with `type="number"` and `type="date"` always use the invariant culture: HTML requires it. Text fields use the current culture or `@bind:culture`.

## Rendering around `await`

**Code:** [`Ex07_Async.razor`](code/Examples/Ex07_Async.razor)

```csharp
private async Task Load()
{
    status = "step 1";          // rendered at the first incomplete await
    await FirstStep();

    status = "step 2";          // not rendered by itself
    if (NotifyBetween)
    {
        StateHasChanged();
    }
    await SecondStep();

    status = "done";            // rendered when the handler completes
}
```

Without `StateHasChanged` the user sees `step 1` while the second step runs, and then `done` at once. With it — `step 2`.

## Best practices

- Return `Task` from an asynchronous handler.
- While an operation runs, disable the button and check a flag in the handler: a second click may arrive before the re-render.
- In Interactive Server avoid `oninput` and mouse events unless needed, or throttle them.
- Format numbers and dates with an explicit culture.

## Common mistakes

- ❌ Assigning `Value` inside the child → ✅ invoke `ValueChanged`.
- ❌ `@bind` and `@oninput`/`@onchange` on one element for the same event → ✅ `@bind:after` or `@bind:set`.
- ❌ `StateHasChanged()` after every line → ✅ only between `await`s when an intermediate state must be shown.

## Comparison with other tracks

| | Blazor | React | Angular |
|---|---|---|---|
| Two-way binding | `@bind` | controlled component: `value` + `onChange` | `[(ngModel)]`, `model()` |
| Event upwards | `EventCallback` | a function in props | `output()` |

## Related materials

- [Expert](expert.en.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Data binding](https://learn.microsoft.com/aspnet/core/blazor/components/data-binding?view=aspnetcore-11.0)
- [Globalization and localization](https://learn.microsoft.com/aspnet/core/blazor/globalization-localization?view=aspnetcore-11.0)
- [Component rendering](https://learn.microsoft.com/aspnet/core/blazor/components/rendering?view=aspnetcore-11.0)
