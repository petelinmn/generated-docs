---
title: "MudBlazor — expert"
lang: en
track: blazor
kind: library
doc: expert
slug: mudblazor
part: 2
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# MudBlazor — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

Popup elements (lists, tooltips, menus) are drawn not by the component itself but by `MudPopoverProvider` at the root: this way a parent container does not clip them. Dialogs and snackbars are likewise output by their providers, and services tell them what to show.

## Theme

`MudTheme` sets the palettes for light and dark modes, typography and sizes. The colour of the top bar is a separate setting, `AppbarBackground`: changing only `Primary` does not repaint the bar.

## Testing

In bUnit register the services, switch JavaScript to loose mode and render the provider:

```csharp
JSInterop.Mode = JSRuntimeMode.Loose;
Services.AddMudServices();
var popover = Render<MudPopoverProvider>();
```

## Reference table

| Group | Components and services |
|---|---|
| Inputs | `MudTextField`, `MudNumericField`, `MudSelect`, `MudAutocomplete`, `MudDatePicker`, `MudCheckBox`, `MudSwitch` |
| Forms | `MudForm`, `For`, `Validation` |
| Data | `MudDataGrid`, `MudTable`, `MudList`, `MudTreeView` |
| Layout | `MudLayout`, `MudAppBar`, `MudDrawer`, `MudGrid`, `MudStack` |
| Feedback | `IDialogService`, `ISnackbar`, `MudAlert`, `MudProgressCircular` |
| Providers | `MudThemeProvider`, `MudPopoverProvider`, `MudDialogProvider`, `MudSnackbarProvider` |

## Gotchas

### Gotcha: two `MudPopoverProvider`s

A second provider leads to the exception `There is already a subscriber to the content with the given section ID`. Keep one in the layout.

### Gotcha: `MudNumericField` has buttons of its own

The spinner arrows are also buttons with the `mud-button-root` class. A test taking "the first button" presses the wrong one.

### Gotcha: a static page

The markup is drawn, but dropdowns, dialogs and binding do not work without interactivity.

### Gotcha: the type of generic components

`MudCheckBox`, `MudList` and others are generic; when the type cannot be inferred, specify `T="bool"` or `T="string"`.

## Trade-offs and alternatives

- **MudBlazor or QuickGrid with your own CSS.** The library gives a look faster but adds a dependency and weight.
- **Other libraries:** Radzen, Fluent UI Blazor, commercial suites.
- **A CSS framework without components** is more flexible, but you write the behaviour yourself.

## Interview questions

**1. What has to be connected for MudBlazor?**

<details><summary>Answer</summary>

Services, CSS, the script and the providers.

</details>

**2. Why does a dialog not open?**

<details><summary>Answer</summary>

There is no `MudDialogProvider` or it is not interactive.

</details>

**3. How does a dialog return a result?**

<details><summary>Answer</summary>

`Dialog.Close(DialogResult.Ok(…))`, and the caller awaits `dialog.Result`.

</details>

**4. Why `For` on a field?**

<details><summary>Answer</summary>

To find the model property and its validation attributes.

</details>

**5. What does `Immediate` do?**

<details><summary>Answer</summary>

Updates the value on every input.

</details>

**6. How do you load a table from a server?**

<details><summary>Answer</summary>

Through `ServerData`.

</details>

**7. Why is there one popover provider?**

<details><summary>Answer</summary>

It fills a shared section; a second subscriber is forbidden.

</details>

**8. How do you change the primary colour?**

<details><summary>Answer</summary>

With the palette of a `MudTheme` passed to `MudThemeProvider`.

</details>

**9. What does a bUnit test need?**

<details><summary>Answer</summary>

`AddMudServices`, loose JSInterop and the provider.

</details>

**10. What is the risk of a third-party library?**

<details><summary>Answer</summary>

Breaking changes between major versions and dependence on its maintenance.

</details>

## Related materials

- [Testing with bUnit](../../modules/14-testing-bunit/expert.en.md)
- [Roadmap](../../overview.en.md)

## Sources

- [MudBlazor: theming](https://mudblazor.com/customization/overview)
- [MudBlazor on GitHub](https://github.com/MudBlazor/MudBlazor)
