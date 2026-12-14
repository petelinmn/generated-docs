---
title: "Exercises: routing"
lang: en
track: blazor
kind: module
doc: exercises
slug: 06-routing-and-navigation
part: 1
tags: [blazor, routing, navigation, layouts, query-string]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: routing

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟡 Breadcrumbs

**Task:** build a chain of links from the current address.

**Expected result:** for `a/b` — `home`, `a` → `a`, `b` → `a/b`.

<details><summary>Hint</summary>

`ToBaseRelativePath` and `LocationChanged`.

</details>

<details><summary>Solution</summary>

```razor
@implements IDisposable
@inject NavigationManager Navigation

<ol>
    <li><a href="">home</a></li>
    @foreach (var (text, href) in Parts())
    {
        <li><a href="@href">@text</a></li>
    }
</ol>

@code {
    protected override void OnInitialized() => Navigation.LocationChanged += Changed;

    private IEnumerable<(string Text, string Href)> Parts()
    {
        var path = Navigation.ToBaseRelativePath(Navigation.Uri).Split('?', '#')[0];
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        for (var i = 0; i < segments.Length; i++)
        {
            yield return (Uri.UnescapeDataString(segments[i]), string.Join('/', segments[..(i + 1)]));
        }
    }

    private void Changed(object? sender, LocationChangedEventArgs e) => _ = InvokeAsync(StateHasChanged);

    public void Dispose() => Navigation.LocationChanged -= Changed;
}
```

File: [`S01_Breadcrumbs.razor`](code/Solutions/S01_Breadcrumbs.razor).

</details>

## 2. 🟢 A pager

**Task:** "prev" and "next" links that keep the other query parameters.

**Expected result:** `list?q=1&page=2` gives `list?q=1&page=3`.

<details><summary>Hint</summary>

`GetUriWithQueryParameter`.

</details>

<details><summary>Solution</summary>

```razor
@inject NavigationManager Navigation

<a href="@Link(Math.Max(1, Current - 1))">prev</a>
<span>@Current / @Total</span>
<a href="@Link(Math.Min(Total, Current + 1))">next</a>

@code {
    [Parameter] public int Current { get; set; } = 1;
    [Parameter] public int Total { get; set; } = 1;

    private string Link(int page) => Navigation.GetUriWithQueryParameter("page", page);
}
```

File: [`S02_Pager.razor`](code/Solutions/S02_Pager.razor).

</details>

## 3. 🟡 An unsaved form

**Task:** ask permission to leave when there is text in the field.

**Expected result:** on refusal the address does not change.

<details><summary>Hint</summary>

An asynchronous `OnBeforeInternalNavigation` handler.

</details>

<details><summary>Solution</summary>

```razor
<textarea @bind="text"></textarea>
<NavigationLock OnBeforeInternalNavigation="Check" ConfirmExternalNavigation="@(text.Length > 0)" />

@code {
    [Parameter, EditorRequired] public Func<Task<bool>> ConfirmLeave { get; set; } = default!;

    private string text = "";

    private async Task Check(LocationChangingContext context)
    {
        if (text.Length > 0 && !await ConfirmLeave())
        {
            context.PreventNavigation();
        }
    }
}
```

File: [`S03_UnsavedForm.razor`](code/Solutions/S03_UnsavedForm.razor).

</details>

## 4. 🟢 A tab from the address

**Task:** the selected tab is stored in `?tab=`.

**Expected result:** an unknown value gives the first tab.

<details><summary>Hint</summary>

`[SupplyParameterFromQuery]` and `replace: true`.

</details>

<details><summary>Solution</summary>

```razor
@inject NavigationManager Navigation

@foreach (var name in Names)
{
    <button aria-selected="@(name == Selected ? "true" : "false")"
            @onclick="() => Select(name)">@name</button>
}

@code {
    private static readonly string[] Names = ["info", "reviews"];

    [SupplyParameterFromQuery(Name = "tab")] public string? Tab { get; set; }

    // An unknown value in the address falls back to the first tab.
    private string Selected => Names.Contains(Tab) ? Tab! : Names[0];

    private void Select(string name) =>
        Navigation.NavigateTo(Navigation.GetUriWithQueryParameter("tab", name), replace: true);
}
```

File: [`S04_Tabs.razor`](code/Solutions/S04_Tabs.razor).

</details>
