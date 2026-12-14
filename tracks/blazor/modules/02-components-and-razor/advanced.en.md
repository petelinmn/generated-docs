---
title: "Blazor: components and Razor — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: components and Razor — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/) · [6. Tests](code/Tests/)

## Attribute splatting

A component that wraps `<input>` should not declare a parameter for every HTML attribute.

**Code:** [`Ex03_TextInput.razor`](code/Examples/Ex03_TextInput.razor)

```razor
<input class="form-control" @attributes="Extra" data-owner="Ex03" />

@code {
    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? Extra { get; set; }
}
```

Priority is set by order: an attribute **after** `@attributes` wins over the one passed from outside, an attribute **before** it is overridden. Passing `class="mine"`, `placeholder="Name"`, `data-owner="caller"` gives `class="mine"`, `placeholder="Name"`, `data-owner="Ex03"`.

## Encoding and MarkupString

**Code:** [`Ex04_Content.razor`](code/Examples/Ex04_Content.razor)

```razor
<div id="safe">@Text</div>
<div id="raw">@((MarkupString)Text)</div>
```

For `Text = "<b>hi</b>"`:

```html
<div id="safe">&lt;b&gt;hi&lt;/b&gt;</div>
<div id="raw"><b>hi</b></div>
```

`MarkupString` turns the XSS protection off. Use it only for markup that you built yourself or cleaned with a sanitizer.

## Markup and code in separate files

`Name.razor` and `Name.razor.cs` are two parts of one `partial` class.

**Code:** [`Ex05_Clock.razor`](code/Examples/Ex05_Clock.razor), [`Ex05_Clock.razor.cs`](code/Examples/Ex05_Clock.razor.cs)

```csharp
public partial class Ex05_Clock
{
    [Inject]
    private TimeProvider Time { get; set; } = default!;

    [Parameter]
    public string Label { get; set; } = "UTC";

    private string Now { get; set; } = "";

    protected override void OnInitialized() => Refresh();

    private void Refresh() =>
        Now = Time.GetUtcNow().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
}
```

`[Inject]` takes a service from the DI container (in markup the `@inject` directive does the same). `TimeProvider` is registered in the application: `builder.Services.AddSingleton(TimeProvider.System)`; a test replaces it with a fixed one.

## CSS isolation

A `Name.razor.css` file applies to its component only.

**Code:** [`Ex07_Card.razor`](code/Examples/Ex07_Card.razor), [`Ex07_Card.razor.css`](code/Examples/Ex07_Card.razor.css)

```css
.card {
    border: 1px solid #ccc;
}

.card ::deep h4 {
    color: teal;
}
```

The build produces:

```css
.card[b-yde1wxc045] {
    border: 1px solid #ccc;
}

.card[b-yde1wxc045]  h4 {
    color: teal;
}
```

And the elements of the component get the same attribute: `<div class="card" b-yde1wxc045>`. `::deep` removes the attribute from the next part of the selector, so the rule reaches the markup of child components.

## Do not change your own parameters

**Code:** [`Ex06_ParameterCopy.razor`](code/Examples/Ex06_ParameterCopy.razor)

```razor
<button @onclick="() => Start++">broken: @Start</button>
<button @onclick="() => current++">fixed: @current</button>

@code {
    [Parameter]
    public int Start { get; set; }

    private int current;

    protected override void OnInitialized() => current = Start;
}
```

When the parent re-renders and passes parameters again, the changed `Start` is overwritten. Keep your own mutable copy in a field. If the parent must see the change, tell it with an event (`EventCallback`, module 03).

## Best practices

- Parameters are input only; state lives in fields.
- `[EditorRequired]` on required parameters, and treat warnings as errors in CI.
- `@key` for lists that are reordered or have items removed in the middle.
- Put large logic into `.razor.cs`, better into an ordinary service that is tested without UI.

## Common mistakes

- ❌ `@key="index"` by position in the list → ✅ by a stable identifier: otherwise state "moves" to the neighbour on removal.
- ❌ CSS isolation without `::deep` for styles of a child component → ✅ `::deep` from an element of your own component.
- ❌ `MarkupString` from user input → ✅ ordinary `@text` output.

## Comparison with other tracks

| | Blazor | React | Angular |
|---|---|---|---|
| Component input | `[Parameter]` | props | `input()` |
| Nested markup | `ChildContent` (`RenderFragment`) | `children` | `ng-content` |
| Style isolation | `.razor.css` | CSS Modules and the like | component styles |

## Related materials

- [Expert](expert.en.md)
- [C#: partial classes and OOP](../../../csharp/modules/04-oop-basics/overview.en.md)

## Sources

- [Splat attributes and arbitrary parameters](https://learn.microsoft.com/aspnet/core/blazor/components/splat-attributes-and-arbitrary-parameters?view=aspnetcore-11.0)
- [CSS isolation](https://learn.microsoft.com/aspnet/core/blazor/components/css-isolation?view=aspnetcore-11.0)
- [Avoid overwriting parameters](https://learn.microsoft.com/aspnet/core/blazor/components/overwriting-parameters?view=aspnetcore-11.0)
