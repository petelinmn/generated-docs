---
title: "Ассеты и Addressables: продвинутая теория"
lang: ru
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

# Ассеты и Addressables: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Счётчик ссылок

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

Каждой загрузке — своё освобождение. Без `Release` память растёт, а лишний `Release` выгружает используемое.

## Прямые ссылки

Префаб со ссылкой на большой ассет тянет его в память вместе с собой. `AssetReference` откладывает загрузку.

## Группы и бандлы

Addressables упаковывает ассеты в бандлы по группам. То, что используется вместе, кладут в одну группу; общие зависимости — отдельно, чтобы не дублировать.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@latest)
- [Unity: Importing assets](https://docs.unity.com/en-us/engine/current/manual)
