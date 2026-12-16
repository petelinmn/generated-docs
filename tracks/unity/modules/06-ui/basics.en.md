---
title: "User interface: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# User interface: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Scripting and the life cycle](../03-scripting-and-lifecycle/overview.en.md) · **Time:** ~3 h

The module is about the two interface systems, layout and updating. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## uGUI

Elements are GameObjects with a `RectTransform` inside a `Canvas`.

```csharp
using UnityEngine.UI;
using TMPro;

public class Menu : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private TMP_Text title;

    void OnEnable() => playButton.onClick.AddListener(Play);
    void OnDisable() => playButton.onClick.RemoveListener(Play);

    void Play() => title.text = "Loading...";
}
```

TextMesh Pro is used for text.

## Anchors

```csharp
// A model of anchors: how a UI element's rectangle depends on the screen size.
foreach (var screen in new[] { (Width: 1280, Height: 720), (Width: 2560, Height: 1080) })
{
    Console.WriteLine($"screen {screen.Width}x{screen.Height}");
    // anchored to the top-right corner, fixed size 200x60, offset 20 from the edges
    Console.WriteLine($"  score  x={screen.Width - 20 - 200,4} width={200}");
    // stretched between 10% and 90% of the width
    var left = screen.Width * 10 / 100;
    var right = screen.Width * 90 / 100;
    Console.WriteLine($"  dialog x={left,4} width={right - left}");
    // anchored to the left edge with a position meant for 1280 wide (no anchoring to the right)
    Console.WriteLine($"  badly anchored x=1060 -> {(1060 + 200 <= screen.Width ? "visible" : "off screen")}, {screen.Width - 1260} px from the right edge");
}
```

```text
screen 1280x720
  score  x=1060 width=200
  dialog x= 128 width=1024
  badly anchored x=1060 -> visible, 20 px from the right edge
screen 2560x1080
  score  x=2340 width=200
  dialog x= 256 width=2048
  badly anchored x=1060 -> visible, 1300 px from the right edge
```

An element pinned to the wrong edge ends up in the wrong place at another resolution, and on a narrow screen may go off it.

## What to remember

- Two UI systems
- Anchors solve resolutions
- Update on change
- Canvas changes cost
- State apart from view

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: UI systems](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: UI Toolkit](https://docs.unity.com/en-us/engine/current/manual)
