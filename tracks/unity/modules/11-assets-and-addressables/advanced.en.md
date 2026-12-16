---
title: "Assets and Addressables: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 11-assets-and-addressables
part: 2
tags: [unity, assets, addressables, asset-bundles, import]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Assets and Addressables: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Reference counting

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

Each load has its own release. Without `Release` memory grows, and an extra `Release` unloads what is in use.

## Direct references

A prefab with a reference to a big asset drags it into memory. `AssetReference` postpones loading.

## Groups and bundles

Addressables packs assets into bundles by groups. What is used together is put into one group; shared dependencies separately, so as not to duplicate them.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@latest)
- [Unity: Importing assets](https://docs.unity.com/en-us/engine/current/manual)
