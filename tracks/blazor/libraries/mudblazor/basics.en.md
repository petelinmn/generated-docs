---
title: "MudBlazor — basics"
lang: en
track: blazor
kind: library
doc: basics
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# MudBlazor — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [components](../../modules/02-components-and-razor/basics.en.md), [render modes](../../modules/08-render-modes/basics.en.md).

## Why it matters

Making a field with a floating label, a dialog and a table from scratch takes long. The library gives them ready and in one style.

## Installation

```bash
dotnet add package MudBlazor
```

```csharp
builder.Services.AddMudServices();
```

In `App.razor` the stylesheet and the script are linked:

```razor
<link href="@Assets["_content/MudBlazor/MudBlazor.min.css"]" rel="stylesheet" />
<script src="@Assets["_content/MudBlazor/MudBlazor.min.js"]"></script>
```

and `HeadOutlet` and `Routes` are made interactive. Providers are placed in the layout:

**Code:** [`Ex05_Layout.razor`](code/Examples/Ex05_Layout.razor)

```razor
@inherits LayoutComponentBase

<MudThemeProvider Theme="theme" />
<MudPopoverProvider />
<MudDialogProvider />
<MudSnackbarProvider />

<MudLayout>
    <MudAppBar>
        <MudText Typo="Typo.h6">Tea shop</MudText>
    </MudAppBar>
    <MudMainContent>
        <MudContainer Class="mt-4">@Body</MudContainer>
    </MudMainContent>
</MudLayout>

@code {
    private readonly MudTheme theme = new()
    {
        // The app bar has a colour of its own, it does not follow Primary.
        PaletteLight = new PaletteLight { Primary = "#2e7d32", AppbarBackground = "#2e7d32" }
    };
}
```

## Inputs and buttons

**Code:** [`Ex01_Basic.razor`](code/Examples/Ex01_Basic.razor)

```razor
<MudPaper Class="pa-4">
    <MudTextField @bind-Value="name" Label="Name" Immediate="true" />
    <MudCheckBox T="bool" @bind-Value="loud" Label="Loud" />
    <MudButton Variant="Variant.Filled" Color="Color.Primary" OnClick="Greet">Greet</MudButton>
    <MudText Class="greeting">@greeting</MudText>
</MudPaper>

@code {
    private string name = "";
    private bool loud;
    private string greeting = "";

    private void Greet() => greeting = loud ? $"HELLO, {name.ToUpperInvariant()}!" : $"Hello, {name}";
}
```

`@bind-Value` binds the value; `Immediate="true"` updates it on every keystroke, not after leaving the field.

## Beginner mistakes

- Forgetting the providers: dialogs and dropdowns do not appear.
- Not linking the library's CSS or JavaScript.
- Leaving the layout static with per-page interactivity.

## Related materials

- [Advanced](advanced.en.md)

## Sources

- [MudBlazor: installation](https://mudblazor.com/getting-started/installation)
- [MudBlazor: usage](https://mudblazor.com/getting-started/usage)
