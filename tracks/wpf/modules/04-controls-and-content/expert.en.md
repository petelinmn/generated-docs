---
title: "Controls and content: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 04-controls-and-content
part: 1
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Controls and content: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Class hierarchy

What an element can do is defined by what it derives from.

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        foreach (Type type in new[] { typeof(Button), typeof(ListBox), typeof(TextBlock), typeof(Grid), typeof(Rectangle) })
        {
            var chain = new List<string>();
            for (Type? t = type; t is not null && t != typeof(DependencyObject); t = t.BaseType)
            {
                chain.Add(t.Name);
            }

            Console.WriteLine(string.Join(" : ", chain));
        }
    }
}
```

```text
Button : ButtonBase : ContentControl : Control : FrameworkElement : UIElement : Visual
ListBox : Selector : ItemsControl : Control : FrameworkElement : UIElement : Visual
TextBlock : FrameworkElement : UIElement : Visual
Grid : Panel : FrameworkElement : UIElement : Visual
Rectangle : Shape : FrameworkElement : UIElement : Visual
```

| Class | What it adds |
|---|---|
| `Visual` | rendering and hit testing |
| `UIElement` | input, events, layout, visibility |
| `FrameworkElement` | sizes, margins, resources, styles, `DataContext`, `Loaded` |
| `Control` | template, font, `Background`, `Padding`, tab focus |
| `ContentControl` | a single `Content` |
| `ItemsControl` / `Selector` | a collection / selection |

`TextBlock`, panels and shapes do **not** derive from `Control`: they have no `ControlTemplate`, which makes them cheaper.

## Control reference

| Group | Controls |
|---|---|
| buttons | `Button`, `RepeatButton`, `ToggleButton`, `CheckBox`, `RadioButton` |
| input | `TextBox`, `PasswordBox`, `RichTextBox`, `Slider`, `DatePicker`, `Calendar` |
| selection | `ComboBox`, `ListBox`, `ListView`, `TreeView`, `DataGrid`, `TabControl` |
| menus and bars | `Menu`, `ContextMenu`, `ToolBar`, `StatusBar`, `ToolTip`, `Popup` |
| containers | `GroupBox`, `Expander`, `ScrollViewer`, `Border`, `Viewbox` |
| display | `TextBlock`, `Label`, `Image`, `ProgressBar`, `MediaElement`, `FlowDocumentScrollViewer` |

`PasswordBox.Password` is deliberately not a dependency property: it cannot be bound the usual way, so that the password does not linger in UI objects.

## Pitfalls

1. `MaxLength` and `CharacterCasing` do not limit assignment from code.
2. `SelectionChanged` of a nested list reaches the handler of the outer one.
3. An object without a template is shown as its type name.
4. `Popup`, `ContextMenu` and `ToolTip` live in a separate visual tree, so name lookup and inherited context behave differently there.
5. One element cannot be the content of two parents: it is an exception.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `TextBlock` | lightweight | no template, no access key |
| `Label` | access key, any content | heavier |
| `DataGrid` | editing, sorting | styling is complex |
| templated `ItemsControl` | full freedom of look | no selection or scrolling |

## Code review checklist

- `IsChecked` is compared with `true`.
- Selection handlers check the event source or are replaced by bindings.
- Data validation does not rely only on input properties.
- Fields have captions and a sensible tab order.
- `DataGrid` columns are declared explicitly.
- The password is not copied into model properties without need.

## Interview questions

**1. How does `ContentControl` differ from `ItemsControl`?**

<details><summary>Answer</summary>

The first holds one object, the second a collection and creates a container per item.

</details>

**2. What happens if your own object is put into `Content`?**

<details><summary>Answer</summary>

It is shown by a data template, otherwise by `ToString()`.

</details>

**3. Trick: is `TextBlock` a control?**

<details><summary>Answer</summary>

No, it derives from `FrameworkElement`, not from `Control`.

</details>

**4. How does `SelectedItem` differ from `SelectedValue`?**

<details><summary>Answer</summary>

The whole object versus the property named by `SelectedValuePath`.

</details>

**5. Why is `IsChecked` of type `bool?`?**

<details><summary>Answer</summary>

Because of the third, indeterminate state.

</details>

**6. How is an access key defined?**

<details><summary>Answer</summary>

With an underscore before a letter in the content: `_Save`.

</details>

**7. Why can't a password be bound directly?**

<details><summary>Answer</summary>

`Password` is not a dependency property: a security decision.

</details>

**8. How does `ListBox` differ from `ListView`?**

<details><summary>Answer</summary>

`ListView` derives from `ListBox` and adds `View`, usually a `GridView` with columns.

</details>

**9. Trick: does `MaxLength` limit assigning `Text` from code?**

<details><summary>Answer</summary>

No, only user input.

</details>

**10. What are `IsDefault` and `IsCancel` for?**

<details><summary>Answer</summary>

The buttons react to Enter and Esc.

</details>

## Cheat sheet

```text
ContentControl: Content    ItemsControl: Items / ItemsSource
Selector: SelectedItem, SelectedIndex (-1), SelectedValue + SelectedValuePath
IsChecked is bool?         input limits apply to typing only
```

## Related materials

- [10 · Templates](../10-templates/expert.en.md)
- [03 · Layout](../03-layout/expert.en.md)

## Sources

- [Control library](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/control-library)
- [PasswordBox](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.passwordbox)
