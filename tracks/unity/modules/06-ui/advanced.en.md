---
title: "User interface: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# User interface: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## UI Toolkit

Structure is UXML, styles are USS, behavior is C#:

```xml
<ui:UXML xmlns:ui="UnityEngine.UIElements">
  <ui:Button name="play" text="Play" />
</ui:UXML>
```

```csharp
using UnityEngine.UIElements;

void OnEnable()
{
    var root = GetComponent<UIDocument>().rootVisualElement;
    root.Q<Button>("play").clicked += Play;
}
```

## Update on change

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

## What to choose

| | uGUI | UI Toolkit |
|---|---|---|
| model | scene objects | an element tree |
| styles | on components | USS |
| in the scene world | familiar | support is developing |
| editor tools | no | the main way |

> ⚠️ Verify: UI Toolkit's abilities for world-space interfaces change between versions.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: UI systems](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: UI Toolkit](https://docs.unity.com/en-us/engine/current/manual)
