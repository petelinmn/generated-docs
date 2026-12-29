---
title: "Exercises: Menus and toolbars"
lang: en
track: winforms
kind: module
doc: exercises
slug: 09-menus-and-toolbars
part: 2
tags: [winforms, menustrip, toolstrip, shortcuts, icommand]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Menus and toolbars

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 An application menu

**Task:** a "File" menu, a toolbar, a status bar and a context menu with one "New order" action.

**Expected result:**

```text
new order, from ToolStripMenuItem
new order, from ToolStripButton
menu shortcut: N, Control
disabled item clicked, status=New order
```

<details><summary>Hint</summary>

`ToolStripMenuItem`, `ShortcutKeys`, `Dock`.

</details>

<details><summary>Solution</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(360, 180);

        var status = new ToolStripStatusLabel("Ready");
        var statusBar = new StatusStrip { Items = { status } };

        void NewOrder(object? sender, EventArgs e)
        {
            status.Text = "New order";
            Console.WriteLine($"new order, from {sender!.GetType().Name}");
        }

        var newItem = new ToolStripMenuItem("&New order", null, NewOrder) { ShortcutKeys = Keys.Control | Keys.N };
        var exit = new ToolStripMenuItem("E&xit", null, (_, _) => Close());
        var file = new ToolStripMenuItem("&File");
        file.DropDownItems.AddRange(newItem, new ToolStripSeparator(), exit);
        var menu = new MenuStrip { Items = { file } };

        var newButton = new ToolStripButton("New", null, NewOrder);
        var toolbar = new ToolStrip { Items = { newButton } };

        var list = new ListBox { Dock = DockStyle.Fill, ContextMenuStrip = new ContextMenuStrip() };
        list.ContextMenuStrip.Items.Add("New order", null, NewOrder);

        Controls.AddRange(list, toolbar, menu, statusBar);
        MainMenuStrip = menu;

        Shown += (_, _) =>
        {
            newItem.PerformClick();
            newButton.PerformClick();
            Console.WriteLine($"menu shortcut: {newItem.ShortcutKeys}");
            newItem.Enabled = false;
            newItem.PerformClick();
            Console.WriteLine($"disabled item clicked, status={status.Text}");
        };
    }
}
```

</details>

## 2. 🟡 A delete command

**Task:** "Delete" is available only when an order is selected; F5 refreshes the list.

**Expected result:**

```text
item=False, button=False
selected, not refreshed: button=False
item=True, button=True
delete order 42
delete order 42
F5: refresh
```

<details><summary>Hint</summary>

`ICommand`, `CanExecuteChanged`, `ProcessCmdKey`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 Recent files

**Task:** a "Recent" item is filled from a list of strings on opening, old items are disposed.

<details><summary>Hint</summary>

`DropDownOpening`, `Dispose`.

</details>

<details><summary>Solution</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    private readonly List<string> _recent = ["a.json", "b.json"];

    public MainForm()
    {
        Text = "Order desk";
        var recent = new ToolStripMenuItem("Recent");
        recent.DropDownItems.Add("(empty)"); // without a child item there is no drop-down to open
        recent.DropDownOpening += (_, _) =>
        {
            foreach (var old in recent.DropDownItems.Cast<ToolStripItem>().ToArray())
                old.Dispose();
            foreach (var path in _recent)
                recent.DropDownItems.Add(path);
        };
        var menu = new MenuStrip { Items = { recent } };
        Controls.Add(menu);
        MainMenuStrip = menu;

        Shown += (_, _) =>
        {
            recent.ShowDropDown();
            Console.WriteLine(Texts());
            recent.HideDropDown();
            _recent.Insert(0, "c.json");
            recent.ShowDropDown();
            Console.WriteLine(Texts());
            recent.HideDropDown();
        };

        string Texts() => string.Join(", ", recent.DropDownItems.Cast<ToolStripItem>().Select(i => i.Text));
    }
}
```

```text
a.json, b.json
c.json, a.json, b.json
```

</details>
