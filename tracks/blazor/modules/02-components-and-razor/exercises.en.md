---
title: "Exercises: components and Razor"
lang: en
track: blazor
kind: module
doc: exercises
slug: 02-components-and-razor
part: 1
tags: [blazor, razor-components, razor-syntax, component-parameters, render-fragment, css-isolation]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Exercises: components and Razor

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers, they are also in [code/solutions/](code/Solutions/) with tests in [code/tests/](code/Tests/).

## 1. 🟢 A user card

**Task:** a component with a required `Name`, an optional `Email` and an `Online` flag. Show the `mailto:` link only when the e-mail is set.

**Expected result:** the class `user online` or `user offline`; no link without an e-mail.

<details><summary>Hint</summary>

`class="user @(…)"` and `@if`.

</details>

<details><summary>Solution</summary>

```razor
<article class="user @(Online ? "online" : "offline")">
    <h3>@Name</h3>
    @if (!string.IsNullOrWhiteSpace(Email))
    {
        <a href="mailto:@Email">@Email</a>
    }
</article>

@code {
    [Parameter, EditorRequired] public string Name { get; set; } = "";
    [Parameter] public string? Email { get; set; }
    [Parameter] public bool Online { get; set; }
}
```

File: [`S01_UserCard.razor`](code/Solutions/S01_UserCard.razor).

</details>

## 2. 🟡 A panel

**Task:** a panel with a title and nested markup. Render nothing if there is no content. Pass extra attributes to the `section` element.

**Expected result:**

```html
<section id="p1"><h2>T</h2><p>body</p></section>
```

<details><summary>Hint</summary>

`ChildContent is not null` and `CaptureUnmatchedValues`.

</details>

<details><summary>Solution</summary>

```razor
@if (ChildContent is not null)
{
    <section @attributes="Extra">
        <h2>@Title</h2>
        @ChildContent
    </section>
}

@code {
    [Parameter] public string Title { get; set; } = "";
    [Parameter] public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? Extra { get; set; }
}
```

File: [`S02_Panel.razor`](code/Solutions/S02_Panel.razor).

</details>

## 3. 🔴 Search highlighting without MarkupString

**Task:** output `Text`, wrapping all occurrences of `Term` (ignoring case) in `<mark>`. User text must stay encoded.

**Expected result:** for `a <b> c` and `<b>`:

```html
a <mark>&lt;b&gt;</mark> c
```

<details><summary>Hint</summary>

Cut the string into parts with a match flag and output each with `@`.

</details>

<details><summary>Solution</summary>

```razor
@foreach (var (part, match) in Split())
{
    if (match)
    {
        <mark>@part</mark>
    }
    else
    {
        @part
    }
}

@code {
    [Parameter] public string Text { get; set; } = "";
    [Parameter] public string Term { get; set; } = "";

    private IEnumerable<(string Part, bool Match)> Split()
    {
        var start = 0;
        while (Term.Length > 0)
        {
            var at = Text.IndexOf(Term, start, StringComparison.OrdinalIgnoreCase);
            if (at < 0) break;
            if (at > start) yield return (Text[start..at], false);
            yield return (Text.Substring(at, Term.Length), true);
            start = at + Term.Length;
        }
        if (start < Text.Length) yield return (Text[start..], false);
    }
}
```

Gluing a string with tags and returning it through `MarkupString` would be XSS. File: [`S03_Highlight.razor`](code/Solutions/S03_Highlight.razor).

</details>

## 4. 🟡 A star rating

**Task:** a component with `Initial` and `Max` parameters; clicking a star changes the rating.

**Expected result:** `★★☆☆☆` for `Initial=2`, `★★★★☆` after clicking the fourth.

<details><summary>Hint</summary>

Own state in a field, a copy of the loop variable.

</details>

<details><summary>Solution</summary>

```razor
<div class="rating">
    @for (var i = 1; i <= Max; i++)
    {
        var star = i;
        <button @onclick="() => value = star">@(star <= value ? "★" : "☆")</button>
    }
</div>

@code {
    [Parameter] public int Initial { get; set; }
    [Parameter] public int Max { get; set; } = 5;

    private int value;

    protected override void OnInitialized() => value = Initial;
}
```

File: [`S04_Rating.razor`](code/Solutions/S04_Rating.razor).

</details>
