---
title: "Windows, navigation and dialogs: basics"
lang: en
track: wpf
kind: module
doc: basics
slug: 14-windows-navigation-dialogs
part: 2
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Windows, navigation and dialogs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · First app](../01-first-app/basics.en.md), [04 · Controls and content](../04-controls-and-content/basics.en.md) · **Time:** ~40 min

## What this module is about

A new order in **OrderDesk** is entered in a separate window, and while it is open the main one is unavailable. You need to open a window and get back "save or cancel" and the data.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation); add an `OrderDialog` window (`dotnet new wpf-window -n OrderDialog`).

## A modal window

`Show()` opens a window and returns at once. `ShowDialog()` opens a **modal** window: other application windows take no input, and the method returns after it closes, giving `DialogResult`.

```mermaid
sequenceDiagram
    participant M as MainWindow
    participant D as OrderDialog
    M->>D: ShowDialog()
    D-->>D: user fills the form
    D->>M: DialogResult = true, window closes
    M->>D: read CustomerName
```

`OrderDialog.xaml`:

```xml
<Window x:Class="OrderDesk.OrderDialog"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Order" SizeToContent="WidthAndHeight" WindowStartupLocation="CenterOwner"
        ShowInTaskbar="False">
    <StackPanel Margin="12" MinWidth="200">
        <TextBox x:Name="Customer" />
        <StackPanel Orientation="Horizontal" HorizontalAlignment="Right" Margin="0,8,0,0">
            <Button x:Name="Ok" Content="OK" IsDefault="True" Click="Ok_Click" MinWidth="70" />
            <Button x:Name="Cancel" Content="Cancel" IsCancel="True" MinWidth="70" Margin="8,0,0,0" />
        </StackPanel>
    </StackPanel>
</Window>
```

`OrderDialog.xaml.cs`:

```csharp
using System.Windows;

namespace OrderDesk;

public partial class OrderDialog : Window
{
    public OrderDialog() => InitializeComponent();

    public string CustomerName => Customer.Text;

    private void Ok_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
```

`MainWindow.xaml`:

```xml
<Window x:Class="OrderDesk.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:local="clr-namespace:OrderDesk"
        Title="Order desk" Width="420" Height="320">
    <Button x:Name="Open" Content="Open" />
</Window>
```

Instead of a user the example fills the box and clicks the button in code through an automation peer, the object screen readers and tests use to drive a control; a real application has none of those lines.

`MainWindow.xaml.cs`:

```csharp
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace OrderDesk;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentRendered += (_, _) =>
        {
            foreach (var press in new[] { "Ok", "Cancel" })
            {
                var dialog = new OrderDialog { Owner = this };
                // Stands in for the user: fills the box and clicks a button
                dialog.ContentRendered += (_, _) =>
                {
                    ((TextBox)dialog.FindName("Customer")).Text = "Anna";
                    var button = (Button)dialog.FindName(press);
                    var peer = new System.Windows.Automation.Peers.ButtonAutomationPeer(button);
                    ((System.Windows.Automation.Provider.IInvokeProvider)peer
                        .GetPattern(System.Windows.Automation.Peers.PatternInterface.Invoke)).Invoke();
                };
                var result = dialog.ShowDialog();
                Console.WriteLine($"{press}: ShowDialog={result}, name={dialog.CustomerName}");
            }
            Console.WriteLine($"owned windows left: {OwnedWindows.Count}");
        };
    }
}
```

```text
Ok: ShowDialog=True, name=Anna
Cancel: ShowDialog=False, name=Anna
owned windows left: 0
```

- `DialogResult = true` closes the window; no separate `Close()` is needed.
- `IsCancel="True"` makes the button respond to Esc and closes the dialog with `false` by itself.
- `IsDefault="True"` responds to Enter.
- Properties of a closed window can be read: `CustomerName` is available after `ShowDialog`, on cancel too, so take the data only on `true`.
- `Owner` keeps the dialog above the main window and centers it on it (`CenterOwner`).

## Messages

A short question needs no window of its own:

```csharp
var answer = MessageBox.Show(this, "Delete the order?", "Order desk",
    MessageBoxButton.YesNo, MessageBoxImage.Question);
if (answer == MessageBoxResult.Yes) { /* delete */ }
```

## When to use

| Task | Tool |
|---|---|
| yes/no, notice | `MessageBox` |
| a form that must be finished first | `ShowDialog` |
| an independent window | `Show` |
| picking a file or folder | `OpenFileDialog`, `SaveFileDialog`, `OpenFolderDialog` |
| switching screens inside one window | swapping content or a `Frame` with `Page` |

## Try it yourself

<details><summary>Call <code>Show()</code> instead of <code>ShowDialog()</code> and click OK. What happens?</summary>

`InvalidOperationException`: `DialogResult` may be set only on a window opened with `ShowDialog`.

</details>

<details><summary>Why can the same dialog object not be shown again?</summary>

A closed window cannot be reopened: create a new instance.

</details>

## Beginner mistakes

- ❌ A dialog without `Owner` → ✅ set `Owner`.
- ❌ Taking data without checking the result → ✅ only on `true`.
- ❌ One dialog instance kept in a field → ✅ a new one each time.

## Summary

- `ShowDialog` waits for closing and returns `DialogResult`.
- `IsDefault` and `IsCancel` give Enter and Esc.
- A window cannot be reopened after closing.

**Next:** ready-made controls ran out, you need your own — [15 · Custom controls](../15-custom-controls/basics.en.md).

## Related materials

- [Windows Forms: forms and dialogs](../../../winforms/modules/05-forms-and-dialogs/basics.en.md)
- [06 · MVVM and commands](../06-mvvm-and-commands/basics.en.md)

## Sources

- [Windows overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/windows/)
- [Window.ShowDialog](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.showdialog)
