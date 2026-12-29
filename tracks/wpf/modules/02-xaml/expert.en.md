---
title: "XAML: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 02-xaml
part: 1
tags: [wpf, xaml, markup-extension, type-converter, attached-property]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# XAML: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How markup gets into the application

```mermaid
flowchart LR
    X["MainWindow.xaml"] -->|markup compiler| B["MainWindow.baml"]
    X -->|markup compiler| G["MainWindow.g.cs"]
    B --> A["assembly resources"]
    G --> A
    A -->|InitializeComponent| O["object tree"]
```

The markup compiler creates two files in `obj/`. `MainWindow.g.cs` declares a `partial` part of the class: fields for `x:Name`, the `InitializeComponent` method and `Connect`, which assigns fields and attaches handlers by number. `MainWindow.baml` is the binary form of the markup: no XML parsing at start. Attribute values are still converted by converters at load time, which is why `Width="wide"` passes the build.

## XAML language reference

| Construct | Purpose |
|---|---|
| `x:Class` | code-behind class of the root element |
| `x:Name` | object name and class field |
| `x:Key` | dictionary key |
| `x:Shared` | `False` — a new instance per access |
| `x:Type` | a `Type` object |
| `x:Static` | static field, property, constant, enum value |
| `x:Null` | `null` |
| `x:Array` | an array of a given type |
| `x:TypeArguments` | type arguments of a generic root type |
| `x:FieldModifier` | accessibility of the generated field (`internal` by default) |
| `x:Code` | C# inside markup; better avoided |
| `xml:space="preserve"` | keep whitespace in text |
| `mc:Ignorable` | namespaces the loader skips (designer data `d:`) |

Value syntax: `{Ext Positional, Name=Value}`; quotes inside an extension are single; `{}` escapes a string starting with a brace; nested extensions are allowed: `{Binding Converter={StaticResource C}}`.

Collections: if a property is a collection, nested elements are added to it; if a dictionary, each needs an `x:Key` (or an implicit key such as a style's `TargetType`).

Requirements for a type used in markup: public, non-abstract, with a public parameterless constructor; properties need a public setter (except collections).

## Pitfalls

1. **An event during loading.** `Minimum`, `IsChecked`, `Text` may call a handler before later elements exist ([details](advanced.en.md#events-during-markup-loading)).

2. **A forward resource reference** with `StaticResource` is a run-time exception.

3. **A shared instance.** A control declared as a resource and used twice cannot have two parents; use `x:Shared="False"` or a template.

4. **Culture in markup.** Attribute values are parsed with invariant rules (dot as the decimal separator), while a binding's `StringFormat` uses the element's `Language`, `en-US` by default.

5. **`Initialized` has already happened** when you subscribe after `InitializeComponent`; override `OnInitialized` or subscribe in markup.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| markup extension | short markup, reusable logic | hidden behaviour, weaker designer support |
| type converter | the type is set from a string everywhere | string errors appear only at run time |
| markup from a string | UI changes without a build | no checks, risk of code execution |

## Code review

A change from a PR: a discount slider with a caption. The markup under review:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="400" Height="300">
    <StackPanel>
        <Slider x:Name="DiscountSlider" Minimum="5" Maximum="50" ValueChanged="OnDiscountChanged" />
        <TextBlock x:Name="DiscountText" Foreground="#FF4682B4" />
        <TextBlock x:Name="HintText" Foreground="#FF4682B4" Text="Discount in percent" />
    </StackPanel>
</Window>
```

```csharp
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Console.WriteLine("Window loaded");
    }

    private void OnDiscountChanged(object sender, RoutedPropertyChangedEventArgs<double> e) =>
        DiscountText.Text = $"{e.NewValue:F0}%";
}
```

| Where | Severity | Comment |
|---|---|---|
| `ValueChanged` + `Minimum="5"` | blocker | the handler runs during loading, `DiscountText` is still `null`: the window does not open |
| `Foreground="#FF4682B4"` ×2 | low | the color is duplicated; move it to a resource |
| handler | low | formatting depends on the Windows culture |

The fixed code (the caption is declared above the slider, the initial value is set explicitly):

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="400" Height="300">
    <Window.Resources>
        <SolidColorBrush x:Key="AccentBrush" Color="SteelBlue" />
    </Window.Resources>
    <StackPanel>
        <TextBlock x:Name="DiscountText" Foreground="{StaticResource AccentBrush}" />
        <TextBlock Foreground="{StaticResource AccentBrush}" Text="Discount in percent" />
        <Slider x:Name="DiscountSlider" Minimum="5" Maximum="50" ValueChanged="OnDiscountChanged" />
    </StackPanel>
</Window>
```

```csharp
using System.Globalization;
using System.Windows;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowDiscount(DiscountSlider.Value);
        Console.WriteLine($"Window loaded, discount = {DiscountText.Text}");
    }

    private void OnDiscountChanged(object sender, RoutedPropertyChangedEventArgs<double> e) =>
        ShowDiscount(e.NewValue);

    private void ShowDiscount(double percent) =>
        DiscountText.Text = string.Format(CultureInfo.InvariantCulture, "{0:F0}%", percent);
}
```

```text
Window loaded, discount = 5%
```

## Code review checklist

- Handlers that fire during loading do not touch elements not yet created.
- Repeated colors, margins and strings are moved to resources.
- `x:Name` only where needed.
- `DynamicResource` is used deliberately.
- No XAML is loaded from untrusted sources.
- The changed window was opened at least once: the build does not check values.

## Interview questions

**1. What is XAML?**

<details><summary>Answer</summary>

An XML notation for creating and configuring .NET objects.

</details>

**2. What is BAML?**

<details><summary>Answer</summary>

The binary form of XAML embedded in the assembly and read by `InitializeComponent`.

</details>

**3. How does `x:Name` differ from `Name`?**

<details><summary>Answer</summary>

`Name` is a property of `FrameworkElement`; `x:Name` is a language directive and works for objects without that property. Both register the name and create a field.

</details>

**4. StaticResource vs DynamicResource?**

<details><summary>Answer</summary>

A one-time lookup at load versus a tracked reference by key; the latter costs more but sees changes and forward references.

</details>

**5. What is an attached property?**

<details><summary>Answer</summary>

A property declared by one type and set on another object, implemented with `GetX` and `SetX` methods.

</details>

**6. Trick: does the build check attribute values?**

<details><summary>Answer</summary>

Not all: an unknown property is a build error, but `Width="wide"` is a run-time exception.

</details>

**7. How do you write your own markup extension?**

<details><summary>Answer</summary>

Derive from `MarkupExtension` and override `ProvideValue`.

</details>

**8. Logical and visual tree?**

<details><summary>Answer</summary>

The first mirrors markup and content; the second includes elements from templates and is used for rendering and hit testing.

</details>

**9. Can you do without XAML?**

<details><summary>Answer</summary>

Yes, everything can be created in code; writing templates in code is much harder.

</details>

**10. Trick: why does a `TextBlock` with line breaks show one line?**

<details><summary>Answer</summary>

Whitespace in XAML collapses into one space; use `xml:space="preserve"` or `<LineBreak/>`.

</details>

## Cheat sheet

```text
element = object, attribute = property/event, nested = content
{StaticResource K} {DynamicResource K} {x:Static ns:Type.Member} {x:Null} {Binding Path}
build error: unknown property / run-time error: bad value, forward StaticResource
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)
- [03 · Layout: expert](../03-layout/expert.en.md)

## Sources

- [x: Language Namespace features](https://learn.microsoft.com/en-us/dotnet/desktop/xaml-services/namespace-language-features)
- [XAML security considerations](https://learn.microsoft.com/en-us/dotnet/desktop/xaml-services/security-considerations)
- [XAML and custom classes for WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/xaml-and-custom-classes-for-wpf)
