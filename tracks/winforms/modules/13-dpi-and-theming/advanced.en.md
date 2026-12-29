---
title: "DPI and theming: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 13-dpi-and-theming
part: 2
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DPI and theming: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## DPI changes at run time

In `PerMonitorV2` mode, moving a window to a monitor with another scale raises `DpiChanged` on the form with the new value. WinForms scales standard controls itself; cached fonts, icons and images are recreated by hand.

```csharp
DpiChanged += (_, e) =>
{
    var icon = LogicalToDeviceUnits(new Size(16, 16));
    toolStrip.ImageScalingSize = icon;
    Invalidate(true);
};
```

## Your own colors in two themes

Choose brand and meaning colors (error, warning) by `Application.IsDarkModeEnabled` and keep them in one place.

```csharp
static class Theme
{
    public static Color Highlight =>
        Application.IsDarkModeEnabled ? Color.FromArgb(80, 70, 20) : Color.LightYellow;
}
```

## Best practices

- `TableLayoutPanel` and `AutoSize` instead of coordinates.
- Icons in several sizes or vector ones.
- Create controls added after loading with `LogicalToDeviceUnits`.
- Check 100, 150, 200% and both themes.

## Common mistakes

- ❌ Different `AutoScaleMode` on forms and user controls.
- ❌ Positions computed in pixels at startup and never updated.
- ❌ Black icons on a dark background.

## Comparison with other tracks

WPF measures everything in device-independent units and scaling comes for free. In WinForms coordinates are physical pixels that get recalculated.

## Related materials

- [11 · Custom controls](../11-custom-controls/basics.en.md)

## Sources

- [Form.DpiChanged](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.form.dpichanged)
- [Control.LogicalToDeviceUnits](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.logicaltodeviceunits)
