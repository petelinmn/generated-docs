---
title: "Blazor: components and Razor — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: components and Razor — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/) · [6. Tests](code/Tests/)

## Under the hood

The Razor compiler generates a class: its name comes from the file name, its namespace from the project's root namespace and folder (or from `@namespace`). The markup becomes `RenderTreeBuilder` calls inside `BuildRenderTree`.

When parameters are passed, the framework calls `SetParametersAsync`: values are assigned to properties by name, then `OnInitialized` (the first time only) and `OnParametersSet` run.

```mermaid
flowchart LR
    P["parent renders"] --> Q{"parameters may have changed?"}
    Q -->|"no: only constant primitives"| S["child is not touched"]
    Q -->|yes| A["SetParametersAsync: assign ALL passed parameters"]
    A --> B["OnParametersSet"] --> R["child renders"]
```

## Reference

### Component directives

| Directive | Purpose |
|---|---|
| `@page "/path"` | make the component a page with a route |
| `@rendermode` | the render mode |
| `@using`, `@namespace` | namespaces |
| `@inherits` | the base class |
| `@implements` | an interface, for example `IDisposable` |
| `@inject Type Name` | a service from DI |
| `@attribute [..]` | a class attribute, for example `[Authorize]` |
| `@layout` | the page layout |
| `@typeparam T` | a generic component |
| `@code` | class members |

### Directive attributes

| Attribute | Purpose |
|---|---|
| `@key` | identity of an element when trees are compared |
| `@ref` | a reference to a component or element |
| `@attributes` | a dictionary of attributes |
| `@on{event}` | an event handler |
| `@on{event}:preventDefault`, `:stopPropagation` | control the DOM event |
| `@bind`, `@bind:event`, `@bind:after`, `@bind:get`, `@bind:set` | data binding |

### Property attributes

| Attribute | Purpose |
|---|---|
| `[Parameter]` | input from the parent; the property is `public` |
| `[EditorRequired]` | the `RZ2012` warning if not passed |
| `[Parameter(CaptureUnmatchedValues = true)]` | a dictionary of the other attributes; one per component |
| `[CascadingParameter]` | a value from an ancestor (module 04) |
| `[Inject]` | a service from DI |

`_Imports.razor` applies directives to every `.razor` file in its folder and below.

## Gotchas

### Gotcha: the parent re-rendered and the parameter was "not reset"

**Code:** [`Ex06_Parent.razor`](code/Examples/Ex06_Parent.razor)

```razor
<Ex06_ParameterCopy Start="10" />
<Ex06_ParameterCopyWithNote Start="10" Note="@renders.ToString()" />
```

The button that changes `Start` was clicked in both children, then the parent was re-rendered:

```text
broken: 11
noted 1: 10
```

The first child receives only a constant primitive — Blazor sees that it could not have changed and does not assign parameters, so the change survives. The second one has a changing `Note`, and **all** parameters are assigned, including `Start=10`. The bug comes and goes depending on unrelated parameters.

### Gotcha: a closure over a `for` loop variable

```razor
@for (var i = 1; i <= Max; i++)
{
    var star = i;
    <button @onclick="() => value = star">…</button>
}
```

Without the `star` copy all lambdas see the final `i` (`Max + 1`). In `foreach` every iteration has its own variable, no copy is needed.

### Gotcha: a typo in a parameter name compiles

`<Ex02_Alert Titel="x" Title="t" />` gives no warning, and on rendering:

```text
InvalidOperationException: Object of type 'Examples.Ex02_Alert' does not have a property matching the name 'Titel'.
```

### Gotcha: the order of `@attributes` decides who wins

`<input @attributes="Extra" type="text">` does not let the caller change `type`, while `<input type="text" @attributes="Extra">` does.

## Trade-offs and alternatives

- **A component or a `RenderFragment` method.** For markup repeated inside one file a fragment in `@code` is enough; a separate component is needed for state, parameters or reuse.
- **`.razor.cs` or `@code`.** Code-behind is convenient for review and analyzers; `@code` keeps everything together.
- **CSS isolation or global styles.** Isolation keeps styles from leaking, but theming is easier with CSS variables.
- **Hand-written `BuildRenderTree`.** Possible for dynamic markup, but sequence numbers must be constants in code, not a counter.

## Interview questions

**1. How does `.razor` differ from `.cshtml`?**

<details><summary>Answer</summary>

`.razor` is a Blazor component with state and re-rendering; `.cshtml` is an MVC view or a Razor Page that runs once per request.

</details>

**2. What is a `RenderFragment`?**

<details><summary>Answer</summary>

A delegate that writes a piece of markup into a `RenderTreeBuilder`. Nested markup and templates are passed this way.

</details>

**3. Why must a parameter be `public`?**

<details><summary>Answer</summary>

It is part of the component's public API: the framework and the calling markup assign it from outside. An analyzer reports a non-public parameter.

</details>

**4. When does Blazor assign a child's parameters again?**

<details><summary>Answer</summary>

When the parent re-renders and at least one parameter may have changed: reference types, delegates and fragments are always considered so, primitives are compared by value.

</details>

**5. What does `@key` do?**

<details><summary>Answer</summary>

It sets the identity of an element or component among siblings: state and DOM nodes follow the key, not the position.

</details>

**6. How do you pass arbitrary HTML attributes to a component?**

<details><summary>Answer</summary>

A dictionary parameter with `CaptureUnmatchedValues = true` and `@attributes` on an element.

</details>

**7. How does CSS isolation work?**

<details><summary>Answer</summary>

The build adds a unique attribute to the elements of the component and appends it to the selectors; the styles are bundled into one `Project.styles.css`.

</details>

**8. Is Blazor protected from XSS?**

<details><summary>Answer</summary>

Values written with `@` are encoded. The protection is switched off by `MarkupString` and unsafe JavaScript through interop; links built from user data must be checked too.

</details>

**9. Can you change a parameter inside a component?**

<details><summary>Answer</summary>

Syntactically yes, but the parent may overwrite the value at any time. Copy it to a field and report changes with an `EventCallback`.

</details>

**10. How do you make a generic component?**

<details><summary>Answer</summary>

`@typeparam TItem` and parameters of that type; the type is usually inferred from the passed values.

</details>

## Cheat sheet

| Task | Code |
|---|---|
| Parameter | `[Parameter] public string X { get; set; }` |
| Required | `[Parameter, EditorRequired]` |
| Nested markup | `[Parameter] public RenderFragment? ChildContent` |
| Other attributes | `CaptureUnmatchedValues` and `@attributes` |
| Raw HTML | `@((MarkupString)html)` |
| Component styles | `Name.razor.css`, `::deep` |

## Related materials

- Next: [03 · Data binding and events](../03-data-binding-and-events/expert.en.md)
- [C#: delegates and closures](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)

## Sources

- [Razor components](https://learn.microsoft.com/aspnet/core/blazor/components/?view=aspnetcore-11.0)
- [Retain element, component, and model relationships with @key](https://learn.microsoft.com/aspnet/core/blazor/components/element-component-model-relationships?view=aspnetcore-11.0)
- [Blazor performance: avoid unnecessary rendering](https://learn.microsoft.com/aspnet/core/blazor/performance/rendering?view=aspnetcore-11.0)
