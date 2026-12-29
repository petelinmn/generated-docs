---
title: "Exercises: Layout"
lang: en
track: winforms
kind: module
doc: exercises
slug: 03-layout
part: 1
tags: [winforms, layout, anchor, dock, high-dpi]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Exercises: Layout

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. The base is the `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation).

## 1. 🟢 Anchors

**Task:** a box stretches horizontally, a button stays in the bottom right corner.

**Expected result:**

```text
600x300: search=(12,12,576x27)  save=(513,265,75x23)  help=(12,165,75x23)
```

<details><summary>Hint</summary>

`Anchor`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 An input form

**Task:** a "label — box" table with a growing comment.

**Expected result:** when the window grows by 200×100 the comment box grows by the same.

<details><summary>Hint</summary>

`AutoSize`, `Percent`.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🔴 Scaling

**Task:** make a form built in code scale with DPI.

**Expected result:** at 125% scaling:

```text
ClientSize=500x250
```

<details><summary>Hint</summary>

`SuspendLayout`, `AutoScaleDimensions`.

</details>

<details><summary>Solution</summary>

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

</details>
