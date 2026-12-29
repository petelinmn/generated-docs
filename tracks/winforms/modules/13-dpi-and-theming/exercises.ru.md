---
title: "Упражнения: DPI и темы оформления"
lang: ru
track: winforms
kind: module
doc: exercises
slug: 13-dpi-and-theming
part: 2
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Упражнения: DPI и темы оформления

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Основа — проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка).

## 1. 🟢 Масштабируемая форма

**Задача:** форма с кнопкой, размеры заданы для 96 DPI; напечатайте фактические.

**Ожидаемый результат** (при 125 %):

```text
mode: SystemAware
DPI: 120, factor 1.25
button: 120x40
16 logical pixels: 20
```

<details><summary>Подсказка</summary>

`AutoScaleDimensions`, `DeviceDpi`.

</details>

<details><summary>Решение</summary>

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Order desk";
        ClientSize = new Size(400, 200);
        var button = new Button { Text = "Save", Location = new Point(12, 12), Size = new Size(96, 32) };
        Controls.Add(button);
        ResumeLayout(false);

        Shown += (_, _) =>
        {
            var factor = DeviceDpi / 96.0;
            Console.WriteLine($"mode: {Application.HighDpiMode}");
            Console.WriteLine($"DPI: {DeviceDpi}, factor {factor.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
            Console.WriteLine($"button: {button.Width}x{button.Height}");
            Console.WriteLine($"16 logical pixels: {LogicalToDeviceUnits(16)}");
        };
    }
}
```

</details>

## 2. 🟡 Тёмная тема

**Задача:** включите тёмную тему и проверьте цвета элементов.

**Ожидаемый результат:**

```text
color mode: Dark, dark: True
window brightness under 0.5: True
text box follows the theme: True
explicit White stays: White
```

<details><summary>Подсказка</summary>

`SetColorMode`, `GetBrightness`.

</details>

<details><summary>Решение</summary>

```csharp
namespace OrderDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetColorMode(SystemColorMode.Dark);
        Application.Run(new MainForm());
    }
}
```

```csharp
namespace OrderDesk;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Order desk";
        var box = new TextBox { Location = new Point(12, 12) };
        var custom = new Panel { Location = new Point(12, 46), BackColor = Color.White };
        Controls.AddRange(box, custom);

        Shown += (_, _) =>
        {
            Console.WriteLine($"color mode: {Application.ColorMode}, dark: {Application.IsDarkModeEnabled}");
            Console.WriteLine($"window brightness under 0.5: {SystemColors.Window.GetBrightness() < 0.5f}");
            Console.WriteLine($"text box follows the theme: {box.BackColor.GetBrightness() < 0.5f}");
            Console.WriteLine($"explicit White stays: {custom.BackColor.Name}");
        };
    }
}
```

</details>

## 3. 🔴 Диаграмма в двух темах

**Задача:** переделайте диаграмму из [модуля 12](../12-drawing/exercises.ru.md), чтобы она читалась в обеих темах и при 150 %.

<details><summary>Подсказка</summary>

`SystemColors`, `LogicalToDeviceUnits`.

</details>

<details><summary>Решение</summary>

Фон — `SystemColors.Window`, столбики — `SystemColors.Highlight`, отступы — `LogicalToDeviceUnits(4)`.

</details>
