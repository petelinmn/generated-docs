---
title: "Exercises: MudBlazor"
lang: en
track: blazor
kind: library
doc: exercises
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# Exercises: MudBlazor

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A shopping list

**Task:** a field, an "Add" button and a list.

**Expected result:** the button is disabled for blank text; `" milk "` is added as `milk`.

<details><summary>Hint</summary>

`Disabled="string.IsNullOrWhiteSpace(text)"` and `Immediate="true"`.

</details>

<details><summary>Solution</summary>

```razor
<MudTextField @bind-Value="text" Label="Item" Immediate="true" />
<MudButton Class="add" Disabled="string.IsNullOrWhiteSpace(text)" OnClick="Add">Add</MudButton>

<MudList T="string">
    @foreach (var item in items)
    {
        <MudListItem T="string" Text="@item" />
    }
</MudList>

@code {
    private readonly List<string> items = [];
    private string text = "";

    private void Add()
    {
        items.Add(text.Trim());
        text = "";
    }
}
```

File: [`S01_ShoppingList.razor`](code/Solutions/S01_ShoppingList.razor).

</details>

## 2. 🟢 Dark mode

**Task:** a switch between the light and dark themes.

**Expected result:** after switching the caption shows `dark`.

<details><summary>Hint</summary>

`@bind-IsDarkMode` of `MudThemeProvider`.

</details>

<details><summary>Solution</summary>

```razor
<MudThemeProvider @bind-IsDarkMode="dark" />
<MudSwitch T="bool" @bind-Value="dark" Label="Dark" />
<p id="mode">@(dark ? "dark" : "light")</p>

@code {
    private bool dark;
}
```

File: [`S02_DarkMode.razor`](code/Solutions/S02_DarkMode.razor).

</details>

## 3. 🟡 Do not lose a draft

**Task:** when leaving a page with a non-empty draft, ask for confirmation with a dialog.

**Expected result:** the navigation waits for the answer in the dialog.

<details><summary>Hint</summary>

`NavigationLock` and `ShowMessageBoxAsync`.

</details>

<details><summary>Solution</summary>

```razor
@inject IDialogService Dialogs

<NavigationLock OnBeforeInternalNavigation="ConfirmAsync" />
<MudTextField @bind-Value="text" Label="Draft" Immediate="true" />

@code {
    private string text = "";

    private async Task ConfirmAsync(LocationChangingContext context)
    {
        if (text.Length == 0)
        {
            return;
        }
        var leave = await Dialogs.ShowMessageBoxAsync(
            "Unsaved changes", "Leave the page?", yesText: "Leave", cancelText: "Stay");
        if (leave != true)
        {
            context.PreventNavigation();
        }
    }
}
```

File: [`S03_Unsaved.razor`](code/Solutions/S03_Unsaved.razor).

</details>
