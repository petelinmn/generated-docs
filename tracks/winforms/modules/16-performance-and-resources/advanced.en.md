---
title: "Performance and resources: advanced"
lang: en
track: winforms
kind: module
doc: advanced
slug: 16-performance-and-resources
part: 3
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Performance and resources: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Layout, bulk changes, window objects

Every added control recalculates layout. `SuspendLayout` defers it, `AddRange` adds at once. Every control is also a window, a USER object, and a process has at most 10,000 by default.

`MainForm.cs`:

```csharp
using System.Runtime.InteropServices;

namespace OrderDesk;

public class MainForm : Form
{
    [DllImport("user32.dll")]
    private static extern int GetGuiResources(IntPtr process, int kind);

    // 1 = USER objects: windows, menus, cursors.
    private static int UserObjects() => GetGuiResources(System.Diagnostics.Process.GetCurrentProcess().Handle, 1);

    public MainForm()
    {
        Text = "Order desk";
        ClientSize = new Size(300, 300);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
        var list = new ListBox { Dock = DockStyle.Right, Width = 100 };
        Controls.Add(panel);
        Controls.Add(list);

        Shown += (_, _) =>
        {
            var layouts = 0;
            panel.Layout += (_, _) => layouts++;

            for (var i = 0; i < 200; i++) panel.Controls.Add(new Label { Text = $"order {i}" });
            Console.WriteLine($"layout passes without SuspendLayout: {layouts}");

            var before = UserObjects();
            foreach (var control in panel.Controls.Cast<Control>().ToArray()) panel.Controls.Remove(control);
            Console.WriteLine($"after Remove: USER objects freed = {before - UserObjects() >= 200}");

            layouts = 0;
            panel.SuspendLayout();
            var labels = Enumerable.Range(0, 200).Select(i => new Label { Text = $"order {i}" }).ToArray();
            panel.Controls.AddRange(labels);
            panel.ResumeLayout();
            Console.WriteLine($"layout passes with SuspendLayout: {layouts}");

            before = UserObjects();
            while (panel.Controls.Count > 0) panel.Controls[0].Dispose();
            Console.WriteLine($"after Dispose: USER objects freed = {before - UserObjects() >= 200}");

            list.BeginUpdate();
            for (var i = 0; i < 10_000; i++) list.Items.Add($"order {i}");
            list.EndUpdate();
            Console.WriteLine($"items: {list.Items.Count}");
        };
    }
}
```

```text
layout passes without SuspendLayout: 400
after Remove: USER objects freed = False
layout passes with SuspendLayout: 2
after Dispose: USER objects freed = True
items: 10000
```

- 200 additions caused 400 layout passes, with `SuspendLayout` and `AddRange` 2.
- `Controls.Remove` does not destroy the window: USER objects were not freed. `Dispose` frees them and removes from the collection.
- The `while` loop with `Controls[0].Dispose()` avoids a trap: a `foreach` over the collection while disposing skips items.
- 10,000 rows in a `ListBox` are not 10,000 windows: the list draws them itself.

## What else is slow

| Symptom | Cause | Fix |
|---|---|---|
| the window freezes | work on the UI thread | [`await`](../10-threading-and-async/basics.en.md) |
| a form opens slowly | everything loads in the constructor | load after showing, per tab |
| flicker | unbuffered repaint | `DoubleBuffered` |
| a big grid crawls | all rows in memory, autosizing | [virtual mode](../07-datagridview/advanced.en.md) |

## Best practices

- Modal forms in `using`.
- Dispose `IDisposable` fields created by the form in `Dispose(bool)` or `FormClosed`.
- Watch USER and GDI counters in Task Manager (the "USER objects" and "GDI objects" columns).
- Do not keep images from files longer than needed.

## Common mistakes

- ❌ Hundreds of `Panel`s and `Label`s instead of a grid or painting.
- ❌ `Image.FromFile` without `Dispose` — the file stays locked.
- ❌ `GC.Collect()` as a "cure".

## Comparison with other tracks

In WPF elements are not windows, so there are no thousands of USER objects, but leaks through events are the same.

## Related materials

- [12 · GDI+ drawing](../12-drawing/advanced.en.md)

## Sources

- [User objects](https://learn.microsoft.com/en-us/windows/win32/sysinfo/user-objects)
- [Control.SuspendLayout](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.suspendlayout)
