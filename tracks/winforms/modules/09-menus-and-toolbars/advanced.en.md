---
title: "Menus and toolbars: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 09-menus-and-toolbars
part: 2
tags: [winforms, menustrip, toolstrip, shortcuts, icommand]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Menus and toolbars: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Commands

A **command** (`ICommand`) joins an action with the answer "can it run now". Buttons and `ToolStrip` items have a `Command` property: the availability of all bound entry points changes on the `CanExecuteChanged` event. `ProcessCmdKey` in the same example intercepts F5 for the whole form.

`MainForm.cs`:

```csharp
using System.Windows.Input;

namespace OrderDesk;

public sealed class Command(Action execute, Func<bool> canExecute) : ICommand
{
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => canExecute();
    public void Execute(object? parameter) => execute();
    public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var selected = 0;
        var delete = new Command(() => Console.WriteLine($"delete order {selected}"), () => selected > 0);

        var item = new ToolStripMenuItem("Delete") { Command = delete };
        var button = new Button { Text = "Delete", Location = new Point(12, 40), Command = delete };
        var menu = new MenuStrip { Items = { item } };
        Controls.AddRange(button, menu);

        Shown += (_, _) =>
        {
            Console.WriteLine($"item={item.Enabled}, button={button.Enabled}");
            selected = 42;
            Console.WriteLine($"selected, not refreshed: button={button.Enabled}");
            delete.Refresh();
            Console.WriteLine($"item={item.Enabled}, button={button.Enabled}");
            button.PerformClick();
            item.PerformClick();
        };
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F5)
        {
            Console.WriteLine("F5: refresh");
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        SendKeys.SendWait("{F5}");
    }
}
```

```text
item=False, button=False
selected, not refreshed: button=False
item=True, button=True
delete order 42
delete order 42
F5: refresh
```

- On binding the item and button became disabled: `CanExecute` returned `false`.
- Changing `selected` changes nothing by itself — `CanExecuteChanged` must be raised.
- `ProcessCmdKey` returns `true` when the key is handled.

## Dynamic items and the context menu

Fill a recent files list in `DropDownOpening`, disposing the old items. For a context menu use `Opening`: disable inapplicable items there or cancel showing (`e.Cancel`). `SourceControl` tells over which control the menu opened.

## Best practices

- One method or command per action.
- Standard shortcuts: Ctrl+N, Ctrl+S, F5.
- An ellipsis in the name when the action asks for more: "Import…".
- Start `ToolStrip` actions with `Validate()` if there are validated fields ([module 08](../08-validation/basics.en.md)).

## Common mistakes

- ❌ The form's `KeyDown` for shortcuts without `KeyPreview`.
- ❌ A forgotten `CanExecuteChanged`.
- ❌ `DropDownItems.Clear()` without disposing the items.

## Comparison with other tracks

In WPF commands are the main mechanism, with `RoutedCommand` and input gestures. In WinForms `Command` is a thin addition to events: just the action and availability.

## Related materials

- [14 · Application architecture](../14-application-architecture/basics.en.md)

## Sources

- [ButtonBase.Command](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.buttonbase.command)
- [Form.ProcessCmdKey](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.processcmdkey)
