---
title: "Упражнения: Компоновка"
lang: ru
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

# Упражнения: Компоновка

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Якоря

**Задача:** поле растягивается по ширине, кнопка держится в правом нижнем углу.

**Ожидаемый результат:**

```text
600x300: search=(12,12,576x27)  save=(513,265,75x23)  help=(12,165,75x23)
```

<details><summary>Подсказка</summary>

`Anchor`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Форма ввода

**Задача:** таблица «подпись — поле» с растущим комментарием.

**Ожидаемый результат:** при росте окна на 200×100 поле комментария растёт на столько же.

<details><summary>Подсказка</summary>

`AutoSize`, `Percent`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Масштаб

**Задача:** сделайте так, чтобы форма из кода масштабировалась по DPI.

**Ожидаемый результат:** при масштабе 125%:

```text
ClientSize=500x250
```

<details><summary>Подсказка</summary>

`SuspendLayout`, `AutoScaleDimensions`.

</details>

<details><summary>Решение</summary>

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
