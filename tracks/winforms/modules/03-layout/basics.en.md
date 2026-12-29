---
title: "Layout: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 03-layout
part: 1
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Layout: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Controls and events](../02-controls-and-events/basics.en.md) · **Time:** ~1 h

## What this module is about

The operator maximizes **OrderDesk** — and the boxes and buttons stay a small island in the top left corner. Opens it on a laptop with enlarged scaling — captions are cut off. The reason is that controls are placed at fixed coordinates (`Location`, `Size`), while windows and screens differ.

After this module you can build a form that stretches with the window and understand what happens at 125% screen scaling and above.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## Three ways to place controls

| Way | Idea | When |
|---|---|---|
| `Anchor` | keep the distance to edges | individual controls on a simple form |
| `Dock` | stick to an edge or take the rest | toolbars, status bar, the main area |
| container panels | the panel places its children | input forms, button sets |

```mermaid
flowchart TD
    F["Form"] --> T["Dock = Top: toolbar"]
    F --> M["Dock = Fill: TableLayoutPanel"]
    F --> B["Dock = Bottom: status bar"]
    M --> L["labels and boxes in cells"]
```

The properties affecting placement are set on the control itself, but they are computed by the **container** — whose `Controls` collection holds the control.

## Anchor

`Anchor` lists the container edges whose distance must be preserved. The default is `Top | Left`: the control stays put. Two opposite edges (`Left | Right`) stretch the control; only right and bottom make it follow the corner.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);

        var search = new TextBox { Name = "search", Location = new Point(12, 12), Width = 376,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        var save = new Button { Name = "save", Location = new Point(313, 165), Size = new Size(75, 23),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        var help = new Button { Name = "help", Location = new Point(12, 165), Size = new Size(75, 23) };
        Controls.AddRange(search, save, help);

        Shown += (_, _) =>
        {
            Report("400x200");
            ClientSize = new Size(600, 300);
            Report("600x300");
        };

        void Report(string title) =>
            Console.WriteLine($"{title}: " + string.Join("  ", new Control[] { search, save, help }
                .Select(c => $"{c.Name}=({c.Left},{c.Top},{c.Width}x{c.Height})")));
    }
}
```

```text
400x200: search=(12,12,376x27)  save=(313,165,75x23)  help=(12,165,75x23)
600x300: search=(12,12,576x27)  save=(513,265,75x23)  help=(12,165,75x23)
```

- The search box with `Left | Right` became wider by the same 200 pixels as the window.
- The `save` button with `Bottom | Right` followed the bottom right corner without changing size.
- `help` kept the default anchor and did not move: at height 300 it is no longer at the bottom.

## Dock

`Dock` presses a control to a container edge along the whole edge, and `Fill` takes what remains. The order of adding matters: WinForms docks controls from the **end** of the `Controls` collection, so the `Fill` control is added first.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);

        Show(fillFirst: true);
        Show(fillFirst: false);

        void Show(bool fillFirst)
        {
            var panel = new Panel { Size = new Size(400, 200) };
            var list = new Panel { Name = "list", Dock = DockStyle.Fill };
            var toolbar = new Panel { Name = "toolbar", Dock = DockStyle.Top, Height = 30 };
            var status = new Panel { Name = "status", Dock = DockStyle.Bottom, Height = 20 };
            panel.Controls.AddRange(fillFirst ? [list, toolbar, status] : [toolbar, status, list]);
            panel.PerformLayout();

            Console.WriteLine($"added: {string.Join(", ", panel.Controls.Cast<Control>().Select(c => c.Name))}");
            foreach (Control c in new[] { toolbar, list, status })
                Console.WriteLine($"  {c.Name,-8} top={c.Top,-3} height={c.Height}");
            panel.Dispose();
        }
    }
}
```

```text
added: list, toolbar, status
  toolbar  top=0   height=30
  list     top=30  height=150
  status   top=180 height=20
added: toolbar, status, list
  toolbar  top=0   height=30
  list     top=0   height=200
  status   top=180 height=20
```

In the first case the toolbar and the status bar took their strips and the list got the middle (150 pixels). In the second the list was added last, docked first and took the whole height — the bars lie on top of it.

## TableLayoutPanel

**`TableLayoutPanel`** arranges controls in rows and columns. Each row and column has a size style: `AutoSize` (by content), `Absolute` (pixels), `Percent` (a share of the rest). It is the main tool for "label — box" forms.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var customer = new TextBox { Dock = DockStyle.Fill };
        var comment = new TextBox { Dock = DockStyle.Fill, Multiline = true };
        table.Controls.Add(new Label { Text = "Customer", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        table.Controls.Add(customer, 1, 0);
        table.Controls.Add(new Label { Text = "Comment", AutoSize = true }, 0, 2);
        table.Controls.Add(comment, 1, 2);
        Controls.Add(table);

        Shown += (_, _) =>
        {
            Report("400x200");
            ClientSize = new Size(600, 300);
            Report("600x300");
        };

        void Report(string title) => Console.WriteLine(
            $"{title}: customer width={customer.Width}, comment={comment.Width}x{comment.Height}, " +
            $"first column={table.GetColumnWidths()[0]}");
    }
}
```

```text
400x200: customer width=314, comment=314x161, first column=80
600x300: customer width=514, comment=514x261, first column=80
```

- The first column fits the longest label and did not change.
- The second column and the third row got everything else: when the window grew by 200×100 the boxes grew by exactly that.
- Labels need no moving or recalculation: the table does it.

## FlowLayoutPanel

**`FlowLayoutPanel`** places controls one after another and wraps to a new line when space runs out — like words in a paragraph.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill };
        for (var i = 1; i <= 4; i++)
            flow.Controls.Add(new Button { Text = $"Tag {i}", Width = 90, Margin = new Padding(3) });
        Controls.Add(flow);

        Shown += (_, _) =>
        {
            Report("width 400");
            ClientSize = new Size(200, 200);
            Report("width 200");
        };

        void Report(string title) => Console.WriteLine(
            $"{title}: " + string.Join(" ", flow.Controls.Cast<Control>().Select(c => $"({c.Left},{c.Top})")));
    }
}
```

```text
width 400: (3,3) (99,3) (195,3) (291,3)
width 200: (3,3) (99,3) (3,32) (99,32)
```

At width 200 two buttons fit in a line, the rest wrapped below.

## Screen scaling

On many screens Windows enlarges everything: 125%, 150%, 200%. The density is measured in **DPI** (dots per inch): 96 DPI is 100%. Coordinates in code are pixels, and for a form to scale WinForms has to know which DPI they were written for.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        SuspendLayout();
        // Coordinates below are written for 96 DPI (100% scale)
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Order desk";
        ClientSize = new Size(400, 200);
        var save = new Button { Location = new Point(313, 165), Size = new Size(75, 23), Text = "Save" };
        Controls.Add(save);
        ResumeLayout(false);

        Shown += (_, _) =>
        {
            Console.WriteLine($"DeviceDpi={DeviceDpi}, scale={DeviceDpi / 96.0:P0}, mode={Application.HighDpiMode}");
            Console.WriteLine($"ClientSize={ClientSize.Width}x{ClientSize.Height}");
            Console.WriteLine($"save: ({save.Left},{save.Top}) {save.Width}x{save.Height}");
        };
    }
}
```

```text
DeviceDpi=120, scale=125%, mode=SystemAware
ClientSize=500x250
save: (391,206) 94x29
```

The example ran on a 125% screen: the given 400×200 became 500×250, and the button moved and grew. The order matters: `SuspendLayout` first, `AutoScaleDimensions` and `AutoScaleMode`, then the controls and `ResumeLayout`. The designer writes this into `Designer.cs` itself; in forms assembled by hand without these lines sizes are not recomputed.

## When to use

- **Coordinates and `Anchor`** — a small dialog with a fixed set of controls.
- **`Dock`** — the frame of a main window.
- **`TableLayoutPanel`** — an input form, especially one translated to other languages where label lengths change.
- **`FlowLayoutPanel`** — a set of similar controls of unknown number.

Deeply nested tables and flows are slow to compute and hard to change; two or three levels are usually enough. In [WPF](../../../wpf/modules/03-layout/basics.en.md) panels are the only usual way of layout and units do not depend on DPI, so these worries are smaller there.

## Try it yourself

<details><summary>Give <code>help</code> the anchor <code>Bottom | Left</code>. Where is the button at 600×300?</summary>

At (12, 265): the distance to the bottom edge is preserved.

</details>

<details><summary>Give a button <code>Anchor = Left | Right</code> in a table cell. What happens?</summary>

It stretches to the cell width: in a `TableLayoutPanel` anchors are relative to the cell.

</details>

<details><summary>Make both columns <code>Percent, 50</code> in the table example. How wide is the first at 400?</summary>

200: percentages split the available width evenly, label content does not matter.

</details>

## Beginner mistakes

- ❌ Recomputing coordinates in a `Resize` handler → ✅ `Anchor`, `Dock` or a panel.
- ❌ Adding the `Fill` control last → ✅ first (or call `BringToFront`).
- ❌ Checking a form at 100% only → ✅ check at least at 150%.
- ❌ Fixed label widths → ✅ `AutoSize`.

## Summary

- `Anchor` keeps distances to edges, `Dock` presses to an edge.
- Docking goes from the end of `Controls`: add `Fill` first.
- `TableLayoutPanel` and `FlowLayoutPanel` compute positions themselves.
- DPI scaling needs `AutoScaleDimensions` and `AutoScaleMode`.

**Next:** the form stretches, but its orders are still a few rows without columns. Lists and input — [04 · Lists and input](../04-lists-and-input/basics.en.md).

## Related materials

- [WPF: layout](../../../wpf/modules/03-layout/basics.en.md)

## Sources

- [Position and layout of controls](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/layout)
- [Automatic form scaling](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/forms/autoscale)
- [TableLayoutPanel](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.tablelayoutpanel)
