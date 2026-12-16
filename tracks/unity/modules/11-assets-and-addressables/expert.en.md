---
title: "Assets and Addressables: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 11-assets-and-addressables
part: 2
tags: [unity, assets, addressables, asset-bundles, import]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Assets and Addressables: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## AssetBundles

Addressables is built on top of AssetBundles and keeps an "address → bundle" catalog. A remote catalog allows content to be updated without a new application version (without new code).

## Memory

A bundle is unloaded when all assets from it are released. For analysis there are the Memory Profiler and build reports.

> ⚠️ Verify: the Addressables package version and report names depend on the Unity version.

## Reference

| API | Purpose |
|---|---|
| `LoadAssetAsync<T>(key)` | load an asset |
| `InstantiateAsync(key)` | load and create |
| `Release(handle)` | release |
| `DownloadDependenciesAsync` | download in advance |
| `GetDownloadSizeAsync` | how much to download |

## Gotchas

### Gotcha 1. Everything in `Resources/`

A long start and a huge build.

### Gotcha 2. No `Release`

A memory leak.

### Gotcha 3. Load errors are not checked

Without a network the object just does not appear.

## Code review checklist

- [ ] Import settings per platform
- [ ] Nothing extra in `Resources`
- [ ] A release for each load
- [ ] Status and errors are checked
- [ ] No duplicated dependencies in bundles
- [ ] The download size is shown to the player

## Interview questions

**1. Why is `Resources` bad?**

<details><summary>Answer</summary>

Everything is in the build and indexed at start.

</details>

**2. What does Addressables give?**

<details><summary>Answer</summary>

Loading by address and content updates.

</details>

**3. Trick: will one of two users releasing unload the asset?**

<details><summary>Answer</summary>

No, the count is not zero yet.

</details>

**4. What is a bundle?**

<details><summary>Answer</summary>

An archive of assets.

</details>

**5. Why are assets duplicated?**

<details><summary>Answer</summary>

A shared dependency is not moved into a group.

</details>

**6. Can code be updated through Addressables?**

<details><summary>Answer</summary>

No, only content.

</details>

**7. What affects texture size in memory?**

<details><summary>Answer</summary>

Resolution, compression format, mipmaps.

</details>

**8. Why `AssetReference`?**

<details><summary>Answer</summary>

A reference without immediate loading.

</details>

**9. How to learn what takes memory?**

<details><summary>Answer</summary>

The Memory Profiler.

</details>

**10. What to check after loading?**

<details><summary>Answer</summary>

The operation status.

</details>

## Cheat sheet

```text
import settings decide size and memory
Addressables: load by key, release every handle
reference counting unloads at zero
group by what loads together
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@latest)
- [Unity: Importing assets](https://docs.unity.com/en-us/engine/current/manual)
