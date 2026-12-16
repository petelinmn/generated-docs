---
title: "Assets and Addressables: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 11-assets-and-addressables
part: 2
tags: [unity, assets, addressables, asset-bundles, import]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Assets and Addressables: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Editor and project](../01-editor-and-project/overview.en.md), [Asynchrony](../08-async/overview.en.md) · **Time:** ~3 h

The module is about import, loading on demand and memory. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Import

Import settings (compression, texture size, mipmaps) strongly affect the build size and memory.

## Ways of loading

| Way | When |
|---|---|
| a direct reference | loaded together with the scene or prefab |
| `Resources/` | quick to do, but everything goes into the build |
| Addressables | on demand, local or from a server |

```csharp
using UnityEngine.AddressableAssets;

var handle = Addressables.InstantiateAsync("enemy/goblin");
var goblin = await handle.Task;
// later
Addressables.ReleaseInstance(goblin);
```

## What to remember

- Import defines size
- Load on demand
- Every Load needs a Release
- Dependencies drag themselves
- Group what lives together

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@latest)
- [Unity: Importing assets](https://docs.unity.com/en-us/engine/current/manual)
