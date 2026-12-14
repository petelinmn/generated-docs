---
title: "MudBlazor: a component library"
lang: en
track: blazor
kind: library
doc: overview
slug: mudblazor
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, mudblazor, material-design, component-library, forms, data-grid]
versions: ".NET 11, MudBlazor 9.15.0"
status: draft
updated: 2026-12-14
---

# MudBlazor: a component library

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

MudBlazor is a third-party component library in the Material Design style: inputs, buttons, tables, dialogs, notifications, themes. The components are written mostly in C#, and you do not need JavaScript of your own.

## Key ideas

- Setup: `AddMudServices()`, the stylesheet, the script and the providers.
- Providers must be interactive and present once each.
- Forms use `MudForm` (or an ordinary `EditForm`).
- Tables are `MudDataGrid` and `MudTable`.
- Dialogs and snackbars are called from code through services.
- The look is set by `MudTheme`.

## Minimal example

```razor
<MudTextField @bind-Value="name" Label="Name" />
<MudButton Variant="Variant.Filled" Color="Color.Primary" OnClick="Save">Save</MudButton>
```

`name` and `Save` are your field and method.

## When to use it, and when not

- ✅ Admin panels and internal applications that need a ready consistent look.
- ✅ A team without a designer and without a wish to write CSS and JavaScript.
- ❌ A unique design of your own, far from Material.
- ❌ Static SSR pages without interactivity: most components need it.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | installation, providers, inputs |
| [2. Advanced](advanced.en.md) | forms, tables, dialogs |
| [3. Expert](expert.en.md) | themes, modes, tests, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor mudblazor level 6` |

## Related materials

- [QuickGrid](../quickgrid/overview.en.md)
- [07 · Forms](../../modules/07-forms-and-validation/overview.en.md)
- [08 · Render modes](../../modules/08-render-modes/overview.en.md)
