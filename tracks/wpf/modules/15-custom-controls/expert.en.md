---
title: "Custom controls: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 15-custom-controls
part: 3
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Custom controls: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Where the look comes from

The default style is looked up by `DefaultStyleKey` in theme dictionaries: first the file of the current Windows theme (`Themes/Aero2.NormalColor.xaml` and so on, if `ThemeInfo` allows), then `Themes/Generic.xaml`. A regular application style applies **on top**: what it does not set comes from the default style.

Resources in `Generic.xaml` are not visible to an application's ordinary `StaticResource`; `ComponentResourceKey` exists for that.

## Accessibility

Screen readers and UI tests see an application through **UI Automation**: every element has an `AutomationPeer`. A custom control overrides `OnCreateAutomationPeer` and implements patterns (for a number, `IRangeValueProvider`). By default a `UserControl` appears as `Custom` (see the output in [basics](basics.en.md)), and `AutomationProperties.Name` labels any element.

## Pitfalls


The last one in action: the control keeps `Value` in range, code sets 5 with `SetCurrentValue`, then lowers and restores `Maximum`.

`QuantityBox.cs` — [advanced](advanced.en.md).

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            foreach (var (title, box) in new[] { ("local Value=2", Quantity), ("default value", Bare) })
            {
                box.Maximum = 100;
                box.SetCurrentValue(QuantityBox.ValueProperty, 5);
                Console.Write($"{title}: {box.Value}");
                box.Maximum = 3;
                Console.Write($" -> max 3: {box.Value}");
                box.Maximum = 100;
                Console.WriteLine($" -> max 100: {box.Value}");
            }
        };
    }
}
```

```text
local Value=2: 5 -> max 3: 3 -> max 100: 2
default value: 5 -> max 3: 3 -> max 100: 0
```

After the maximum is restored the value is neither 5 nor 3 but the **base** one: from markup (2) or the default (0). A value from `SetCurrentValue` is not stored as durably as a local one. If a "desired value" must survive limit changes, keep it in a bound model.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `UserControl` | fast to write | the look is fixed |
| custom control | themeable | more code |
| attached behavior | no new type | hidden magic |

## Code review checklist

- Public properties are dependency properties with logic-free wrappers.
- The control's `DataContext` is not reassigned.
- Subscriptions in `OnApplyTemplate` are symmetric.
- The control does not crash without template parts.
- Values are set from inside with `SetCurrentValue`.
- A label and a peer exist for accessibility.

## Interview questions

**1. `UserControl` or custom control?**

<details><summary>Answer</summary>

Composition versus a replaceable look.

</details>

**2. What is `DefaultStyleKey` for?**

<details><summary>Answer</summary>

The lookup key of the default style.

</details>

**3. Where does the default style live?**

<details><summary>Answer</summary>

`Themes/Generic.xaml`.

</details>

**4. When is `OnApplyTemplate` called?**

<details><summary>Answer</summary>

Each time a template is applied.

</details>

**5. What is `TemplatePart`?**

<details><summary>Answer</summary>

A declaration of a named part for template authors and tools.

</details>

**6. Trick: the control is invisible. Why?**

<details><summary>Answer</summary>

The default style is not found: no `ThemeInfo`, `OverrideMetadata` or a wrong path.

</details>

**7. What is an `AutomationPeer`?**

<details><summary>Answer</summary>

The element's representation for UI Automation.

</details>

**8. Why not assign a property directly inside the control?**

<details><summary>Answer</summary>

A local value destroys a one-way binding.

</details>

**9. How do you add behavior without inheritance?**

<details><summary>Answer</summary>

An attached property or a behavior.

</details>

**10. Trick: does a `SetCurrentValue` value survive re-coercion?**

<details><summary>Answer</summary>

Not necessarily: the base value may come back.

</details>

## Cheat sheet

```text
DefaultStyleKeyProperty.OverrideMetadata + ThemeInfo + Themes/Generic.xaml
OnApplyTemplate: unsubscribe, GetTemplateChild, subscribe
```

## Related materials

- [18 · Testing](../18-testing/advanced.en.md)

## Sources

- [UI Automation of a WPF custom control](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/ui-automation-of-a-wpf-custom-control)
- [ComponentResourceKey](https://learn.microsoft.com/en-us/dotnet/api/system.windows.componentresourcekey)
