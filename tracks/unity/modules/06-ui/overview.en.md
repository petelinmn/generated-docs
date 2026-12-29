---
title: "User interface"
lang: en
track: unity
kind: module
doc: overview
slug: 06-ui
part: 1
levels: [1, 2, 3, 4]
tags: [unity, ui, ugui, ui-toolkit, canvas]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# User interface

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Unity has two main ways to make UI: **uGUI** (objects on a `Canvas`) and **UI Toolkit** (a tree of elements with UXML markup and USS styles).

## Key ideas

- Two UI systems
- Anchors solve resolutions
- Update on change
- Canvas changes cost
- State apart from view

## Minimal example

```csharp
// Rewriting a label every frame rebuilds it every frame; updating on change does not.
var naive = new Label();
var onChange = new Label();
var shown = -1;
var score = 0;

for (var frame = 0; frame < 600; frame++)
{
    if (frame % 100 == 99) score += 10;           // the score changes rarely
    naive.Set($"Score: {score}");
    if (score != shown) { onChange.Set($"Score: {score}"); shown = score; }
}
Console.WriteLine($"every frame: {naive.Writes} writes");
Console.WriteLine($"on change:   {onChange.Writes} writes");

class Label
{
    public int Writes;
    public string Text = "";
    public void Set(string value) { Text = value; Writes++; }
}
```

```text
every frame: 600 writes
on change:   7 writes
```

## When you need this

- **uGUI:** game interface, objects in the world.
- **UI Toolkit:** editor windows and screen interfaces with reusable styles.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | uGUI and anchors |
| [2. Advanced](advanced.en.md) | UI Toolkit, updating on change |
| [3. Expert](expert.en.md) | Canvas, scale, binding |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: data and architecture](../07-data-and-architecture/overview.en.md)
- [Performance](../13-performance/overview.en.md)
- [React](../../../react/overview.en.md)
- [WPF: XAML](../../../wpf/modules/02-xaml/overview.en.md), [layout](../../../wpf/modules/03-layout/overview.en.md)
- [Track glossary](../../glossary.en.md)
