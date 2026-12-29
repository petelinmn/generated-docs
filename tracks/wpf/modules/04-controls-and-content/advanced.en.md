---
title: "Controls and content: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 04-controls-and-content
part: 1
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Controls and content: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The bubbling SelectionChanged

Events in WPF travel up the tree from the source to the root ([module 08](../08-routed-events-and-input/basics.en.md)). Both `ComboBox` and `TabControl` have `SelectionChanged`, so the tab handler also receives events of a list inside a tab.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <TabControl x:Name="Tabs" SelectionChanged="OnTabChanged">
        <TabItem Header="Order">
            <ComboBox x:Name="StatusBox" VerticalAlignment="Top">
                <ComboBoxItem Content="New" />
                <ComboBoxItem Content="Paid" />
            </ComboBox>
        </TabItem>
        <TabItem Header="Lines" />
    </TabControl>
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            Console.WriteLine("--- choosing a status");
            StatusBox.SelectedIndex = 1;
            Console.WriteLine("--- switching the tab");
            Tabs.SelectedIndex = 1;
        };
    }

    private void OnTabChanged(object sender, SelectionChangedEventArgs e) =>
        Console.WriteLine($"TabControl handler: source = {e.OriginalSource.GetType().Name}, own = {e.OriginalSource == Tabs}");
}
```

```text
TabControl handler: source = TabControl, own = True
--- choosing a status
TabControl handler: source = ComboBox, own = False
--- switching the tab
TabControl handler: source = TabControl, own = True
```

The first output line is the selection of the first tab during loading. Loading data on such an event would run on every status choice. The fix is to check the source: `if (e.OriginalSource != Tabs) return;`, or better bind `SelectedItem` to a model property.

## DataGrid

A `DataGrid` with `AutoGenerateColumns="True"` (the default) creates a column per public property and picks the column type by the property type.

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <DataGrid x:Name="Grid1" IsReadOnly="True" />
</Window>
```

`MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public record OrderRow(string Number, string Customer, decimal Total, bool Paid);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Grid1.ItemsSource = new[]
        {
            new OrderRow("ORD-1001", "Anna", 99.90m, true),
            new OrderRow("ORD-1002", "Boris", 15m, false),
        };

        ContentRendered += (_, _) =>
        {
            foreach (var column in Grid1.Columns)
            {
                Console.WriteLine($"{column.Header}: {column.GetType().Name}");
            }
        };
    }
}
```

```text
Number: DataGridTextColumn
Customer: DataGridTextColumn
Total: DataGridTextColumn
Paid: DataGridCheckBoxColumn
```

Real windows turn auto generation off and declare columns explicitly: that sets order, headers and format, and a new technical property of the model will not appear in the UI by itself. The explicit columns are `DataGridTextColumn`, `DataGridCheckBoxColumn`, `DataGridComboBoxColumn`, `DataGridTemplateColumn`.

## Selection in lists

| Property | What it gives |
|---|---|
| `SelectedItem` | the selected object |
| `SelectedIndex` | the index, −1 with no selection |
| `SelectedValue` + `SelectedValuePath` | one property of the selected object |
| `DisplayMemberPath` | which property to show in a row |
| `SelectionMode`, `SelectedItems` | multiple selection in a `ListBox` |

## Best practices

- Label fields with `Label Target` or `AutomationProperties.Name`: it helps screen readers and UI tests.
- Define the Tab order by the order in markup, not only by `TabIndex`.
- Mark the default button with `IsDefault` and the cancel button with `IsCancel`.

## Common mistakes

- ❌ A `SelectionChanged` handler without checking the source → ✅ `OriginalSource` or a binding.
- ❌ Filling `Items` by hand and setting `ItemsSource` → ✅ one of the two, otherwise an exception.
- ❌ Leaving auto-generated columns in a production window → ✅ explicit columns.

## Comparison with other tracks

In [React](../../../react/overview.en.md) the same "any content" is the `children` prop. An HTML button also takes nested markup, but not an arbitrary object.

## Related materials

- [11 · Lists and collections](../11-items-and-collections/basics.en.md)
- [03 · Layout](../03-layout/advanced.en.md)

## Sources

- [DataGrid](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/datagrid)
- [Selector.SelectionChanged](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.primitives.selector.selectionchanged)
