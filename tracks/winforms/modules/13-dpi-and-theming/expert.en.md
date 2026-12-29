---
title: "DPI and theming: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 13-dpi-and-theming
part: 2
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# DPI and theming: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How it works

DPI awareness is a property of a process and thread in Windows. An unaware application gets a "virtual" 96 DPI and is stretched by the system. With `AutoScaleMode.Dpi` WinForms compares `AutoScaleDimensions` with the current value and multiplies control positions and sizes by the factor.

## Reference

| `HighDpiMode` | Behavior |
|---|---|
| `DpiUnaware` | stretched by Windows |
| `SystemAware` | DPI of the primary monitor at start (default) |
| `PerMonitor` | notified of changes |
| `PerMonitorV2` | also scales window chrome and dialogs |
| `DpiUnawareGdiScaled` | unaware, with sharper GDI text |

| `AutoScaleMode` | Scales by |
|---|---|
| `Font` | font size (designer default) |
| `Dpi` | screen DPI |
| `Inherit` | as the parent |
| `None` | nothing |

## Pitfalls

1. Controls added after scaling are not recalculated if their sizes are for 96 DPI.
2. `AutoScaleDimensions` without `SuspendLayout`/`ResumeLayout` may not apply to everything.
3. Explicit colors do not follow the theme.
4. `SetColorMode` after a window exists does not repaint it fully.
5. In `SystemAware` a window on a second monitor with another scale is blurry.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| `Font` scaling | follows the font | two factors at once, harder to predict |
| `Dpi` scaling | predictable | ignores the font |
| dark mode | user comfort | every form checked twice |

## Code review checklist

- No hard-coded colors where a system color is needed.
- No unscaled pixel constants in painting.
- The DPI mode is set in the project, not conflicting with a manifest.
- Icons come in several sizes.

## Interview questions

**1. What does 144 DPI mean?**

<details><summary>Answer</summary>

150% scaling.

</details>

**2. Why does an application look blurry?**

<details><summary>Answer</summary>

It did not declare DPI support, and Windows stretches it.

</details>

**3. `SystemAware` versus `PerMonitorV2`?**

<details><summary>Answer</summary>

The latter reacts to a monitor change.

</details>

**4. Where do you set the DPI mode?**

<details><summary>Answer</summary>

`ApplicationHighDpiMode` / `Application.SetHighDpiMode`.

</details>

**5. What does `AutoScaleDimensions` do?**

<details><summary>Answer</summary>

States which DPI or font the sizes are designed for.

</details>

**6. How do you turn on dark mode?**

<details><summary>Answer</summary>

`Application.SetColorMode`.

</details>

**7. Trick: the theme is dark but a panel is white. Why?**

<details><summary>Answer</summary>

The color is set explicitly.

</details>

**8. What is `LogicalToDeviceUnits` for?**

<details><summary>Answer</summary>

To convert a 96 DPI size into current screen pixels.

</details>

**9. How do you know dark mode is on?**

<details><summary>Answer</summary>

`Application.IsDarkModeEnabled`.

</details>

**10. What do you do with icons on a DPI change?**

<details><summary>Answer</summary>

Pick the right size and reassign.

</details>

## Cheat sheet

```text
<ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>
AutoScaleMode = Dpi; AutoScaleDimensions = 96,96
Application.SetColorMode(SystemColorMode.System); SystemColors.Window
```

## Related materials

- [03 · Layout](../03-layout/expert.en.md)

## Sources

- [Automatic scaling](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/forms/autoscale)
- [HighDpiMode](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.highdpimode)
