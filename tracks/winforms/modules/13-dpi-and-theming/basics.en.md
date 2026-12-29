---
title: "DPI and theming: basics"
lang: en
track: winforms
kind: module
doc: basics
slug: 13-dpi-and-theming
part: 2
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DPI and theming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Layout](../03-layout/basics.en.md) · **Time:** ~45 min

## What this module is about

**OrderDesk** operators work on laptops scaled to 125–150%, and some turn on Windows dark mode. In [module 03](../03-layout/basics.en.md) the form already stretches; after this module it also looks right at any scale and in a dark theme.

## Preparation

The `OrderDesk` project from the [first module](../01-first-app/basics.en.md#preparation): `Program.cs` stays, only `MainForm.cs` changes, except in the theme example.

## What DPI is

**DPI** is dots per inch. 96 DPI is 100% scaling, 120 is 125%, 144 is 150%. An application that cannot scale is stretched by Windows like a picture and the text blurs. An application declaring DPI support scales itself.

```mermaid
flowchart LR
    D["sizes for 96 DPI"] --> A["AutoScaleMode.Dpi"] --> R["pixels of the current screen"]
```

Like a sewing pattern: one set of measures, cut with a scale factor.

## Scaling

`MainForm.cs`:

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

The output was taken on a screen scaled to 125%; on another scale the numbers differ.

```text
mode: SystemAware
DPI: 120, factor 1.25
button: 120x40
16 logical pixels: 20
```

- `AutoScaleDimensions = 96, 96` says the sizes in code are for 96 DPI. `ResumeLayout` recalculates them. The designer writes these lines itself.
- The 96×32 button became 120×40.
- `LogicalToDeviceUnits` is needed where a size is computed after the form loads: in painting, when creating controls.
- `SystemAware` mode takes the primary monitor's DPI at start. It is set with the `ApplicationHighDpiMode` property in `.csproj`; `PerMonitorV2` follows the window between monitors.

```xml
<PropertyGroup>
  <ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>
</PropertyGroup>
```

## Dark mode

Call `Application.SetColorMode` before creating forms. `Classic` is light, `Dark` is dark, `System` follows Windows.

`Program.cs`:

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

`MainForm.cs`:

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

```text
color mode: Dark, dark: True
window brightness under 0.5: True
text box follows the theme: True
explicit White stays: White
```

- System colors and standard controls turned dark with not a line in the form.
- The explicit `Color.White` stayed white: hard-coded colors break the theme.
- Not every control and drawing path fully supports dark mode — each form must be checked by eye.

## When to use

| Setting | Fits | Does not fit |
|---|---|---|
| `SystemAware` | one monitor or equal scaling | monitors with different scaling |
| `PerMonitorV2` | mixed monitors | unchecked layouts with fixed pixels |
| `SystemColorMode.System` | respect the user's choice | brand colors that were not adapted |

## Try it yourself

<details><summary>Remove the two <code>AutoScale…</code> lines. What size is the button?</summary>

96×32: no recalculation, and on a dense screen the button is small compared with the text.

</details>

<details><summary>Set the panel's <code>BackColor = SystemColors.Window</code>. What does dark mode print?</summary>

The color name is <code>Window</code> and the color itself is dark.

</details>

## Beginner mistakes

- ❌ Checking a form only at 100% → ✅ at 150% too.
- ❌ `Color.White` and `Color.Black` → ✅ `SystemColors`.
- ❌ `SetColorMode` after windows exist → ✅ before `Application.Run`.

## Summary

- Sizes are given for 96 DPI and recalculated.
- The DPI mode is configured in the project.
- Dark mode is one call.
- System colors follow the theme, explicit ones do not.

**Next:** forms have grown and mix UI with rules. How to separate them — [14 · Application architecture](../14-application-architecture/basics.en.md).

## Related materials

- [12 · GDI+ drawing](../12-drawing/basics.en.md)

## Sources

- [High DPI support](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/high-dpi-support-in-windows-forms)
- [Application.SetColorMode](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.application.setcolormode)
