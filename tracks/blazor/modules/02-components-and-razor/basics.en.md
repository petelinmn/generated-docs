---
title: "Blazor: components and Razor — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: components and Razor — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/) · [6. Tests](code/Tests/)

**Prerequisites:** [01 · The first app](../01-first-app/basics.en.md) · **Time:** ~1.5 h

## Why it matters

Without components a page is a long file where markup repeats and everything depends on everything. A component gives a name to a piece of UI, an explicit input (parameters) and a place for nested content.

## Razor syntax

**Code:** [`Ex01_ProductList.razor`](code/Examples/Ex01_ProductList.razor)

```razor
<h2>Products (@Items.Count)</h2>

@if (Items.Count == 0)
{
    <p class="empty">Nothing here yet</p>
}
else
{
    <ul>
        @foreach (var item in Items)
        {
            <li @key="item.Id" class="@(item.InStock ? "available" : null)">
                @item.Name - @item.Price.ToString("0.00", CultureInfo.InvariantCulture)
            </li>
        }
    </ul>
}

<p>Total: @(Items.Sum(i => i.Price).ToString("0.00", CultureInfo.InvariantCulture)) (@@ is an at sign)</p>
```

| Syntax | Meaning |
|---|---|
| `@name`, `@item.Name` | output a value |
| `@(a + b)` | an expression with spaces and operators goes in parentheses |
| `@if`, `@foreach`, `@switch` | control the markup |
| `@@` | a literal `@` |
| `@* … *@` | a Razor comment, not in the HTML |
| `@code { }` | members of the component class |

- An attribute whose value is `null` is not rendered at all — handy for a conditional class.
- `@key` ties a list element to its data: on reordering Blazor moves DOM nodes instead of rewriting them.
- `CultureInfo.InvariantCulture` fixes the decimal point; without it the format depends on the thread culture. It needs `@using System.Globalization` in `_Imports.razor`.

## Parameters and nested markup

**Code:** [`Ex02_Alert.razor`](code/Examples/Ex02_Alert.razor)

```razor
<div class="alert alert-@Level.ToString().ToLowerInvariant()" role="alert">
    <strong>@Title</strong>
    @ChildContent
</div>

@code {
    public enum Severity { Info, Warning, Error }

    [Parameter, EditorRequired]
    public string Title { get; set; } = "";

    [Parameter]
    public Severity Level { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
```

Usage:

```razor
<Ex02_Alert Title="Careful" Level="Ex02_Alert.Severity.Warning">
    <em>low disk space</em>
</Ex02_Alert>
```

- A parameter is a **public** property with `[Parameter]`.
- Everything between the component tags goes to `ChildContent`. The parameter name is exactly that.
- `[EditorRequired]` produces the `RZ2012` warning if the parameter is not passed. It is not a runtime check.
- Values of non-string parameters are C# expressions: `Level="Ex02_Alert.Severity.Warning"`.

## Beginner mistakes

- ❌ `[Parameter] private string Title` → ✅ the property must be `public`.
- ❌ `class="alert-@Level"` expecting lower case → ✅ an enum is printed by its name as is, convert explicitly.
- ❌ A typo in a parameter name (`Titel="x"`) → it compiles, and rendering fails with `InvalidOperationException: … does not have a property matching the name 'Titel'`. A test catches it.

## Related materials

- Next: [advanced](advanced.en.md)
- [C#: LINQ](../../../csharp/modules/07-linq/overview.en.md) — `Sum`, `Select` in markup
- The same idea in other tracks: [JSX and props in React](../../../react/modules/01-components-and-jsx/overview.en.md)

## Sources

- [Razor syntax reference](https://learn.microsoft.com/aspnet/core/mvc/views/razor?view=aspnetcore-11.0)
- [Razor components](https://learn.microsoft.com/aspnet/core/blazor/components/?view=aspnetcore-11.0)
