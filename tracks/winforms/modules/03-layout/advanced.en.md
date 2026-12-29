---
title: "Layout: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 03-layout
part: 1
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Layout: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## SplitContainer

`SplitContainer` gives two areas with a splitter the user drags. `FixedPanel` chooses which one does not stretch; the form's `MinimumSize` keeps the window from shrinking to nonsense.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(400, 200);
        MinimumSize = new Size(300, 200);

        var split = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1, SplitterDistance = 120 };
        Controls.Add(split);

        Shown += (_, _) =>
        {
            Report();
            ClientSize = new Size(600, 200);
            Report();
            Width = 100;
            Console.WriteLine($"asked for width 100, got {Width}");
        };

        void Report() => Console.WriteLine($"left={split.Panel1.Width}, right={split.Panel2.Width}");
    }
}
```

```text
left=120, right=276
left=120, right=476
asked for width 100, got 300
```

## Suspending layout

Every added control triggers a recalculation. Suspend it during bulk filling.

`MainForm.cs`:

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 300);

        Shown += (_, _) =>
        {
            Fill(suspend: false);
            Fill(suspend: true);
        };
    }

    private void Fill(bool suspend)
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill };
        Controls.Add(panel);
        var layouts = 0;
        panel.Layout += (_, _) => layouts++;

        if (suspend) panel.SuspendLayout();
        for (var i = 0; i < 100; i++)
            panel.Controls.Add(new Label { Text = i.ToString(), AutoSize = true });
        if (suspend) panel.ResumeLayout();

        Console.WriteLine($"suspend={suspend,-5} layout passes={layouts}");
        Controls.Remove(panel);
        panel.Dispose();
    }
}
```

```text
suspend=False layout passes=100
suspend=True  layout passes=1
```

A hundred passes against one. `SuspendLayout` affects only the container it is called on: call it separately for nested panels. `ResumeLayout(false)` lifts the suspension without laying out at once.

## AutoScaleMode and DPI modes

| `AutoScaleMode` | Factor |
|---|---|
| `Font` (set by the designer) | the ratio of font metrics |
| `Dpi` | the DPI ratio |
| `None` | no scaling |

The **process DPI mode** is set separately: `DpiUnaware` (Windows stretches the picture, text is blurry), `SystemAware` (the default: sharp at the primary screen's DPI), `PerMonitorV2` (recomputed when a window moves to another monitor). Details in [13 · DPI and theming](../13-dpi-and-theming/basics.en.md).

## Best practices

- One frame on `Dock`, tables inside.
- Labels and buttons with `AutoSize`.
- A `MinimumSize` on the window.
- Set spacing with `Margin` and `Padding`, not empty controls.

## Common mistakes

- ❌ `Anchor` on a control inside a panel that does not stretch itself.
- ❌ `Anchor` and `Dock` together: only the one set last applies.
- ❌ `AutoSize` on a container and `Dock = Fill` on its child at once.

## Comparison with other tracks

`FlowLayoutPanel` resembles a wrapping flexbox, `TableLayoutPanel` a CSS grid with simpler sizing.

## Related materials

- [WPF: layout, advanced](../../../wpf/modules/03-layout/advanced.en.md)

## Sources

- [SplitContainer](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.splitcontainer)
- [High DPI support in Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/high-dpi-support-in-windows-forms)
