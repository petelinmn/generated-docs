---
title: "Assets and Addressables"
lang: en
track: unity
kind: module
doc: overview
slug: 11-assets-and-addressables
part: 2
levels: [1, 2, 3, 4]
tags: [unity, assets, addressables, asset-bundles, import]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Assets and Addressables

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**Import** turns files into assets with per-platform settings. **Addressables** loads them by address on demand and allows content to be updated apart from the application.

## Key ideas

- Import defines size
- Load on demand
- Every Load needs a Release
- Dependencies drag themselves
- Group what lives together

## Minimal example

```csharp
// A model of reference counting: an asset is unloaded only when every handle is released.
var cache = new AssetCache();
var menu = cache.Load("logo");
var hud = cache.Load("logo");              // the second load reuses the same asset
cache.Release(menu);
Console.WriteLine($"after one release:  loaded = {cache.IsLoaded("logo")}");
cache.Release(hud);
Console.WriteLine($"after both:         loaded = {cache.IsLoaded("logo")}");
Console.WriteLine($"disk reads in total: {cache.Reads}");

class AssetCache
{
    private readonly Dictionary<string, int> _references = new();
    public int Reads;

    public string Load(string key)
    {
        if (!_references.ContainsKey(key)) { Reads++; _references[key] = 0; }
        _references[key]++;
        return key;
    }
    public void Release(string key) { if (--_references[key] == 0) _references.Remove(key); }
    public bool IsLoaded(string key) => _references.ContainsKey(key);
}
```

```text
after one release:  loaded = True
after both:         loaded = False
disk reads in total: 1
```

## When you need this

- **Needed:** much content, updates, mobile limits.
- **References are enough:** a small game.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | import and ways of loading |
| [2. Advanced](advanced.en.md) | reference counting and groups |
| [3. Expert](expert.en.md) | bundles, memory |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: testing](../12-testing/overview.en.md)
- [Performance: memory](../13-performance/overview.en.md)
- [Build and CI](../17-build-and-ci/overview.en.md)
- [Track glossary](../../glossary.en.md)
